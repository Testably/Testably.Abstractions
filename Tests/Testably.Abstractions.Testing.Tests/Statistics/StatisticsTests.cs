using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Testably.Abstractions.Testing.Tests.Statistics.FileSystem;

namespace Testably.Abstractions.Testing.Tests.Statistics;

public sealed partial class StatisticsTests
{
	[Test]
	public async Task FileSystem_Initialize_ShouldNotRegisterStatistics()
	{
		MockFileSystem sut = new();
		sut.Initialize()
			.WithSubdirectory("d0").Initialized(d => d.WithASubdirectory())
			.WithSubdirectories("d1", "d2")
			.WithASubdirectory()
			.WithFile("f0").Which(f => f.HasBytesContent(Encoding.UTF8.GetBytes("bar")))
			.WithAFile().Which(f => f.HasStringContent("foo"));

		await That(sut.Statistics.TotalCount).IsEqualTo(0);
		await That(sut.Statistics.Directory.Methods).IsEmpty();
		await That(sut.Statistics.File.Methods).IsEmpty();
	}

	[Test]
	[Arguments(nameof(MockFileSystem.Directory), false,
		typeof(IDirectory), typeof(DirectoryStatisticsTests))]
	[Arguments(nameof(MockFileSystem.DirectoryInfo), false,
		typeof(IDirectoryInfoFactory), typeof(DirectoryInfoFactoryStatisticsTests))]
	[Arguments(nameof(MockFileSystem.DirectoryInfo), true,
		typeof(IDirectoryInfo), typeof(DirectoryInfoStatisticsTests))]
	[Arguments(nameof(MockFileSystem.DriveInfo), false,
		typeof(IDriveInfoFactory), typeof(DriveInfoFactoryStatisticsTests))]
	[Arguments(nameof(MockFileSystem.DriveInfo), true,
		typeof(IDriveInfo), typeof(DriveInfoStatisticsTests))]
	[Arguments(nameof(MockFileSystem.File), false,
		typeof(IFile), typeof(FileStatisticsTests))]
	[Arguments(nameof(MockFileSystem.FileInfo), false,
		typeof(IFileInfoFactory), typeof(FileInfoFactoryStatisticsTests))]
	[Arguments(nameof(MockFileSystem.FileInfo), true,
		typeof(IFileInfo), typeof(FileInfoStatisticsTests))]
	[Arguments(nameof(MockFileSystem.FileStream), false,
		typeof(IFileStreamFactory), typeof(FileStreamFactoryStatisticsTests))]
	[Arguments(nameof(MockFileSystem.FileStream), true,
		typeof(FileSystemStream), typeof(FileStreamStatisticsTests))]
	[Arguments(nameof(MockFileSystem.FileSystemWatcher), false,
		typeof(IFileSystemWatcherFactory), typeof(FileSystemWatcherFactoryStatisticsTests))]
	[Arguments(nameof(MockFileSystem.FileSystemWatcher), true,
		typeof(IFileSystemWatcher), typeof(FileSystemWatcherStatisticsTests))]
	[Arguments(nameof(MockFileSystem.FileVersionInfo), false,
		typeof(IFileVersionInfoFactory), typeof(FileVersionInfoFactoryStatisticsTests))]
	[Arguments(nameof(MockFileSystem.FileVersionInfo), true,
		typeof(IFileVersionInfo), typeof(FileVersionInfoStatisticsTests))]
	[Arguments(nameof(MockFileSystem.Path), false,
		typeof(IPath), typeof(FileSystem.PathStatisticsTests))]
#if FEATURE_FILESYSTEM_RANDOMACCESS
	[Arguments(nameof(MockFileSystem.RandomAccess), false,
		typeof(IRandomAccess), typeof(RandomAccessStatisticsTests))]
#endif
	public async Task ShouldHaveTestedAllFileSystemMethods(string className, bool requireInstance,
		Type mockType, Type testType)
	{
		string result =
			Helper.CheckPropertiesAndMethods(className, requireInstance, mockType, testType);

		await That(result).IsEmpty();
	}

	[Test]
	public async Task Properties_WithoutPropertyAccess_ShouldBeEmpty()
	{
		MockFileSystem sut = new();

		await That(sut.Statistics.Directory.Properties).IsEmpty();
	}

	[Test]
	public async Task Statistics_ShouldIncrementCallOrder()
	{
		MockFileSystem sut = new();
		string[] directories = Enumerable.Range(1, 20)
			.Select(i => $"foo-{i}")
			.ToArray();

		foreach (string directory in directories)
		{
			sut.Directory.CreateDirectory(directory);
		}

		for (int i = 0; i < directories.Length; i++)
		{
			await That(sut.Statistics.Directory.Methods[i]
				.Parameters[0].Is(directories[i])).IsTrue();
		}
	}

	[Test]
	public async Task Statistics_ShouldKeepCallOrder()
	{
		MockFileSystem sut = new();
		string[] directories = Enumerable.Range(1, 20)
			.Select(i => $"foo-{i}")
			.ToArray();

		foreach (string directory in directories)
		{
			sut.Directory.CreateDirectory(directory);
		}

		for (int i = 0; i < directories.Length; i++)
		{
			await That(sut.Statistics.Directory.Methods
				.OrderBy(x => x.Counter)
				.Skip(i)
				.First()
				.Parameters[0].Is(directories[i])).IsTrue();
		}
	}

	[Test]
	public async Task Statistics_ShouldSupportParallelCalls()
	{
		int parallelTasks = 100;
		MockFileSystem sut = new();
		string[] directories = Enumerable.Range(1, parallelTasks)
			.Select(i => $"foo-{i}")
			.ToArray();
		Task[] tasks = new Task[parallelTasks];

		for (int i = 0; i < directories.Length; i++)
		{
			int taskId = i;
			tasks[taskId] = Task.Run(() =>
			{
				sut.Directory.CreateDirectory(directories[taskId]);
			}, TestContext.Current!.Execution.CancellationToken);
		}

		await Task.WhenAll(tasks);

		foreach (string directory in directories)
		{
			await That(sut.Statistics.Directory.Methods).HasSingle().Matching(x
				=> string.Equals(x.Name, nameof(Directory.CreateDirectory),
					   StringComparison.Ordinal) &&
				   x.Parameters.Length == 1 &&
				   x.Parameters[0].Is(directory));
		}

		await That(sut.Statistics.Directory.Methods.Select(x => x.Counter))
			.IsEqualTo(Enumerable.Range(1, directories.Length)).InAnyOrder();
	}

	[Test]
	public async Task Statistics_WhenGateIsHeldAcrossIncompleteTask_ShouldOnlyDisableOwnFlow()
	{
		MockFileSystem sut = new();
		CancellationToken token = TestContext.Current!.Execution.CancellationToken;
		TaskCompletionSource<bool> gateIsHeld = new(TaskCreationOptions.RunContinuationsAsynchronously);
		TaskCompletionSource<bool> otherFlowHasCalled =
			new(TaskCreationOptions.RunContinuationsAsynchronously);
		Task otherFlow = Task.Run(async () =>
		{
			await gateIsHeld.Task;
			sut.Path.GetFileName("other-flow");
			otherFlowHasCalled.SetResult(true);
		}, token);

		bool isAcquired = sut.Registration.TryGetLock(out IDisposable release);
		gateIsHeld.SetResult(true);
		await Task.WhenAny(otherFlowHasCalled.Task, otherFlow).Unwrap();
		Thread thread = new(() => sut.Path.GetFileName("own-flow-on-new-thread"));
		thread.Start();
		thread.Join();
		sut.Path.GetFileName("own-flow");
		release.Dispose();
		sut.Path.GetFileName("after-release");
		await otherFlow;

		await That(isAcquired).IsTrue();
		await That(sut.Statistics.Path.Methods.Count(x => x.Parameters[0].Is("other-flow"))).IsEqualTo(1)
			.Because("another flow must not see the gate that this flow holds");
		await That(sut.Statistics.Path.Methods.Count(x => x.Parameters[0].Is("own-flow-on-new-thread")))
			.IsEqualTo(0)
			.Because("a thread started while the gate is held inherits the execution context of this flow");
		await That(sut.Statistics.Path.Methods.Count(x => x.Parameters[0].Is("own-flow"))).IsEqualTo(0)
			.Because("the gate stays held across the incomplete task, also when the flow resumes on another thread");
		await That(sut.Statistics.Path.Methods.Count(x => x.Parameters[0].Is("after-release"))).IsEqualTo(1)
			.Because("disposing the release enables the registration again");
	}

	[Test]
	public async Task Statistics_WhenGateIsHeld_ShouldNotRegisterFileStreamMethods()
	{
		MockFileSystem sut = new();
		CancellationToken token = TestContext.Current!.Execution.CancellationToken;
		using FileSystemStream fileStream = sut.FileStream.New("foo", FileMode.OpenOrCreate);
		byte[] buffer = Encoding.UTF8.GetBytes("foo");

		bool isAcquired = sut.Registration.TryGetLock(out IDisposable release);
		try
		{
			#pragma warning disable CA1835 // The test covers the array overloads.
			await fileStream.WriteAsync(buffer, 0, buffer.Length, token);
			fileStream.EndWrite(fileStream.BeginWrite(buffer, 0, buffer.Length, null, null));
			fileStream.Position = 0;
			_ = await fileStream.ReadAsync(buffer, 0, buffer.Length, token);
			#pragma warning restore CA1835
			_ = fileStream.EndRead(fileStream.BeginRead(buffer, 0, buffer.Length, null, null));
#if FEATURE_SPAN
			_ = fileStream.Read(buffer.AsSpan());
#endif
		}
		finally
		{
			release.Dispose();
		}

		await That(isAcquired).IsTrue();
		await That(sut.Statistics.FileStream["foo"].Methods).IsEmpty()
			.Because("calls while the gate is held are not registered");
	}

	[Test]
	public async Task Statistics_ShouldUseGlobalIncrement()
	{
		MockFileSystem sut = new();
		sut.Directory.CreateDirectory("foo");
		sut.File.WriteAllText("bar.txt", null);
		IFileInfo fileInfo = sut.FileInfo.New("bar.txt");
		using FileSystemStream stream = fileInfo.Open(FileMode.Open, FileAccess.Read);
		_ = new StreamReader(stream).ReadToEnd();

		await That(sut.Statistics.Directory.Methods[0]).Satisfies(m
			=> string.Equals(m.Name, nameof(IDirectory.CreateDirectory),
				   StringComparison.Ordinal) &&
			   m.Counter == 1);
		await That(sut.Statistics.File.Methods[0]).Satisfies(m
			=> string.Equals(m.Name, nameof(IFile.WriteAllText), StringComparison.Ordinal) &&
			   m.Counter == 2);
		await That(sut.Statistics.FileInfo.Methods[0]).Satisfies(m
			=> string.Equals(m.Name, nameof(IFileInfoFactory.New), StringComparison.Ordinal) &&
			   m.Counter == 3);
		await That(sut.Statistics.FileInfo["bar.txt"].Methods[0]).Satisfies(m
			=> string.Equals(m.Name, nameof(IFileInfo.Open), StringComparison.Ordinal) &&
			   // Note: Index 4 could be used internally for creating the full path of the file info.
			   m.Counter >= 4);
	}
}
