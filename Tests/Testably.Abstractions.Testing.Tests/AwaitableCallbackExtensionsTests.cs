using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Testably.Abstractions.Testing.FileSystem;

namespace Testably.Abstractions.Testing.Tests;

public class AwaitableCallbackExtensionsTests
{
#if NET6_0_OR_GREATER
	public sealed class ToAsyncEnumerableTests
	{
		[Test]
		public async Task ShouldReturnAllEvents(CancellationToken cancellationToken)
		{
			MockFileSystem fileSystem = new();
			IAwaitableCallback<ChangeDescription> sut = fileSystem.Notify.OnEvent();

			fileSystem.Directory.CreateDirectory("Test");
			fileSystem.File.WriteAllText("Test/abc.txt", "foo");
			fileSystem.File.Delete("Test/abc.txt");
			fileSystem.Directory.Delete("Test");

			ChangeDescription[] results = await sut
				.ToAsyncEnumerable(cancellationToken: cancellationToken)
				.Take(5)
				.ToArrayAsync(cancellationToken: cancellationToken);

			await That(results[0]).IsEquivalentTo(new
			{
				ChangeType = WatcherChangeTypes.Created,
				FileSystemType = FileSystemTypes.Directory,
				Name = "Test",
			});
			await That(results[1]).IsEquivalentTo(new
			{
				ChangeType = WatcherChangeTypes.Created,
				FileSystemType = FileSystemTypes.File,
				Name = "Test/abc.txt",
			});
			await That(results[2]).IsEquivalentTo(new
			{
				ChangeType = WatcherChangeTypes.Changed,
				FileSystemType = FileSystemTypes.File,
				Name = "Test/abc.txt",
			});
			await That(results[3]).IsEquivalentTo(new
			{
				ChangeType = WatcherChangeTypes.Deleted,
				FileSystemType = FileSystemTypes.File,
				Name = "Test/abc.txt",
			});
			await That(results[4]).IsEquivalentTo(new
			{
				ChangeType = WatcherChangeTypes.Deleted,
				FileSystemType = FileSystemTypes.Directory,
				Name = "Test",
			});
		}

		[Test]
		public async Task WithCancelledToken_ShouldAbort(CancellationToken cancellationToken)
		{
			MockFileSystem fileSystem = new();
			IAwaitableCallback<ChangeDescription> sut = fileSystem.Notify
				.OnEvent(predicate: p => p.FileSystemType == FileSystemTypes.Directory);
			using CancellationTokenSource cts = new();
			CancellationToken token = cts.Token;

			for (int i = 0; i < 10; i++)
			{
				fileSystem.Directory.CreateDirectory($"Test{i}");
			}

			List<ChangeDescription> results = [];
			await foreach (ChangeDescription item in sut
				.ToAsyncEnumerable(cancellationToken: token)
				.WithCancellation(cancellationToken))
			{
				results.Add(item);
				if (results.Count == 6)
				{
					cts.Cancel();
				}
			}

			await That(results.Count).IsEqualTo(6);
		}

		[Test]
		public async Task WithFilter_ShouldOnlyReturnMatchingEvents(CancellationToken cancellationToken)
		{
			MockFileSystem fileSystem = new();
			IAwaitableCallback<ChangeDescription> sut = fileSystem.Notify
				.OnEvent(predicate: p => p.FileSystemType == FileSystemTypes.Directory);

			fileSystem.Directory.CreateDirectory("Test");
			fileSystem.File.WriteAllText("Test/abc.txt", "foo");
			fileSystem.File.Delete("Test/abc.txt");
			fileSystem.Directory.Delete("Test");

			ChangeDescription[] results = await sut
				.ToAsyncEnumerable(cancellationToken: cancellationToken)
				.Take(2)
				.ToArrayAsync(cancellationToken: cancellationToken);

			await That(results[0]).IsEquivalentTo(new
			{
				ChangeType = WatcherChangeTypes.Created,
				FileSystemType = FileSystemTypes.Directory,
				Name = "Test",
			});
			await That(results[1]).IsEquivalentTo(new
			{
				ChangeType = WatcherChangeTypes.Deleted,
				FileSystemType = FileSystemTypes.Directory,
				Name = "Test",
			});
		}

		[Test]
		public async Task WithIntTimeout_ShouldAbortAfterwards(CancellationToken cancellationToken)
		{
			MockFileSystem fileSystem = new();
			IAwaitableCallback<ChangeDescription> sut = fileSystem.Notify
				.OnEvent(predicate: p => p.FileSystemType == FileSystemTypes.Directory);

			_ = Task.Run(async () =>
			{
				for (int i = 0; i < 10; i++)
				{
					fileSystem.Directory.CreateDirectory($"Test{i}");
					await Task.Delay(100, cancellationToken);
				}
			}, cancellationToken);

			ChangeDescription[] results = await sut
				.ToAsyncEnumerable(150, cancellationToken: cancellationToken)
				.Take(10)
				.ToArrayAsync(cancellationToken: cancellationToken);

			await That(results.Length).IsLessThan(9);
		}

		[Test]
		public async Task WithTimeout_ShouldAbortAfterwards(CancellationToken cancellationToken)
		{
			MockFileSystem fileSystem = new();
			IAwaitableCallback<ChangeDescription> sut = fileSystem.Notify
				.OnEvent(predicate: p => p.FileSystemType == FileSystemTypes.Directory);

			_ = Task.Run(async () =>
			{
				for (int i = 0; i < 10; i++)
				{
					fileSystem.Directory.CreateDirectory($"Test{i}");
					await Task.Delay(100, cancellationToken);
				}
			}, cancellationToken);

			ChangeDescription[] results = await sut
				.ToAsyncEnumerable(TimeSpan.FromMilliseconds(150),
					cancellationToken: cancellationToken)
				.Take(10)
				.ToArrayAsync(cancellationToken: cancellationToken);

			await That(results.Length).IsLessThan(9);
		}
	}
#endif
}
