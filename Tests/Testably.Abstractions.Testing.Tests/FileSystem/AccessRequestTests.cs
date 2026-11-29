using System.Collections.Generic;
using System.IO;
using Testably.Abstractions.Testing.FileSystem;

namespace Testably.Abstractions.Testing.Tests.FileSystem;

public class AccessRequestTests
{
	[Test]
	[Arguments(FileAccess.Read, false)]
	[Arguments(FileAccess.Read, true)]
	[Arguments(FileAccess.Write, false)]
	[Arguments(FileAccess.Write, true)]
	[Arguments(FileAccess.ReadWrite, false)]
	[Arguments(FileAccess.ReadWrite, true)]
	[Arguments((FileAccess)0, false)]
	[Arguments((FileAccess)42, true)]
	public async Task Get_ShouldReturnRequestWithGivenValues(FileAccess access, bool isDelete)
	{
		AccessRequest result = AccessRequest.Get(access, isDelete);

		await That(result.Access).IsEqualTo(access);
		await That(result.IsDelete).IsEqualTo(isDelete);
	}

	[Test]
	[Arguments(FileAccess.Read, false)]
	[Arguments(FileAccess.Read, true)]
	[Arguments(FileAccess.Write, false)]
	[Arguments(FileAccess.Write, true)]
	[Arguments(FileAccess.ReadWrite, false)]
	[Arguments(FileAccess.ReadWrite, true)]
	public async Task Get_WithDefinedAccess_ShouldReturnSharedInstance(FileAccess access, bool isDelete)
	{
		AccessRequest result1 = AccessRequest.Get(access, isDelete);
		AccessRequest result2 = AccessRequest.Get(access, isDelete);

		await That(result1).IsSameAs(result2);
	}

	[Test]
	public async Task RequestAccess_ShouldPassRequestToAccessControlStrategy()
	{
		Skip.IfNot(Test.RunsOnWindows);

		List<AccessRequest> requests = [];
		MockFileSystem fileSystem = new();
		fileSystem.File.WriteAllText("foo.txt", "bar");
		fileSystem.WithAccessControlStrategy(new DefaultAccessControlStrategy((_, _, request) =>
		{
			requests.Add(request);
			return true;
		}));

		_ = fileSystem.File.ReadAllText("foo.txt");
		fileSystem.File.Delete("foo.txt");

		await That(requests[0].Access).IsEqualTo(FileAccess.Read);
		await That(requests[0].IsDelete).IsFalse();
		await That(requests[1].Access).IsEqualTo(FileAccess.Write);
		await That(requests[1].IsDelete).IsTrue();
	}
}
