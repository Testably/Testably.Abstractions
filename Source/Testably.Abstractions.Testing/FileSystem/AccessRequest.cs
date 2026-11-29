using System.IO;

namespace Testably.Abstractions.Testing.FileSystem;

/// <summary>
///     Describes the access to a file or directory that is checked by an <see cref="AccessControlStrategy" /> or a
///     <c>UnixFileModeStrategy</c>.
/// </summary>
public sealed class AccessRequest
{
	/// <summary>
	///     The requested <see cref="FileAccess" /> of the file or directory.
	/// </summary>
	/// <remarks>
	///     Enumerating a directory requests <see cref="FileAccess.Read" />. As <see cref="FileAccess" /> is a flags enum,
	///     check write access with <c>Access.HasFlag(FileAccess.Write)</c> to also cover
	///     <see cref="FileAccess.ReadWrite" />.
	/// </remarks>
	public FileAccess Access { get; }

	/// <summary>
	///     Flag, indicating if the file or directory is deleted.
	/// </summary>
	/// <remarks>
	///     A delete also requests <see cref="FileAccess.Write" /> in <see cref="Access" />.
	/// </remarks>
	public bool IsDelete { get; }

	/// <summary>
	///     The requests are immutable and requested on every access, so the valid combinations are shared.
	/// </summary>
	private static readonly AccessRequest[] Shared =
	[
		new(FileAccess.Read, false),
		new(FileAccess.Read, true),
		new(FileAccess.Write, false),
		new(FileAccess.Write, true),
		new(FileAccess.ReadWrite, false),
		new(FileAccess.ReadWrite, true),
	];

	internal AccessRequest(FileAccess access, bool isDelete)
	{
		Access = access;
		IsDelete = isDelete;
	}

	internal static AccessRequest Get(FileAccess access, bool isDelete)
	{
		if (access is not (FileAccess.Read or FileAccess.Write or FileAccess.ReadWrite))
		{
			return new AccessRequest(access, isDelete);
		}

		int index = ((int)access - 1) * 2;
		if (isDelete)
		{
			index++;
		}

		return Shared[index];
	}
}
