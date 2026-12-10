using System;
#if FEATURE_TIMEPROVIDER
using System.Reflection;
#endif
using System.Threading;
using System.Threading.Tasks;
using Testably.Abstractions.Testing.Helpers;
using Testably.Abstractions.TimeSystem;
using ITimer = Testably.Abstractions.TimeSystem.ITimer;

namespace Testably.Abstractions.Testing.TimeSystem;

internal sealed class TimerMock : ITimerMock
{
#if FEATURE_TIMEPROVIDER
	#pragma warning disable S3011 // Read-only access: the private `Task.DelayPromiseWithCancellation` cannot be referenced, and a missing member falls back to `null`.
	private static readonly FieldInfo? DelayRegistrationField = typeof(Task)
		.GetNestedType("DelayPromiseWithCancellation", BindingFlags.NonPublic)?
		.GetField("_registration", BindingFlags.Instance | BindingFlags.NonPublic);
	#pragma warning restore S3011
#endif

	private readonly TimerCallback _callback;
	private CancellationTokenSource? _cancellationTokenSource;
	private TimeSpan _dueTime;
	private Exception? _exception;
	private readonly ExecutionContext? _executionContext;
	private long _executionCount;
	private bool _isDisposed;
#if NET9_0_OR_GREATER
	private readonly Lock _lock = new();
#else
	private readonly object _lock = new();
#endif
	private readonly MockTimeSystem _mockTimeSystem;
	private Action? _onDispose;
	private TimeSpan _period;
	private readonly bool _autoAdvance;
	private TimerScheduler.ScheduledTimer? _scheduled;
	private readonly object? _state;
	private readonly TimerStrategy _timerStrategy;
	private WaitHandshake? _waitHandshake;

	internal TimerMock(MockTimeSystem timeSystem,
		TimerStrategy timerStrategy,
		TimerCallback callback,
		object? state,
		TimeSpan dueTime,
		TimeSpan period,
		bool autoAdvance)
	{
		if (dueTime.TotalMilliseconds < -1)
		{
			throw ExceptionFactory.TimerArgumentOutOfRange(nameof(dueTime),
				(long)dueTime.TotalMilliseconds);
		}

		if (period.TotalMilliseconds < -1)
		{
			throw ExceptionFactory.TimerArgumentOutOfRange(nameof(period),
				(long)period.TotalMilliseconds);
		}

		_mockTimeSystem = timeSystem;
		_timerStrategy = timerStrategy;
		_callback = callback;
		_state = state;
		_dueTime = dueTime;
		_period = period;
		_autoAdvance = autoAdvance;
		_executionContext = ExecutionContext.Capture();
		if (_timerStrategy.Mode == TimerMode.StartImmediately)
		{
			Start();
		}
	}

	#region ITimerMock Members

	/// <inheritdoc cref="ITimeSystemEntity.TimeSystem" />
	public ITimeSystem TimeSystem
		=> _mockTimeSystem;

	/// <inheritdoc cref="ITimerMock.ExecutionCount" />
	public long ExecutionCount
		=> Volatile.Read(ref _executionCount);

	/// <inheritdoc cref="ITimer.Change(int, int)" />
	public bool Change(int dueTime, int period)
		=> Change(TimeSpan.FromMilliseconds(dueTime), TimeSpan.FromMilliseconds(period));

	/// <inheritdoc cref="ITimer.Change(long, long)" />
	public bool Change(long dueTime, long period)
		=> Change(TimeSpan.FromMilliseconds(dueTime), TimeSpan.FromMilliseconds(period));

	/// <inheritdoc cref="ITimer.Change(TimeSpan, TimeSpan)" />
	public bool Change(TimeSpan dueTime, TimeSpan period)
	{
		if (_isDisposed)
		{
#if NET8_0_OR_GREATER
			return false;
#else
			throw ExceptionFactory.ObjectDisposed();
#endif
		}

		if (dueTime.TotalMilliseconds < -1)
		{
			throw ExceptionFactory.TimerArgumentOutOfRange(nameof(dueTime),
				(long)dueTime.TotalMilliseconds);
		}

		if (period.TotalMilliseconds < -1)
		{
			throw ExceptionFactory.TimerArgumentOutOfRange(nameof(period),
				(long)period.TotalMilliseconds);
		}

		try
		{
			Stop();
			_dueTime = dueTime;
			_period = period;
			Start();
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <inheritdoc cref="IDisposable.Dispose()" />
	public void Dispose()
	{
		if (!_isDisposed)
		{
			_isDisposed = true;
			Stop();
			_onDispose?.Invoke();
			lock (_lock)
			{
				_cancellationTokenSource?.Dispose();
				_cancellationTokenSource = null;
			}
		}
	}

	/// <inheritdoc cref="ITimer.Dispose(WaitHandle)" />
	public bool Dispose(WaitHandle notifyObject)
	{
		if (_isDisposed)
		{
			return false;
		}

		switch (notifyObject)
		{
#if FEATURE_TIMER_DISPOSE_SIGNALS_ONLY_EVENTS_ON_UNIX
			case Mutex or Semaphore when !OperatingSystem.IsWindows():
				// Since .NET 11, Unix disposes the timer and then fails to signal anything but an event.
				Dispose();
				throw new InvalidOperationException("The handle is invalid.");
#endif
			case Mutex m:
				m.WaitOne();
				Dispose();
				m.ReleaseMutex();
				break;
			case Semaphore s:
				s.WaitOne();
				Dispose();
				s.Release();
				break;
			case EventWaitHandle e:
				Dispose();
				e.Set();
				break;
			default:
				throw new NotSupportedException(
					$"The wait handle '{nameof(notifyObject)}' is of type '{notifyObject.GetType()}' which is not supported!");
		}

		return true;
	}

#if FEATURE_ASYNC_DISPOSABLE
	/// <inheritdoc cref="IAsyncDisposable.DisposeAsync()" />
	public ValueTask DisposeAsync()
	{
		Dispose();
#if NETSTANDARD2_1
		return new ValueTask();
#else
		return ValueTask.CompletedTask;
#endif
	}
#endif

	/// <inheritdoc cref="ITimerMock.Wait(int, int, Action{ITimerMock})" />
	public ITimerMock Wait(
		int executionCount = 1,
		int timeout = 10000,
		Action<ITimerMock>? callback = null)
	{
		if (executionCount <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(executionCount),
				"Execution count must be greater than zero.");
		}

		if (timeout < -1)
		{
			throw new ArgumentOutOfRangeException(nameof(timeout));
		}

		WaitHandshake handshake = new(executionCount);
		Volatile.Write(ref _waitHandshake, handshake);
		if (_timerStrategy.Mode != TimerMode.StartImmediately)
		{
			Start();
		}

		TimerScheduler.ReleaseClock();
		try
		{
			if (!handshake.Reached.Task.Wait(timeout, CancellationToken.None))
			{
				throw ExceptionFactory.TimerWaitTimeoutException(executionCount, timeout);
			}

			if (_exception != null)
			{
				throw _exception;
			}

			callback?.Invoke(this);
		}
		finally
		{
			Interlocked.CompareExchange(ref _waitHandshake, null, handshake);
			handshake.Continue.TrySetResult(true);
		}

		return this;
	}

	#endregion

	internal void RegisterOnDispose(Action? onDispose)
	{
		_onDispose = onDispose;
	}

	/// <summary>
	///     Whether the timer is a timeout, like the one of <c>new CancellationTokenSource(TimeSpan, TimeProvider)</c> or of
	///     <c>Task.WaitAsync(TimeSpan, TimeProvider)</c>, which must not move the clock on its own, so that the operation it
	///     guards is not canceled before it starts. A timeout fires once, so a periodic timer is never one.
	/// </summary>
	/// <remarks>
	///     <c>Task.WaitAsync</c> passes its private <c>Task.CancellationPromise&lt;TResult&gt;</c> as state, which is
	///     recognized by its name, as it cannot be referenced.
	/// </remarks>
	private bool IsTimeout()
		=> _period.TotalMilliseconds <= 0 &&
		   (_state is CancellationTokenSource ||
		    (_state?.GetType() is { IsGenericType: true, Name: "CancellationPromise`1", } type &&
		     type.DeclaringType == typeof(Task)));

	/// <summary>
	///     Returns whether the creator of the timer with the <paramref name="state" /> is still setting it up, or
	///     <see langword="null" /> when it is done once the timer is created.
	/// </summary>
	/// <remarks>
	///     <c>Task.Delay(TimeSpan, TimeProvider, CancellationToken)</c> passes its private
	///     <c>Task.DelayPromiseWithCancellation</c> as state and registers its token only after it created the timer, so
	///     that a timeout which fires before would not cancel it. Its registration is read by reflection, as the type
	///     cannot be referenced.
	/// </remarks>
	#pragma warning disable S1172 // The parameter is only used when `FEATURE_TIMEPROVIDER` is defined.
	private static Func<bool>? GetIsBeingSetUp(object? state)
	#pragma warning restore S1172
	{
#if FEATURE_TIMEPROVIDER
		if (DelayRegistrationField is { } field && state is Task delay &&
		    delay.GetType() == field.DeclaringType)
		{
			return () => !delay.IsCompleted &&
			             field.GetValue(delay) is CancellationTokenRegistration registration &&
			             registration.Equals(default);
		}
#endif
		return null;
	}

	private void Execute(TimerScheduler.ScheduledTimer scheduled, CancellationToken cancellationToken)
	{
		if (!TryExecute(scheduled.DueTicks, cancellationToken))
		{
			lock (_lock)
			{
				if (_scheduled == scheduled)
				{
					_scheduled = null;
				}
			}
		}
	}

	/// <summary>
	///     Runs the callback and schedules the next run, if there is one.
	/// </summary>
	private bool TryExecute(long dueTicks, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return false;
		}

		try
		{
			InvokeCallback();
		}
		catch (Exception swallowedException)
		{
			_exception = swallowedException;
		}

		Interlocked.Increment(ref _executionCount);

		if (Volatile.Read(ref _waitHandshake) is { } handshake && handshake.Signal())
		{
			try
			{
				handshake.Continue.Task.Wait(cancellationToken);
			}
			catch (OperationCanceledException)
			{
				return false;
			}
		}

		if ((_exception != null && !_timerStrategy.SwallowExceptions) ||
		    _period.TotalMilliseconds <= 0)
		{
			return false;
		}

		return Schedule(TimerScheduler.AddTicks(dueTicks, _period.Ticks), cancellationToken);
	}

	/// <summary>
	///     Runs the callback with the execution context of the creator of the timer, like a real timer.
	/// </summary>
	private void InvokeCallback()
	{
		if (_executionContext is null)
		{
			_callback(_state);
			return;
		}

		ExecutionContext.Run(_executionContext.CreateCopy(), static timer =>
		{
			TimerMock timerMock = (TimerMock)timer!;
			timerMock._callback(timerMock._state);
		}, this);
	}

	private bool Schedule(long dueTicks, CancellationToken cancellationToken)
	{
		TimerScheduler.ScheduledTimer? scheduled = null;
		scheduled = new TimerScheduler.ScheduledTimer(dueTicks, _autoAdvance && !IsTimeout(),
			() => Execute(scheduled!, cancellationToken), GetIsBeingSetUp(_state));
		lock (_lock)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return false;
			}

			_scheduled = scheduled;
		}

		return _mockTimeSystem.Scheduler.Schedule(scheduled, cancellationToken);
	}

	private void Start()
	{
		CancellationTokenSource cancellationTokenSource = new();
		CancellationToken token = cancellationTokenSource.Token;
		Stop(cancellationTokenSource);
		if (token.IsCancellationRequested || _dueTime.TotalMilliseconds < 0)
		{
			return;
		}

		Schedule(TimerScheduler.AddTicks(_mockTimeSystem.TimeProvider.ElapsedTicks, _dueTime.Ticks),
			token);
	}

	/// <summary>
	///     Stops the current run and installs the <paramref name="next" /> run in the same step, so that concurrent
	///     restarts cannot leave a run behind.
	/// </summary>
	private void Stop(CancellationTokenSource? next = null)
	{
		TimerScheduler.ScheduledTimer? scheduled;
		lock (_lock)
		{
			try
			{
				_cancellationTokenSource?.Cancel();
			}
			catch (ObjectDisposedException)
			{
				// Ignore if the cancellationTokenSource is already disposed.
			}

			_cancellationTokenSource?.Dispose();
			_cancellationTokenSource = next;
			if (_isDisposed && next is not null)
			{
				next.Cancel();
				next.Dispose();
				_cancellationTokenSource = null;
			}

			scheduled = _scheduled;
			_scheduled = null;
		}

		if (scheduled is not null)
		{
			_mockTimeSystem.Scheduler.Unschedule(scheduled);
		}
	}

	/// <summary>
	///     Lets a <see cref="Wait(int, int, Action{ITimerMock})" /> run its callback while the timer is blocked after the
	///     expected execution. Each wait has its own handshake, so that a late or canceled execution cannot release a later
	///     wait.
	/// </summary>
	/// <remarks>
	///     The completion sources are only waited for synchronously, so they do not run their continuations
	///     asynchronously: on .NET Framework, that would wake each waiting thread through the thread pool.
	/// </remarks>
	private sealed class WaitHandshake(int executionCount)
	{
		private int _remaining = executionCount;

		/// <summary>
		///     Completed by the wait, so that the blocked timer continues.
		/// </summary>
		public TaskCompletionSource<bool> Continue { get; } = new();

		/// <summary>
		///     Completed by the timer at the expected execution.
		/// </summary>
		public TaskCompletionSource<bool> Reached { get; } = new();

		/// <summary>
		///     Counts an execution and returns <see langword="true" /> for the expected one, after which the timer has to
		///     wait for <see cref="Continue" />.
		/// </summary>
		public bool Signal()
		{
			if (Interlocked.Decrement(ref _remaining) != 0)
			{
				return false;
			}

			Reached.TrySetResult(true);
			return true;
		}
	}
}
