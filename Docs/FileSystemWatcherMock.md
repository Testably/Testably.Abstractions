# FileSystemWatcherMock

This document explains the implementation of the `FileSystemWatcherMock` class.

## Events

Before we can go into the different events the operating systems fire, we first have to define the locations the entry
can be moved from and to.

| Location | Description                                            |
|----------|--------------------------------------------------------|
| _        | Entry was created or deleted                           |
| Outside  | The location is outside the watching path              |
| Inside   | The location is immediately inside the watching path   |
| Nested   | The location is nested under the watching path         |
| Deep     | The location is deeply nested inside the watching path |

For `IncludeSubdirectories = false` we have the following event table:

| From -> To        | Linux     | Windows   | Mac       |
|-------------------|-----------|-----------|-----------|
| _ -> Inside       | `Created` | `Created` | `Created` |
| Inside -> _       | `Deleted` | `Deleted` | `Deleted` |
| _ -> Nested       | -         | -         | -         |
| Nested -> _       | -         | -         | -         |
| _ -> Deep         | -         | -         | -         |
| Deep -> _         | -         | -         | -         |
| Outside -> Inside | `Created` | `Created` | `Created` |
| Inside -> Inside  | `Renamed` | `Renamed` | `Renamed` |
| Inside -> Outside | `Deleted` | `Deleted` | `Deleted` |
| Outside -> Nested | -         | -         | -         |
| Nested -> Nested  | -         | -         | -         |
| Nested -> Outside | -         | -         | -         |
| Outside -> Deep   | -         | -         | -         |
| Deep -> Deep      | -         | -         | -         |
| Deep -> Outside   | -         | -         | -         |
| Inside -> Nested  | `Deleted` | `Deleted` | `Renamed` |
| Inside -> Deep    | `Deleted` | `Deleted` | `Renamed` |
| Nested -> Inside  | `Created` | `Created` | `Created` |
| Deep -> Inside    | `Created` | `Created` | `Created` |
| Nested -> Deep    | -         | -         | -         |
| Deep -> Nested    | -         | -         | -         |

For `IncludeSubdirectories = true` we have the following event table:

| From -> To        | Linux     | Windows               | Mac       |
|-------------------|-----------|-----------------------|-----------|
| _ -> Inside       | `Created` | `Created`             | `Created` |
| Inside -> _       | `Deleted` | `Deleted`             | `Deleted` |
| _ -> Nested       | `Created` | `Created`             | `Created` |
| Nested -> _       | `Deleted` | `Deleted`             | `Deleted` |
| _ -> Deep         | `Created` | `Created`             | `Created` |
| Deep -> _         | `Deleted` | `Deleted`             | `Deleted` |
| Outside -> Inside | `Created` | `Created`             | `Created` |
| Inside -> Inside  | `Renamed` | `Renamed`             | `Renamed` |
| Inside -> Outside | `Deleted` | `Deleted`             | `Deleted` |
| Outside -> Nested | `Created` | `Created`             | `Created` |
| Nested -> Nested  | `Renamed` | `Renamed`             | `Renamed` |
| Nested -> Outside | `Deleted` | `Deleted`             | `Deleted` |
| Outside -> Deep   | `Created` | `Created`             | `Created` |
| Deep -> Deep      | `Renamed` | `Renamed`             | `Renamed` |
| Deep -> Outside   | `Deleted` | `Deleted`             | `Deleted` |
| Inside -> Nested  | `Renamed` | `Deleted` + `Created` | `Renamed` |
| Inside -> Deep    | `Renamed` | `Deleted` + `Created` | `Renamed` |
| Nested -> Inside  | `Renamed` | `Deleted` + `Created` | `Renamed` |
| Deep -> Inside    | `Renamed` | `Deleted` + `Created` | `Renamed` |
| Nested -> Deep    | `Renamed` | `Deleted` + `Created` | `Renamed` |
| Deep -> Nested    | `Renamed` | `Deleted` + `Created` | `Renamed` |

## Deleting the watched directory

When the watched directory itself is deleted, the watcher reacts per platform. The deletion itself never throws.

| Platform                 | Reaction                                                                                   | `EnableRaisingEvents` afterwards                                 | Recreated directory |
|--------------------------|--------------------------------------------------------------------------------------------|------------------------------------------------------------------|---------------------|
| Windows                  | `Error` with a `Win32Exception` (5, "Access is denied.")                                   | `false`, but `true` on .NET when changes inside completed the read | not watched         |
| Linux before .NET 11     | nothing                                                                                    | `true`                                                           | not watched         |
| Linux since .NET 11      | `Error` with a `DirectoryNotFoundException` ("The directory being watched ... was deleted or moved.") | `true`                                                 | not watched         |
| Mac before .NET 11       | nothing                                                                                    | `true`                                                           | watched again       |
| Mac since .NET 11        | `Error` with a `DirectoryNotFoundException`, the path ends with a separator               | `true`                                                           | not watched         |

The watcher stops before it raises the `Error` event, so a restart from the `Error` handler (e.g. setting `EnableRaisingEvents` to `false`, changing `Path` and setting `EnableRaisingEvents` back to `true`) keeps watching. Only .NET Framework raises the `Error` event while `EnableRaisingEvents` is still `true` and disables the watcher afterwards, which also stops a watcher restarted in the handler.

Known gap: when the watched directory is deleted recursively, Mac does not report the deletion of its content at all, because FSEvents delivers the whole batch together with the deletion of the watched directory. The mock reports the content before it learns about the deletion of the watched directory, so it raises a `Deleted` event for each entry of the content. Suppressing them would require batching the events like FSEvents.

## Exceptions in event handlers

When an event handler throws, Linux raises the `Error` event with that exception and stops watching, while `EnableRaisingEvents` stays `true`. On Windows and Mac the real watcher crashes the process, because the exception escapes on a thread pool thread or a native callback, so not even a `try`/`catch` around the whole program catches it.

Known gap: the mock does not crash the process on Windows and Mac, because that would also end the test run. Instead it swallows the exception and stops watching without raising the `Error` event: the changes still queued behind the failing event are discarded, later changes are lost, and `EnableRaisingEvents` stays `true`. Restarting the watcher (setting `EnableRaisingEvents` to `false` and back to `true`, or changing `Path`, `IncludeSubdirectories` or `NotifyFilter`) makes it watch again.

## Moving the watched directory

When the watched directory itself is moved, Windows and Linux before .NET 11 keep watching it at its new location, because the handle or inode moves with it. `Path` stays unchanged and every event is reported relative to it, also for changes that were queued before the move. After several moves only the last location is watched. Restarting the watcher starts again on `Path`. Mac before .NET 11 keeps watching the path, so it ignores the moved directory and sees a directory recreated at `Path`. Since .NET 11, Linux and Mac raise the `Error` event for the move and stop watching.

When a parent of the watched directory is renamed, Linux follows the move on every version without raising an event, Mac before .NET 11 keeps watching the path and Mac since .NET 11 raises the `Error` event and stops watching.

The content of a moved directory keeps its place relative to that directory, so like the real watcher the mock reports only the rename of the directory itself and nothing for its content.

Known gap: Windows denies renaming a parent of a watched directory, because the directory handle of the watcher locks it. The mock allows the rename, because the rest of the mock file system does not know about watchers.

