using System.IO;
using Testably.Abstractions.Testing.Storage;

namespace Testably.Abstractions.Testing.FileSystem;

/// <summary>
///     Describes the change in the <see cref="MockFileSystem" />.
/// </summary>
public class ChangeDescription
{
	/// <summary>
	///     Changes that might occur to a file or directory.
	/// </summary>
	public WatcherChangeTypes ChangeType { get; }

	/// <summary>
	///     The type of the file system entry where the change originated.
	/// </summary>
	public FileSystemTypes FileSystemType { get; }

	/// <summary>
	///     The name of the file or directory that changed.
	/// </summary>
	public string? Name { get; }

	/// <summary>
	///     The property changes affected by the change.
	/// </summary>
	public NotifyFilters NotifyFilters { get; }

	/// <summary>
	///     The old name of the file or directory that changed on a <see cref="WatcherChangeTypes.Renamed" /> change.
	/// </summary>
	public string? OldName { get; }

	/// <summary>
	///     The old path of the file or directory that changed on a <see cref="WatcherChangeTypes.Renamed" /> change.
	/// </summary>
	public string? OldPath { get; }

	/// <summary>
	///     The path of the file or directory that changed.
	/// </summary>
	public string Path { get; }

	/// <summary>
	///     The storage reports the move of each descendant of a moved directory, but the operating system only reports
	///     the rename of the directory itself.
	/// </summary>
	internal bool IsMovedWithAncestor { get; set; }

	internal ChangeDescription(WatcherChangeTypes changeType,
		FileSystemTypes fileSystemType,
		NotifyFilters notifyFilters,
		IStorageLocation location,
		IStorageLocation? oldLocation)
	{
		Path = location.FullPath;
		Name = location.FriendlyName;
		OldPath = oldLocation?.FullPath;
		OldName = oldLocation?.FriendlyName;
		ChangeType = changeType;
		FileSystemType = fileSystemType;
		NotifyFilters = notifyFilters;
	}

	internal ChangeDescription(ChangeDescription source)
	{
		Path = source.Path;
		Name = source.Name;
		OldPath = source.OldPath;
		OldName = source.OldName;
		ChangeType = source.ChangeType;
		FileSystemType = source.FileSystemType;
		NotifyFilters = source.NotifyFilters;
		IsMovedWithAncestor = source.IsMovedWithAncestor;
	}

	/// <inheritdoc cref="object.ToString()" />
	public override string ToString()
		=> $"{ChangeType} ({FileSystemType}) {Path} [{NotifyFilters}]";
}
