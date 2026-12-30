# Business Systems (.NET 10)

Author: Yossef Ghozal

C# Fundamentals assignment implementing two standalone business console applications (`ShipmentManagement` and `ExamManagement`) and one `BenchmarkDotNet` project (`ShipmentBenchmarks`). The console applications are built using `string` methods, `StringBuilder`, and IANA time zone identifiers—without arrays, collections, LINQ, or custom classes (only Task 19 uses a benchmark class).

## Projects

- `ShipmentManagement/` — **Shipment Management System (Tasks 01–09):** Validates and normalizes shipment references (`SH-` + 4 digits), customer names, routes (`Berlin`, `Cairo`, `Dubai`), and categories (`Express`, `Standard`, `Heavy Cargo`); validates registration dates/times against origin IANA time zones (`Europe/Berlin`, `Africa/Cairo`, `Asia/Dubai`) with DST checks; calculates dispatch times and destination working-day delivery deadlines; evaluates UTC-based statuses (`Scheduled`, `In Transit`, `Overdue`, `Delivered on Time`, `Delivered Late`) and trip durations against the fixed current time (`2026-12-24 15:00 UTC`); prints formatted shipment reports and an end-of-day summary.
- `ExamManagement/` — **Exam Management System (Tasks 10–18):** Configures exam schedules in Germany time (`Europe/Berlin`), converts official start/end and login windows (`-30` min / `+15` min) to UTC, and validates `A–D` answer keys; validates candidate names (`>= 2` words) and converts exam times to candidate local times (`Germany`, `Egypt`, `UAE`, `New York`); enforces UTC login/submission windows with DST checks; marks answers (`+`, `x`, `-`), computes scores and grades (`Excellent`, `Very Good`, `Good`, `Pass`, `Fail`), prints formatted exam results and 2-year certificates (using the Germany submission date), and generates an end-of-day candidate summary.
- `ShipmentBenchmarks/` — **Shipment Text Benchmarks (Task 19):** Uses `BenchmarkDotNet` in Release mode to compare `StringConcat`, `Builder`, and `BuilderWithCapacity` across 10, 100, and 1000 lines for execution time, managed memory allocation, and garbage collection (`Gen0`, `Gen1`, `Gen2`).

## Repository Structure

```text
├── ExamManagement/
│   └── Program.cs
├── ShipmentBenchmarks/
│   └── Program.cs
├── ShipmentManagement/
│   └── Program.cs
├── .gitignore
├── BusinessSystems.slnx
└── README.md
```

## How to Run

Run the following commands from the repository root directory.

### Shipment Management System

```bash
dotnet run --project ShipmentManagement
```

### Exam Management System

```bash
dotnet run --project ExamManagement
```

### Shipment Text Benchmarks

```bash
dotnet run --project ShipmentBenchmarks -c Release
```

## Task 19 - Shipment Text Benchmarks

### Objective

Compare three methods for building shipment summary text without printing:

- A: `StringConcat` (baseline)
- B: `Builder`
- C: `BuilderWithCapacity`

Each method was measured with 10, 100, and 1000 lines in Release mode.

### BenchmarkDotNet Results

```text
BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
Intel Core i7-10850H CPU 2.70GHz (Max: 2.71GHz), 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
```

| Method              | LineCount | Mean           | Error         | StdDev        | Median         | Ratio | RatioSD | Gen0       | Gen1       | Gen2      | Allocated   | Alloc Ratio |
|-------------------- |---------- |---------------:|--------------:|--------------:|---------------:|------:|--------:|-----------:|-----------:|----------:|------------:|------------:|
| StringConcat        | 10        |       517.8 ns |      30.74 ns |      89.19 ns |       505.3 ns |  1.03 |    0.24 |     1.0672 |     0.0029 |         - |     6.54 KB |        1.00 |
| Builder             | 10        |       311.7 ns |      17.02 ns |      46.31 ns |       308.9 ns |  0.62 |    0.14 |     0.5698 |     0.0048 |         - |     3.49 KB |        0.53 |
| BuilderWithCapacity | 10        |       221.3 ns |      24.88 ns |      68.94 ns |       196.6 ns |  0.44 |    0.16 |     0.3979 |     0.0019 |         - |     2.44 KB |        0.37 |
|                     |           |                |               |               |                |       |         |            |            |           |             |             |
| StringConcat        | 100       |    70,318.3 ns |   2,659.17 ns |   7,456.60 ns |    68,373.7 ns |  1.01 |    0.15 |    96.9238 |     2.9297 |         - |      594 KB |        1.00 |
| Builder             | 100       |     3,106.6 ns |     162.21 ns |     468.01 ns |     3,159.6 ns |  0.04 |    0.01 |     4.4632 |     0.2441 |         - |    27.38 KB |        0.05 |
| BuilderWithCapacity | 100       |     1,847.6 ns |     123.78 ns |     345.06 ns |     1,711.0 ns |  0.03 |    0.01 |     3.8300 |     0.1736 |         - |    23.53 KB |        0.04 |
|                     |           |                |               |               |                |       |         |            |            |           |             |             |
| StringConcat        | 1000      | 8,445,123.7 ns | 265,518.95 ns | 761,823.69 ns | 8,451,917.2 ns |  1.01 |    0.13 | 48046.8750 | 44671.8750 | 8156.2500 | 58678.32 KB |       1.000 |
| Builder             | 1000      |   104,855.2 ns |   5,508.40 ns |  15,626.42 ns |   107,348.0 ns |  0.01 |    0.00 |    36.9873 |    36.9873 |   36.9873 |    242.1 KB |       0.004 |
| BuilderWithCapacity | 1000      |   130,696.2 ns |   8,672.83 ns |  24,603.38 ns |   122,795.2 ns |  0.02 |    0.00 |   374.7559 |   374.7559 |   62.2559 |   234.49 KB |       0.004 |

The run completed all 9 benchmarks. Global total time: 14 min 24 sec. `Mean` is time per operation; `Allocated` is managed memory per operation; `Gen0`, `Gen1`, and `Gen2` are collection counts per 1000 operations. A dash (`-`) in the original table is recorded as `0` in the ranking tables.

### 10 lines

| Rank | Way | Time | Memory | Gen0 | Gen1 | Gen2 |
|---:|---|---:|---:|---:|---:|---:|
| 1 | C - BuilderWithCapacity | 221.3 ns | 2.44 KB | 0.3979 | 0.0019 | 0 |
| 2 | B - Builder | 311.7 ns | 3.49 KB | 0.5698 | 0.0048 | 0 |
| 3 | A - StringConcat | 517.8 ns | 6.54 KB | 1.0672 | 0.0029 | 0 |

### 100 lines

| Rank | Way | Time | Memory | Gen0 | Gen1 | Gen2 |
|---:|---|---:|---:|---:|---:|---:|
| 1 | C - BuilderWithCapacity | 1,847.6 ns | 23.53 KB | 3.8300 | 0.1736 | 0 |
| 2 | B - Builder | 3,106.6 ns | 27.38 KB | 4.4632 | 0.2441 | 0 |
| 3 | A - StringConcat | 70,318.3 ns | 594 KB | 96.9238 | 2.9297 | 0 |

### 1000 lines

| Rank | Way | Time | Memory | Gen0 | Gen1 | Gen2 |
|---:|---|---:|---:|---:|---:|---:|
| 1 | B - Builder | 104,855.2 ns | 242.1 KB | 36.9873 | 36.9873 | 36.9873 |
| 2 | C - BuilderWithCapacity | 130,696.2 ns | 234.49 KB | 374.7559 | 374.7559 | 62.2559 |
| 3 | A - StringConcat | 8,445,123.7 ns | 58678.32 KB | 48046.8750 | 44671.8750 | 8156.2500 |

### Winners

| Lines | Fastest | Least memory | Least GC |
|---:|---|---|---|
| 10 | C | C | C |
| 100 | C | C | C |
| 1000 | B | C | B |

Least GC is determined by comparing the reported collection frequencies across generations. In each case, the winner has the lowest (or tied lowest) value in every generation; no weighting or summation of generations is required.

### Questions and Answers

#### 1. With 1000 lines, which way is the fastest, and how many times faster than A?

B (`Builder`) is the fastest, with a mean time of 104,855.2 ns, compared with 8,445,123.7 ns for A.

Speedup = `8,445,123.7 / 104,855.2` = **80.54 times**.

#### 2. Which way uses the most memory and gives the GC the most work? Why?

A (`StringConcat`) allocates the most memory at all three sizes and has the highest overall GC activity. At 1000 lines, it allocates 58,678.32 KB per operation, compared with 242.1 KB for B and 234.49 KB for C. Its Gen0, Gen1, and Gen2 values are 48,046.8750, 44,671.8750, and 8,156.2500 per 1000 operations, respectively.

Strings are immutable. Repeated concatenation creates new strings and repeatedly copies the growing text, resulting in many temporary allocations and more garbage collection.

#### 3. What is the difference between B and C? Why?

B uses a default-capacity `StringBuilder` that grows as needed, whereas C preallocates enough character capacity for the complete text. C allocates less memory at every tested size and is faster at 10 and 100 lines (221.3 ns and 1,847.6 ns, respectively).

However, at 1000 lines, B is faster (104,855.2 ns versus 130,696.2 ns) and has lower GC frequencies in every generation, even though C allocates slightly less memory (234.49 KB versus 242.1 KB). One possible explanation is that C's large initial character buffer is allocated on the large object heap (LOH), whereas B grows through smaller chunks. Both methods still allocate the final string. This explanation is plausible, not directly proven by the benchmark output.

#### 4. Which way will you use in task 09?

I will use B (`Builder`) because the shipment count is not known in advance and B is the fastest method with 1000 shipments in this run. It also has lower GC activity than C at that size and avoids the repeated string copying of A. This matches the existing `StringBuilder` implementation in Task 09.

### Measurement Notes

BenchmarkDotNet reported multimodal or bimodal distributions for some measurements and removed some outliers. These results describe this run on this machine, not a universal performance guarantee. Repeating the benchmark under stable conditions can help verify the ranking.