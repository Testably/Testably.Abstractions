using System.Collections.Concurrent;
using System.IO;
using System.Text;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileStream;

[FileSystemTests]
public class FileAccessTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments(FileAccess.Read, FileShare.Read,
		FileAccess.ReadWrite, FileShare.Read)]
	[AutoArguments(FileAccess.ReadWrite, FileShare.Read,
		FileAccess.Read, FileShare.Read)]
	[AutoArguments(FileAccess.ReadWrite, FileShare.ReadWrite,
		FileAccess.ReadWrite, FileShare.Read)]
	[AutoArguments(FileAccess.ReadWrite, FileShare.ReadWrite,
		FileAccess.ReadWrite, FileShare.Write)]
	[AutoArguments(FileAccess.Read, FileShare.Read,
		FileAccess.ReadWrite, FileShare.ReadWrite)]
	public async Task FileAccess_ConcurrentAccessWithInvalidScenarios_ShouldThrowIOException(
		FileAccess access1, FileShare share1,
		FileAccess access2, FileShare share2,
		string path, string contents)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.File.WriteAllText(path, contents);

		void Act()
		{
			_ = FileSystem.FileStream.New(path, FileMode.Open,
				access1, share1);
			_ = FileSystem.FileStream.New(path, FileMode.Open,
				access2, share2);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<IOException>()
				.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
				.WithHResult(-2147024864)
				.Because(
					$"Access {access1}, Share {share1} of file 1 is incompatible with Access {access2}, Share {share2} of file 2");
		}
		else
		{
			await That(Act).DoesNotThrow();
		}
	}

	[Test]
	[AutoArguments(FileAccess.Read, FileShare.Read, FileAccess.ReadWrite, FileShare.None)]
	[AutoArguments(FileAccess.Read, FileShare.Read, FileAccess.Read, FileShare.None)]
	[AutoArguments(FileAccess.Read, FileShare.ReadWrite, FileAccess.ReadWrite, FileShare.None)]
	[AutoArguments(FileAccess.ReadWrite, FileShare.None, FileAccess.Read, FileShare.Read)]
	[AutoArguments(FileAccess.ReadWrite, FileShare.None, FileAccess.ReadWrite, FileShare.None)]
	public async Task FileAccess_ExclusiveAndOtherStream_ShouldThrowIOException(
		FileAccess access1, FileShare share1,
		FileAccess access2, FileShare share2,
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);
		using FileSystemStream stream1 = FileSystem.FileStream.New(path, FileMode.Open,
			access1, share1);

		void Act()
		{
			using FileSystemStream _ = FileSystem.FileStream.New(path, FileMode.Open,
				access2, share2);
		}

		int expectedHResult = -2147024864;
		if (Test.RunsOnLinux)
		{
			expectedHResult = 11;
		}
		else if (Test.RunsOnMac)
		{
			expectedHResult = 35;
		}

		await That(Act).Throws<IOException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
			.WithHResult(expectedHResult)
			.Because("on Unix, `FileShare.None` takes an exclusive `flock`, which fails with `EWOULDBLOCK`");
	}

	[Test]
	[AutoArguments(FileShare.Inheritable)]
	[AutoArguments(FileShare.Delete)]
	public async Task FileAccess_SharedStreamWithoutReadOrWriteShareOnUnix_ShouldNotBeExclusive(
		FileShare share, string path, string contents)
	{
		Skip.If(Test.RunsOnWindows,
			"On Windows, a stream without read or write share refuses every other stream.");

		FileSystem.File.WriteAllText(path, contents);
		using FileSystemStream stream1 = FileSystem.FileStream.New(path, FileMode.Open,
			FileAccess.Read, FileShare.Read);

		void Act()
		{
			using FileSystemStream _ = FileSystem.FileStream.New(path, FileMode.Open,
				FileAccess.ReadWrite, share);
		}

		await That(Act).DoesNotThrow();
	}

	[Test]
	[AutoArguments(FileAccess.Read, FileShare.Read, FileAccess.Read, FileShare.Read)]
	[AutoArguments(FileAccess.Read, FileShare.ReadWrite, FileAccess.ReadWrite,
		FileShare.Read)]
	public async Task FileAccess_ConcurrentReadAccessWithValidScenarios_ShouldNotThrowException(
		FileAccess access1, FileShare share1,
		FileAccess access2, FileShare share2,
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);

		FileSystemStream stream1 = FileSystem.FileStream.New(path, FileMode.Open,
			access1, share1);
		FileSystemStream stream2 = FileSystem.FileStream.New(path, FileMode.Open,
			access2, share2);

		using StreamReader sr1 = new(stream1, Encoding.UTF8);
		using StreamReader sr2 = new(stream2, Encoding.UTF8);
		string result1 = sr1.ReadToEnd();
		string result2 = sr2.ReadToEnd();

		await That(result1).IsEqualTo(contents);
		await That(result2).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments(FileAccess.Write, FileShare.Write, FileAccess.Write, FileShare.Write)]
	[AutoArguments(FileAccess.ReadWrite, FileShare.ReadWrite, FileAccess.ReadWrite,
		FileShare.ReadWrite)]
	public async Task FileAccess_ConcurrentWriteAccessWithValidScenarios_ShouldNotThrowException(
		FileAccess access1, FileShare share1,
		FileAccess access2, FileShare share2,
		string path, string contents1, string contents2)
	{
		FileSystem.File.WriteAllText(path, null);

		FileSystemStream stream1 = FileSystem.FileStream.New(path, FileMode.Open,
			access1, share1);
		FileSystemStream stream2 = FileSystem.FileStream.New(path, FileMode.Open,
			access2, share2);

		byte[] bytes1 = Encoding.UTF8.GetBytes(contents1);
		stream1.Write(bytes1, 0, bytes1.Length);
		stream1.Flush();
		byte[] bytes2 = Encoding.UTF8.GetBytes(contents2);
		stream2.Write(bytes2, 0, bytes2.Length);
		stream2.Flush();

		stream1.Dispose();
		stream2.Dispose();
		string result = FileSystem.File.ReadAllText(path);

		await That(result).IsEqualTo(contents2);
	}

	[Test]
	[AutoArguments]
	public async Task FileAccess_ReadAfterFirstAppend_ShouldContainBothContents(
		string path, string contents1, string contents2)
	{
		FileSystem.File.WriteAllText(path, null);

		FileSystemStream stream1 = FileSystem.FileStream.New(path, FileMode.Append,
			FileAccess.Write, FileShare.Write);

		byte[] bytes1 = Encoding.UTF8.GetBytes(contents1);
		stream1.Write(bytes1, 0, bytes1.Length);
		stream1.Flush();

		FileSystemStream stream2 = FileSystem.FileStream.New(path, FileMode.Append,
			FileAccess.Write, FileShare.Write);
		byte[] bytes2 = Encoding.UTF8.GetBytes(contents2);
		stream2.Write(bytes2, 0, bytes2.Length);
		stream2.Flush();

		stream1.Dispose();
		stream2.Dispose();
		string result = FileSystem.File.ReadAllText(path);
		await That(result).IsEqualTo(contents1 + contents2);
	}

	[Test]
	[AutoArguments]
	public async Task FileAccess_ReadBeforeFirstAppend_ShouldOnlyContainSecondContent(
		string path, string contents1, string contents2)
	{
		FileSystem.File.WriteAllText(path, null);

		FileSystemStream stream1 = FileSystem.FileStream.New(path, FileMode.Append,
			FileAccess.Write, FileShare.Write);
		FileSystemStream stream2 = FileSystem.FileStream.New(path, FileMode.Append,
			FileAccess.Write, FileShare.Write);

		byte[] bytes1 = Encoding.UTF8.GetBytes(contents1);
		stream1.Write(bytes1, 0, bytes1.Length);
		stream1.Flush();
		byte[] bytes2 = Encoding.UTF8.GetBytes(contents2);
		stream2.Write(bytes2, 0, bytes2.Length);
		stream2.Flush();

		stream1.Dispose();
		stream2.Dispose();
		string result = FileSystem.File.ReadAllText(path);

		await That(result).IsEqualTo(contents2);
	}

	[Test]
	[AutoArguments]
	public async Task FileAccess_ReadWhileWriteLockActive_ShouldThrowIOException(
		string path, string contents)
	{
		using FileSystemStream stream = FileSystem.FileStream.New(path, FileMode.Create);

		byte[] bytes = Encoding.UTF8.GetBytes(contents);
		stream.Write(bytes, 0, bytes.Length);

		void Act()
		{
			FileSystem.File.ReadAllText(path);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<IOException>()
				.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
				.WithHResult(-2147024864);
		}
		else
		{
			await That(Act).DoesNotThrow();
		}
	}

	[Test]
	[Arguments(0)]
	[Arguments(1)]
	[Arguments(2)]
	public async Task FileAccess_ClosingOneOfThreeStreams_ShouldKeepTheOthersOpen(int closedIndex)
	{
		Skip.IfNot(Test.RunsOnWindows,
			"Only Windows refuses an exclusive stream while shared streams are open.");

		string path = "foo.txt";
		FileSystem.File.WriteAllText(path, "bar");
		FileSystemStream[] streams =
		[
			FileSystem.FileStream.New(path, FileMode.Open, FileAccess.Read, FileShare.Read),
			FileSystem.FileStream.New(path, FileMode.Open, FileAccess.Read, FileShare.Read),
			FileSystem.FileStream.New(path, FileMode.Open, FileAccess.Read, FileShare.Read),
		];

		void OpenExclusively()
		{
			using FileSystemStream _ = FileSystem.FileStream.New(path, FileMode.Open,
				FileAccess.ReadWrite, FileShare.None);
		}

		streams[closedIndex].Dispose();
		// Disposing a stream twice must not release the access of another stream.
		streams[closedIndex].Dispose();

		await That(OpenExclusively).Throws<IOException>();

		foreach (FileSystemStream stream in streams)
		{
			stream.Dispose();
		}

		await That(OpenExclusively).DoesNotThrow();
	}

	[Test]
	public async Task FileAccess_CompetingExclusiveStreams_ShouldOnlyGrantOne()
	{
		string path = "foo.txt";
		FileSystem.File.WriteAllText(path, "bar");
		ConcurrentBag<FileSystemStream> openedStreams = [];
		int failures = 0;

		Parallel.For(0, 50, _ =>
		{
			try
			{
				openedStreams.Add(FileSystem.FileStream.New(path, FileMode.Open,
					FileAccess.ReadWrite, FileShare.None));
			}
			catch (IOException)
			{
				Interlocked.Increment(ref failures);
			}
		});

		int openedCount = openedStreams.Count;
		foreach (FileSystemStream stream in openedStreams)
		{
			stream.Dispose();
		}

		await That(openedCount).IsEqualTo(1);
		await That(failures).IsEqualTo(49);
	}

	[Test]
	[AutoArguments]
	public async Task MultipleParallelReads_ShouldBeAllowed(string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);
		ConcurrentBag<string> results = [];

		ParallelLoopResult wait = Parallel.For(0, 100, _ =>
		{
			FileSystemStream stream = FileSystem.FileStream.New(path, FileMode.Open,
				FileAccess.Read, FileShare.Read);
			using StreamReader sr = new(stream, Encoding.UTF8);
			results.Add(sr.ReadToEnd());
		});

		while (!wait.IsCompleted)
		{
			await Task.Delay(10, CancellationToken);
		}

		await That(results).HasCount(100);
		await That(results).All().AreEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task Read_ShouldCreateValidFileStream(string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents, Encoding.UTF8);
		FileSystemStream stream = FileSystem.FileStream.New(path, FileMode.Open);
		using StreamReader sr = new(stream, Encoding.UTF8);
		string result = sr.ReadToEnd();

		await That(result).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task Write_ShouldCreateValidFileStream(string path, string contents)
	{
		FileSystemStream stream = FileSystem.FileStream.New(path, FileMode.CreateNew);

		byte[] bytes = Encoding.UTF8.GetBytes(contents);
		stream.Write(bytes, 0, bytes.Length);

		stream.Dispose();

		string result = FileSystem.File.ReadAllText(path);

		await That(result).IsEqualTo(contents);
	}
}
