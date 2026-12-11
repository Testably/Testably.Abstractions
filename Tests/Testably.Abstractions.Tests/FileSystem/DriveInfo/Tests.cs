namespace Testably.Abstractions.Tests.FileSystem.DriveInfo;

[FileSystemTests]
public class Tests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	public async Task ToString_ShouldReturnDriveName()
	{
		Skip.IfNot(Test.RunsOnWindows);

		IDriveInfo result =
			FileSystem.DriveInfo.New(FileTestHelper.RootDrive(Test));

		await That(result.ToString()).IsEqualTo("C:\\");
	}

	[Test]
	public async Task VolumeLabel_SetOnNonWindows_ShouldNotChangeLabel()
	{
		Skip.If(Test.RunsOnWindows);

		IDriveInfo result =
			FileSystem.DriveInfo.New(FileTestHelper.RootDrive(Test));
		string previousVolumeLabel = result.VolumeLabel;

		void Act()
		{
			#pragma warning disable CA1416
			result.VolumeLabel = "TEST";
			#pragma warning restore CA1416
		}

		await That(Act).Throws<PlatformNotSupportedException>().WithHResult(-2146233031);
		await That(result).HasVolumeLabel(previousVolumeLabel)
			.Because("a failed set must not change the volume label");
	}

	[Test]
	public async Task VolumeLabel_SetToNull_ShouldRemoveLabel_OnWindows()
	{
		Skip.IfNot(Test.RunsOnWindows);
		SkipIfLongRunningTestsShouldBeSkipped();

		IDriveInfo result =
			FileSystem.DriveInfo.New(FileTestHelper.RootDrive(Test));
		string previousVolumeLabel = result.VolumeLabel;
		#pragma warning disable CA1416
		result.VolumeLabel = "TEST";
		#pragma warning restore CA1416

		try
		{
			await That(result).HasVolumeLabel("TEST");

			#pragma warning disable CA1416
			result.VolumeLabel = null;
			#pragma warning restore CA1416

			await That(result).HasVolumeLabel(string.Empty)
				.Because("SetVolumeLabel with a null name deletes the existing label");
		}
		finally
		{
			#pragma warning disable CA1416
			result.VolumeLabel = previousVolumeLabel;
			#pragma warning restore CA1416
		}
	}

	[Test]
	public async Task VolumeLabel_ShouldBeWritable_OnWindows()
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		IDriveInfo result =
			FileSystem.DriveInfo.New(FileTestHelper.RootDrive(Test));
		string previousVolumeLabel = result.VolumeLabel;

		try
		{
			void Act()
			{
				#pragma warning disable CA1416
				result.VolumeLabel = "TEST";
				#pragma warning restore CA1416
			}

			if (Test.RunsOnWindows)
			{
				await That(Act).DoesNotThrow();
				await That(result).HasVolumeLabel("TEST");
			}
			else
			{
				await That(Act).Throws<PlatformNotSupportedException>().WithHResult(-2146233031);
			}
		}
		finally
		{
			if (Test.RunsOnWindows)
			{
				#pragma warning disable CA1416
				result.VolumeLabel = previousVolumeLabel;
				#pragma warning restore CA1416
			}
		}
	}
}
