using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Testably.Abstractions.Testing.Helpers;

namespace Testably.Abstractions.Testing.TimeSystem;

/// <summary>
///     Schedules the timers of the <see cref="MockTimeSystem" /> and moves its <see cref="ITimeProvider" /> from one due
///     time to the next, so that the timers fire in the order of their due time, with the clock at the due time of each
///     timer while its callback runs.
/// </summary>
/// <remarks>
///     Taking the next timer and moving the clock to its due time is one step, but the callback runs after it, so that a
///     callback may wait for another thread that moves the clock. Such a thread may move the clock past the due time of
///     a running callback, so the order holds for the timers that one thread fires. All timers that advance the clock
///     share one thread. Like a real timer, the callback runs on another thread. The thread that fires it waits until
///     the callback completes, so that the clock stands still while it runs. A callback that waits for the clock
///     releases that thread, and a callback that blocks on anything else holds it for at most
///     <see cref="BlockedCallbackLimit" />, as it may wait for the thread that moves the clock. With a strict timer order,
///     the clock never moves on while such a callback blocks: after the strict callback timeout, the scheduler fails, and
///     every later move of the clock throws.
///     The built-in <see cref="TimeProviderMock" /> moves its clock through the scheduler. When any other provider is
///     moved directly, the timers that became due are fired afterward in the background, as the clock is already past
///     them.
/// </remarks>
internal sealed class TimerScheduler
{
	/// <summary>
	///     How long the thread that fired a callback waits for it, when the callback blocks on something else than the
	///     clock, e.g. on a lock held by the code that moves the clock.
	/// </summary>
	/// <remarks>
	///     Only the time in which the thread of the callback is blocked in a wait counts, as a callback whose thread does
	///     not get scheduled on a loaded machine would otherwise let the clock pass the next timer while it still runs.
	/// </remarks>
	private static readonly TimeSpan BlockedCallbackLimit = TimeSpan.FromSeconds(1);

	/// <summary>
	///     How long the timers that advance the clock wait for the creator of the earliest timer to set it up, e.g. for
	///     <c>Task.Delay</c> on the <c>TimeProvider</c> to register its cancellation.
	/// </summary>
	/// <remarks>
	///     A creator usually finishes at once, but on a loaded machine its thread may not run for a while, and a timer
	///     that fires before then cannot be canceled by it. The limit only matters for a creator that never finishes,
	///     e.g. on the token of a disposed source, which then delays the clock once for each such timer.
	/// </remarks>
	private static readonly TimeSpan SetUpLimit = TimeSpan.FromSeconds(5);

	/// <summary>
	///     How often the thread that fired a callback checks whether the callback is blocked.
	/// </summary>
	private static readonly TimeSpan CallbackCheckInterval = TimeSpan.FromMilliseconds(10);

	/// <summary>
	///     How long the thread that fired a callback waits for it at most, also when it never blocks, e.g. when it spins
	///     until the clock moves.
	/// </summary>
	private static readonly TimeSpan RunningCallbackLimit = TimeSpan.FromSeconds(30);

	/// <summary>
	///     The scheduler that moves the clock on the current thread and did not get notified about the change yet.
	/// </summary>
	[ThreadStatic] private static TimerScheduler? _movingClock;

#if NET9_0_OR_GREATER
	private readonly Lock _advanceLock = new();
#else
	private readonly object _advanceLock = new();
#endif
	private readonly SortedSet<ScheduledTimer> _advancingTimers = new(ScheduledTimer.DueTimeComparer);
	private readonly ITimeProvider _clock;
	private readonly object _creatingLock = new();
	private int _creatingTimers;

	/// <summary>
	///     How long the clock waits for the creator of a timer to set it up.
	/// </summary>
	private readonly TimeSpan _setUpLimit;
	private TaskCompletionSource<bool>? _idle;
	private bool _isAdvancing;
	private int _isFiringDuePending;
#if NET9_0_OR_GREATER
	private readonly Lock _lock = new();
#else
	private readonly object _lock = new();
#endif
	private long _nextSequence;
	private int _reservations;
	private long _reservedTicks = long.MinValue;
	private int _runningCallbacks;
	private readonly TimeSpan? _strictCallbackTimeout;
	private string? _strictFailure;
	private readonly SortedSet<ScheduledTimer> _timers = new(ScheduledTimer.DueTimeComparer);

	/// <param name="clock">The clock that the scheduler moves.</param>
	/// <param name="strictCallbackTimeout">
	///     How long to wait for a callback that blocks, before the scheduler fails instead of moving the clock on, or
	///     <see langword="null" /> to move the clock on after the <see cref="BlockedCallbackLimit" />.
	/// </param>
	public TimerScheduler(ITimeProvider clock, TimeSpan? strictCallbackTimeout = null)
	{
		_clock = clock;
		_strictCallbackTimeout = strictCallbackTimeout;
		_setUpLimit = strictCallbackTimeout ?? SetUpLimit;
	}

	/// <summary>
	///     Whether the timers that advance the clock are moving it right now.
	/// </summary>
	internal bool IsAdvancing
	{
		get
		{
			lock (_lock)
			{
				return _isAdvancing;
			}
		}
	}

	/// <summary>
	///     Whether this scheduler moves the clock on the current thread, so that the clock must change without it.
	/// </summary>
	internal bool IsMovingClock
		=> _movingClock == this;

	/// <summary>
	///     Moves the clock by the <paramref name="interval" />. The timers that are due within it fire in the order of
	///     their due time, while the clock is at their due time, and the calling thread waits for each callback until it
	///     completes or blocks.
	/// </summary>
	/// <remarks>
	///     Concurrent calls add up, as each one starts where the calls before it end, even before the clock got there.
	/// </remarks>
	public void AdvanceBy(TimeSpan interval)
	{
		ThrowIfFailed();
		long targetTicks;
		lock (_advanceLock)
		{
			if (interval < TimeSpan.Zero)
			{
				Step(() => _clock.AdvanceBy(interval));
				return;
			}

			// The lock that moves the clock also guards the reservation, so that reading the clock keeps the lock
			// order of moving it.
			targetTicks = AddTicks(Math.Max(_clock.ElapsedTicks, _reservedTicks), interval.Ticks);
			_reservedTicks = targetTicks;
			_reservations++;
		}

		try
		{
			AdvanceTo(targetTicks);
		}
		finally
		{
			lock (_advanceLock)
			{
				if (--_reservations == 0)
				{
					_reservedTicks = long.MinValue;
				}
			}
		}
	}

	/// <summary>
	///     Moves the clock by the <paramref name="interval" /> and fires the timers due until then, in the order of their
	///     due time.
	/// </summary>
	/// <returns>
	///     <see langword="false" />, when the <paramref name="stopAfter" /> predicate stopped the clock after a fired
	///     timer, otherwise <see langword="true" />.
	/// </returns>
	public bool AdvanceBy(TimeSpan interval, Func<ScheduledTimer, bool>? stopAfter)
		=> AdvanceTo(AddTicks(_clock.ElapsedTicks, interval.Ticks), stopAfter);

	/// <summary>
	///     Sets the clock to the <paramref name="value" />, which does not change the elapsed ticks the timers depend on.
	/// </summary>
	public void SetTo(DateTime value)
	{
		ThrowIfFailed();
		lock (_advanceLock)
		{
			Step(() => _clock.SetTo(value));
		}
	}

	/// <summary>
	///     Marks that a timer is created, until <see cref="EndCreatingTimer" />, so that the timers that advance the clock
	///     wait until its creator finished setting it up.
	/// </summary>
	public void BeginCreatingTimer()
	{
		lock (_creatingLock)
		{
			_creatingTimers++;
		}
	}

	/// <summary>
	///     Marks that a timer from <see cref="BeginCreatingTimer" /> is created.
	/// </summary>
	public void EndCreatingTimer()
	{
		lock (_creatingLock)
		{
			if (--_creatingTimers == 0)
			{
				Monitor.PulseAll(_creatingLock);
			}
		}
	}

	/// <summary>
	///     Adds the <paramref name="ticks" /> to the <paramref name="dueTicks" />, without overflowing past the end of the
	///     clock.
	/// </summary>
	public static long AddTicks(long dueTicks, long ticks)
		=> ticks > long.MaxValue - dueTicks ? long.MaxValue : dueTicks + ticks;

	/// <summary>
	///     Moves the clock to the <paramref name="targetTicks" /> and fires the timers due until then, in the order of
	///     their due time.
	/// </summary>
	/// <returns>
	///     <see langword="false" />, when the <paramref name="stopAfter" /> predicate stopped the clock after a fired
	///     timer, otherwise <see langword="true" />.
	/// </returns>
	public bool AdvanceTo(long targetTicks, Func<ScheduledTimer, bool>? stopAfter = null)
	{
		while (TakeNext(targetTicks) is { } next)
		{
			Fire(next);
			if (stopAfter?.Invoke(next) == true)
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	///     Fires the timers that became due while the clock was moved without the scheduler.
	/// </summary>
	/// <remarks>
	///     The first notification while the scheduler moves the clock is about its own change. Any later one comes from a
	///     time change callback that moves the clock again, which therefore has to go through the scheduler.
	/// </remarks>
	public void OnTimeChanged()
	{
		if (IsMovingClock)
		{
			SetMovingClock(null);
			return;
		}

		StartFiringDue();
	}

	/// <summary>
	///     Schedules the <paramref name="timer" />, unless the <paramref name="cancellationToken" /> is canceled or its due
	///     time lies beyond the end of the clock. A timer that is already due fires in the background.
	/// </summary>
	/// <returns><see langword="true" />, when the <paramref name="timer" /> is scheduled.</returns>
	public bool Schedule(ScheduledTimer timer, CancellationToken cancellationToken)
	{
		long now = _clock.ElapsedTicks;
		if (timer.DueTicks > AddTicks(now, DateTime.MaxValue.Ticks - _clock.Read().Ticks))
		{
			return false;
		}

		bool startAdvancing = false;
		lock (_lock)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return false;
			}

			timer.Sequence = _nextSequence++;
			timer.IsScheduled = true;
			_timers.Add(timer);
			if (timer.AdvancesClock)
			{
				_advancingTimers.Add(timer);
				startAdvancing = !_isAdvancing;
				_isAdvancing = true;
			}
		}

		if (startAdvancing)
		{
			CallbackThread.Run(AdvanceToTheAdvancingTimers);
		}
		else if (timer.DueTicks <= _clock.ElapsedTicks)
		{
			StartFiringDue();
		}

		return true;
	}

	/// <summary>
	///     Removes the <paramref name="timer" /> from the schedule, if it did not fire yet.
	/// </summary>
	public void Unschedule(ScheduledTimer timer)
	{
		lock (_lock)
		{
			if (!timer.IsScheduled)
			{
				return;
			}

			Remove(timer);
		}

		if (Volatile.Read(ref _idle) is not null)
		{
			// Not on this thread, as reading the clock waits while the clock notifies about a time change, whose
			// callback may wait for this thread, e.g. to dispose a timer.
			CallbackThread.Run(SignalIfIdle);
		}
	}

	/// <summary>
	///     Moves the clock to the earliest scheduled timer, also a timeout, fires it and waits until its callback
	///     completes or waits for the clock, at most for the <paramref name="timeout" />.
	/// </summary>
	/// <returns><see langword="false" />, when no timer is scheduled, otherwise <see langword="true" />.</returns>
	/// <remarks>
	///     Like the timers that advance the clock, it waits until no timer is being created and until the creator of
	///     the earliest timer set it up.
	/// </remarks>
	public bool AdvanceToNextTimer(int timeout)
	{
		ThrowIfFailed();
		while (true)
		{
			WaitWhileCreatingTimers();
			ScheduledTimer earliest;
			lock (_lock)
			{
				if (_timers.Count == 0)
				{
					return false;
				}

				earliest = _timers.Min!;
			}

			if (earliest.WaitUntilSetUp(_setUpLimit))
			{
				continue;
			}

			// The earliest timer may have been fired or removed, or an earlier one scheduled, in the meantime, so the
			// next attempt checks the timer that is the earliest then.
			if (TakeEarliest(earliest) is not { } next)
			{
				continue;
			}

			if (!StartFiring(next).Ended.Task.Wait(timeout))
			{
				if (_strictCallbackTimeout is null)
				{
					throw ExceptionFactory.TimerCallbackTimeout(timeout);
				}

				throw Fail(ExceptionFactory.StrictTimerCallbackTimeout(DueTimeOf(next),
					TimeSpan.FromMilliseconds(timeout)).Message);
			}

			return true;
		}
	}

	/// <summary>
	///     Describes what keeps the timers from being idle, e.g. for the message of a timeout.
	/// </summary>
	public string DescribeBusyTimers()
	{
		long now = _clock.ElapsedTicks;
		lock (_lock)
		{
			int dueTimers = 0;
			foreach (ScheduledTimer timer in _timers)
			{
				if (timer.DueTicks > now)
				{
					break;
				}

				dueTimers++;
			}

			return $"{_runningCallbacks} running callback(s), {dueTimers} due timer(s) and " +
			       $"{_advancingTimers.Count} timer(s) that advance the clock";
		}
	}

	/// <summary>
	///     Returns a task that completes once the timers are idle: no timer is due or advances the clock on its own and no
	///     timer callback runs, except for callbacks that wait for the clock.
	/// </summary>
	/// <remarks>
	///     The task completes on the thread that made the timers idle, which may be a thread of the scheduler, so it must
	///     only be waited for synchronously. After a failure with a strict timer order, the task is completed, so that the
	///     caller reports the failure.
	/// </remarks>
	public Task WhenIdle()
	{
		long now = _clock.ElapsedTicks;
		lock (_lock)
		{
			if (_strictFailure is not null || IsIdle(now))
			{
				return Task.CompletedTask;
			}

			// It stays until the timers become idle, also when the wait for it timed out, which only costs the check
			// for idle when a callback ends or a timer is removed.
			_idle ??= new TaskCompletionSource<bool>();
			return _idle.Task;
		}
	}

	/// <summary>
	///     Moves the clock to the earliest timer that advances the clock, one fired timer at a time, until no such timer
	///     is left.
	/// </summary>
	/// <remarks>
	///     An exception that a time change callback throws while the clock moves has no caller to report to, so it is
	///     swallowed, unless the clock stopped moving, which would otherwise repeat it forever.
	///     <para />
	///     Before each step, it waits until no timer is being created, as a creator, e.g. of a delay, may cancel or
	///     dispose its timer only once it holds it, and until the creator of the earliest timer set it up, e.g. registered
	///     the token that cancels a delay.
	/// </remarks>
	private void AdvanceToTheAdvancingTimers()
	{
		try
		{
			while (true)
			{
				WaitWhileCreatingTimers();
				ScheduledTimer earliest;
				lock (_lock)
				{
					if (_advancingTimers.Count == 0)
					{
						_isAdvancing = false;
						return;
					}

					earliest = _advancingTimers.Min!;
				}

				if (earliest.WaitUntilSetUp(_setUpLimit))
				{
					continue;
				}

				long targetTicks = earliest.DueTicks;

				long ticksBefore = _clock.ElapsedTicks;
				try
				{
					if (TakeNext(targetTicks) is { } next)
					{
						Fire(next);
					}
				}
				catch (Exception) when (_clock.ElapsedTicks != ticksBefore)
				{
					// The timer stays scheduled and fires in the next iteration, as the clock already reached it.
				}
			}
		}
		catch (Exception)
		{
			lock (_lock)
			{
				_isAdvancing = false;
			}

			throw;
		}
	}

	/// <summary>
	///     Lets a callback that waits for the clock release the thread that fired it, so that the clock can move on.
	/// </summary>
	/// <remarks>
	///     Only the waits of the <see cref="MockTimeSystem" /> that end when the clock moves release it. Waiting in the
	///     handshake of <see cref="ITimerMock.Wait(int, int, Action{ITimerMock})" /> does not, so that the clock stands still
	///     while its callback runs.
	/// </remarks>
	public static void ReleaseClock()
		=> FiringCallback.Current?.End();

	/// <summary>
	///     Runs the callback of the <paramref name="timer" /> on a <see cref="CallbackThread" /> and waits until it
	///     completes, until it waits for the clock (<see cref="ReleaseClock" />), or until it blocked for the
	///     <see cref="BlockedCallbackLimit" />.
	/// </summary>
	/// <remarks>
	///     The callback does not run on the thread pool, as the thread that waits for it often is a pool thread itself,
	///     so that waiting callbacks would starve each other of threads. The limit only counts from the start of the
	///     callback.
	///     <para />
	///     The completion sources are only waited for synchronously, so they do not run their continuations
	///     asynchronously: on .NET Framework, that would wake each waiting thread through the thread pool.
	/// </remarks>
	private void Fire(ScheduledTimer timer)
	{
		FiringCallback firing = StartFiring(timer);
		if (_strictCallbackTimeout is { } timeout)
		{
			if (!firing.Ended.Task.Wait(timeout))
			{
				throw Fail(ExceptionFactory.StrictTimerCallbackTimeout(DueTimeOf(timer), timeout).Message);
			}

			return;
		}

		Stopwatch running = Stopwatch.StartNew();
		TimeSpan blocked = TimeSpan.Zero;
		while (!firing.Ended.Task.Wait(CallbackCheckInterval) &&
		       blocked < BlockedCallbackLimit && running.Elapsed < RunningCallbackLimit)
		{
			if (firing.IsBlocked)
			{
				blocked += CallbackCheckInterval;
			}
		}
	}

	/// <summary>
	///     Describes the time at which the <paramref name="timer" /> is due, for the message of a failure.
	/// </summary>
	/// <remarks>
	///     Falls back to the elapsed time, when the clock was set so close to the end of its range that the due time
	///     lies beyond it, so that describing the timer never keeps the failure from being recorded.
	/// </remarks>
	private string DueTimeOf(ScheduledTimer timer)
	{
		long ticksSinceDue = _clock.ElapsedTicks - timer.DueTicks;
		DateTime now = _clock.Read();
		return ticksSinceDue <= now.Ticks && ticksSinceDue >= now.Ticks - DateTime.MaxValue.Ticks
			? now.AddTicks(-ticksSinceDue).ToString("O", CultureInfo.InvariantCulture)
			: $"{TimeSpan.FromTicks(timer.DueTicks)} elapsed";
	}

	/// <summary>
	///     Lets the scheduler fail with the <paramref name="message" />, so that the clock never moves on.
	/// </summary>
	/// <remarks>
	///     The waits for idle timers are woken, so that they report the failure instead of their own timeout.
	/// </remarks>
	/// <returns>The exception to throw, which reports the first failure of the scheduler.</returns>
	private TimeoutException Fail(string message)
	{
		TaskCompletionSource<bool>? idle;
		string failure;
		lock (_lock)
		{
			failure = _strictFailure ??= message;
			idle = _idle;
			_idle = null;
		}

		idle?.TrySetResult(true);
		return new TimeoutException(failure);
	}

	/// <summary>
	///     Throws a <see cref="TimeoutException" />, when a callback blocked for longer than the strict callback timeout.
	/// </summary>
	public void ThrowIfFailed()
	{
		if (Volatile.Read(ref _strictFailure) is { } failure)
		{
			throw new TimeoutException(failure);
		}
	}

	/// <summary>
	///     Runs the callback of the <paramref name="timer" /> on a <see cref="CallbackThread" /> and waits until it
	///     started.
	/// </summary>
	private FiringCallback StartFiring(ScheduledTimer timer)
	{
		FiringCallback firing = new(this);
		CallbackThread.Run(() => RunFiringCallback(firing, timer));
		firing.Started.Task.Wait();
		return firing;
	}

	/// <summary>
	///     Runs the callback of the <paramref name="timer" /> as the <paramref name="firing" /> callback of the current
	///     thread.
	/// </summary>
	private static void RunFiringCallback(FiringCallback firing, ScheduledTimer timer)
	{
		FiringCallback.Current = firing;
		firing.Start();
		try
		{
			timer.RunCallback();
		}
		finally
		{
			FiringCallback.Current = null;
			firing.End();
		}
	}

	/// <summary>
	///     A dedicated thread for timer callbacks and for the loops that fire them, which is reused for the next one once
	///     it is idle, so that neither waits for the thread pool nor pays for creating a thread. Starting a loop then
	///     does not block the code that schedules a timer until a new thread runs.
	/// </summary>
	/// <remarks>
	///     A new thread only starts when all callback threads are busy, e.g. blocked in a callback. The most recently
	///     idle thread is reused first, so that the others stay idle and end after the <see cref="IdleLimit" />.
	/// </remarks>
	private sealed class CallbackThread
	{
		private static readonly TimeSpan IdleLimit = TimeSpan.FromSeconds(10);
		private static readonly LinkedList<CallbackThread> Idle = new();
		private readonly LinkedListNode<CallbackThread> _idleNode;
		private readonly SemaphoreSlim _signal = new(0);
		private Action? _work;

		private CallbackThread()
		{
			_idleNode = new LinkedListNode<CallbackThread>(this);
		}

		/// <summary>
		///     Runs the <paramref name="work" /> on an idle callback thread, or on a new one, when all are busy.
		/// </summary>
		/// <remarks>
		///     A new thread does not capture the execution context of the code that starts it, as it outlives that code;
		///     the timer runs its callback with the execution context of its creator.
		/// </remarks>
		public static void Run(Action work)
		{
			CallbackThread? callbackThread = null;
			lock (Idle)
			{
				if (Idle.Last is { } node)
				{
					Idle.Remove(node);
					callbackThread = node.Value;
				}
			}

			if (callbackThread is null)
			{
				callbackThread = new CallbackThread();
				Thread thread = new(callbackThread.Loop) { IsBackground = true, Name = "Testably timer callback", };
				if (ExecutionContext.IsFlowSuppressed())
				{
					thread.Start();
				}
				else
				{
					using AsyncFlowControl _ = ExecutionContext.SuppressFlow();
					thread.Start();
				}
			}

			callbackThread._work = work;
			callbackThread._signal.Release();
		}

		private void Loop()
		{
			while (true)
			{
				if (!_signal.Wait(IdleLimit))
				{
					lock (Idle)
					{
						if (_idleNode.List is not null)
						{
							Idle.Remove(_idleNode);
							_signal.Dispose();
							return;
						}
					}

					continue;
				}

				Action? work = _work;
				_work = null;
				try
				{
					work?.Invoke();
				}
				catch (Exception)
				{
					// The timer reports the exception of its callback; nothing else must end the shared thread.
				}

				lock (Idle)
				{
					Idle.AddLast(_idleNode);
				}
			}
		}
	}

	private void FireDue()
	{
		Volatile.Write(ref _isFiringDuePending, 0);
		AdvanceBy(TimeSpan.Zero, null);
	}

	/// <summary>
	///     Fires the due timers in the background, unless that is already pending, as one run fires all due timers.
	/// </summary>
	private void StartFiringDue()
	{
		if (Interlocked.Exchange(ref _isFiringDuePending, 1) == 0)
		{
			CallbackThread.Run(FireDue);
		}
	}

	private void WaitWhileCreatingTimers()
	{
		lock (_creatingLock)
		{
			while (_creatingTimers > 0)
			{
				Monitor.Wait(_creatingLock);
			}
		}
	}

	private void MoveTo(long ticks)
	{
		long now = _clock.ElapsedTicks;
		if (ticks > now)
		{
			Step(() => _clock.AdvanceBy(TimeSpan.FromTicks(ticks - now)));
		}
	}

	/// <summary>
	///     Whether the timers are idle at the elapsed ticks <paramref name="now" />. Must be called while holding
	///     <see cref="_lock" />.
	/// </summary>
	private bool IsIdle(long now)
		=> _runningCallbacks == 0 &&
		   _advancingTimers.Count == 0 &&
		   (_timers.Count == 0 || _timers.Min!.DueTicks > now);

	private void OnCallbackEnded()
	{
		lock (_lock)
		{
			_runningCallbacks--;
		}

		SignalIfIdle();
	}

	/// <summary>
	///     Completes the task of <see cref="WhenIdle" />, when the timers are idle.
	/// </summary>
	/// <remarks>
	///     The clock is read before the schedule is locked, as moving the clock locks it and notifies about the change,
	///     whose callbacks may schedule timers.
	/// </remarks>
	private void SignalIfIdle()
	{
		if (Volatile.Read(ref _idle) is null)
		{
			return;
		}

		long now = _clock.ElapsedTicks;
		TaskCompletionSource<bool>? idle;
		lock (_lock)
		{
			if (_idle is null || !IsIdle(now))
			{
				return;
			}

			idle = _idle;
			_idle = null;
		}

		idle.TrySetResult(true);
	}

	private void Remove(ScheduledTimer timer)
	{
		timer.IsScheduled = false;
		_timers.Remove(timer);
		_advancingTimers.Remove(timer);
	}

	/// <summary>
	///     Sets the scheduler that moves the clock on the current thread and returns the previous one.
	/// </summary>
	private static TimerScheduler? SetMovingClock(TimerScheduler? scheduler)
	{
		TimerScheduler? previous = _movingClock;
		_movingClock = scheduler;
		return previous;
	}

	private void Step(Action changeTime)
	{
		TimerScheduler? previous = SetMovingClock(this);
		try
		{
			changeTime();
		}
		finally
		{
			SetMovingClock(previous);
		}
	}

	/// <summary>
	///     Moves the clock to the earliest timer due until the <paramref name="targetTicks" /> and takes it from the
	///     schedule, or moves the clock to the <paramref name="targetTicks" /> and returns <see langword="null" />.
	/// </summary>
	/// <remarks>
	///     The schedule is not locked while the clock moves, as moving it notifies about the time change, whose callbacks
	///     may change timers. The timer stays on the schedule until the clock reached it, so that it is not lost when
	///     moving the clock throws.
	/// </remarks>
	private ScheduledTimer? TakeNext(long targetTicks)
	{
		ThrowIfFailed();
		lock (_advanceLock)
		{
			while (true)
			{
				long dueTicks;
				lock (_lock)
				{
					dueTicks = _timers.Count > 0 ? Math.Min(_timers.Min!.DueTicks, targetTicks) : targetTicks;
				}

				MoveTo(dueTicks);
				lock (_lock)
				{
					if (_timers.Count > 0 && _timers.Min!.DueTicks <= dueTicks)
					{
						ScheduledTimer next = _timers.Min;
						Remove(next);
						// Counted from here, as the timer is no longer on the schedule, until its callback ends.
						_runningCallbacks++;
						return next;
					}
				}

				if (dueTicks == targetTicks)
				{
					return null;
				}
			}
		}
	}

	/// <summary>
	///     Moves the clock to the <paramref name="expected" /> timer and takes it from the schedule, or returns
	///     <see langword="null" /> without moving the clock, when it is no longer the earliest scheduled timer.
	/// </summary>
	/// <remarks>
	///     It holds the lock that moves the clock while it checks the earliest timer, so that no other thread moves the
	///     clock past it in between. A timer that is removed right after the check leaves the clock at its due time.
	/// </remarks>
	private ScheduledTimer? TakeEarliest(ScheduledTimer expected)
	{
		lock (_advanceLock)
		{
			lock (_lock)
			{
				if (_timers.Count == 0 || _timers.Min != expected)
				{
					return null;
				}
			}

			return TakeNext(expected.DueTicks);
		}
	}

	/// <summary>
	///     A timer callback that runs on its own thread, while the thread that fired it waits.
	/// </summary>
	private sealed class FiringCallback(TimerScheduler scheduler)
	{
		/// <summary>
		///     The callback that runs on the current thread.
		/// </summary>
		[ThreadStatic] public static FiringCallback? Current;

		private Thread? _thread;

		/// <summary>
		///     Whether the thread of the callback is blocked in a wait, once it <see cref="Started" />.
		/// </summary>
		public bool IsBlocked => _thread!.ThreadState.HasFlag(System.Threading.ThreadState.WaitSleepJoin);

		/// <summary>
		///     Completed when the callback completes or waits for the clock.
		/// </summary>
		public TaskCompletionSource<bool> Ended { get; } = new();

		/// <summary>
		///     Completed when the callback got a thread and starts.
		/// </summary>
		public TaskCompletionSource<bool> Started { get; } = new();

		/// <summary>
		///     Marks that the callback starts on the current thread.
		/// </summary>
		public void Start()
		{
			_thread = Thread.CurrentThread;
			Started.TrySetResult(true);
		}

		/// <summary>
		///     Marks that the callback completed or waits for the clock, after which it no longer keeps the timers from
		///     being idle.
		/// </summary>
		public void End()
		{
			if (Ended.TrySetResult(true))
			{
				scheduler.OnCallbackEnded();
			}
		}
	}

	/// <summary>
	///     A timer on the schedule of the <see cref="TimerScheduler" />.
	/// </summary>
	/// <param name="dueTicks">The <see cref="ITimeProvider.ElapsedTicks" /> at which the timer is due.</param>
	/// <param name="advancesClock">Whether the timer moves the clock to its due time on its own.</param>
	/// <param name="fire">Runs the callback of the timer.</param>
	/// <param name="isBeingSetUp">
	///     Whether the creator of the timer is still setting it up, or <see langword="null" /> when it is done once the
	///     timer is created.
	/// </param>
	internal sealed class ScheduledTimer(
		long dueTicks,
		bool advancesClock,
		Action fire,
		Func<bool>? isBeingSetUp = null)
	{
		/// <summary>
		///     Orders the timers by their due time, and timers with the same due time by the order of scheduling.
		/// </summary>
		public static readonly IComparer<ScheduledTimer> DueTimeComparer = Comparer<ScheduledTimer>.Create(
			(x, y) => x.DueTicks != y.DueTicks
				? x.DueTicks.CompareTo(y.DueTicks)
				: x.Sequence.CompareTo(y.Sequence));

		private Func<bool>? _isBeingSetUp = isBeingSetUp;
		private volatile bool _isScheduled;

		/// <summary>
		///     Whether the timer moves the clock to its due time on its own.
		/// </summary>
		public bool AdvancesClock { get; } = advancesClock;

		/// <summary>
		///     The <see cref="ITimeProvider.ElapsedTicks" /> at which the timer is due.
		/// </summary>
		public long DueTicks { get; } = dueTicks;

		/// <summary>
		///     Whether the timer is on the schedule, i.e. neither fired nor removed.
		/// </summary>
		public bool IsScheduled
		{
			get => _isScheduled;
			set => _isScheduled = value;
		}

		/// <summary>
		///     The order of timers with the same due time.
		/// </summary>
		public long Sequence { get; set; }

		/// <summary>
		///     Runs the callback of the timer.
		/// </summary>
		public void RunCallback() => fire();

		/// <summary>
		///     Waits until the creator set the timer up, at most for the <paramref name="limit" />.
		/// </summary>
		/// <remarks>
		///     It checks only once, as a creator sets its timer up only once, and the limit keeps a creator that never
		///     completes it, e.g. on the token of a disposed source, from stopping the clock.
		/// </remarks>
		/// <param name="limit">How long to wait at most, or <see cref="Timeout.InfiniteTimeSpan" />.</param>
		/// <returns><see langword="true" />, when it waited.</returns>
		public bool WaitUntilSetUp(TimeSpan limit)
		{
			Func<bool>? isSettingUp = Interlocked.Exchange(ref _isBeingSetUp, null);
			if (isSettingUp?.Invoke() != true)
			{
				return false;
			}

			Stopwatch stopwatch = Stopwatch.StartNew();
			SpinWait spinWait = default;
			while (isSettingUp() && (limit == Timeout.InfiniteTimeSpan || stopwatch.Elapsed < limit))
			{
				spinWait.SpinOnce();
			}

			return true;
		}
	}
}
