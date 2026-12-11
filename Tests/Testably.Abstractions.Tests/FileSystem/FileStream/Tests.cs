using System.IO;
using System.Threading;
using Testably.Abstractions.Helpers;
#if FEATURE_SPAN
using System.Text;
#endif

namespace Testably.Abstractions.Tests.FileSystem.FileStream;

[FileSystemTests]
public class Tests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task CanSeek_ShouldReturnTrue(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);

		using FileSystemStream stream = FileSystem.File.OpenRead(path);

		await That(stream.CanSeek).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task ExplicitCastToFileStream_ShouldOnlySucceedOnRealFileSystem(string path)
	{
		using FileSystemStream stream = FileSystem.File.Create(path);

		void Act() => _ = (System.IO.FileStream)stream;

		if (FileSystem is RealFileSystem)
		{
			await That(Act).DoesNotThrow();
		}
		else
		{
			await That(Act).Throws<InvalidCastException>()
				.Because("the mock does not wrap a real `FileStream`");
		}
	}

	[Test]
	[AutoArguments]
	public async Task CanTimeout_ShouldReturnFalse(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);

		using FileSystemStream stream = FileSystem.File.OpenRead(path);

		await That(stream.CanTimeout).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task Close_CalledMultipleTimes_ShouldNotThrow(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);
		using FileSystemStream stream = FileSystem.File.OpenRead(path);
		stream.Close();

		void Act()
		{
			// ReSharper disable once AccessToDisposedClosure
			stream.Close();
		}

		await That(Act).DoesNotThrow();
	}

	[Test]
	[AutoArguments]
	public async Task Extensibility_ShouldWrapFileStreamOnRealFileSystem(
		string path)
	{
		FileSystem.File.WriteAllText(path, null);
		using FileSystemStream readStream = FileSystem.File.OpenRead(path);
		IFileSystemExtensibility? extensibility = readStream as IFileSystemExtensibility;
		bool result = extensibility?.TryGetWrappedInstance(out System.IO.FileStream? fileStream)
		              ?? throw new NotSupportedException(
			              $"{readStream.GetType()} does not implement IFileSystemExtensibility");

		if (FileSystem is RealFileSystem)
		{
			await That(result).IsTrue();
			await That(fileStream!.Name).IsEqualTo(readStream.Name);
		}
		else
		{
			await That(result).IsFalse();
		}
	}

	[Test]
	[AutoArguments]
	public async Task Flush_ShouldNotChangePosition(
		string path, byte[] bytes)
	{
		using FileSystemStream stream = FileSystem.File.Create(path);
		stream.Write(bytes, 0, bytes.Length);
		stream.Seek(2, SeekOrigin.Begin);
		await That(stream.Position).IsEqualTo(2);

		stream.Flush();

		await That(stream.Position).IsEqualTo(2);
	}

	[Test]
	[AutoArguments]
	public async Task Flush_ShouldNotUpdateFileContentWhenAlreadyFlushed(
		string path, byte[] bytes1, byte[] bytes2)
	{
		using (FileSystemStream stream1 = FileSystem.File.Open(
			path,
			FileMode.OpenOrCreate,
			FileAccess.ReadWrite,
			FileShare.ReadWrite))
		{
			using FileSystemStream stream2 = FileSystem.File.Open(
				path,
				FileMode.OpenOrCreate,
				FileAccess.ReadWrite,
				FileShare.ReadWrite);
			stream1.Write(bytes1, 0, bytes1.Length);
			stream1.Flush();
			stream2.Write(bytes2, 0, bytes2.Length);
			stream2.Flush();

			stream1.Flush();
		}

		await That(FileSystem.File.Exists(path)).IsTrue();
		await That(FileSystem.File.ReadAllBytes(path)).IsEqualTo(bytes2);
	}

	[Test]
	[AutoArguments(false)]
	[AutoArguments(true)]
	public async Task Flush_WriteToDisk_ShouldNotChangePosition(
		bool flushToDisk, string path, byte[] bytes)
	{
		using FileSystemStream stream = FileSystem.File.Create(path);
		stream.Write(bytes, 0, bytes.Length);
		stream.Seek(2, SeekOrigin.Begin);
		await That(stream.Position).IsEqualTo(2);

		stream.Flush(flushToDisk);

		await That(stream.Position).IsEqualTo(2);
	}

	[Test]
	[AutoArguments]
	public async Task FlushAsync_Cancelled_ShouldThrowTaskCanceledException(
		string path)
	{
		using CancellationTokenSource cts = new();
		await cts.CancelAsync();

		async Task Act()
		{
			// ReSharper disable once UseAwaitUsing
			using FileSystemStream stream = FileSystem.File.Create(path);
			await stream.FlushAsync(cts.Token);
		}

		await That(Act).Throws<TaskCanceledException>().WithHResult(-2146233029);
	}

	[Test]
	[AutoArguments]
	public async Task FlushAsync_ShouldNotChangePosition(
		string path, byte[] bytes)
	{
		// ReSharper disable once UseAwaitUsing
		using FileSystemStream stream = FileSystem.File.Create(path);
		stream.Write(bytes, 0, bytes.Length);
		stream.Seek(2, SeekOrigin.Begin);
		await That(stream.Position).IsEqualTo(2);

		await stream.FlushAsync(CancellationToken);

		await That(stream.Position).IsEqualTo(2);
	}

	[Test]
	[AutoArguments]
	public async Task Name_ShouldReturnFullPath(string path)
	{
		string expectedName = FileSystem.Path.GetFullPath(path);
		using FileSystemStream stream = FileSystem.File.Create(path);

		await That(stream.Name).IsEqualTo(expectedName);
	}

	[Test]
	[AutoArguments]
	public async Task Position_ShouldChangeWhenReading(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);

		using FileSystemStream stream = FileSystem.File.OpenRead(path);

		await That(stream.Position).IsEqualTo(0);
		stream.ReadByte();
		await That(stream.Position).IsEqualTo(1);
	}

#if FEATURE_SPAN
	[Test]
	[AutoArguments]
	public async Task Position_ShouldNotChangeSharedBufferStreamsWhenWriting(
		string path, string contents, string changedContents)
	{
		FileSystem.File.WriteAllText(path, contents);

		using FileSystemStream fileStream1 = FileSystem.FileStream.New(
			path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite);
		using FileSystemStream fileStream2 = FileSystem.FileStream.New(
			path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
		long initialPosition1 = 3L;
		long initialPosition2 = 4L;

		fileStream1.Position = initialPosition1;
		fileStream2.Position = initialPosition2;

		fileStream1.Write(Encoding.UTF8.GetBytes(changedContents));

		await That(fileStream1.Position).IsEqualTo(initialPosition1 + changedContents.Length);
		await That(fileStream2.Position).IsEqualTo(initialPosition2);

		fileStream1.Flush();

		await That(fileStream1.Position).IsEqualTo(initialPosition1 + changedContents.Length);
		await That(fileStream2.Position).IsEqualTo(initialPosition2);
	}
#endif

	[Test]
	[AutoArguments]
	public async Task Seek_Begin_ShouldSetAbsolutePositionFromBegin(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);

		using FileSystemStream stream = FileSystem.File.OpenRead(path);

		await That(stream.Position).IsEqualTo(0);
		stream.Seek(4, SeekOrigin.Begin);
		await That(stream.Position).IsEqualTo(4);
	}

	[Test]
	[AutoArguments]
	public async Task Seek_Current_ShouldSetRelativePosition(string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);

		using FileSystemStream stream = FileSystem.File.OpenRead(path);

		await That(stream.Position).IsEqualTo(0);
		stream.Seek(4, SeekOrigin.Current);
		await That(stream.Position).IsEqualTo(4);
		stream.Seek(3, SeekOrigin.Current);
		await That(stream.Position).IsEqualTo(7);
		stream.Seek(-1, SeekOrigin.Current);
		await That(stream.Position).IsEqualTo(6);
	}

	[Test]
	[AutoArguments]
	public async Task Seek_End_ShouldSetAbsolutePositionFromEnd(string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);

		using FileSystemStream stream = FileSystem.File.OpenRead(path);

		await That(stream.Position).IsEqualTo(0);
		stream.Seek(-4, SeekOrigin.End);
		await That(stream.Position).IsEqualTo(contents.Length - 4);
	}

	[Test]
	[AutoArguments]
	public async Task SetLength(string path, int length)
	{
		using FileSystemStream stream = FileSystem.File.Create(path);

		stream.SetLength(length);

		await That(stream.Length).IsEqualTo(length);
	}

	[Test]
	[AutoArguments]
	public async Task SetLength_ReadOnlyStream_ShouldThrowNotSupportedException(
		string path, int length)
	{
		FileSystem.File.WriteAllText(path, null);

		void Act()
		{
			using FileSystemStream stream = FileSystem.File.OpenRead(path);
			stream.SetLength(length);
		}

		await That(Act).Throws<NotSupportedException>().WithHResult(-2146233067);
	}

	[Test]
	[AutoArguments]
	public async Task SetLength_Truncate_ShouldShrinkOtherStreamsWithPendingWrites(
		string path)
	{
		FileSystem.File.WriteAllBytes(path, new byte[100]);
		using (FileSystemStream stream1 = FileSystem.FileStream.New(
			path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
		{
			using FileSystemStream stream2 = FileSystem.FileStream.New(
				path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
			stream2.SetLength(4);
			stream1.Position = 0;
			stream1.WriteByte(1);
		}

		byte[] result = FileSystem.File.ReadAllBytes(path);
		await That(result.Length).IsEqualTo(4)
			.Because("the flush of the first stream must not resurrect the truncated content");
		await That(result[0]).IsEqualTo(1);
	}

	[Test]
	[AutoArguments]
	public async Task SetLength_Truncate_WhenOtherStreamFlushesAfterwards_ShouldKeepNewLength(
		string path)
	{
		FileSystem.File.WriteAllBytes(path, new byte[100]);
		using (FileSystemStream stream1 = FileSystem.FileStream.New(
			path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
		{
			using FileSystemStream stream2 = FileSystem.FileStream.New(
				path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
			stream1.SetLength(10);
			stream2.Position = 0;
			stream2.WriteByte(2);
			stream2.Flush();
		}

		byte[] result = FileSystem.File.ReadAllBytes(path);
		await That(result.Length).IsEqualTo(10)
			.Because("the other stream's flush must not revert the truncation");
		await That(result[0]).IsEqualTo(2);
	}

	[Test]
	[AutoArguments]
	public async Task SetLength_Truncate_WhileOtherStreamHasPendingWrites_ShouldNotThrow(
		string path)
	{
		FileSystem.File.WriteAllBytes(path, new byte[100]);
		using FileSystemStream stream1 = FileSystem.FileStream.New(
			path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
		using FileSystemStream stream2 = FileSystem.FileStream.New(
			path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
		stream1.Position = 90;
		stream1.Write(new byte[10], 0, 10);

		void Act()
		{
			stream2.SetLength(10);
			stream2.Flush();
		}

		await That(Act).DoesNotThrow();
	}

	[Test]
	[AutoArguments]
	public async Task SetLength_WithoutOtherWrites_ShouldPersistNewLength(string path)
	{
		FileSystem.File.WriteAllBytes(path, new byte[10]);

		using (FileSystemStream stream = FileSystem.File.Open(path, FileMode.Open))
		{
			stream.SetLength(100);
		}

		await That(FileSystem.File.ReadAllBytes(path).Length).IsEqualTo(100);
	}

	[Test]
	[AutoArguments]
	public async Task SetLength_Truncate_AfterPendingWriteBeyondNewLength_ShouldPersistNewLength(
		string path)
	{
		FileSystem.File.WriteAllBytes(path, new byte[] { 1, 2, 3, 4, 5 });

		using (FileSystemStream stream = FileSystem.File.Open(path, FileMode.Open))
		{
			stream.Write(new byte[] { 9, 9, 9, 9, 9, 9, 9, 9, 9, 9 }, 0, 10);
			stream.SetLength(5);

			await That(stream.Length).IsEqualTo(5);
		}

		await That(FileSystem.File.ReadAllBytes(path)).IsEqualTo(new byte[] { 9, 9, 9, 9, 9 })
			.Because("the truncated part of the pending write must not be persisted");
	}

	[Test]
	[AutoArguments]
	public async Task Write_ScatteredWrites_WhenOtherStreamFlushes_ShouldKeepAllPendingWrites(
		string path)
	{
		FileSystem.File.WriteAllBytes(path, new byte[100]);
		using (FileSystemStream stream1 = FileSystem.FileStream.New(
			path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
		{
			using FileSystemStream stream2 = FileSystem.FileStream.New(
				path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
			stream1.Position = 10;
			stream1.WriteByte(1);
			stream1.Position = 20;
			stream1.WriteByte(2);
			stream2.Position = 80;
			stream2.WriteByte(3);
			stream2.Flush();
		}

		byte[] result = FileSystem.File.ReadAllBytes(path);
		await That(result[10]).IsEqualTo(1);
		await That(result[20]).IsEqualTo(2);
		await That(result[80]).IsEqualTo(3);
	}

	[Test]
	[AutoArguments]
	public async Task Write_WithInvalidArguments_ShouldNotCorruptContentOfOtherStreams(
		string path)
	{
		FileSystem.File.WriteAllBytes(path, new byte[10]);
		using (FileSystemStream stream1 = FileSystem.FileStream.New(
			path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
		{
			using FileSystemStream stream2 = FileSystem.FileStream.New(
				path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
			void Act() => stream1.Write(new byte[5], 0, 10);

			await That(Act).Throws<ArgumentException>();

			stream2.Position = 0;
			stream2.WriteByte(1);
			stream2.Flush();
		}

		byte[] result = FileSystem.File.ReadAllBytes(path);
		await That(result[0]).IsEqualTo(1)
			.Because(
				"the rejected write must not leave a pending write range that overwrites the flushed content");
	}
}
