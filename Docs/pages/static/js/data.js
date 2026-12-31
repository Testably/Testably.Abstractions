window.BENCHMARK_DATA = {
  "Complete": {
    "commits": [
      {
        "sha": "18dc6f8437164a324053bd4515587148de786f23",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 13:40:29 2026 \u002B0100",
        "message": "ci: add benchmarks against System.IO.Abstractions (#1240)"
      },
      {
        "sha": "8a9738102a3ac97627b0db34710b0187f8cd8b87",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 13:54:18 2026 \u002B0100",
        "message": "docs: list migration, benchmarks and changelog last in the sidebar (#1246)"
      },
      {
        "sha": "d554fb35a1653fdaeeb5eef654043ebefde800c1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 16:39:25 2026 \u002B0100",
        "message": "perf: avoid boxing in AdjustTimes and per-miss allocations in NullContainer (#1244)"
      },
      {
        "sha": "08688d5f042ddbe7e0885b7c0e8d93d44fe0ad2f",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 18:30:09 2026 \u002B0100",
        "message": "perf: avoid copying the file content when flushing a mock file stream (#1242)"
      },
      {
        "sha": "d6001d7dae9e10e63509c7f2171f8656c9a6949c",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:41:09 2026 \u002B0100",
        "message": "perf: create the parent directory of an initialized file only when it is missing (#1250)"
      },
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "18dc6f84",
      "8a973810",
      "d554fb35",
      "08688d5f",
      "d6001d7d",
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          90815.49308894231,
          116557.3568359375,
          83024.0362141927,
          125978.25885881696,
          112291.30416666667,
          85516.76722935268,
          89415.31227463942,
          100528.51832682292,
          98216.57666015625,
          78199.28155048077,
          98897.51134314903,
          47850.30677083333,
          75419.04176432292,
          39223.326334635414,
          54432.25385742188,
          44365.912817382814,
          29079.109436035156,
          40260.059309895834,
          19645.400597205527,
          37193.49668666295,
          31379.767643229166,
          34946.02021484375,
          32549.880769856773,
          21187.82990722656,
          21767.322910853796,
          32687.614510091145,
          35797.09047154018,
          20024.17647705078,
          27423.0822265625,
          32491.764876302084,
          21237.41160888672,
          19961.59051106771,
          19794.583349609376,
          20281.337506975447,
          18525.420961507163,
          16425.600317382814,
          31171.885819498697,
          20830.512243652345,
          23854.869108072915,
          21225.062312534876,
          29268.012241908484,
          26458.78508112981,
          20019.588557652063,
          32453.074303260215,
          22606.039742606026,
          16412.17942592076,
          37590.105189732145,
          31448.69695172991,
          36099.80572916667,
          19791.927978515625,
          20495.604583740234,
          20606.818986002603,
          29473.73810686384,
          34486.658430989584,
          19802.70149129232,
          24583.1614461263,
          19720.38232421875,
          30933.347981770832,
          26256.040462239584,
          15989.534311147836,
          19766.81935773577,
          34766.111328125,
          57336.228776041666,
          20575.581909179688,
          19352.62936604818,
          20317.406005859375,
          28991.087630208334,
          14451.162345377605,
          23278.2880859375,
          34232.830859375,
          34103.40012904576,
          23104.014095052084,
          20871.921651204426,
          20192.167291259764,
          20175.312076822916,
          20457.628077915735,
          16844.414778645834,
          31590.80629319411,
          16525.024658203125,
          32171.487837727866,
          17327.20502580915,
          15398.501383463541,
          14437.218668619791
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          114699,
          114699,
          113699,
          113611,
          113611,
          113611,
          113611,
          91523,
          87050,
          87050,
          87051,
          86425,
          86490,
          80266,
          59474,
          48145,
          48145,
          47488,
          47425,
          47489,
          47232,
          44000,
          43025,
          43025,
          42496,
          42497,
          41744,
          41745,
          40857,
          40856,
          40857,
          40857,
          40857,
          40856,
          40856,
          40857,
          40857,
          40857,
          40857,
          40857,
          40857,
          40857,
          40856,
          40857,
          40857,
          40857,
          40857,
          40840,
          40840,
          40840,
          40841,
          40841,
          40840,
          40841,
          40841,
          40840,
          40840,
          40840,
          40840,
          40841,
          40841,
          40873,
          40873,
          40873,
          40872,
          40977,
          40976,
          40977,
          40977,
          40976,
          40977,
          40977,
          40977,
          40977,
          40976,
          40977,
          40977,
          40977,
          40977,
          40977,
          40977,
          40977,
          40977
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          73660.97040264423,
          118830.13169642857,
          70835.3853515625,
          117364.02378627232,
          107761.44315592448,
          72710.16807454427,
          75305.74851888021,
          113986.93366350446,
          111561.86940354567,
          77819.41668294271,
          113990.11901041666,
          80892.72030436198,
          70500.23137555804,
          75032.71643066406,
          105456.7861328125,
          110498.37377929688,
          76446.17185756138,
          114734.18225911459,
          50714.55106608073,
          108562.04222005208,
          114198.99098307292,
          115365.59695870536,
          106481.60741373697,
          74198.19776204428,
          95311.07585797991,
          112987.68293108259,
          118425.38895089286,
          71919.82463785807,
          70939.25405649039,
          111858.02975260417,
          78462.55235188802,
          71528.10960036058,
          74096.07934570312,
          87214.48786808894,
          80764.27512770433,
          60648.37880765475,
          108145.95853969028,
          75122.0631998698,
          72457.49675105169,
          80726.38352748325,
          96556.78273111979,
          72258.86791992188,
          83683.83190917969,
          107166.01293945312,
          80279.70919596354,
          62389.18389020647,
          107760.4363141741,
          110888.00401088169,
          109709.03274972098,
          84071.14958844866,
          76105.31447753907,
          77657.44962855747,
          110483.19775390625,
          90327.78037109374,
          70485.38848876953,
          110501.52611432757,
          76546.88141276041,
          105371.73775809152,
          92779.42220052083,
          54984.24664713542,
          70736.60634202223,
          103793.59193638393,
          106458.05224609375,
          74309.33272879464,
          85250.59596604567,
          72622.21468098958,
          113439.01220703125,
          51304.40244954427,
          73028.55040564903,
          104379.61471354167,
          107454.47513834636,
          68939.26298014323,
          75076.26407296317,
          72010.20668945313,
          86362.88523763021,
          71454.73444824219,
          57951.875179036455,
          102588.89821213942,
          56134.89888509115,
          108981.14699009487,
          59701.81819974459,
          49290.31399972098,
          48654.77903529576
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          170699,
          170700,
          170699,
          170700,
          170699,
          170699,
          170699,
          170700,
          170700,
          170699,
          170700,
          170697,
          170699,
          170699,
          170700,
          170700,
          170699,
          170699,
          170698,
          170699,
          170699,
          170699,
          170699,
          170699,
          170699,
          170700,
          170699,
          170699,
          170698,
          170699,
          170699,
          170699,
          170699,
          170698,
          170697,
          170698,
          170699,
          170699,
          170699,
          170699,
          170700,
          170700,
          170697,
          170700,
          170700,
          168386,
          168387,
          168387,
          168387,
          168387,
          168385,
          168385,
          168387,
          168387,
          168385,
          168385,
          168386,
          168386,
          168386,
          168385,
          168385,
          168387,
          168387,
          168385,
          168385,
          168386,
          168387,
          168385,
          168387,
          168387,
          168385,
          168386,
          168385,
          168385,
          168385,
          168385,
          168386,
          168387,
          168386,
          168386,
          168385,
          168385,
          168385
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  },
  "Enumerate (N=10\u0026Pattern=*)": {
    "commits": [
      {
        "sha": "18dc6f8437164a324053bd4515587148de786f23",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 13:40:29 2026 \u002B0100",
        "message": "ci: add benchmarks against System.IO.Abstractions (#1240)"
      },
      {
        "sha": "8a9738102a3ac97627b0db34710b0187f8cd8b87",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 13:54:18 2026 \u002B0100",
        "message": "docs: list migration, benchmarks and changelog last in the sidebar (#1246)"
      },
      {
        "sha": "d554fb35a1653fdaeeb5eef654043ebefde800c1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 16:39:25 2026 \u002B0100",
        "message": "perf: avoid boxing in AdjustTimes and per-miss allocations in NullContainer (#1244)"
      },
      {
        "sha": "08688d5f042ddbe7e0885b7c0e8d93d44fe0ad2f",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 18:30:09 2026 \u002B0100",
        "message": "perf: avoid copying the file content when flushing a mock file stream (#1242)"
      },
      {
        "sha": "d6001d7dae9e10e63509c7f2171f8656c9a6949c",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:41:09 2026 \u002B0100",
        "message": "perf: create the parent directory of an initialized file only when it is missing (#1250)"
      },
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "18dc6f84",
      "8a973810",
      "d554fb35",
      "08688d5f",
      "d6001d7d",
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          7550.577056884766,
          4362.400796450102,
          4460.491538492838,
          6410.253675333659,
          7990.957745143345,
          7125.18950007512,
          6081.637459891183,
          5886.178949991862,
          5531.493281437801,
          4142.117671086238,
          7390.478306361607,
          6119.926845005581,
          5591.535451253255,
          4620.128873384916,
          6261.4191331129805,
          3715.5713829627402,
          6328.705202542818,
          3931.3827689034597,
          3850.0262189592636,
          4027.8762868245444,
          4335.60923414964,
          5964.152328491211,
          4496.441680908203,
          3376.952662876674,
          5118.036198933919,
          4823.082503255208,
          5675.743225097656,
          2967.0702362060547,
          5812.660341702975,
          5459.182556152344,
          6185.705909142127,
          6160.314561110276,
          5878.6915611853965,
          3775.417251586914,
          5137.911722819011,
          4420.180094401042,
          6260.997212727864,
          5835.788982684796,
          3838.5808766682944,
          5292.649036114032,
          4386.353525015024,
          4170.8385995718145,
          5236.557230631511,
          3765.6375826322114,
          5394.693739670974,
          3628.6948852539062,
          4035.62619527181,
          5535.719177246094,
          4627.040187290737,
          3977.6801401774087,
          3720.430607386998,
          3488.3409138997395,
          5653.254552205403,
          5857.569493611653,
          6258.286768595378,
          3384.6551106770835,
          3108.3265991210938,
          3658.267940266927,
          7202.192541503906,
          5621.101858285757,
          5441.52201944987,
          5872.536660330637,
          4557.333604079026,
          4255.929624430339,
          5776.8996988932295,
          3667.955801827567,
          4273.469710129958,
          4157.176574707031,
          4080.4620314378003,
          4259.205937312199,
          6464.523183186849,
          3750.5058797200522,
          5733.302365816557,
          3762.5208994547525,
          4274.884084848257,
          4217.410578801082,
          5741.692769368489,
          4054.782511393229,
          4403.475723266602,
          6383.255077655499,
          4164.063130696614,
          3788.8651451697715,
          4333.115854899089
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          6040,
          6040,
          6040,
          6040,
          6040,
          6072,
          6072,
          5696,
          5520,
          5520,
          5520,
          5416,
          5416,
          5272,
          5272,
          4976,
          4976,
          4976,
          4976,
          4976,
          4976,
          4832,
          4488,
          4488,
          4488,
          4488,
          4488,
          4488,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4416,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4408,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424,
          4424
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          5898.923741658528,
          3280.531248855591,
          3144.2673482259115,
          4643.859964643206,
          6850.7497767130535,
          6470.888131277902,
          4793.603533063616,
          4592.7413330078125,
          4630.6385826697715,
          3296.930733235677,
          6412.695861816406,
          4677.336752755301,
          4710.131998697917,
          3723.534658578726,
          6504.266575404576,
          4259.844130295974,
          6912.524069649832,
          4351.248570033482,
          4229.158559945913,
          4145.700256347656,
          4073.7250225360576,
          5785.510427621694,
          4098.2916015625,
          3107.892830403646,
          5723.4682050432475,
          3554.3106219951924,
          5769.6480058942525,
          2848.768477376302,
          6980.557010904948,
          6017.211111215444,
          6051.9280344645185,
          6039.352900578426,
          5973.83212515024,
          4076.599499511719,
          4118.306648763021,
          3191.5999674479167,
          5979.595900315505,
          5705.751403808594,
          4094.252206655649,
          5244.188184465681,
          4143.445600237165,
          3985.127371651786,
          5892.3113199869795,
          3945.3843806340146,
          6009.538705679087,
          3487.3729435847354,
          4028.2716369628906,
          5958.168701171875,
          3406.4661677433896,
          4069.8345467703684,
          4103.216748918806,
          2812.376779409555,
          5461.11601969401,
          5795.362520658053,
          5741.420708289514,
          3653.7922081580527,
          2922.8946140834264,
          3065.065477643694,
          6024.902420043945,
          5902.022251674107,
          4146.309952799479,
          6032.589121500651,
          4062.153730119978,
          3615.5472646859976,
          5981.517272949219,
          3580.518123081752,
          4030.9192810058594,
          3965.909218924386,
          3966.7002563476562,
          3938.7576337541855,
          5729.582679161658,
          4089.4885609944663,
          6077.92519906851,
          3725.226416015625,
          4011.8243361253003,
          4022.900325520833,
          5945.195200602214,
          2924.267744954427,
          4849.416273850661,
          6235.961688701923,
          3541.3829885629507,
          3936.683972167969,
          4123.695805140904
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024,
          4024
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  },
  "Enumerate (N=10\u0026Pattern=*.txt)": {
    "commits": [
      {
        "sha": "18dc6f8437164a324053bd4515587148de786f23",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 13:40:29 2026 \u002B0100",
        "message": "ci: add benchmarks against System.IO.Abstractions (#1240)"
      },
      {
        "sha": "8a9738102a3ac97627b0db34710b0187f8cd8b87",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 13:54:18 2026 \u002B0100",
        "message": "docs: list migration, benchmarks and changelog last in the sidebar (#1246)"
      },
      {
        "sha": "d554fb35a1653fdaeeb5eef654043ebefde800c1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 16:39:25 2026 \u002B0100",
        "message": "perf: avoid boxing in AdjustTimes and per-miss allocations in NullContainer (#1244)"
      },
      {
        "sha": "08688d5f042ddbe7e0885b7c0e8d93d44fe0ad2f",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 18:30:09 2026 \u002B0100",
        "message": "perf: avoid copying the file content when flushing a mock file stream (#1242)"
      },
      {
        "sha": "d6001d7dae9e10e63509c7f2171f8656c9a6949c",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:41:09 2026 \u002B0100",
        "message": "perf: create the parent directory of an initialized file only when it is missing (#1250)"
      },
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "18dc6f84",
      "8a973810",
      "d554fb35",
      "08688d5f",
      "d6001d7d",
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          7730.804481506348,
          4498.408233055701,
          4332.064102172852,
          6348.926529475621,
          8761.940542093913,
          7151.390664236887,
          6081.5754961286275,
          6046.177844238281,
          6271.823554405799,
          4518.323451450893,
          7556.248164585659,
          6260.452425130208,
          5972.920994059245,
          3733.3077596028647,
          6318.696911621094,
          3678.067927433894,
          5902.424163818359,
          3915.55411202567,
          3808.3729945591517,
          4218.34368460519,
          4573.236598423549,
          6195.0357032189,
          4207.531780536358,
          3318.75051007952,
          5057.129856989934,
          4002.3312639508927,
          5291.998862130301,
          2906.778153483073,
          5259.458142961775,
          5101.707257952009,
          5427.043783334585,
          5623.934186662947,
          5193.496483435998,
          3456.7950388590493,
          3836.0806884765625,
          3179.715496826172,
          5690.2694620768225,
          5071.083988734654,
          3634.5821533203125,
          4883.8848063151045,
          4004.9031851632253,
          3852.4461364746094,
          4953.847566731771,
          3408.8240559895835,
          5012.041076660156,
          3128.969940185547,
          3850.0353044782364,
          5251.551348005022,
          3116.3428170340403,
          3769.480924479167,
          3570.6282399495444,
          2953.5863124302455,
          5671.913789876302,
          5489.294076772837,
          5456.288548396184,
          3260.669591267904,
          3094.725622558594,
          2916.4918823242188,
          5445.879749004657,
          4975.037668863933,
          4162.699951171875,
          5558.198726109096,
          4063.171173095703,
          3210.7288208007812,
          5182.086517333984,
          3326.5349477132163,
          3863.8281766451323,
          4001.360591343471,
          3713.8226130558896,
          3879.081298828125,
          5841.2870526994975,
          3516.4445292154946,
          5437.775841346154,
          3222.084690974309,
          3815.3815755208334,
          3889.2557416643417,
          5478.175579364483,
          3049.610824584961,
          4266.005164513221,
          5736.858971228967,
          3568.2354032076323,
          3552.099862905649,
          3876.0903930664062
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          5720,
          5720,
          5720,
          5720,
          5720,
          5752,
          5752,
          5376,
          5200,
          5200,
          5200,
          5096,
          5096,
          4952,
          4952,
          4656,
          4656,
          4656,
          4656,
          4656,
          4656,
          4512,
          4040,
          4040,
          4040,
          4040,
          4040,
          4040,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3968,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3960,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976,
          3976
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          8892.343344370523,
          4979.911379300631,
          4880.9429931640625,
          7203.838280359904,
          11557.201964823405,
          10265.361335167518,
          7507.2728271484375,
          7208.8968177208535,
          7168.888080303485,
          5186.792851374699,
          9973.449632917132,
          7192.773057204026,
          7370.486301967076,
          5802.101728166853,
          10179.656702677408,
          6662.042137732873,
          10297.772453894982,
          6670.365616861979,
          6494.2589765276225,
          6526.3597462972,
          6598.064644949777,
          9801.028240497295,
          6711.696313476563,
          4815.63177054269,
          9344.01366780599,
          5738.231039864676,
          9591.07717191256,
          4374.048213413784,
          9662.31982828776,
          9430.503521259014,
          9341.092520577567,
          9609.340118408203,
          9680.224524864783,
          6672.037061418806,
          6610.573976956881,
          4939.267217000325,
          9494.884020996094,
          9361.49607195173,
          6661.3665110270185,
          8660.424182128907,
          6610.378304617746,
          6643.880828857422,
          9467.268115703877,
          6576.290171305339,
          9472.947889055524,
          3845.232491629464,
          4582.795673076923,
          6671.833227539062,
          3849.4185921805247,
          4535.797644042968,
          4543.0625,
          3016.49562726702,
          5919.595062255859,
          6511.338660606971,
          6524.670147235577,
          3997.2198814978965,
          3051.3241664341517,
          3194.9081400553387,
          6696.033604548527,
          6632.039079938616,
          4585.984632219587,
          6812.375694861779,
          4503.649038461538,
          3981.974797566732,
          6713.098055013021,
          3886.532937186105,
          4481.718043736049,
          4459.553823617788,
          4746.013994489397,
          4405.246786934988,
          6497.06064077524,
          4461.216344197591,
          6775.47516305106,
          3726.6480428059895,
          4433.153268667368,
          4519.543342003455,
          6534.386028583233,
          3119.8448110727163,
          5304.782679966518,
          6491.306322370257,
          3928.728299967448,
          4415.139641394982,
          4561.9288991292315
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4344,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136,
          4136
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  },
  "Enumerate (N=1000\u0026Pattern=*)": {
    "commits": [
      {
        "sha": "18dc6f8437164a324053bd4515587148de786f23",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 13:40:29 2026 \u002B0100",
        "message": "ci: add benchmarks against System.IO.Abstractions (#1240)"
      },
      {
        "sha": "8a9738102a3ac97627b0db34710b0187f8cd8b87",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 13:54:18 2026 \u002B0100",
        "message": "docs: list migration, benchmarks and changelog last in the sidebar (#1246)"
      },
      {
        "sha": "d554fb35a1653fdaeeb5eef654043ebefde800c1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 16:39:25 2026 \u002B0100",
        "message": "perf: avoid boxing in AdjustTimes and per-miss allocations in NullContainer (#1244)"
      },
      {
        "sha": "08688d5f042ddbe7e0885b7c0e8d93d44fe0ad2f",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 18:30:09 2026 \u002B0100",
        "message": "perf: avoid copying the file content when flushing a mock file stream (#1242)"
      },
      {
        "sha": "d6001d7dae9e10e63509c7f2171f8656c9a6949c",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:41:09 2026 \u002B0100",
        "message": "perf: create the parent directory of an initialized file only when it is missing (#1250)"
      },
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "18dc6f84",
      "8a973810",
      "d554fb35",
      "08688d5f",
      "d6001d7d",
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          876866.1480887277,
          478755.91636439733,
          466292.928780692,
          705252.2022181919,
          969562.2145647322,
          680309.0935997596,
          678223.6828125,
          899941.2528645833,
          925776.1099609375,
          898133.9924479167,
          880612.9916015625,
          904833.0289963942,
          910590.4231770834,
          903652.2493990385,
          873246.5987079327,
          879934.4210379465,
          505538.66180889425,
          713929.7262834822,
          888916.5775240385,
          634275.990234375,
          562785.6125837053,
          676099.0417131697,
          866701.5188337053,
          877866.0052734375,
          496497.2950520833,
          873561.7243088942,
          475186.8641183036,
          855442.9185267857,
          636723.1707589285,
          482638.9559151786,
          621323.5130208334,
          739993.2259765625,
          820592.3667689732,
          873775.8362379808,
          675380.287109375,
          681784.9594350961,
          688760.9626116072,
          648351.966936384,
          662472.9308894231,
          665850.5221354166,
          648117.2989583333,
          804902.4705528846,
          621127.3927283654,
          641677.363141741,
          832831.4012276785,
          871597.5428185096,
          885345.8740885417,
          850511.0259765625,
          861405.9954427084,
          902719.8895833333,
          625118.8762770433,
          670894.5770833333,
          878884.794921875,
          455955.07882254466,
          485031.61202566966,
          857094.4959635417,
          590855.8243689904,
          538060.8014787947,
          841814.5570963542,
          668408.616015625,
          853177.7448381697,
          676577.9979166667,
          852286.949079241,
          667555.9581380208,
          668223.1201822917,
          618446.5921875,
          660155.5366586539,
          487421.6315104167,
          827091.7101004465,
          783236.9087890625,
          511001.9979166667,
          632529.595842634,
          625022.8856770833,
          843591.0534319197,
          830755.70859375,
          851510.828125,
          650520.6762319711,
          817097.1376302083,
          862187.5915364583,
          641114.6023763021,
          591822.6106305803,
          728305.4575892857,
          794495.0692608173
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          326949,
          326950,
          326950,
          326953,
          326958,
          326974,
          326970,
          326597,
          326421,
          326421,
          326420,
          316021,
          316021,
          315877,
          315877,
          315581,
          315581,
          315581,
          315581,
          315577,
          315577,
          309889,
          274697,
          274697,
          274697,
          274697,
          274697,
          274697,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269873,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269865,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881,
          269881
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          379627.4311686198,
          191123.2173508864,
          182151.01782226562,
          287028.46168870194,
          435919.858586238,
          284387.58111979166,
          260463.16781850962,
          362281.27223557694,
          401410.07061298075,
          391391.71695963544,
          335204.50646033656,
          408303.1580528846,
          422373.8875,
          404676.4755108173,
          400626.43915264425,
          399269.90985576925,
          191162.18763950892,
          291894.67893629806,
          428196.55572916666,
          187606.4418247768,
          164262.78483072916,
          229693.60911458332,
          327720.11944110575,
          320345.6317608173,
          153582.60638020834,
          314974.00615985575,
          159111.2880108173,
          249766.74038461538,
          196343.49972098213,
          167302.26438802082,
          187756.94308035713,
          217695.52413504463,
          247963.8032924107,
          323044.5936104911,
          231284.94186197917,
          228237.5439453125,
          235992.12434895834,
          197263.334375,
          228997.04567307694,
          227738.97688802084,
          191105.3540736607,
          244182.1357421875,
          194531.03878348213,
          195782.09849330358,
          323694.93610491074,
          322225.08984375,
          329373.97881610575,
          242328.02078683037,
          282348.96717247594,
          321489.13694411056,
          191960.02134486608,
          227538.7074497768,
          319870.0938895089,
          150179.7133091518,
          158623.83567708332,
          330495.1829427083,
          188133.24330357142,
          183259.8341471354,
          332382.7431640625,
          226323.6455078125,
          333672.24053485575,
          227071.54356971153,
          323429.63470052084,
          226216.53390066963,
          194507.4677734375,
          190430.47611177884,
          228276.89280348556,
          166888.71158854166,
          246007.51787860578,
          235645.29965444712,
          166947.06710379463,
          191085.3452845982,
          188170.52162388392,
          323093.2313701923,
          321919.4474609375,
          325631.14176432294,
          228811.9893329327,
          251685.4535435268,
          251075.94486177884,
          189836.63490513392,
          190704.33619791668,
          208537.5966796875,
          249307.28671875
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          72138,
          72136,
          72136,
          72138,
          72138,
          72114,
          72114,
          72114,
          72114,
          72113,
          72114,
          72114,
          72114,
          72114,
          72114,
          72114,
          72145,
          72105,
          72114,
          72114,
          72106,
          72112,
          72114,
          72112,
          72104,
          72114,
          72107,
          72111,
          72114,
          72141,
          72114,
          72114,
          72113,
          72111,
          72114,
          72111,
          72107,
          72114,
          72113,
          72114,
          72114,
          72110,
          72114,
          72114,
          72114,
          72113,
          72114,
          72112,
          72113,
          72114,
          72114,
          72113,
          72114,
          72104,
          72104,
          72114,
          72114,
          72112,
          72114,
          72114,
          72114,
          72113,
          72114,
          72107,
          72114,
          72111,
          72114,
          72111,
          72114,
          72110,
          72104,
          72114,
          72114,
          72113,
          72114,
          72114,
          72114,
          72114,
          72111,
          72114,
          72114,
          72114,
          72114
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  },
  "Enumerate (N=1000\u0026Pattern=*.txt)": {
    "commits": [
      {
        "sha": "18dc6f8437164a324053bd4515587148de786f23",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 13:40:29 2026 \u002B0100",
        "message": "ci: add benchmarks against System.IO.Abstractions (#1240)"
      },
      {
        "sha": "8a9738102a3ac97627b0db34710b0187f8cd8b87",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 13:54:18 2026 \u002B0100",
        "message": "docs: list migration, benchmarks and changelog last in the sidebar (#1246)"
      },
      {
        "sha": "d554fb35a1653fdaeeb5eef654043ebefde800c1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 16:39:25 2026 \u002B0100",
        "message": "perf: avoid boxing in AdjustTimes and per-miss allocations in NullContainer (#1244)"
      },
      {
        "sha": "08688d5f042ddbe7e0885b7c0e8d93d44fe0ad2f",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 18:30:09 2026 \u002B0100",
        "message": "perf: avoid copying the file content when flushing a mock file stream (#1242)"
      },
      {
        "sha": "d6001d7dae9e10e63509c7f2171f8656c9a6949c",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:41:09 2026 \u002B0100",
        "message": "perf: create the parent directory of an initialized file only when it is missing (#1250)"
      },
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "18dc6f84",
      "8a973810",
      "d554fb35",
      "08688d5f",
      "d6001d7d",
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          892115.8911830357,
          490873.63127790176,
          477046.9509684245,
          716742.6134765625,
          1004090.7448381697,
          693305.6254507211,
          687372.2986653646,
          914003.3134765625,
          937458.1565755209,
          906170.2257254465,
          907511.2972005209,
          924132.925641741,
          923515.6277901785,
          915637.7671274039,
          891006.0291666667,
          898288.3713942308,
          509394.8982979911,
          717082.735952524,
          888275.3220402644,
          645510.9989483173,
          566892.4735677083,
          673750.7804129465,
          823689.1897135417,
          856945.4383138021,
          480534.578515625,
          860897.6379743303,
          468249.959375,
          835283.3127604167,
          630375.7049479167,
          469805.4677734375,
          615066.4693080357,
          734124.2956194197,
          806569.6564127604,
          845003.3722098215,
          643433.6259765625,
          665148.6932091346,
          662747.951171875,
          637410.1479116586,
          647871.7955729166,
          651210.1762695312,
          639319.7424479167,
          793061.9578125,
          615641.2307477678,
          630587.2200055803,
          815578.8324819711,
          833377.767578125,
          847533.5871394231,
          838851.7251674107,
          848696.8776506697,
          884351.4364583333,
          617120.6946149553,
          655751.2020833333,
          849311.9527064732,
          428540.97467447916,
          471757.84695870534,
          822189.1272321428,
          569792.7289341518,
          502943.22795758926,
          820113.7702287947,
          651199.1063058035,
          808057.369140625,
          638564.6586538461,
          815120.5323893229,
          649460.5186197917,
          660596.2940104167,
          607914.7326822917,
          636666.4713541666,
          486004.203125,
          808304.2482096354,
          762812.3178335336,
          496041.09983473556,
          623917.0783854167,
          612887.2789963942,
          821580.1979631697,
          808003.7351888021,
          839486.8804408482,
          635193.7216145833,
          799259.2325846354,
          847574.08046875,
          627121.834123884,
          611610.1139973958,
          714428.0189732143,
          784666.9725260417
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          291349,
          291349,
          291350,
          291352,
          291356,
          291382,
          291380,
          291007,
          290831,
          290831,
          290829,
          280431,
          280431,
          280287,
          280287,
          279991,
          279981,
          279989,
          279991,
          279987,
          279987,
          274298,
          223139,
          223139,
          223138,
          223139,
          223139,
          223139,
          218315,
          218315,
          218315,
          218314,
          218311,
          218314,
          218315,
          218312,
          218314,
          218315,
          218308,
          218312,
          218315,
          218315,
          218315,
          218315,
          218315,
          218315,
          218315,
          218304,
          218307,
          218307,
          218307,
          218307,
          218307,
          218306,
          218307,
          218306,
          218307,
          218297,
          218307,
          218307,
          218306,
          218307,
          218307,
          218307,
          218307,
          218323,
          218323,
          218313,
          218321,
          218322,
          218313,
          218323,
          218323,
          218323,
          218323,
          218323,
          218323,
          218321,
          218318,
          218323,
          218323,
          218321,
          218321
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          664904.094140625,
          369230.4501604353,
          358178.89114815847,
          523241.9098307292,
          861299.5257161459,
          526275.2681790865,
          474186.4696514423,
          673524.3858173077,
          727191.0085100447,
          723485.5883413461,
          652806.7996651785,
          746918.4945591518,
          758382.1411830357,
          756968.15859375,
          757461.1646205357,
          732352.3901041667,
          364025.6571514423,
          530192.6920572916,
          738012.4827473959,
          388603.2978515625,
          355272.90973772324,
          469222.357421875,
          679933.9761117789,
          659880.1121651785,
          313851.26682692306,
          662423.3586774553,
          335167.4662109375,
          532278.2465444711,
          388080.55018028844,
          334470.0242745536,
          393441.44283854164,
          456603.2078683036,
          513029.86983816966,
          660147.5825892857,
          483947.96663411456,
          469367.00179036456,
          489947.094921875,
          399427.09344951925,
          470629.87086838944,
          473133.5089285714,
          394350.0606863839,
          500631.94308035716,
          382122.7225060096,
          391655.3404947917,
          677421.4466646635,
          389697.3297526042,
          385920.63641826925,
          286938.0098407452,
          327031.67399088544,
          392506.2005208333,
          224014.779296875,
          269166.40750558034,
          385430.3468191964,
          175958.27096354167,
          186794.62176983172,
          429055.1446814904,
          225590.45677083332,
          207704.823046875,
          410937.27392578125,
          270292.82101004466,
          403754.2020089286,
          271121.33161272324,
          393802.6665414664,
          274161.54743303574,
          228313.34915865384,
          224846.79702524038,
          270009.2089092548,
          186968.9181315104,
          295109.7360026042,
          275034.99386160716,
          191352.37179129463,
          224435.5892857143,
          216412.43885216347,
          392572.115234375,
          404543.32200520835,
          393588.11872209824,
          267923.7104867789,
          301976.3380408654,
          299688.980078125,
          223150.2490234375,
          215940.0171595982,
          246053.52057291666,
          284725.2674278846
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          68501,
          68498,
          68498,
          68501,
          68501,
          68474,
          68474,
          68474,
          68473,
          68474,
          68473,
          68474,
          68474,
          68474,
          68474,
          68474,
          68496,
          68464,
          68474,
          68474,
          68467,
          68474,
          68474,
          68474,
          68467,
          68474,
          68464,
          68473,
          68474,
          68506,
          68474,
          68471,
          68473,
          68473,
          68473,
          68469,
          68470,
          68474,
          68474,
          68473,
          68474,
          68472,
          68474,
          68474,
          68473,
          68266,
          68266,
          68262,
          68266,
          68266,
          68266,
          68266,
          68265,
          68256,
          68266,
          68266,
          68266,
          68265,
          68265,
          68265,
          68266,
          68265,
          68266,
          68266,
          68266,
          68266,
          68266,
          68259,
          68262,
          68263,
          68263,
          68266,
          68266,
          68266,
          68266,
          68266,
          68266,
          68264,
          68261,
          68266,
          68266,
          68264,
          68264
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  },
  "CreateMock": {
    "commits": [
      {
        "sha": "18dc6f8437164a324053bd4515587148de786f23",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 13:40:29 2026 \u002B0100",
        "message": "ci: add benchmarks against System.IO.Abstractions (#1240)"
      },
      {
        "sha": "8a9738102a3ac97627b0db34710b0187f8cd8b87",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 13:54:18 2026 \u002B0100",
        "message": "docs: list migration, benchmarks and changelog last in the sidebar (#1246)"
      },
      {
        "sha": "d554fb35a1653fdaeeb5eef654043ebefde800c1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 16:39:25 2026 \u002B0100",
        "message": "perf: avoid boxing in AdjustTimes and per-miss allocations in NullContainer (#1244)"
      },
      {
        "sha": "08688d5f042ddbe7e0885b7c0e8d93d44fe0ad2f",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 18:30:09 2026 \u002B0100",
        "message": "perf: avoid copying the file content when flushing a mock file stream (#1242)"
      },
      {
        "sha": "d6001d7dae9e10e63509c7f2171f8656c9a6949c",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:41:09 2026 \u002B0100",
        "message": "perf: create the parent directory of an initialized file only when it is missing (#1250)"
      },
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "18dc6f84",
      "8a973810",
      "d554fb35",
      "08688d5f",
      "d6001d7d",
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          3873.015458170573,
          4330.15598042806,
          4356.95914662679,
          4835.509000338041,
          5329.926654052734,
          4244.0099889119465,
          2984.3352040608725,
          2733.3376562935964,
          2856.0228167215982,
          4767.010438537598,
          4396.538684300014,
          3385.5241322835286,
          2009.4695381164552,
          3700.397867475237,
          5189.448301587786,
          4876.151696886335,
          3171.143601826259,
          1233.0625038146973,
          1606.9934069315593,
          1488.1727155049641,
          1513.2558199564617,
          840.0977745056152,
          1497.660494486491,
          1166.6768140157064,
          1442.6878023783365,
          1413.983209101359,
          1989.6943702697754,
          699.3484979629517,
          953.5737229755947,
          1066.801456451416,
          727.2563858032227,
          1454.132357788086,
          2102.0541422526044,
          1505.9604268391927,
          1970.0361281803675,
          1135.4261365618024,
          909.922754423959,
          1263.057280222575,
          1023.6745862960815,
          1440.2893867492676,
          1539.5421387808663,
          1016.1963027318319,
          1197.2682477315268,
          1530.2343214670816,
          1157.6267987569174,
          1027.275257873535,
          1215.732565198626,
          1101.0893346150717,
          1471.1706145150322,
          1298.7765556335448,
          855.6126091820853,
          710.3180005000188,
          789.7010521207537,
          1495.3312798817954,
          1206.1537738213171,
          1080.2929014478411,
          898.6668453216553,
          997.0970067342122,
          1307.8186024983725,
          1309.6734296162924,
          1275.1335739135743,
          1065.9334608224722,
          1026.5180165217473,
          1498.701296488444,
          1274.2838307698569,
          1068.1743861607142,
          1128.8575822194418,
          1490.374273300171,
          1638.8470567556528,
          2142.245256169637,
          2257.8506551889272,
          924.5832061131795,
          1420.09125734965,
          1324.9219771703085,
          762.5174198150635,
          937.7497750600179,
          1323.0399720509847,
          852.2072662989299,
          1407.2920431409564,
          994.3151546478272,
          1482.6503524780273,
          1009.033069674174,
          1354.012710571289
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          16344,
          16344,
          16344,
          16344,
          16344,
          16344,
          16344,
          7584,
          7184,
          7184,
          7184,
          7184,
          7184,
          7312,
          7312,
          6800,
          6800,
          6144,
          6144,
          6144,
          6144,
          6088,
          6088,
          6088,
          6088,
          6088,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336,
          5336
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          4368.570028577532,
          3817.576567077637,
          3943.783376057943,
          5171.465235900879,
          5079.625560215542,
          3957.778362819127,
          2780.3713919321694,
          3701.8034249623615,
          4100.714330546061,
          3609.845932006836,
          5575.043641226633,
          5291.219116755894,
          2770.4625186920166,
          3581.409721883138,
          4697.295085362026,
          4690.8671226501465,
          5032.942026265462,
          3944.5932174682616,
          5804.513086591448,
          5057.932474772136,
          5323.679370625814,
          3060.9971256256104,
          5300.32666179112,
          3954.768149784633,
          5441.258261460524,
          5311.877397664388,
          4124.148174830845,
          2686.576725769043,
          3558.2972804478236,
          3756.1786201477053,
          2923.9123009272985,
          5134.103132629394,
          5143.260781606038,
          4758.292295309214,
          4859.1453241984045,
          3849.155289967855,
          3306.81734085083,
          4260.138439941406,
          3902.1892355600994,
          3593.081111090524,
          5317.080000741141,
          3481.8449796040854,
          3694.1267541249595,
          4816.907373868502,
          3929.577926635742,
          3423.1153648376467,
          3647.6347819010416,
          3858.8893552507675,
          3741.2407968961274,
          5091.240497843424,
          3082.9309251149493,
          2815.88515625,
          3048.280794290396,
          3727.8279459817068,
          3736.8985237121583,
          3488.7732150738057,
          3244.0171373807466,
          3602.468344468337,
          5006.052055903843,
          5049.283202616373,
          5125.519362313406,
          3652.047725423177,
          3623.200796000163,
          3734.03133392334,
          4577.994430796305,
          3836.82390158517,
          3996.5444788251602,
          3551.924402364095,
          5903.580007112943,
          5085.150400015024,
          5639.816964830671,
          3590.8385228474936,
          4651.859725952148,
          5165.233624267578,
          2761.701703898112,
          3252.7528263972354,
          3693.88099416097,
          3160.34116897583,
          4654.437550471379,
          3684.2589346078726,
          5251.473184313093,
          3705.152744565691,
          5310.5750864664715
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8344,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280,
          8280
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  },
  "Chunks": {
    "commits": [
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          49987.863525390625,
          54723.47385817308,
          65521.205826822916,
          38859.10345052083,
          48243.63002232143,
          45776.04291992188,
          26005.41336495536,
          47636.60874720982,
          52304.856608072914,
          36800.685546875,
          35721.57610212053,
          50904.27627328726,
          36596.77765764509,
          29993.291080729166,
          32967.83802083333,
          49144.73102213542,
          46352.31201171875,
          44262.86880258413,
          33816.83760579427,
          55406.753580729164,
          45225.253743489586,
          48800.05465494792,
          24410.448880709133,
          47920.37145182292,
          40480.515869140625,
          43757.76087239583,
          52846.03486328125,
          46457.30092075893,
          45834.769810267855,
          35574.38828125,
          45647.832068810094,
          62648.01618303572,
          43016.635704627406,
          38767.093001302084,
          36239.94711538462,
          34873.15902944712,
          36170.48067220052,
          40950.92591145833,
          55351.30130208333,
          35093.079627403844,
          53353.84416852678,
          34213.86361929087,
          42055.75390625,
          29580.797721354167,
          34106.82711356027,
          38588.21292550223,
          43180.277531550484,
          48167.790226862984,
          47896.41556803385,
          29602.154459635418,
          49593.022705078125,
          39669.24162946428,
          43350.66936383928,
          62496.504720052086,
          29431.599576822915,
          40109.6102469308,
          39139.827962239586,
          40742.930013020836,
          24917.368570963543,
          37330.98646763393,
          34241.275146484375,
          37198.129638671875,
          31781.00966796875,
          49829.449397786455,
          43211.010044642855,
          44749.23995267428,
          39618.91126302083,
          33111.9258858817,
          27157.07160295759,
          46162.49222005208,
          50311.52068219866,
          45479.29739583333,
          30347.988807091348,
          37801.22075946514,
          36088.917252604166,
          34759.24136117788,
          33995.857346754805,
          55928.621826171875
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          214988,
          214991,
          214236,
          207727,
          207727,
          207724,
          207519,
          207519,
          207102,
          207100,
          206510,
          206508,
          206510,
          206510,
          206507,
          206507,
          206395,
          206395,
          206395,
          206395,
          206395,
          206395,
          206395,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206347,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363,
          206363
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          64492.20703125,
          95724.866015625,
          97265.32649739583,
          62156.70676832933,
          117805.47160993304,
          75686.53867885044,
          47839.283970424105,
          123203.29949079241,
          111823.19934895834,
          109023.28606305804,
          71307.83897181919,
          95130.29674479166,
          71991.53932542067,
          49877.96009114583,
          54008.2578125,
          80207.25406901042,
          121667.60579427083,
          89255.35017903645,
          71142.72021484375,
          98389.69737025669,
          114887.35180664062,
          82287.25022786458,
          50715.55377604167,
          92705.8574594351,
          85313.96794782366,
          86300.55217633929,
          80565.939453125,
          90651.83231608073,
          93731.65380859375,
          63387.279541015625,
          93050.57732282366,
          124117.84807942709,
          129926.10260881696,
          54052.19729817708,
          75782.57981520433,
          72863.76220703125,
          73073.29751352164,
          75465.00260416667,
          81762.0578125,
          73359.19611467634,
          98426.18513997395,
          98064.21435546875,
          82696.0349469866,
          50536.41214192708,
          51393.910853794645,
          76994.412109375,
          90399.5810922476,
          91539.30325520833,
          91198.91245814732,
          55954.11073521205,
          90046.053515625,
          81485.64674479167,
          83388.02204777644,
          107421.28934733073,
          47583.501627604164,
          74295.07836914062,
          71402.94876534598,
          72512.42457682292,
          45131.61680385045,
          53451.3849609375,
          70341.29938151041,
          59869.26946614583,
          52305.03229166667,
          78803.57840401786,
          89662.81370192308,
          80883.18142903646,
          76138.10397135417,
          70963.62802734374,
          55013.58541666667,
          74112.95084635417,
          89182.27214704241,
          86460.39338030134,
          50576.59287109375,
          71389.90032087054,
          72241.03948102679,
          71472.89493815105,
          71126.4587751116,
          97553.22023111979
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          334515,
          334515,
          334515,
          334515,
          334515,
          334515,
          334514,
          334515,
          334515,
          334515,
          334515,
          334515,
          334515,
          334513,
          334515,
          334515,
          334515,
          334515,
          334514,
          334515,
          334515,
          334515,
          334514,
          334515,
          334514,
          334515,
          334515,
          334515,
          334515,
          334515,
          334515,
          334514,
          334513,
          334515,
          334514,
          334513,
          334515,
          334515,
          334515,
          334515,
          332915,
          332915,
          332915,
          332914,
          332915,
          332915,
          332915,
          332915,
          332915,
          332914,
          332915,
          332915,
          332915,
          332915,
          332915,
          332915,
          332915,
          332913,
          332913,
          332913,
          332915,
          332915,
          332913,
          332915,
          332915,
          332913,
          332915,
          332915,
          332914,
          332915,
          332915,
          332915,
          332913,
          332914,
          332915,
          332915,
          332915,
          332915
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  },
  "Inspect": {
    "commits": [
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          2239.0643524169923,
          3410.1318222045898,
          4181.82209777832,
          2297.1222381591797,
          2472.8761352539063,
          1778.0447194417318,
          2924.6928067888534,
          2869.5454762776694,
          2425.479183959961,
          3679.6792327880858,
          3396.2389842442103,
          2059.662282307943,
          2577.579823811849,
          2385.9879216512045,
          2251.4211523873464,
          2793.067389351981,
          1864.189117940267,
          2065.744534301758,
          2328.238880411784,
          2440.356969393217,
          1259.7991808377778,
          1149.2732489449638,
          1266.1950416564941,
          1462.3367396036783,
          1283.6804758707683,
          1275.832022530692,
          1299.849447983962,
          1950.9876305716377,
          1495.651324971517,
          1504.0183486938477,
          1699.3801765441895,
          1873.095074244908,
          933.2261899312338,
          1423.3900451660156,
          1139.779501108023,
          1281.270271888146,
          1233.3316169151892,
          1667.0427633432241,
          2136.3443732628457,
          975.1574312845866,
          1273.8896822248187,
          1129.5639587402343,
          2413.873398917062,
          1293.449117388044,
          1329.7562319437664,
          938.6248888288226,
          1040.3575655619304,
          2015.4412256876628,
          1238.255522410075,
          1820.3082209995814,
          1265.1053085327148,
          1070.9632404033955,
          1359.5388651529947,
          1346.4230237688337,
          1039.8941802978516,
          2025.3513676961263,
          1039.5716311136882,
          1122.709480872521,
          1311.9906899588448,
          1881.1465759277344,
          1183.0684180626502,
          1394.901048787435,
          973.5482248942058,
          1889.6385258265905,
          1777.281635538737,
          944.0150909423828,
          1284.4899433680944,
          1300.7053189958845,
          1283.145514855018,
          1852.491647338867,
          1678.6234087262835,
          1008.2619761149089,
          1833.6022120157877,
          1410.9624323527019,
          1114.2237771841196,
          1289.5303746541342,
          1370.6978790283204,
          956.3949061802456
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          2856,
          2856,
          2856,
          1800,
          1800,
          1800,
          1800,
          1800,
          1800,
          1800,
          1800,
          1800,
          1800,
          1800,
          1800,
          1800,
          1720,
          1720,
          1648,
          1648,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552,
          1552
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          980.2374857584635,
          1485.1717661539712,
          1790.705002339681,
          1491.504030080942,
          1328.1156992594401,
          995.8516041682317,
          1965.2507792881556,
          1928.5013682047527,
          1307.732236735026,
          1885.4306041172572,
          1800.3996058872767,
          1437.0707041422527,
          1387.7786451067243,
          1371.6072474888392,
          1356.097392155574,
          1997.070111955915,
          1506.275827026367,
          1425.3048945835658,
          1488.0313885028545,
          1919.1144175211589,
          1434.682856968471,
          1118.1563354492187,
          1350.145952664889,
          1364.8760452270508,
          1380.119483947754,
          1418.747083223783,
          1412.6779556274414,
          1792.7640715378982,
          1529.3309778849284,
          1487.1026910635142,
          1899.2988962809245,
          1912.638178898738,
          1483.1951686314173,
          1478.180170694987,
          1768.5414087931315,
          1323.7842461722237,
          1276.7910232543945,
          1779.053970336914,
          2010.9035263061523,
          1055.1831319173177,
          1949.1352175199067,
          1873.3343571254186,
          1945.9780949183873,
          1404.2771559495193,
          1402.7873357137044,
          1493.4314127604166,
          1082.6739857991536,
          1816.0638046264648,
          1325.3885258265905,
          1857.3873373178335,
          1390.5872312273298,
          1091.067886352539,
          1467.7901273454938,
          1973.7186737060547,
          1513.5820934589092,
          1913.2555095966045,
          1051.9726821899415,
          1696.8981689453126,
          1372.3328211857722,
          1929.3913362943208,
          1154.9227259709285,
          1416.6721719595103,
          1397.76745060512,
          1818.815633646647,
          1915.945785522461,
          1467.8224095662436,
          1435.3264966692243,
          1328.4906056722004,
          1360.0582163492838,
          1804.6964378356934,
          1733.6827023824055,
          1423.9055953979491,
          1835.6948896135602,
          1930.5827351888022,
          1741.412368774414,
          1973.5136586507163,
          2011.9181500948393,
          1493.0156880696616
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616,
          2616
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  },
  "RoundTrip (Size=1024)": {
    "commits": [
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          15043.368896484375,
          9453.661165364583,
          7858.5506591796875,
          12138.660758463542,
          9477.219140625,
          10071.533317057292,
          9147.936873372395,
          10514.22021484375,
          9593.791878255208,
          8120.008024088542,
          8692.974772135416,
          7635.512141927084,
          10023.253759765625,
          5694.222998046875,
          7328.8393961588545,
          7883.174853515625,
          7443.914290364583,
          9364.806982421875,
          9612.169368489584,
          10892.806111653646,
          6299.555794270834,
          8595.726318359375,
          6053.193570963542,
          8712.13662109375,
          2144.9666341145835,
          6648.033121744792,
          3132.224295479911,
          8843.37607421875,
          11439.319205729167,
          8953.845441545758,
          9511.04261997768,
          6339.033056640625,
          7041.638899739583,
          6264.261831430288,
          9976.319791666667,
          7724.662632533482,
          10812.559326171875,
          9214.462931315104,
          7638.30166391226,
          3640.2437825520833,
          9236.768766276042,
          6833.566064453125,
          8617.836321149554,
          8645.37861328125,
          5328.976253255209,
          7347.194222005209,
          7628.156787109375,
          11511.718418666294,
          4398.134342447916,
          6216.826236979166,
          5032.448111979166,
          8724.271809895834,
          13348.068880208333,
          9056.551339285714,
          10365.773356119791,
          8214.62529296875,
          9004.7873046875,
          11918.086995442709,
          8161.876936848958,
          6153.591910807291,
          8179.999576822916,
          6002.469051106771,
          10166.690447126117,
          9177.071858723959,
          10699.654630533854,
          5233.6556396484375,
          9115.04560546875,
          7368.858178710938,
          6650.700358072917,
          8233.079817708332,
          6649.229931640625,
          5709.518131510416,
          7205.431396484375,
          9493.36131998698,
          5091.845076497396,
          6819.765730794271,
          7502.983049665178,
          6805.494189453125
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          13393,
          13393,
          12657,
          12546,
          12305,
          12289,
          12289,
          12289,
          12001,
          6465,
          5873,
          5873,
          5873,
          5873,
          5873,
          4825,
          4529,
          4529,
          4529,
          4409,
          4409,
          4409,
          4409,
          4361,
          4361,
          4361,
          4361,
          4361,
          4361,
          4361,
          4361,
          4314,
          4361,
          4313,
          4361,
          4313,
          4362,
          4649,
          4361,
          4649,
          4361,
          4649,
          4361,
          4361,
          4362,
          4361,
          4361,
          4649,
          4649,
          4649,
          4649,
          4313,
          4361,
          4649,
          4361,
          4649,
          4649,
          4361,
          4361,
          4361,
          4361,
          4361,
          4649,
          4313,
          4361,
          4313,
          4313,
          4361,
          4361,
          4361,
          4649,
          4361,
          4313,
          4649,
          4649,
          4361,
          4361,
          4649
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          6427.530338541666,
          8184.676114908854,
          9751.715250651041,
          8529.359340122768,
          8566.941845703124,
          6185.245833333333,
          8749.516780598959,
          4364.158063616072,
          8599.216552734375,
          8854.608154296875,
          9169.908186848957,
          11518.332779947918,
          6653.677095853365,
          11000.516292317709,
          4334.378275553386,
          8335.454996744791,
          7695.156070963541,
          6464.861226399739,
          5755.9603271484375,
          8399.095735677083,
          8707.46630859375,
          8203.873486328124,
          9528.0861328125,
          7925.982470703125,
          10396.669873046874,
          6103.688659667969,
          9152.203515625,
          8882.281575520834,
          9397.409877232143,
          6970.53359375,
          7562.58447265625,
          9473.549874441964,
          7742.132893880208,
          12444.276106770832,
          8440.819655198316,
          8400.35801595052,
          10005.72353515625,
          10356.327555338541,
          9980.755387369793,
          7268.373807466947,
          10796.217947823661,
          9260.416446940104,
          6550.753068033854,
          9878.951236979166,
          7172.5552978515625,
          9277.037386067708,
          9853.027571614582,
          8000.862269810268,
          7832.701676432292,
          8983.331461588541,
          9005.658536783854,
          10685.820670572917,
          8270.638899739582,
          7880.33994140625,
          12055.922770182291,
          6769.733203125,
          7359.212109375,
          9986.502598353794,
          7928.607808430989,
          6294.004036458334,
          8167.0666910807295,
          6157.167131696428,
          6910.074988731971,
          8591.184448242188,
          8647.856013997396,
          5856.4251708984375,
          8441.400748697917,
          7585.639347330729,
          10895.469775390626,
          8256.403938802083,
          8412.245936802456,
          7311.963370768229,
          6082.815266927083,
          6097.422034630408,
          4537.706461588542,
          8839.856427873883,
          7651.396763392857,
          9664.303170340401
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          17302,
          16937,
          16937,
          17003,
          16937,
          16936,
          16937,
          16936,
          16936,
          16937,
          16937,
          16937,
          17465,
          17257,
          17513,
          16937,
          16937,
          16937,
          17465,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937,
          17465,
          16937,
          16937,
          16937,
          16936,
          16937,
          16937,
          16937,
          16936,
          16937,
          16936,
          16937,
          16937,
          16937,
          16936,
          16936,
          16936,
          16937,
          16985,
          16936,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937,
          17465,
          16937,
          16936,
          16937,
          16936,
          16937,
          16937,
          16936,
          16937,
          16937,
          16936,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937,
          16937
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  },
  "RoundTrip (Size=65536)": {
    "commits": [
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          164375.10815429688,
          159150.7074544271,
          165329.7353690011,
          133589.38147786458,
          173742.4031982422,
          102638.64903041294,
          124649.66706194196,
          109477.10708821614,
          107444.09563337054,
          106581.78267996652,
          98897.78004807692,
          125755.60393880209,
          101196.07709209736,
          78873.31378580729,
          77816.65520368304,
          96843.56740025112,
          96389.49268391928,
          116681.0487467448,
          94733.07599283854,
          114198.22814941406,
          73310.93243815104,
          116784.64875139509,
          92122.83274739583,
          91295.12018694196,
          74230.29933268229,
          78533.58209228516,
          76568.18810221353,
          112671.04867117746,
          114317.25035807291,
          93957.63696289062,
          96165.99589029948,
          113052.94458007812,
          94489.62981770834,
          115284.39700520833,
          92879.87528483073,
          124562.60321044922,
          113045.38815104167,
          93370.77543945312,
          120513.12757161459,
          71936.85491473858,
          114342.28856482872,
          100668.44534505208,
          92459.3647984096,
          114446.45981852214,
          72197.08571777344,
          91906.85869140625,
          96363.93165690104,
          119739.460546875,
          79235.97108677456,
          77092.38025716147,
          71579.77859933036,
          114182.58445521763,
          105397.7748500279,
          92195.89658900669,
          118763.66492513022,
          92639.89025878906,
          94774.414289202,
          113121.27568359375,
          78089.22045898438,
          91469.53428141277,
          91967.60607910156,
          71727.94427083334,
          93450.38718261718,
          114119.8896484375,
          96356.84217122397,
          72045.76612955729,
          113832.44857584636,
          78573.3478922526,
          114405.16845703125,
          113486.94982096353,
          92169.6494140625,
          71422.90825946514,
          113957.26381138393,
          93995.69272460937,
          72065.63637695313,
          112584.93157087054,
          120675.51839192708,
          77745.74820963542
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          414774,
          414775,
          414023,
          413670,
          413671,
          413671,
          413671,
          413670,
          413254,
          264590,
          263998,
          263999,
          263998,
          263997,
          263988,
          198429,
          198197,
          198197,
          198197,
          198077,
          198077,
          198077,
          198077,
          198029,
          198029,
          198028,
          198028,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198028,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198028,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029,
          198029
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          63162.10939127604,
          74778.34749348958,
          71567.82048688616,
          47287.19982096354,
          71641.94657389323,
          56105.03897530692,
          60141.30938313802,
          39658.13432617187,
          39566.421638997395,
          67079.22284807477,
          57130.38336588542,
          73695.96166992188,
          61413.79165039062,
          56434.30522460937,
          40227.2967703683,
          60677.243383789064,
          58008.13960148738,
          71393.23671875,
          56436.42396647135,
          75062.06154087612,
          64836.68076171875,
          79618.73487955729,
          61352.91368001302,
          60192.68673502604,
          56931.35044508714,
          45558.29026576451,
          44703.96157226562,
          75062.35106482872,
          77647.2912109375,
          65231.61873372396,
          66918.50791015624,
          75191.62112630208,
          62943.60509440104,
          77347.81139322916,
          78130.58902994792,
          80552.71176757812,
          75661.53846028647,
          76951.4899576823,
          80561.07385253906,
          56397.920109675484,
          78453.01196289062,
          76248.16110026042,
          60939.57268880208,
          76128.93756510416,
          56902.56883138021,
          60544.847115652905,
          68122.9150390625,
          77102.36750139509,
          48018.080875651045,
          42898.06735026042,
          57212.02053598257,
          76856.03902994792,
          86970.02249348958,
          61082.67890276228,
          84317.14664713542,
          63463.81048177083,
          79496.77995954241,
          75468.69152018228,
          44072.41466471354,
          59575.42032877604,
          67130.58579101562,
          56913.546311598555,
          60063.65616861979,
          75955.0839029948,
          81293.85154622396,
          56322.76416015625,
          76740.52323091947,
          67631.28186035156,
          77289.98580729167,
          75162.65658804086,
          60356.37911783854,
          56048.455078125,
          76578.44581705729,
          78858.73017578125,
          56426.662841796875,
          74862.22763671874,
          75884.74468524639,
          45523.710261418266
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          418292,
          418292,
          418292,
          418291,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418291,
          418291,
          418291,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418291,
          418291,
          418291,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418291,
          418291,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418292,
          418291,
          418292,
          418292,
          418291
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  },
  "Initialize (N=10)": {
    "commits": [
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          43691.93149977464,
          34759.920710637016,
          36842.825721153844,
          51558.802760532926,
          38431.94948323568,
          37550.32959798177,
          34330.7521080604,
          49819.89513346354,
          49662.60712541853,
          24455.56306893485,
          34317.15242513021,
          34671.40150334285,
          42882.76402994792,
          33471.64412144252,
          25740.822581699915,
          36632.2361731896,
          32955.64161464146,
          35587.812526157926,
          19494.515454973494,
          18053.528505765476,
          28242.637958233172,
          18139.050935872398,
          17999.862866210937,
          23954.27492675781,
          32468.179081508093,
          17469.999582926434,
          33989.495928083146,
          32746.763334147134,
          25732.407422746932,
          30634.623112269812,
          33197.04087611607,
          21180.50625828334,
          19667.679857694187,
          23616.68231670673,
          23425.76810099284,
          36190.150931222095,
          28575.67436335637,
          32156.510291466348,
          31403.538116455078,
          19083.33094569615,
          33760.047498430526,
          17664.659460885185,
          33560.622161865234,
          23393.642323811848,
          32831.72123500279,
          33066.259868915266,
          17138.404168265206,
          32704.61719970703,
          24115.194451904295,
          23843.57628455529,
          19547.07997639974,
          32277.197680664063,
          20652.307474772137,
          19394.23160603841,
          23148.669173177084,
          41076.17473958333,
          20974.886657714844,
          27886.185056413924,
          22669.393253871374,
          19055.383943684898,
          25263.174181111655,
          28274.41948038737,
          34026.81701660156,
          31801.33740234375,
          33036.04604492187,
          27438.18858924279,
          23768.770212026742,
          26728.33064856896,
          33366.76841227213,
          18660.729529747598,
          23772.495646158855,
          27960.217256818498,
          18303.549578857423,
          27766.30778808594,
          23700.591424560545,
          20371.534025065102,
          23740.810498046874,
          17788.591670735677
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          66753,
          66753,
          57993,
          56393,
          56393,
          56393,
          52753,
          52753,
          52881,
          52881,
          52369,
          52369,
          51713,
          51713,
          51712,
          51232,
          45072,
          45072,
          45072,
          44192,
          44192,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43442,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43440,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536,
          43536
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          22490.56621500651,
          17371.19305419922,
          21312.654110717773,
          31860.229850260417,
          22550.016768391928,
          22401.01004246303,
          21133.098497663224,
          31028.694204477164,
          31826.098310198104,
          17561.10549316406,
          22009.90234273275,
          21973.543763224283,
          28048.346868896486,
          21479.945914713542,
          27614.65373433431,
          31063.998077392578,
          30889.9495980399,
          33800.77888590495,
          18284.338813194863,
          17240.70937347412,
          34886.195024762834,
          17605.56149902344,
          17164.718880208333,
          23552.970897129602,
          31922.922137920672,
          16232.605564371745,
          32223.976384480793,
          31564.589891706193,
          23825.41880900065,
          30589.995994059245,
          30523.855224609375,
          26360.750113932292,
          25075.968275960287,
          21905.891872151693,
          22408.117583211264,
          31188.992578125,
          26946.220993041992,
          31654.823281424386,
          31117.314566476005,
          17911.017028808594,
          32683.44807786208,
          17133.24970703125,
          33763.47133585612,
          21787.555395507814,
          32186.826378455527,
          31126.14396885463,
          16022.354561941964,
          30694.634501139324,
          22835.746674601236,
          22092.94051688058,
          19000.60271344866,
          33042.672825404574,
          25810.579842122395,
          19145.458035786945,
          21968.017959594727,
          33417.360404459636,
          26007.270152500696,
          34927.11771937779,
          21771.240546090263,
          23994.93279012044,
          31271.90871320452,
          26319.723334757487,
          30565.764428710936,
          31598.201071602958,
          33082.58029581706,
          33194.247275216236,
          23229.860001784105,
          33818.09635271345,
          31731.723005022322,
          18186.953589303153,
          23024.656447347006,
          34837.172367350264,
          23928.873272235578,
          34413.15379987444,
          22221.26708330427,
          25753.360225423177,
          30214.300539143882,
          17110.889683314734
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49760,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49697,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696,
          49696
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  },
  "Initialize (N=100)": {
    "commits": [
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          359237.49137369794,
          285589.3126046317,
          305044.9337239583,
          419537.89393833705,
          314701.4044015067,
          317452.46822916664,
          284086.2998395647,
          396864.94203404017,
          394537.67561848956,
          215335.28701171876,
          280603.2873372396,
          286750.1679338728,
          346740.9656808036,
          283493.7646158854,
          212072.20567908653,
          301030.9025390625,
          262278.9300292969,
          281582.0123046875,
          161062.60510253906,
          148500.36748395648,
          226282.6029750279,
          152090.44861653645,
          150873.67228190103,
          199429.86206054688,
          260735.90747070312,
          137297.75428989955,
          270955.979280599,
          266674.84748186386,
          207682.18081054688,
          247312.56162109374,
          252413.83297293526,
          169100.94982910156,
          164993.5578125,
          189211.88255092077,
          187731.49993024554,
          289635.2565220424,
          231160.0073805589,
          255308.5707356771,
          250692.22897135417,
          153377.4246907552,
          263265.8098144531,
          152231.80754394532,
          265124.4881998698,
          189491.72106119792,
          256696.62014973958,
          264485.56747671275,
          140685.19859212238,
          263232.48786272324,
          197780.93481445312,
          187462.27100423176,
          161616.3592122396,
          256568.24000651043,
          167820.2138671875,
          157828.20567103795,
          192492.14840494792,
          219679.31604003906,
          162337.96665039062,
          228998.22685895648,
          184272.980859375,
          151780.7159830729,
          202422.37241210937,
          234825.91495186943,
          261895.7872140067,
          256113.27263532366,
          272679.7564453125,
          213902.7239641462,
          193202.4318002554,
          215425.74366173378,
          267402.498046875,
          161061.75730678014,
          183488.09073311943,
          226133.5131312779,
          147209.71974283856,
          225866.6185546875,
          187123.960546875,
          171605.40815429686,
          188827.13457380023,
          152925.37474646934
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          459535,
          459151,
          450487,
          448742,
          448310,
          449222,
          417070,
          417310,
          415950,
          416190,
          416686,
          417406,
          416696,
          415736,
          415393,
          411698,
          355042,
          355186,
          355185,
          341353,
          343321,
          350369,
          341609,
          341417,
          341994,
          341993,
          341802,
          341226,
          341609,
          342090,
          341034,
          341465,
          350897,
          342089,
          342569,
          341370,
          340985,
          341226,
          341370,
          350273,
          340938,
          341897,
          341514,
          341945,
          342138,
          341418,
          340841,
          342090,
          349265,
          341465,
          341753,
          341706,
          350417,
          341273,
          350753,
          350369,
          341993,
          351041,
          341897,
          348929,
          342761,
          351857,
          342570,
          351330,
          350994,
          342569,
          342281,
          341705,
          342138,
          343097,
          342041,
          350081,
          342617,
          342473,
          342857,
          350801,
          351089,
          341945
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          175199.6931966146,
          135556.71069335938,
          167745.51548258463,
          253537.17794095553,
          176661.02118791852,
          178011.4560546875,
          163167.78153170072,
          244068.99142252604,
          252447.49169921875,
          127410.20148577009,
          170436.0555013021,
          175631.88497488838,
          215804.7359375,
          168958.7169189453,
          225439.7198404948,
          243580.7861328125,
          243447.0541294643,
          264213.1951032366,
          140902.36341271034,
          131891.36563546318,
          282376.510811942,
          129298.23301188152,
          133427.1380521334,
          187972.9228341239,
          252017.15205078124,
          126088.22759137835,
          252446.88249860491,
          252626.70607096356,
          188466.73725585936,
          244945.1562674386,
          241035.1949811663,
          226854.14637169472,
          206669.30579427083,
          169000.8314941406,
          176704.39861653646,
          243363.7222377232,
          212598.27556966146,
          251139.70455729167,
          244052.39957101006,
          137414.82880045573,
          256806.03662109375,
          130431.03699544272,
          265681.2329589844,
          178274.88841145832,
          253754.97583007812,
          247187.649937221,
          124912.12001953126,
          244977.40194266182,
          178116.7661295573,
          177292.23642578124,
          147395.9185221354,
          260360.94736328124,
          214434.43650716144,
          148856.8760172526,
          167516.8168247768,
          273356.22324916295,
          219371.6990559896,
          283227.7890950521,
          171725.99129231772,
          192428.05329589843,
          253101.1967936198,
          207168.67239583333,
          241906.205078125,
          249043.16925920759,
          258868.54213867188,
          267944.8744741586,
          185495.9702671596,
          274335.6199776786,
          255465.84884207588,
          145589.2106201172,
          176122.56259765624,
          282785.9634440104,
          192930.4430501302,
          280156.602750651,
          170226.79708658854,
          225296.47942708334,
          245711.8782063802,
          133188.76957820012
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          402209,
          402209,
          402209,
          402210,
          402209,
          402209,
          402209,
          402209,
          402210,
          402209,
          402209,
          402209,
          402209,
          402209,
          402209,
          402210,
          402209,
          402210,
          402209,
          402209,
          402210,
          402209,
          402209,
          402209,
          402210,
          402209,
          402210,
          402210,
          402209,
          402209,
          402209,
          402209,
          402209,
          402209,
          402209,
          402210,
          402209,
          402210,
          402209,
          402209,
          402146,
          402145,
          402146,
          402145,
          402146,
          402146,
          402145,
          402145,
          402145,
          402145,
          402145,
          402146,
          402145,
          402145,
          402145,
          402146,
          402145,
          402146,
          402145,
          402145,
          402146,
          402145,
          402145,
          402146,
          402146,
          402146,
          402145,
          402146,
          402146,
          402145,
          402145,
          402146,
          402145,
          402146,
          402145,
          402145,
          402145,
          402145
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  },
  "MoveTree": {
    "commits": [
      {
        "sha": "281bf1ccf550f9dab022d2c862eb4fe19c508bbf",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 19:49:36 2026 \u002B0100",
        "message": "ci: add benchmarks for realistic file system usage (#1247)"
      },
      {
        "sha": "fa51e30ffcaeb114b55ee7d69bb1e452c7f0ab93",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:14:54 2026 \u002B0100",
        "message": "perf: append bytes with a block copy instead of LINQ (#1251)"
      },
      {
        "sha": "ee20965df366670d6891a583cc355ea54f5e978d",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 20:22:51 2026 \u002B0100",
        "message": "perf: avoid default-sized concurrent dictionaries for file handles, notifications and path statistics (#1243)"
      },
      {
        "sha": "39a6964756f8c93bd7384e1543192def77713016",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 22:44:40 2026 \u002B0100",
        "message": "perf: avoid boxing and allocations in the statistics gate (#1245)"
      },
      {
        "sha": "79fcd07d53c8ab4a1aa85c5507aad69de6612ce3",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:30:03 2026 \u002B0100",
        "message": "perf: find only the direct children of a moved directory (#1254)"
      },
      {
        "sha": "94bde4e6449d748604f11f2e2640ac109cf2b128",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:20 2026 \u002B0100",
        "message": "perf: create the destination location of a moved entry without resolving it again (#1256)"
      },
      {
        "sha": "3d33235c7d2d73829e39620f10255c766f3890c4",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:40:39 2026 \u002B0100",
        "message": "perf: look up the usual drive roots without creating a drive (#1249)"
      },
      {
        "sha": "47bc74cdfc30ee397e0170b2f3a2c4c86ea595da",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Nov 28 23:51:36 2026 \u002B0100",
        "message": "perf: look up path statistics before creating them (#1252)"
      },
      {
        "sha": "712f009c227a65864bc0e2c8e0b5a6e3614cac08",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 03:56:33 2026 \u002B0100",
        "message": "perf: register file handles without a random key and without closures (#1257)"
      },
      {
        "sha": "35ebff5ec0063e4a2e795e8efae83aad4162c678",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:02:20 2026 \u002B0100",
        "message": "perf: decode the content in \u0060ReadAllText\u0060 without a \u0060StreamReader\u0060 when it has no byte order mark (#1261)"
      },
      {
        "sha": "70cb8b3f801dc2fbb721bc74641a24ebb78e972b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:06:16 2026 \u002B0100",
        "message": "perf: register file handles in a linked list instead of a concurrent dictionary per file (#1260)"
      },
      {
        "sha": "8d5c18b466d819898ff8e2c1c73e65f1f98dfd89",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 07:25:26 2026 \u002B0100",
        "message": "fix: refuse an exclusive stream on Linux and macOS while the file is open (#1262)"
      },
      {
        "sha": "3079559aebf326e0c0d226a2d6a37b97c0d45c92",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:16 2026 \u002B0100",
        "message": "perf: create the weak tables of safe file handles and random access on first use (#1263)"
      },
      {
        "sha": "122b203f3c39cd5f419e4f8e885c6ce55ccb114f",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:39:58 2026 \u002B0100",
        "message": "perf: move entries without allocating a closure, a rollback object and a substring per entry (#1265)"
      },
      {
        "sha": "31962d6b465987f6061c82df64bdbd005e567ff5",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 08:44:27 2026 \u002B0100",
        "message": "perf: remove the drive letter on Linux and macOS without a regex (#1259)"
      },
      {
        "sha": "1fae172f80b5a3f046122d1fb9846f19c01e5994",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 10:08:27 2026 \u002B0100",
        "message": "perf: store the encoded text in \u0060WriteAllText\u0060 without a second copy (#1264)"
      },
      {
        "sha": "6570ec40928dee681f2c51261e965b9ad264a858",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:03:24 2026 \u002B0100",
        "message": "perf: create fewer strings and closures when resolving locations (#1266)"
      },
      {
        "sha": "f80be13739325a682f1a8a8303d5a6cf17c58113",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:14:40 2026 \u002B0100",
        "message": "perf: do less work per item when enumerating (#1268)"
      },
      {
        "sha": "709ecbd2492391c299305e2e0d72660fe9936814",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:29:17 2026 \u002B0100",
        "message": "perf: compute \u0060FileInfo.DirectoryName\u0060 without creating a \u0060DirectoryInfo\u0060 (#1272)"
      },
      {
        "sha": "2bcdf9223e3d2f4f6b0ad63968fe4caa235f8c8b",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:44:08 2026 \u002B0100",
        "message": "perf: write the content of \u0060WriteAllText\u0060 with a single write (#1269)"
      },
      {
        "sha": "5f68db4be40115beab8a308d14694c28f2c87c14",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 16:52:34 2026 \u002B0100",
        "message": "perf: store property statistics as values (#1267)"
      },
      {
        "sha": "4a34d2ff0fa370f77fe696d391939ff7c760a7fe",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:17 2026 \u002B0100",
        "message": "perf: create the drive and timer dictionaries with a single lock (#1270)"
      },
      {
        "sha": "3d3f65dcde90b54ab45e492b607caaa0ffb4706d",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 17:08:37 2026 \u002B0100",
        "message": "perf: check the current directory on Windows moves without concatenating strings (#1273)"
      },
      {
        "sha": "f3c603972c693e75f144dddce6e52ab5390fcade",
        "author": "Valentin Breu\u00DF",
        "date": "Sun Nov 29 19:49:24 2026 \u002B0100",
        "message": "perf: share the access requests instead of creating one per access (#1271)"
      },
      {
        "sha": "0c3b5240f0f200ed820b78ffbdd39ba4b87fab54",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:02:08 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1276)"
      },
      {
        "sha": "e4cdc1c2f628534459367b8718b3ab6d270f80b1",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:05:24 2026 \u002B0000",
        "message": "chore: Bump SharpCompress from 0.50.8 to 0.50.12 (#1279)"
      },
      {
        "sha": "86f0a2a5d595bcccefd2dc8ee1415c3b5f9db016",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 04:09:22 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.342 to 3.0.344 (#1277)"
      },
      {
        "sha": "6fbaada25ccaf0bfb863302bf315a3964fda9453",
        "author": "dependabot[bot]",
        "date": "Thu Dec 3 05:05:35 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 11.4.5 to 12.0.0 (#1278)"
      },
      {
        "sha": "435c5fb9d84e3bf78b40316f49b285ab07720d92",
        "author": "Paul Wintrich",
        "date": "Wed Dec 9 13:51:10 2026 \u002B0100",
        "message": "refactor: reworked the FileSystemWatcherMock (#1275)"
      },
      {
        "sha": "f3268d8ecdf6b9a1cb8d1931aef32841ff010859",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 14:27:34 2026 \u002B0100",
        "message": "chore: add the third-party notice for the watcher mock and document its behavior changes (#1281)"
      },
      {
        "sha": "d00aa7285945e99feba5d991a96f5ae90f97b7c8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:10:28 2026 \u002B0100",
        "message": "fix: throw InvalidEnumArgumentException for an invalid NotifyFilter on .NET Framework (#1280)"
      },
      {
        "sha": "c5469dac8eda5ecb48487024d282ecd27727e319",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 15:49:51 2026 \u002B0100",
        "message": "test: make the watcher tests independent of the OS language and wait longer for events that must not arrive (#1282)"
      },
      {
        "sha": "4f35f19bdd9f9e8bb5392878e75f144c5bc68e90",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 16:01:29 2026 \u002B0100",
        "message": "fix(watcher): keep the .NET Framework state after enabling a disposed watcher (#1283)"
      },
      {
        "sha": "c37a4704aa2d7ea3d987c392a8201727cef1c15a",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:00:35 2026 \u002B0100",
        "message": "ci: analyze the coverage of all unit test jobs in Sonar instead of running the tests again (#1285)"
      },
      {
        "sha": "89e9939d06fb973116bfbb10fb695e6f6b4adcab",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:01:05 2026 \u002B0100",
        "message": "fix(watcher): always clear EnableRaisingEvents on windows when the watched directory is deleted (#1284)"
      },
      {
        "sha": "db993d9ca925cd9409d265d8262aaccf9f311eb8",
        "author": "Valentin Breu\u00DF",
        "date": "Wed Dec 9 18:11:41 2026 \u002B0100",
        "message": "refactor: resolve Sonar issues in the watcher mocks and storage (#1286)"
      },
      {
        "sha": "d1b844fed83a0133075a2769e11b2efc9b8edf85",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:01:31 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.4 to 3.0.5 (#1287)"
      },
      {
        "sha": "831579429e8b1c1676da43cebb97eb990ce3a83d",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:12:45 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.344 to 3.0.347 (#1289)"
      },
      {
        "sha": "5af38370c11107f3bd8394f3c1f0db4cbdb5c94b",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:23:32 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.2.0 to 4.3.0 (#1291)"
      },
      {
        "sha": "a75c5cc4ec0bfb3463e5a70d3453bdd516e781e2",
        "author": "dependabot[bot]",
        "date": "Wed Dec 9 23:46:16 2026 \u002B0000",
        "message": "chore: Bump Microsoft.Bcl.Memory from 10.0.14 to 11.0.1 (#1290)"
      },
      {
        "sha": "6330a6564cc495ed752c1abf44008b48c1e4c057",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 07:31:22 2026 \u002B0000",
        "message": "chore: Bump TestableIO.System.IO.Abstractions.TestingHelpers from 23.0.0 to 23.1.1 (#1292)"
      },
      {
        "sha": "8f6fbe0154f0a3b0aae870fc0259e9a90dc9bf71",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 08:42:44 2026 \u002B0100",
        "message": "test: run the tests against the source of the core wrappers (#1294)"
      },
      {
        "sha": "ebfe08e4111300d885f1c7c784320b0dafe27f14",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 09:13:43 2026 \u002B0100",
        "message": "refactor: resolve Sonar cognitive complexity and accessibility bypass findings (#1293)"
      },
      {
        "sha": "2cd663fe5ff81d917b5bf9f35b8dc6b7e7e8bb70",
        "author": "dependabot[bot]",
        "date": "Thu Dec 10 08:19:01 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.2 to 1.90.6 (#1288)"
      },
      {
        "sha": "b90f07867436998712c873c295b1f47bfe1d0e24",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 11:25:03 2026 \u002B0100",
        "message": "test: cover the gaps reported by Sonar (#1298)"
      },
      {
        "sha": "d4efd64bdbdd94036b4452eb7169a1e69d37ed8f",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:29:33 2026 \u002B0100",
        "message": "perf: scan the containers once per directory move (#1295)"
      },
      {
        "sha": "3ceaea1e613145405ce3397e005ad4153a482633",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 13:54:01 2026 \u002B0100",
        "message": "fix: copy the last access time before reading the real directory (#1297)"
      },
      {
        "sha": "4950b915a507a6c4e3fb09af24a116a8b847b634",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 14:41:09 2026 \u002B0100",
        "message": "chore: suppress intentional and false-positive Sonar findings (#1299)"
      },
      {
        "sha": "a2f281fe0259411ba27a28d6cba7fe7e9e4c07ca",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 18:24:11 2026 \u002B0100",
        "message": "test: avoid race with in-flight watcher events in replay test (#1302)"
      },
      {
        "sha": "5a93af720cb10acc60e0e5fd66afb02ea9bdd0d2",
        "author": "Valentin Breu\u00DF",
        "date": "Thu Dec 10 15:31:35 2026 \u002B0100",
        "message": "fix: reject moving a directory into its own subdirectory (#1296)"
      },
      {
        "sha": "62db43a3efe896aea5e6360ce8e0099abdd8de6c",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 06:45:10 2026 \u002B0100",
        "message": "test: count the NullSafeFileHandleStrategy tests towards coverage (#1301)"
      },
      {
        "sha": "c938e66276ef85e0e168c1b4c1336a02d7a90613",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:40:04 2026 \u002B0100",
        "message": "fix: delete the volume label on null and keep it on unsupported platforms (#1305)"
      },
      {
        "sha": "2af6e788ae9f91e884bd3ad6958844e5a6b38b0f",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 09:42:25 2026 \u002B0100",
        "message": "refactor: remove unreachable code from the mocks (#1304)"
      },
      {
        "sha": "fc44d27b829aba4bd82f8cdd65929ea9cfce4796",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:03 2026 \u002B0100",
        "message": "test: cover reachable gaps reported by Sonar and resolve open Sonar findings (#1303)"
      },
      {
        "sha": "1cef27f6c85d73e4f128daffa13cb21f05c0d7cb",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:01:25 2026 \u002B0100",
        "message": "fix: reject a directory as source of File.Move and FileInfo.MoveTo (#1307)"
      },
      {
        "sha": "de2b5e045fb16c99f9ccd9d74757fcb0dfa939f6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 10:09:29 2026 \u002B0100",
        "message": "fix: match the real behaviour of executable memory-mapped files (#1308)"
      },
      {
        "sha": "d788630fad20878e87e8d4efb222d77252f7d6a6",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 14:33:04 2026 \u002B0100",
        "message": "fix: follow symbolic links when opening a file in the mock (#1309)"
      },
      {
        "sha": "a15525f44a95aed360d0275d5836c08b1e0f570b",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 15:32:42 2026 \u002B0100",
        "message": "fix: reject creating a directory or file below a regular file (#1312)"
      },
      {
        "sha": "194a50643a722007e2376cf9f9de8a51e2ebdadd",
        "author": "Valentin Breu\u00DF",
        "date": "Fri Dec 11 17:15:21 2026 \u002B0100",
        "message": "fix: match the real exceptions of File.Replace when the destination or backup lies below a file (#1313)"
      },
      {
        "sha": "83d97c6740d1b278e4056c9b50b5e355b38b6df1",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 07:24:03 2026 \u002B0100",
        "message": "ci: align the build pipeline with aweXpect and Mockolate (#1316)"
      },
      {
        "sha": "3dace8940d1c5d6e9c6a044ce9f1e112449d7533",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 12:32:23 2026 \u002B0100",
        "message": "fix: name the first missing directory when creating directories below a dangling link on Unix (#1314)"
      },
      {
        "sha": "3d94e89c9e6e90a327a40b8443f2b0448a378a57",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 12 16:28:09 2026 \u002B0100",
        "message": "ci: exclude .github from code coverage (#1317)"
      },
      {
        "sha": "4c5966376ecc2990a76ca88c85b42eeff88c8035",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:06:35 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.5 to 3.0.6 (#1319)"
      },
      {
        "sha": "9674f47976288fbb0461c6ecef291d1c484ac28e",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:11:20 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1320)"
      },
      {
        "sha": "942b4f36a3b4bdec0048e1d8971c7082c125c334",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:45:53 2026 \u002B0000",
        "message": "chore: Bump Mockolate from 4.3.0 to 4.3.1 (#1324)"
      },
      {
        "sha": "67af94495bc560fb8f245d50c0760fedc9d14f80",
        "author": "dependabot[bot]",
        "date": "Wed Dec 16 23:46:53 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.347 to 3.0.357 (#1323)"
      },
      {
        "sha": "3323ee010151ac4017df1cfd77e4e47ebaede384",
        "author": "dependabot[bot]",
        "date": "Thu Dec 17 00:56:51 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.90.6 to 1.95.0 (#1321)"
      },
      {
        "sha": "e0ce77179be059a6a6daa1f76d29e288c41cf2ee",
        "author": "dependabot[bot]",
        "date": "Sat Dec 19 07:18:44 2026 \u002B0000",
        "message": "chore: Bump aweXpect and 2 others (#1322)"
      },
      {
        "sha": "a313f78da1f02905cc29f38ffee366125016a63a",
        "author": "Valentin Breu\u00DF",
        "date": "Sat Dec 19 12:31:08 2026 \u002B0100",
        "message": "ci: ignore memory changes below 8 B in the benchmark comparison (#1325)"
      },
      {
        "sha": "711ff3c1d11465c254b9f867f7bd0c68a031051f",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 04:03:53 2026 \u002B0000",
        "message": "chore: Bump softprops/action-gh-release from 3.0.6 to 3.1.0 (#1326)"
      },
      {
        "sha": "db38723473a2144ab1f2661ef3e408f66faae4bd",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 10:28:42 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.0.0 to 12.1.0 (#1329)"
      },
      {
        "sha": "415032e9de85d6e75378d0ed880ccc07b2d589a7",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:03:26 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.357 to 3.0.362 (#1328)"
      },
      {
        "sha": "7a8bb66c9f15d3da15a51499f4decb834718caad",
        "author": "dependabot[bot]",
        "date": "Thu Dec 24 14:46:30 2026 \u002B0000",
        "message": "chore: Bump TUnit.Engine from 1.95.0 to 1.95.10 (#1327)"
      },
      {
        "sha": "700efe31d8ca5748407a14b900fc3a44e1ced242",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:04:33 2026 \u002B0000",
        "message": "chore: Bump peter-evans/repository-dispatch from 4.0.1 to 4.0.2 (#1330)"
      },
      {
        "sha": "49b6ed13d0eeda09a388964f4d2f21e7b47be7b4",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:08:55 2026 \u002B0000",
        "message": "chore: Bump Meziantou.Analyzer from 3.0.362 to 3.0.367 (#1334)"
      },
      {
        "sha": "2ef809ff265bd68a23750b3eca30c7dc8d018f92",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:09:33 2026 \u002B0000",
        "message": "chore: Bump the fallout group with 2 updates (#1332)"
      },
      {
        "sha": "ec74ee79dabd4cf873017824d9f43dcfce11c109",
        "author": "dependabot[bot]",
        "date": "Wed Dec 30 23:12:10 2026 \u002B0000",
        "message": "chore: Bump the tunit group with 1 update (#1333)"
      },
      {
        "sha": "12eaec391be6a94c5cdb4decf5a6408bc4c34739",
        "author": "dependabot[bot]",
        "date": "Thu Dec 31 00:20:50 2026 \u002B0000",
        "message": "chore: Bump Polyfill from 12.1.0 to 12.2.0 (#1335)"
      }
    ],
    "labels": [
      "281bf1cc",
      "fa51e30f",
      "ee20965d",
      "39a69647",
      "79fcd07d",
      "94bde4e6",
      "3d33235c",
      "47bc74cd",
      "712f009c",
      "35ebff5e",
      "70cb8b3f",
      "8d5c18b4",
      "3079559a",
      "122b203f",
      "31962d6b",
      "1fae172f",
      "6570ec40",
      "f80be137",
      "709ecbd2",
      "2bcdf922",
      "5f68db4b",
      "4a34d2ff",
      "3d3f65dc",
      "f3c60397",
      "0c3b5240",
      "e4cdc1c2",
      "86f0a2a5",
      "6fbaada2",
      "435c5fb9",
      "f3268d8e",
      "d00aa728",
      "c5469dac",
      "4f35f19b",
      "c37a4704",
      "89e9939d",
      "db993d9c",
      "d1b844fe",
      "83157942",
      "5af38370",
      "a75c5cc4",
      "6330a656",
      "8f6fbe01",
      "ebfe08e4",
      "2cd663fe",
      "b90f0786",
      "d4efd64b",
      "3ceaea1e",
      "4950b915",
      "a2f281fe",
      "5a93af72",
      "62db43a3",
      "c938e662",
      "2af6e788",
      "fc44d27b",
      "1cef27f6",
      "de2b5e04",
      "d788630f",
      "a15525f4",
      "194a5064",
      "83d97c67",
      "3dace894",
      "3d94e89c",
      "4c596637",
      "9674f479",
      "942b4f36",
      "67af9449",
      "3323ee01",
      "e0ce7717",
      "a313f78d",
      "711ff3c1",
      "db387234",
      "415032e9",
      "7a8bb66c",
      "700efe31",
      "49b6ed13",
      "2ef809ff",
      "ec74ee79",
      "12eaec39"
    ],
    "datasets": [
      {
        "label": "Testably time",
        "unit": "ns",
        "data": [
          1112368.59765625,
          929283.5263671875,
          866216.9860491072,
          800747.0132161458,
          456628.99834735575,
          483161.4356863839,
          589927.8522385817,
          462903.69991629466,
          350680.27734375,
          278568.939453125,
          196323.57513020834,
          253193.5171875,
          261901.076953125,
          304941.78782552085,
          266158.9329427083,
          211209.46707589287,
          119693.724609375,
          133816.90924479166,
          118308.873046875,
          134148.8046875,
          148711.9425455729,
          123835.90401785714,
          131089.58815104168,
          260284.1730143229,
          175453.58999399038,
          219549.52511160713,
          236208.01590401787,
          190809.19596354166,
          206661.39388020834,
          115434.75325520833,
          172152.3394252232,
          154961.46664663462,
          172499.11951622597,
          151730.78369140625,
          229273.95475260416,
          118413.85171274039,
          121593.29213169643,
          105947.6357421875,
          224590.39317908653,
          237602.44838169642,
          233043.46123798078,
          221996.9564453125,
          181127.33175223213,
          132978.28828125,
          190184.546875,
          161374.16848958333,
          86264.88528645833,
          80231.91462053571,
          172792.5775669643,
          174033.9814453125,
          70827.96500651042,
          186678.5757533482,
          184343.8720703125,
          115479.86356026786,
          150134.60268930288,
          173453.25851004463,
          103030.01981026786,
          201783.8207310268,
          121665.310546875,
          171091.40985576922,
          154685.29407552083,
          144315.19733072916,
          135347.2762044271,
          89662.77790178571,
          175524.2158203125,
          73581.37877604166,
          139190.36704799108,
          67116.27268629808,
          171557.310546875,
          104867.0453125,
          132256.478515625,
          172018.42884114583,
          78675.96923828125,
          71878.57864583333,
          191292.29086538462,
          66932.5712890625,
          100764.67333984375,
          85300.32669270833
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "Testably memory",
        "unit": "b",
        "data": [
          579548,
          579548,
          467658,
          467301,
          303189,
          267992,
          267784,
          267781,
          235813,
          235796,
          170102,
          170102,
          170102,
          139334,
          139332,
          139332,
          133585,
          133604,
          133585,
          133612,
          133612,
          133612,
          133593,
          128284,
          128265,
          128284,
          128284,
          128284,
          128265,
          128265,
          128265,
          128265,
          128284,
          128265,
          128284,
          128284,
          128284,
          128265,
          128284,
          128284,
          128284,
          128284,
          128265,
          128284,
          128265,
          125628,
          125609,
          125628,
          125656,
          125628,
          125628,
          125609,
          125609,
          125628,
          125609,
          125609,
          125609,
          125609,
          125628,
          125628,
          125609,
          125609,
          125628,
          125628,
          125628,
          125609,
          125609,
          125628,
          125628,
          125628,
          125609,
          125609,
          125628,
          125628,
          125609,
          125628,
          125628,
          125609
        ],
        "borderColor": "#63A2AC",
        "backgroundColor": "#63A2AC",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      },
      {
        "label": "SystemIOAbstractions time",
        "unit": "ns",
        "data": [
          59514.357682291666,
          45741.08909254808,
          45818.19231770833,
          45020.00013020833,
          53490.95452008928,
          43120.376652644234,
          59882.56849888393,
          55910.799729567305,
          58304.14166666667,
          44288.996256510414,
          45684.842447916664,
          46832.411946614586,
          53526.6845703125,
          79144.1765625,
          61682.696965144234,
          45884.2314453125,
          56593.947916666664,
          48836.384765625,
          46740.65087890625,
          46699.42565104167,
          63406.99713541667,
          40748.2802734375,
          53871.469140625,
          61923.82406850962,
          45253.44651442308,
          62349.14272836538,
          65692.40189302884,
          46276.512858072914,
          58614.981770833336,
          47173.10426682692,
          45512.163411458336,
          42814.24947916667,
          43991.852213541664,
          60282.8125,
          62761.405198317305,
          45055.407151442305,
          53430.129603794645,
          39446.432917668266,
          61121.63727678572,
          65203.45192307692,
          62492.52483258928,
          62193.16448102678,
          56037.90221354167,
          48522.333723958334,
          48740.057917668266,
          49008.33849158654,
          44750.199544270836,
          60973.77036830357,
          66228.95345052083,
          50152.639973958336,
          47415.275390625,
          62278.870442708336,
          63029.051832932695,
          57599.60826822917,
          47319.26134314904,
          57472.665564903844,
          47984.40872395833,
          66185.57707331731,
          46371.821875,
          61895.67047991072,
          46318.840294471156,
          51778.78561197917,
          45521.964680989586,
          43252.364453125,
          63180.579176682695,
          45790.6416015625,
          49309.1328125,
          41956.835774739586,
          59901.1724609375,
          59451.7529296875,
          45905.99212239583,
          63833.802455357145,
          52412.060471754805,
          45943.909104567305,
          74509.07926432292,
          43705.64794921875,
          49295.108072916664,
          44027.544921875
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y",
        "borderDash": [],
        "pointStyle": "circle"
      },
      {
        "label": "SystemIOAbstractions memory",
        "unit": "b",
        "data": [
          109178,
          109177,
          109178,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109176,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109176,
          109173,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109171,
          109177,
          109175,
          109177,
          109176,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109173,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109176,
          109177,
          109177,
          109175,
          109177,
          109176,
          109177,
          109177,
          109177,
          109177,
          109174,
          109177,
          109176,
          109175,
          109177,
          109177,
          109177,
          109177,
          109177,
          109177,
          109176,
          109177,
          109177,
          109176,
          109177
        ],
        "borderColor": "#A052B0",
        "backgroundColor": "#A052B0",
        "yAxisID": "y1",
        "borderDash": [
          5,
          5
        ],
        "pointStyle": "triangle"
      }
    ]
  }
}