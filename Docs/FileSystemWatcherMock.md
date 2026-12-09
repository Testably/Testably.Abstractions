# FileSystemWatcherMock

This document explains the implementation of the mocked `IFileSystemWatcher`.

## Structure

`FileSystemWatcherFactoryMock` creates one watcher per simulated platform: `WindowsFileSystemWatcherMock`, `LinuxFileSystemWatcherMock` or `MacFileSystemWatcherMock`. They share `FileSystemWatcherMockBase`, which holds the public API, the events, the shared checks before starting and the cases that every platform reports alike. Each platform watcher contains only the behavior of its platform: how it buffers and delivers the changes, how it reacts when the watched directory is removed or moved and how it reports moves between the watched directory and its subdirectories. Differences between .NET versions stay `FEATURE_*` constants inside the platform watcher.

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
| Windows                  | `Error` with a `Win32Exception` (5, "Access is denied.")                                   | `false` when the deletion fails the pending read, `true` when it fails starting the next read | not watched         |
| Linux before .NET 11     | nothing                                                                                    | `true`                                                           | not watched         |
| Linux since .NET 11      | `Error` with a `DirectoryNotFoundException` ("The directory being watched ... was deleted or moved.") | `true`                                                 | not watched         |
| Mac before .NET 11       | nothing                                                                                    | `true`                                                           | watched again       |
| Mac since .NET 11        | `Error` with a `DirectoryNotFoundException`, the path ends with a separator               | `true`                                                           | not watched         |

The watcher stops before it raises the `Error` event, so a restart from the `Error` handler (e.g. setting `EnableRaisingEvents` to `false`, changing `Path` and setting `EnableRaisingEvents` back to `true`) keeps watching. Only .NET Framework raises the `Error` event while `EnableRaisingEvents` is still `true` and, when the deletion failed the pending read, disables the watcher afterwards, which also stops a watcher restarted in the handler.

Windows reads the changes in batches: a read completes with the first change, and the watcher starts the next read only after the handlers of the current one returned. When the watcher keeps up, the next read is already pending when the watched directory is deleted: all earlier changes were read and are reported, and the deletion fails the pending read and clears `EnableRaisingEvents`. When it falls behind, e.g. while a handler is busy, no read is pending: starting the next read fails on the deletion, the changes since the last read are lost and `EnableRaisingEvents` stays `true`, also on .NET Framework. Which case applies after a recursive deletion is a race on the real system, which the real watcher almost always wins when its handlers return immediately. The mock always clears `EnableRaisingEvents`, see [Known gaps](#known-gaps).

Linux before .NET 11 holds a move out of the watched directory back when another change follows within 2 ms, because that change could complete it as a rename, and reports the move only before the next change. When the deletion of the watched directory follows, the watcher ignores it as a change of the watched directory itself before it reports the held back move, so the move is never reported. This does not depend on how fast the handlers are: moving the content out and deleting the watched directory right afterwards always loses the last move.

## Exceptions in event handlers

When an event handler throws, the platforms react differently:

- **Linux:** stops watching and raises the `Error` event with the exception, while `EnableRaisingEvents` stays `true`. If the `Error` handler throws as well, the process crashes before .NET 11, because the runtime raises the event from the `catch` block of its read loop. Since .NET 11, the exception from the `Error` handler is ignored.
- **Windows and Mac:** the process crashes, because the exception escapes on a thread pool thread or in the FSEvents callback, where no `try`/`catch` of the program can catch it.

The mock does not crash the process, see [Known gaps](#known-gaps).

## Moving the watched directory

When the watched directory itself is moved, Windows and Linux before .NET 11 keep watching it at its new location, because the handle or inode moves with it. `Path` stays unchanged and every event is reported relative to it, also for changes that were queued before the move. After several moves only the last location is watched. Restarting the watcher starts again on `Path`. Mac before .NET 11 keeps watching the path, so it ignores the moved directory and sees a directory recreated at `Path`. Since .NET 11, Linux and Mac raise the `Error` event for the move and stop watching.

When a parent of the watched directory is renamed, Linux follows the move on every version without raising an event, Mac before .NET 11 keeps watching the path and Mac since .NET 11 raises the `Error` event and stops watching.

The content of a moved directory keeps its place relative to that directory, so like the real watcher the mock reports only the rename of the directory itself and nothing for its content.

When a subdirectory is moved out of the watched directory, Linux with `IncludeSubdirectories` keeps its inotify watch, so changes in the moved directory are still reported under its old path:

- **Linux before .NET 11:** the watch is removed only when the moved directory was directly in the watched directory and another change follows before the move was reported, i.e. within 2 ms or while the handlers are busy (see [Deleting the watched directory](#deleting-the-watched-directory) for the held back move). That change is still reported, also when it happened inside the moved-out directory. A subdirectory moved out of a deeper level, or one whose move was reported while the watcher was idle, stays watched until the watcher stops. When `NotifyFilter` lacks `DirectoryName`, the move is not reported, so the watch is never removed this way. In every case the watch follows further moves of the directory and ends when it is deleted.
- **Linux since .NET 11:** the watch ends when the move is reported, for every subdirectory. Only a change inside the moved-out directory that reports the move is still reported, which requires it to follow the move almost at once. The mock reports it when it is the next change before the move is delivered. When `NotifyFilter` lacks `DirectoryName`, the watch still ends with the move, but the mock never reports such a change, because it only keeps the watch of a move it reports.
- **Windows and Mac:** no change of a moved-out directory is reported.

## Changes of the watched directory itself

No platform reports a change of the watched directory itself, neither when its timestamps or attributes change nor when it is recreated after a deletion, also with `IncludeSubdirectories` and every `NotifyFilters` value. The mock ignores these changes as well.

## Buffer overflow

When more changes happen than the buffer holds while the handlers are busy, the watcher reacts per platform.

- **Windows:** discards the whole buffer and raises one `Error` event with an `InternalBufferOverflowException` once the current handler returned, then it reports new changes again. A deletion of the watched directory is no buffered change, so it is never lost and wins over the overflow: starting the next read fails and the watcher raises only the `Error` event for the deletion (see [Deleting the watched directory](#deleting-the-watched-directory)).
- **Linux before .NET 11:** the handlers run on the thread that reads inotify, so busy handlers fill the inotify queue (16384 events by default). The watcher delivers the changes that fit into the queue and raises the `Error` event. Without `IncludeSubdirectories` it then delivers nothing more, while `EnableRaisingEvents` stays `true`; with `IncludeSubdirectories` it restarts and reports new changes again. `InternalBufferSize` has no effect. The mock limits its queue to 16384 changes, the default of `max_queued_events`.
- **Linux since .NET 11:** a dedicated thread reads inotify into an unbounded queue and the handlers run on the thread pool, so busy handlers do not cause an overflow and `InternalBufferSize` is ignored. The deletion or move of the watched directory is reported after all pending changes.
- **Mac before .NET 11:** the handlers run in the FSEvents callback and fseventsd keeps the pending events, so busy handlers do not cause an overflow and `InternalBufferSize` is ignored.
- **Mac since .NET 11:** like before .NET 11, but the deletion or move of the watched directory is reported before the changes that are still pending, which are lost.

## Known gaps

- Exceptions in event handlers: where the real watcher crashes the process (on Windows and Mac, and on Linux before .NET 11 when the `Error` handler throws as well), the mock swallows the exception, because a crash would end the whole test run. Like on Linux, it stops watching while `EnableRaisingEvents` stays `true`, but on Windows and Mac it raises no `Error` event. It writes the swallowed exception to the trace output (`System.Diagnostics.Trace`, category `Testably.Abstractions.Testing`).
- Deleting the watched directory recursively: Mac does not report the deletions that FSEvents delivers in the same batch as the deletion of the watched directory, independent of how fast the handlers are. Small directories usually fit into that batch, so none of their content is reported; for larger ones FSEvents delivers earlier batches before, so only the content deleted last is missing (measured: none of 1 entry, mostly none of 20, about 60 to 90 percent of 200 reported). The mock reports the content before it learns about the deletion of the watched directory, so it raises a `Deleted` event for each entry of the content (since .NET 11 for each entry it delivered before the deletion arrived). Suppressing them would require batching the events like FSEvents.
- Deleting the watched directory while a handler is busy: Windows keeps `EnableRaisingEvents` at `true`, because no read is pending and only starting the next read fails. The mock always clears it (on .NET Framework after the `Error` event), because it cannot tell a busy handler from one that has not started yet without waiting in real time. The changes since the last read are lost in both.
- Renaming a parent of the watched directory: Windows denies the rename, because the directory handle of the watcher locks it. The mock allows the rename, because the rest of the mock file system does not know about watchers.
- Timestamps of the watched directory: on .NET Framework the directory handle of the watcher denies setting them with an `IOException` ("The process cannot access the file ... because it is being used by another process."). The mock has no handles for watchers, so it cannot block these calls and allows them.
- Restarting the watcher: the mock delivers a change either to the session in which it happened or not at all. The real watchers may hand it to the new session when the watcher is restarted (disabled and enabled again, or restarted by a setter like `IncludeSubdirectories`) right after the change. On Mac since .NET 11 this happens for nearly every restart within a few milliseconds, even for changes made while the watcher was disabled, while a gap of 10 ms or more loses them. Before .NET 11, Mac delivers such changes rarely to the new session and mostly loses them, because FSEvents has not delivered them before the restart. On Windows and Linux it is a rare race, except on Windows when toggling `IncludeSubdirectories` (up to 8 of 10 restarts). It depends on the timing of the FSEvents batches and of the reads, which the mock cannot reproduce reliably.
- `Changed` after renaming a directory: Windows may raise a `Changed` event for a renamed directory after its `Renamed` event. The real watcher reports it inconsistently (it was seen on CI but not on every local run), so the mock does not raise it.
