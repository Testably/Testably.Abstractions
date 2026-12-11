// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: adapted from the System.IO.FileSystemWatcher tests in dotnet/runtime
// (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the Testably file systems.

#if FEATURE_FILESYSTEMWATCHER_ADVANCED
using System.Collections;
using System.Collections.Generic;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class FiltersTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	public async Task Filters_ShouldBeInitializedEmpty()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);

		await That(sut.Filters).IsEmpty();
		await That(sut.Filter).IsEqualTo("*");
	}

	[Test]
	public async Task Filters_Add_ShouldKeepTheOrderOfTheFilters()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);

		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		string[] copy = new string[2];
		sut.Filters.CopyTo(copy, 0);
		await That(sut.Filters).IsEqualTo(["*.pdb", "*.dll"]);
		await That(copy).IsEqualTo(["*.pdb", "*.dll"]);
	}

	[Test]
	public async Task Filters_NonGenericEnumeration_ShouldReturnTheFilters()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");
		List<object?> result = [];

		foreach (object? filter in (IEnumerable)sut.Filters)
		{
			result.Add(filter);
		}

		await That(result).IsEqualTo(["*.pdb", "*.dll"]);
	}

	[Test]
	[Arguments("")]
	[Arguments(null)]
	public async Task Filters_Add_EmptyOrNull_ShouldStoreAllFilesFilter(string? filter)
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		sut.Filters.Add(filter!);

		await That(sut.Filters).IsEqualTo(["*.pdb", "*.dll", "*"]);
	}

	[Test]
	public async Task Filters_Indexer_Set_ShouldKeepTheCasing()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("foo");

		sut.Filters[0] = "Foo";

		await That(sut.Filters[0]).IsEqualTo("Foo");
	}

	[Test]
	[Arguments("")]
	[Arguments(null)]
	public async Task Filters_Indexer_SetEmptyOrNull_ShouldStoreAllFilesFilter(string? filter)
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		sut.Filters[0] = filter!;

		await That(sut.Filters).IsEqualTo(["*", "*.dll"]);
	}

	[Test]
	public async Task Filters_Indexer_OnEmptyCollection_ShouldThrowArgumentOutOfRangeException()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);

		void Act()
		{
			_ = sut.Filters[0];
		}

		await That(Act).Throws<ArgumentOutOfRangeException>();
	}

	[Test]
	public async Task Filters_Remove_ShouldRemoveTheFilter()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		bool result = sut.Filters.Remove("*.pdb");

		await That(result).IsTrue();
		await That(sut.Filters).IsEqualTo(["*.dll"]);
	}

	[Test]
	public async Task Filters_Remove_NotContainedFilter_ShouldReturnFalse()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.dll");

		bool result = sut.Filters.Remove("*.pdb");

		await That(result).IsFalse();
		await That(sut.Filters).IsEqualTo(["*.dll"]);
	}

	[Test]
	[Arguments("")]
	[Arguments(null)]
	public async Task Filters_Remove_EmptyOrNull_ShouldNotRemoveTheNormalizedAllFilesFilter(
		string? filter)
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add(filter!);

		bool result = sut.Filters.Remove(filter!);

		await That(result).IsFalse();
		await That(sut.Filters).IsEqualTo(["*.pdb", "*"]);
	}

	[Test]
	public async Task Filters_RemoveAt_ShouldUpdateTheFilter()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		sut.Filters.RemoveAt(0);

		await That(sut.Filters).IsEqualTo(["*.dll"]);
		await That(sut.Filter).IsEqualTo("*.dll");
	}

	[Test]
	public async Task Filters_RemoveAt_LastFilter_ShouldResetTheFilterToAllFiles()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");

		sut.Filters.RemoveAt(0);

		await That(sut.Filters).IsEmpty();
		await That(sut.Filter).IsEqualTo("*");
	}

	[Test]
	public async Task Filters_Contains_ShouldFindExistingFilters()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		await That(sut.Filters.Contains("*.pdb")).IsTrue();
		await That(sut.Filters.Contains("foo")).IsFalse();
	}

	[Test]
	[Arguments("")]
	[Arguments(null)]
	public async Task Filters_Contains_EmptyOrNull_ShouldOnlyFindTheNormalizedAllFilesFilter(
		string? filter)
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add(filter!);

		await That(sut.Filters.Contains(filter!)).IsFalse();
		await That(sut.Filters.Contains("*")).IsTrue();
	}

	[Test]
	public async Task Filters_Insert_ShouldInsertAtTheIndex()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		sut.Filters.Insert(1, "foo");

		await That(sut.Filters).IsEqualTo(["*.pdb", "foo", "*.dll"]);
	}

	[Test]
	public async Task Filters_Insert_AtZero_ShouldUpdateTheFilter()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		sut.Filters.Insert(0, "foo");

		await That(sut.Filters).IsEqualTo(["foo", "*.pdb", "*.dll"]);
		await That(sut.Filter).IsEqualTo("foo");
	}

	[Test]
	[Arguments("")]
	[Arguments(null)]
	public async Task Filters_Insert_EmptyOrNull_ShouldStoreAllFilesFilter(string? filter)
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		sut.Filters.Insert(1, filter!);

		await That(sut.Filters).IsEqualTo(["*.pdb", "*", "*.dll"]);
	}

	[Test]
	public async Task Filters_Insert_AfterTheEnd_ShouldThrowArgumentOutOfRangeException()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		void Act()
		{
			sut.Filters.Insert(4, "*");
		}

		await That(Act).Throws<ArgumentOutOfRangeException>();
	}

	[Test]
	public async Task Filters_IndexOf_ShouldReturnTheIndexOrMinusOne()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		await That(sut.Filters.IndexOf("*.pdb")).IsEqualTo(0);
		await That(sut.Filters.IndexOf("*.dll")).IsEqualTo(1);
		await That(sut.Filters.IndexOf("foo")).IsEqualTo(-1);
	}

	[Test]
	[Arguments("")]
	[Arguments(null)]
	public async Task Filters_IndexOf_EmptyOrNull_ShouldReturnMinusOne(string? filter)
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add(filter!);

		await That(sut.Filters.IndexOf(filter!)).IsEqualTo(-1);
	}

	[Test]
	public async Task Filters_Clear_ShouldRemoveAllFiltersAndResetTheFilter()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		sut.Filters.Clear();

		await That(sut.Filters).IsEmpty();
		await That(sut.Filter).IsEqualTo("*");
	}

	[Test]
	public async Task Filters_Clear_ShouldMakeTheIndexerThrowArgumentOutOfRangeException()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");
		sut.Filters.Clear();

		void Act()
		{
			_ = sut.Filters[0];
		}

		await That(Act).Throws<ArgumentOutOfRangeException>();
	}

	[Test]
	public async Task Filter_Set_ShouldReplaceAllFilters()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath, "*.pdb");
		sut.Filters.Add("foo");
		await That(sut.Filters).IsEqualTo(["*.pdb", "foo"]);

		sut.Filter = "*.doc";

		await That(sut.Filter).IsEqualTo("*.doc");
		await That(sut.Filters).IsEqualTo(["*.doc"]);
	}

	[Test]
	public async Task Filter_ShouldReturnTheFirstFilter()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Filters.Add("*.pdb");
		sut.Filters.Add("*.dll");

		await That(sut.Filter).IsEqualTo("*.pdb");
	}
}
#endif
