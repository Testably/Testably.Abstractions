// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: some tests in this file are adapted from the System.IO.FileSystemWatcher
// tests in dotnet/runtime (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the
// Testably file systems.

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcherFactory;

[FileSystemTests]
public class ExceptionTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	public static IEnumerable<(Expression<Action<IFileSystemWatcherFactory>>, string, bool)>
		GetFileSystemWatcherFactoryCallbacksWithEmptyPath()
		=> GetFileSystemWatcherFactoryCallbacks("");

	public static IEnumerable<(Expression<Action<IFileSystemWatcherFactory>>, string, bool)>
		GetFileSystemWatcherFactoryCallbacksWithIllegalPathCharacters()
		=> GetFileSystemWatcherFactoryCallbacks("Illegal\tCharacter?InPath");

	public static IEnumerable<(Expression<Action<IFileSystemWatcherFactory>>, string, bool)>
		GetFileSystemWatcherFactoryCallbacksWithNullPath()
		=> GetFileSystemWatcherFactoryCallbacks(null);

	public static IEnumerable<(Expression<Action<IFileSystemWatcherFactory>>, string, bool)>
		GetFileSystemWatcherFactoryCallbacksWithWhitespacePath()
		=> GetFileSystemWatcherFactoryCallbacks("  ");

	[Test]
	[MethodDataSource(nameof(GetFileSystemWatcherFactoryCallbacksWithIllegalPathCharacters))]
	public async Task
		Operations_WhenValueContainsIllegalPathCharacters_ShouldThrowCorrectException_OnWindows(
			Expression<Action<IFileSystemWatcherFactory>> callback, string paramName,
			bool ignoreParamCheck)
	{
		void Act()
		{
			callback.Compile().Invoke(FileSystem.FileSystemWatcher);
		}

		if (!Test.RunsOnWindows)
		{
			Exception? exception = Record.Exception(Act);
			if (exception is IOException ioException)
			{
				await That(ioException.HResult).IsNotEqualTo(-2147024809).Because(
					$"\n{callback}\n contains invalid path characters for '{paramName}' (ignored: {ignoreParamCheck})");
			}
		}
		else
		{
			await That(Act).Throws<ArgumentException>()
				.WithHResult(-2147024809)
				.Because(
					$"\n{callback}\n contains invalid path characters for '{paramName}' (ignored: {ignoreParamCheck})");
		}
	}

	[Test]
	[MethodDataSource(nameof(GetFileSystemWatcherFactoryCallbacksWithEmptyPath))]
	public async Task Operations_WhenValueIsEmpty_ShouldThrowArgumentException(
		Expression<Action<IFileSystemWatcherFactory>> callback, string paramName,
		bool ignoreParamCheck)
	{
		void Act()
		{
			callback.Compile().Invoke(FileSystem.FileSystemWatcher);
		}

		await That(Act).Throws<ArgumentException>()
			.WithHResult(-2147024809)
			.AndIf(!ignoreParamCheck && !Test.IsNetFramework, x => x.WithParamName(paramName))
			.Because(
				$"\n{callback}\n has empty parameter for '{paramName}' (ignored: {ignoreParamCheck})");
	}

	[Test]
	[MethodDataSource(nameof(GetFileSystemWatcherFactoryCallbacksWithNullPath))]
	public async Task Operations_WhenValueIsNull_ShouldThrowArgumentNullException(
		Expression<Action<IFileSystemWatcherFactory>> callback, string paramName,
		bool ignoreParamCheck)
	{
		void Act()
		{
			callback.Compile().Invoke(FileSystem.FileSystemWatcher);
		}

		await That(Act).Throws<ArgumentNullException>()
			.AndIf(!ignoreParamCheck, x => x.WithParamName(paramName))
			.Because(
				$"\n{callback}\n has `null` parameter for '{paramName}' (ignored: {ignoreParamCheck})");
	}

	[Test]
	[MethodDataSource(nameof(GetFileSystemWatcherFactoryCallbacksWithWhitespacePath))]
	public async Task Operations_WhenValueIsWhitespace_ShouldThrowArgumentException(
		Expression<Action<IFileSystemWatcherFactory>> callback, string paramName,
		bool ignoreParamCheck)
	{
		Skip.IfNot(Test.RunsOnWindows);

		void Act()
		{
			callback.Compile().Invoke(FileSystem.FileSystemWatcher);
		}

		await That(Act).Throws<ArgumentException>()
			.WithHResult(-2147024809)
			.AndIf(!ignoreParamCheck && !Test.IsNetFramework, x => x.WithParamName(paramName))
			.Because(
				$"\n{callback}\n has whitespace parameter for '{paramName}' (ignored: {ignoreParamCheck})");
	}

	[Test]
	[AutoArguments]
	public async Task New_WithNotExistingDirectory_ShouldThrowArgumentException(string path)
	{
		void Act()
		{
			_ = FileSystem.FileSystemWatcher.New(path);
		}

		await That(Act).Throws<ArgumentException>()
			.WithHResult(-2147024809).And
			.WithMessage().Containing(path);
	}

	[Test]
	[AutoArguments]
	public async Task New_WithNotExistingDirectoryAndFilter_ShouldThrowArgumentException(
		string path)
	{
		void Act()
		{
			_ = FileSystem.FileSystemWatcher.New(path, "*");
		}

		await That(Act).Throws<ArgumentException>()
			.WithHResult(-2147024809).And
			.WithMessage().Containing(path);
	}

	#region Helpers

	private static IEnumerable<(Expression<Action<IFileSystemWatcherFactory>>, string, bool)>
		GetFileSystemWatcherFactoryCallbacks(string? path)
	{
		foreach ((ExceptionTestHelper.TestTypes TestType,
			string ParamName,
			Expression<Action<IFileSystemWatcherFactory>> Callback) item in
			GetFileSystemWatcherFactoryCallbackTestParameters(path!)
				.Where(item => item.TestType.HasFlag(path.ToTestType())))
		{
			yield return (
				item.Callback,
				item.ParamName,
				item.TestType.HasFlag(ExceptionTestHelper.TestTypes.IgnoreParamNameCheck));
		}
	}

	private static IEnumerable<(ExceptionTestHelper.TestTypes TestType, string ParamName,
			Expression<Action<IFileSystemWatcherFactory>> Callback)>
		GetFileSystemWatcherFactoryCallbackTestParameters(string value)
	{
		yield return (ExceptionTestHelper.TestTypes.All, "path", fileSystemWatcherFactory
			=> fileSystemWatcherFactory.New(value));
		yield return (ExceptionTestHelper.TestTypes.All, "path", fileSystemWatcherFactory
			=> fileSystemWatcherFactory.New(value, "*"));
	}

	#endregion
}
