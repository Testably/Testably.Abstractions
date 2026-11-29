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
      }
    ],
    "labels": [
      "18dc6f84",
      "8a973810",
      "d554fb35",
      "08688d5f",
      "d6001d7d"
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
          112291.30416666667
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
          113611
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
          107761.44315592448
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
          170699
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
      }
    ],
    "labels": [
      "18dc6f84",
      "8a973810",
      "d554fb35",
      "08688d5f",
      "d6001d7d"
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
          7990.957745143345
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
          6040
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
          6850.7497767130535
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
      }
    ],
    "labels": [
      "18dc6f84",
      "8a973810",
      "d554fb35",
      "08688d5f",
      "d6001d7d"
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
          8761.940542093913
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
          5720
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
          11557.201964823405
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
          4344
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
      }
    ],
    "labels": [
      "18dc6f84",
      "8a973810",
      "d554fb35",
      "08688d5f",
      "d6001d7d"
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
          969562.2145647322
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
          326958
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
          435919.858586238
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
          72138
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
      }
    ],
    "labels": [
      "18dc6f84",
      "8a973810",
      "d554fb35",
      "08688d5f",
      "d6001d7d"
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
          1004090.7448381697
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
          291356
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
          861299.5257161459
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
          68501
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
      }
    ],
    "labels": [
      "18dc6f84",
      "8a973810",
      "d554fb35",
      "08688d5f",
      "d6001d7d"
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
          5329.926654052734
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
          16344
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
          5079.625560215542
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
          8344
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