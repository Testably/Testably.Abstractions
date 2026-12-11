using aweXpect.Synchronous;
using System.Collections.Generic;
using System.IO;
using Testably.Abstractions.Testing.FileSystem;

namespace Testably.Abstractions.Testing.Tests.FileSystem;

public class ChangeHandlerTests
{
	public MockFileSystem FileSystem { get; } = new();

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_CustomException_ShouldNotCreateDirectory(
		string path, Exception exceptionToThrow)
	{
		FileSystem.Intercept.Event(_ =>
		{
			Synchronously.Verify(That(FileSystem.Directory.Exists(path)).IsFalse());
			throw exceptionToThrow;
		});
		Exception? exception = Record.Exception(() =>
		{
			FileSystem.Directory.CreateDirectory(path);
		});

		await That(FileSystem.Directory.Exists(path)).IsFalse();
		await That(exception).IsEqualTo(exceptionToThrow);
	}

	[Test]
	public async Task MoveDirectory_WithOnlyAnInterceptCallback_ShouldMoveAllDescendants()
	{
		FileSystem.Initialize()
			.WithSubdirectory("src").Initialized(s => s
				.WithSubdirectory("a").Initialized(a => a.WithFile("a.txt"))
				.WithSubdirectory("b").Initialized(b => b.WithFile("b.txt")));
		List<string> intercepted = [];
		FileSystem.Intercept.Event(c => intercepted.Add(c.Path));

		FileSystem.Directory.Move("src", "dst");

		await That(FileSystem.Directory.GetFiles("dst", "*", SearchOption.AllDirectories))
			.HasCount(2);
		await That(FileSystem.Directory.Exists("src")).IsFalse();
		await That(intercepted).IsNotEmpty();
	}

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_CustomException_ShouldOnlyTriggerChangeOccurring(
		string path, Exception exceptionToThrow)
	{
		string? receivedPath = null;
		FileSystem.Intercept.Event(_ => throw exceptionToThrow);
		Exception? exception = Record.Exception(() =>
		{
			FileSystem.Directory.CreateDirectory(path);
		});

		await That(exception).IsEqualTo(exceptionToThrow);
		await That(receivedPath!).IsNull();
	}

	[Test]
	[AutoArguments]
	public async Task
		CreateDirectory_WithParentDirectories_ShouldTriggerNotificationForEachDirectory(
			string path1, string path2, string path3)
	{
		FileSystem.Initialize();

		string path = FileSystem.Path.Combine(path1, path2, path3);
		int eventCount = 0;
		using IAwaitableCallback<ChangeDescription> onEvent = FileSystem.Notify
			.OnEvent(c =>
				{
					Console.WriteLine($"Received event {c}");
					eventCount++;
				},
				c => c.ChangeType == WatcherChangeTypes.Created);
		FileSystem.Directory.CreateDirectory(path);

		onEvent.Wait(3);

		await That(eventCount).IsEqualTo(3);
	}

	[Test]
	[MethodDataSource(nameof(NotificationTriggeringMethods))]
	public async Task ExecuteCallback_ShouldTriggerNotification(
		Action<IFileSystem, string>? initialization,
		Action<IFileSystem, string> callback,
		WatcherChangeTypes expectedChangeType,
		FileSystemTypes expectedFileSystemType,
		string path)
	{
		string? receivedPath = null;
		FileSystem.Initialize();
		initialization?.Invoke(FileSystem, path);

		using IAwaitableCallback<ChangeDescription> onEvent = FileSystem.Notify
			.OnEvent(c => receivedPath = c.Path,
				c => c.ChangeType == expectedChangeType &&
				     c.FileSystemType == expectedFileSystemType);

		callback.Invoke(FileSystem, path);

		onEvent.Wait();

		await That(receivedPath).IsEqualTo(FileSystem.Path.GetFullPath(path));
	}

	public static
		IEnumerable<(Action<IFileSystem, string>?, Action<IFileSystem, string>, WatcherChangeTypes,
			FileSystemTypes, string)> NotificationTriggeringMethods()
	{
		yield return (null, (f, p) => f.Directory.CreateDirectory(p), WatcherChangeTypes.Created,
			FileSystemTypes.Directory, $"path_{Guid.NewGuid()}");
		yield return ((f, p) => f.Directory.CreateDirectory(p), (f, p) => f.Directory.Delete(p),
			WatcherChangeTypes.Deleted, FileSystemTypes.Directory, $"path_{Guid.NewGuid()}");
		yield return (null, (f, p) => f.File.WriteAllText(p, null), WatcherChangeTypes.Created,
			FileSystemTypes.File, $"path_{Guid.NewGuid()}");
		yield return ((f, p) => f.File.WriteAllText(p, null), (f, p) => f.File.Delete(p),
			WatcherChangeTypes.Deleted, FileSystemTypes.File, $"path_{Guid.NewGuid()}");
	}

	[Test]
	[AutoArguments]
	public async Task OnEventOrReplay_CallbackThrowsDuringReplay_ShouldNotLeakWaiter(string path)
	{
		FileSystem.File.WriteAllText(path, null);

		void Subscribe()
			=> FileSystem.Notify.OnEventOrReplay(_ => throw new InvalidOperationException("boom"));

		await That(Subscribe).Throws<InvalidOperationException>().WithMessage("boom");

		void TriggerAnotherChange() => FileSystem.File.WriteAllText(path, "more");
		await That(TriggerAnotherChange).DoesNotThrow();
	}

	[Test]
	public async Task OnEvent_CallbackThrowsWhileStreamIsDisposed_ShouldNotLeaveStreamWritingToFile()
	{
		byte[] contents = new byte[256];
		FileSystemStream stream = FileSystem.FileStream.New("foo.bin", FileMode.Create);
		stream.Write(contents, 0, contents.Length);
		using (FileSystem.Notify.OnEvent(_ => throw new InvalidOperationException("boom"),
			       c => c.ChangeType == WatcherChangeTypes.Changed))
		{
			void Dispose() => stream.Dispose();

			await That(Dispose).Throws<InvalidOperationException>().WithMessage("boom");
		}

		void Overwrite()
		{
			stream.Position = 0;
			stream.WriteByte(42);
		}

		await That(Overwrite).Throws<ObjectDisposedException>()
			.Because("the file took over the buffer of the stream, so the stream must be closed");
		await That(FileSystem.File.ReadAllBytes("foo.bin")).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task OnEventOrReplay_ShouldAlsoReceiveFutureEvents(string path1, string path2)
	{
		FileSystem.File.WriteAllText(path1, null);

		using IAwaitableCallback<ChangeDescription> onEvent = FileSystem.Notify
			.OnEventOrReplay(predicate: c => c.ChangeType == WatcherChangeTypes.Created);

		FileSystem.File.WriteAllText(path2, null);

		ChangeDescription[] received = await onEvent.WaitAsync(
			count: 2,
			timeout: TimeSpan.FromSeconds(5));

		await That(received.Length).IsEqualTo(2);
	}

	[Test]
	[AutoArguments]
	public async Task OnEventOrReplay_ShouldNotReplayEventsFilteredOutByPredicate(string path)
	{
		FileSystem.File.WriteAllText(path, null);

		using IAwaitableCallback<ChangeDescription> onEvent = FileSystem.Notify
			.OnEventOrReplay(predicate: c => c.ChangeType == WatcherChangeTypes.Deleted);

		void Act() =>
			// ReSharper disable once AccessToDisposedClosure
			onEvent.Wait(timeout: 50);

		await That(Act).Throws<TimeoutException>();
	}

	[Test]
	[AutoArguments]
	public async Task OnEventOrReplay_ShouldReplayPriorMatchingEvents(string path)
	{
		FileSystem.File.WriteAllText(path, null);

		using IAwaitableCallback<ChangeDescription> onEvent = FileSystem.Notify
			.OnEventOrReplay(predicate: c => c.ChangeType == WatcherChangeTypes.Created);

		ChangeDescription[] replayed =
			await onEvent.WaitAsync(timeout: TimeSpan.FromMilliseconds(100));

		await That(replayed.Length).IsEqualTo(1);
		await That(replayed[0].Path).IsEqualTo(FileSystem.Path.GetFullPath(path));
	}

	[Test]
	public async Task OnEventOrReplay_WithoutNotificationHistory_ShouldThrow()
	{
		MockFileSystem fileSystem = new(o => o.WithoutNotificationHistory());

		void Act() => fileSystem.Notify.OnEventOrReplay();

		await That(Act).Throws<InvalidOperationException>()
			.WithMessage("*WithoutNotificationHistory*").AsWildcard();
	}

	[Test]
	[AutoArguments]
	public async Task OnEvent_WithoutNotificationHistory_ShouldStillNotify(string path)
	{
		MockFileSystem fileSystem = new(o => o.WithoutNotificationHistory());
		using IAwaitableCallback<ChangeDescription> onEvent = fileSystem.Notify
			.OnEvent(predicate: c => c.ChangeType == WatcherChangeTypes.Created);

		fileSystem.File.WriteAllText(path, null);

		ChangeDescription[] received =
			await onEvent.WaitAsync(timeout: TimeSpan.FromSeconds(5));
		await That(received.Length).IsEqualTo(1);
		await That(received[0].Path).IsEqualTo(fileSystem.Path.GetFullPath(path));
	}

	[Test]
	public async Task OnTriggered_WithoutNotificationHistory_ShouldStillNotify()
	{
		MockFileSystem fileSystem = new(o => o.WithoutNotificationHistory());
		fileSystem.InitializeIn(".");
		IFileSystemWatcher watcher = fileSystem.FileSystemWatcher.New(".");
		watcher.EnableRaisingEvents = true;
		using IAwaitableCallback<WatcherChangeDescription> onEvent = fileSystem.Watcher
			.OnTriggered(predicate: c => c.ChangeType == WatcherChangeTypes.Created);

		fileSystem.File.WriteAllText("foo.txt", "some-text");

		WatcherChangeDescription[] received =
			await onEvent.WaitAsync(timeout: TimeSpan.FromSeconds(30));
		await That(received.Length).IsEqualTo(1);
		await That(received[0].FileSystemWatcher).IsSameAs(watcher);
	}

	[Test]
	public async Task OnTriggeredOrReplay_CallbackThrowsDuringReplay_ShouldNotLeakWaiter()
	{
		FileSystem.InitializeIn(".");
		IFileSystemWatcher watcher = FileSystem.FileSystemWatcher.New(".");
		watcher.EnableRaisingEvents = true;
		using IAwaitableCallback<WatcherChangeDescription> warmup =
			FileSystem.Watcher.OnTriggered();
		FileSystem.File.WriteAllText("foo.txt", "some-text");
		warmup.Wait(timeout: 30000);

		void Subscribe()
			=> FileSystem.Watcher.OnTriggeredOrReplay(
				_ => throw new InvalidOperationException("boom"),
				c => c.ChangeType == WatcherChangeTypes.Created);

		await That(Subscribe).Throws<InvalidOperationException>().WithMessage("boom");

		using IAwaitableCallback<WatcherChangeDescription> onEvent = FileSystem.Watcher
			.OnTriggered(predicate: c => c.ChangeType == WatcherChangeTypes.Created);
		FileSystem.File.WriteAllText("bar.txt", "more-text");

		WatcherChangeDescription[] received =
			await onEvent.WaitAsync(timeout: TimeSpan.FromSeconds(30));
		await That(received.Length).IsEqualTo(1)
			.Because("the throwing callback was unregistered, so later emissions still reach the other callbacks");
	}

	[Test]
	public async Task OnTriggeredOrReplay_ShouldAlsoReceiveFutureEmissions()
	{
		FileSystem.InitializeIn(".");
		IFileSystemWatcher watcher = FileSystem.FileSystemWatcher.New(".");
		watcher.EnableRaisingEvents = true;

		using IAwaitableCallback<WatcherChangeDescription> warmup =
			FileSystem.Watcher.OnTriggered();
		FileSystem.File.WriteAllText("foo.txt", "some-text");
		warmup.Wait(timeout: 30000);

		using IAwaitableCallback<WatcherChangeDescription> onEvent = FileSystem.Watcher
			.OnTriggeredOrReplay(predicate: c => c.ChangeType == WatcherChangeTypes.Created);

		FileSystem.File.WriteAllText("bar.txt", "more-text");

		WatcherChangeDescription[] received = await onEvent.WaitAsync(
			count: 2,
			timeout: TimeSpan.FromSeconds(5));

		await That(received.Length).IsEqualTo(2);
	}

	[Test]
	public async Task OnTriggeredOrReplay_ShouldFilterByEmittingWatcher()
	{
		FileSystem.InitializeIn(".");
		IFileSystemWatcher watcher1 = FileSystem.FileSystemWatcher.New(".");
		IFileSystemWatcher watcher2 = FileSystem.FileSystemWatcher.New(".");
		watcher1.EnableRaisingEvents = true;
		watcher2.EnableRaisingEvents = true;

		using IAwaitableCallback<WatcherChangeDescription> warmup =
			FileSystem.Watcher.OnTriggered();
		FileSystem.File.WriteAllText("foo.txt", "some-text");
		warmup.Wait(count: 2, timeout: TimeSpan.FromSeconds(30));

		using IAwaitableCallback<WatcherChangeDescription> onEvent = FileSystem.Watcher
			.OnTriggeredOrReplay(predicate: c =>
				ReferenceEquals(c.FileSystemWatcher, watcher1));

		WatcherChangeDescription[] replayed =
			await onEvent.WaitAsync(timeout: TimeSpan.FromSeconds(5));

		await That(replayed.Length).IsEqualTo(1);
		await That(replayed[0].FileSystemWatcher).IsSameAs(watcher1);
	}

	[Test]
	public async Task OnTriggeredOrReplay_ShouldNotReplayEmissionsFilteredOutByPredicate()
	{
		FileSystem.InitializeIn(".");
		IFileSystemWatcher watcher = FileSystem.FileSystemWatcher.New(".");
		watcher.EnableRaisingEvents = true;

		using IAwaitableCallback<WatcherChangeDescription> warmup =
			FileSystem.Watcher.OnTriggered();
		FileSystem.File.WriteAllText("foo.txt", "some-text");
		warmup.Wait(timeout: 30000);

		using IAwaitableCallback<WatcherChangeDescription> onEvent = FileSystem.Watcher
			.OnTriggeredOrReplay(predicate: c => c.ChangeType == WatcherChangeTypes.Deleted);

		void Act() =>
			// ReSharper disable once AccessToDisposedClosure
			onEvent.Wait(timeout: 50);

		await That(Act).Throws<TimeoutException>();
	}

	[Test]
	public async Task OnTriggeredOrReplay_ShouldReplayPriorMatchingEmissions()
	{
		FileSystem.InitializeIn(".");
		IFileSystemWatcher watcher = FileSystem.FileSystemWatcher.New(".");
		watcher.EnableRaisingEvents = true;

		using IAwaitableCallback<WatcherChangeDescription> warmup =
			FileSystem.Watcher.OnTriggered();
		FileSystem.File.WriteAllText("foo.txt", "some-text");
		warmup.Wait(timeout: 30000);

		using IAwaitableCallback<WatcherChangeDescription> onEvent = FileSystem.Watcher
			.OnTriggeredOrReplay(predicate: c => c.ChangeType == WatcherChangeTypes.Created);

		WatcherChangeDescription[] replayed =
			await onEvent.WaitAsync(timeout: TimeSpan.FromSeconds(5));

		await That(replayed.Length).IsEqualTo(1);
		await That(replayed[0].Path).IsEqualTo(FileSystem.Path.GetFullPath("foo.txt"));
	}

	[Test]
	public async Task OnTriggeredOrReplay_WithoutNotificationHistory_ShouldThrow()
	{
		MockFileSystem fileSystem = new(o => o.WithoutNotificationHistory());

		void Act() => fileSystem.Watcher.OnTriggeredOrReplay();

		await That(Act).Throws<InvalidOperationException>()
			.WithMessage("*WithoutNotificationHistory*").AsWildcard();
	}

	[Test]
	public async Task Watcher_ShouldNotTriggerWhenFileSystemWatcherDoesNotMatch()
	{
		FileSystem.Directory.CreateDirectory("bar");
		IFileSystemWatcher watcher = FileSystem.FileSystemWatcher.New("bar");
		watcher.EnableRaisingEvents = true;

		using IAwaitableCallback<WatcherChangeDescription> onEvent =
			FileSystem.Watcher.OnTriggered();

		FileSystem.File.WriteAllText(@"foo.txt", "some-text");

		void Act() =>
			// ReSharper disable once AccessToDisposedClosure
			onEvent.Wait(timeout: 100);

		await That(Act).Throws<TimeoutException>();
	}

	[Test]
	public async Task Watcher_WhenOnlyTheOldNameMatchesTheFilter_ShouldTrigger()
	{
		FileSystem.InitializeIn(".");
		FileSystem.File.WriteAllText("foo.txt", "some-text");
		using IFileSystemWatcher watcher = FileSystem.FileSystemWatcher.New(".", "*.txt");
		watcher.EnableRaisingEvents = true;

		using IAwaitableCallback<WatcherChangeDescription> onEvent =
			FileSystem.Watcher.OnTriggered();
		FileSystem.File.Move("foo.txt", "foo.bak");

		void Act() =>
			// ReSharper disable once AccessToDisposedClosure
			onEvent.Wait(timeout: 30000);

		await That(Act).DoesNotThrow()
			.Because("the watcher reports the rename, as the old name matches its filter");
	}

	[Test]
	public async Task Watcher_ShouldTriggerWhenFileSystemWatcherSendsNotification()
	{
		bool isTriggered = false;
		FileSystem.InitializeIn(".");
		IFileSystemWatcher watcher = FileSystem.FileSystemWatcher.New(".");
		watcher.Created += (_, _) => isTriggered = true;
		watcher.EnableRaisingEvents = true;

		using IAwaitableCallback<WatcherChangeDescription> onEvent =
			FileSystem.Watcher.OnTriggered();
		FileSystem.File.WriteAllText(@"foo.txt", "some-text");

		onEvent.Wait(timeout: 30000);

		await That(isTriggered).IsTrue();
	}
}
