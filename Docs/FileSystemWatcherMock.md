# FileSystemWatcherMock

This document explains the implementation of the `FileSystemWatcherMock` class.

## Events

Before we can go into the different events the operating systems fire, we first have to define the locations the entry
can be moved from and to.

| Location | Description                                                  |
|----------|--------------------------------------------------------------|
| _        | Entry was created or deleted                                 |
| Outside  | The location is outside the watching path                    |
| Inside   | The location is immediately inside the watching path         |
| Nested   | The location is nested at any depth under the watching path  |

For `IncludeSubdirectories = false` we have the following event table:

| From -> To        | Linux     | Windows   | Mac       |
|-------------------|-----------|-----------|-----------|
| _ -> Inside       | `Created` | `Created` | `Created` |
| Inside -> _       | `Deleted` | `Deleted` | `Deleted` |
| _ -> Nested       | -         | -         | -         |
| Nested -> _       | -         | -         | -         |
| Outside -> Inside | `Created` | `Created` | `Created` |
| Inside -> Inside  | `Renamed` | `Renamed` | `Renamed` |
| Inside -> Outside | `Deleted` | `Deleted` | `Deleted` |
| Outside -> Nested | -         | -         | -         |
| Nested -> Nested  | -         | -         | -         |
| Nested -> Outside | -         | -         | -         |
| Inside -> Nested  | `Deleted` | `Deleted` | `Renamed` |
| Nested -> Inside  | `Created` | `Created` | `Created` |

For `IncludeSubdirectories = true` we have the following event table:

| From -> To                         | Linux     | Windows               | Mac       |
|------------------------------------|-----------|-----------------------|-----------|
| _ -> Inside                        | `Created` | `Created`             | `Created` |
| Inside -> _                        | `Deleted` | `Deleted`             | `Deleted` |
| _ -> Nested                        | `Created` | `Created`             | `Created` |
| Nested -> _                        | `Deleted` | `Deleted`             | `Deleted` |
| Outside -> Inside                  | `Created` | `Created`             | `Created` |
| Inside -> Inside                   | `Renamed` | `Renamed`             | `Renamed` |
| Inside -> Outside                  | `Deleted` | `Deleted`             | `Deleted` |
| Outside -> Nested                  | `Created` | `Created`             | `Created` |
| Nested -> Nested (same directory)  | `Renamed` | `Renamed`             | `Renamed` |
| Nested -> Nested (other directory) | `Renamed` | `Deleted` + `Created` | `Renamed` |
| Nested -> Outside                  | `Deleted` | `Deleted`             | `Deleted` |
| Inside -> Nested                   | `Renamed` | `Deleted` + `Created` | `Renamed` |
| Nested -> Inside                   | `Renamed` | `Deleted` + `Created` | `Renamed` |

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

## Exceptions in event handlers

When an event handler throws, Linux raises the `Error` event with that exception and stops watching, while `EnableRaisingEvents` stays `true`. On Windows and Mac the real watcher crashes the process, because the exception escapes on a thread pool thread or a native callback, so not even a `try`/`catch` around the whole program catches it.

## Moving the watched directory

When the watched directory itself is moved, Windows and Linux before .NET 11 keep watching it at its new location, because the handle or inode moves with it. `Path` stays unchanged and every event is reported relative to it, also for changes that were queued before the move. After several moves only the last location is watched. Restarting the watcher starts again on `Path`. Mac before .NET 11 keeps watching the path, so it ignores the moved directory and sees a directory recreated at `Path`. Since .NET 11, Linux and Mac raise the `Error` event for the move and stop watching.

When a parent of the watched directory is renamed, Linux follows the move on every version without raising an event, Mac before .NET 11 keeps watching the path and Mac since .NET 11 raises the `Error` event and stops watching.

The content of a moved directory keeps its place relative to that directory, so like the real watcher the mock reports only the rename of the directory itself and nothing for its content.

## Changes of the watched directory itself

No platform reports a change of the watched directory itself, neither when its timestamps or attributes change nor when it is recreated after a deletion, also with `IncludeSubdirectories` and every `NotifyFilters` value. The mock ignores these changes as well.

## Known gaps

- Deleting the watched directory recursively: Mac does not report the deletion of its content at all, because FSEvents delivers the whole batch together with the deletion of the watched directory. The mock reports the content before it learns about the deletion of the watched directory, so it raises a `Deleted` event for each entry of the content. Suppressing them would require batching the events like FSEvents.
- Exceptions in event handlers: the mock does not crash the process on Windows and Mac, because that would also end the test run. Instead it swallows the exception and stops watching without raising the `Error` event: the changes still queued behind the failing event are discarded, later changes are lost, and `EnableRaisingEvents` stays `true`. Restarting the watcher (setting `EnableRaisingEvents` to `false` and back to `true`, or changing `Path`, `IncludeSubdirectories` or `NotifyFilter`) makes it watch again.
- Renaming a parent of the watched directory: Windows denies the rename, because the directory handle of the watcher locks it. The mock allows the rename, because the rest of the mock file system does not know about watchers.
- Timestamps of the watched directory: on .NET Framework the directory handle of the watcher denies setting them with an `IOException` ("The process cannot access the file ... because it is being used by another process."). The mock has no handles for watchers, so it cannot block these calls and allows them.
- Buffer overflow: the real watcher raises one `Error` event per overflow on its own thread, after the events it read before. The mock has no thread of its own that reads the changes, so it raises the `Error` event on the thread of the file system operation whose change no longer fits into the buffer, once for every dropped change and before the queued events. An exception from the `Error` handler therefore escapes from that file system operation.
- `Changed` after renaming a directory: Windows may raise a `Changed` event for a renamed directory after its `Renamed` event. The real watcher reports it inconsistently (it was seen on CI but not on every local run), so the mock does not raise it.
