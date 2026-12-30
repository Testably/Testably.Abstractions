namespace Testably.Abstractions.TestHelpers;

public static class Settings
{
	/// <summary>
	///     Affects some tests, that are brittle on the real file system.
	/// </summary>
	/// <remarks>Per default, they are <see cref="TestSettingStatus.AlwaysDisabled" />.</remarks>
	public static TestSettingStatus BrittleTests { get; set; }
		= TestSettingStatus.AlwaysDisabled;

	/// <summary>
	///     Affects some tests, that take a long time to run against the real file system (e.g. timeout).
	/// </summary>
	/// <remarks>Per default, they are <see cref="TestSettingStatus.DisabledInDebugMode" />.</remarks>
	public static TestSettingStatus LongRunningTests { get; set; }
		= TestSettingStatus.DisabledInDebugMode;

	/// <summary>
	///     Affects the tests that move files and directories between volumes on the real file system.
	/// </summary>
	/// <remarks>
	///     Per default, they are <see cref="TestSettingStatus.DisabledInDebugMode" />. In DEBUG mode they also need
	///     <see cref="OtherVolumePath" />.
	/// </remarks>
	public static TestSettingStatus OtherVolumeTests { get; set; }
		= TestSettingStatus.DisabledInDebugMode;

	/// <summary>
	///     A directory on another volume than the temporary directory (e.g. a network drive) for
	///     <see cref="OtherVolumeTests" />.
	/// </summary>
	/// <remarks>
	///     Per default, it is <see langword="null" />, which outside DEBUG mode (the CI) means:
	///     <list type="bullet">
	///         <item>Linux: <c>/dev/shm</c></item>
	///         <item>Windows: the first writable fixed drive other than the one of the temporary directory</item>
	///         <item>macOS: skipped</item>
	///     </list>
	/// </remarks>
	public static string? OtherVolumePath { get; set; }

	/// <summary>
	///     Affects all tests against the real file system.
	/// </summary>
	/// <remarks>Per default, they are <see cref="TestSettingStatus.DisabledInDebugMode" />.</remarks>
	public static TestSettingStatus RealFileSystemTests { get; set; }
		= TestSettingStatus.DisabledInDebugMode;

	public enum TestSettingStatus
	{
		/// <summary>
		///     The tests are always enabled.
		/// </summary>
		AlwaysEnabled,

		/// <summary>
		///     The tests are only disabled in DEBUG mode.
		/// </summary>
		DisabledInDebugMode,

		/// <summary>
		///     The tests are always disabled.
		/// </summary>
		AlwaysDisabled,
	}
}
