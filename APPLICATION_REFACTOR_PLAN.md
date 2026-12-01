# Application.cs Refactor Plan

Target: `src/AdventOfCode/Application.cs` (114 lines, 10 members, ~7 responsibilities)
Status: **All phases implemented** (Phase 3.2 evaluated and deliberately skipped — see notes)

## 1. Current state

`Application` currently owns:

| Responsibility | Members |
| --- | --- |
| Command orchestration | `ExecutePuzzles` |
| Part execution + `NotImplementedException` handling | `RunPart` |
| Timing | `MeasureExecutionTimes`, `FormatTime`, `GetTimeColor`, `GetTimeDisplay` |
| Result classification | `FormatResult` |
| Pass/fail status | `GetStatusIcon` |
| Expected-results cache + loading | `GetExpectedResult`, `LoadResults` |
| Console output | `PrintHeader`, `RunPart` (returns markup strings) |

`ExecutePuzzles` also drives `InputDownloader`, so a single class coordinates I/O, execution,
classification, formatting and presentation.

## 2. Problems

1. **Stringly-typed outcome protocol.** `FormatResult` returns the literal `"Incomplete"`
   (Application.cs:69) and `GetStatusIcon` string-compares against it (Application.cs:77).
   The pass/fail logic is coupled to display text; changing the text silently breaks status.
2. **Empty string is overloaded.** A puzzle returning `""` means "not implemented yet", but an
   empty string is a legal `object` result — the distinction is lost.
3. **Exceptions as control flow.** `NotImplementedException` drives the "Not Implemented"
   display (Application.cs:45). Workable, but it makes the outcome invisible to the type system.
4. **`ConcurrentDictionary` in sequential code.** Application.cs:20 — the loop is strictly
   sequential; the concurrent type adds noise and cost.
5. **Markup injection.** Spectre markup is built with string interpolation
   (Application.cs:28–29, 43, 47, 83). A result or puzzle name containing `[` or `]` corrupts
   rendering. `Markup.Escape`/`MarkupLineInterpolated` is not used.
6. **Unnecessary allocation.** `MeasureExecutionTimes` builds a `List<TimeSpan>` per part only to
   call `Average` (Application.cs:51–64); a running sum is enough.
7. **Fragile resource loading.** `GetManifestResourceStream(...)!` (Application.cs:93) throws a
   bare `NullReferenceException` if the embedded `results.json` is missing; silent `new Dictionary<>()`
   fallback on deserialization failure.
8. **Untestable presentation.** Static `AnsiConsole` calls everywhere; no `Application` tests exist.
9. **Magic values.** Colors (`"red"`, `"cyan"`, …), part names (`"Part 1"`), timing thresholds
   (`1000`, `500`), `"Not Implemented"`, `"Incomplete"` are inline.
10. **Unvalidated parameter.** `Iterations` can be `0` or negative (ApplicationParameters.cs:22–24);
    the run silently produces an empty result.
11. **No feedback when nothing matches.** `GetPuzzles(year, day)` can return empty; the app exits
    silently with no output.
12. **Dead collaborators.** `PuzzleContainer.FromType` (PuzzleContainer.cs:13) and
    `PuzzleRegistry.AllPuzzles` are unused; `PuzzleContainer` also has a redundant manual
    `Deconstruct` for a positional record.

## 3. Target design

Split by responsibility; `Application` becomes a thin orchestrator.

```
src/AdventOfCode/
├── Application.cs                      # orchestration only, sealed
├── Execution/
│   ├── PuzzleRunner.cs                 # run part N times, classify outcome, measure time
│   ├── PartOutcome.cs                  # C# 15 union: NotImplemented | Incomplete | Value
│   └── ExpectedResults.cs              # results.json loading + per-year cache
└── Presentation/
    └── ConsoleReporter.cs              # header / part lines / time / status (IAnsiConsole)
```

### 3.1 `PartOutcome` — replace the sentinel protocol (C# 15 union)

```csharp
public sealed record NotImplemented;
public sealed record Incomplete;
public sealed record PartValue(string Text);

public union PartOutcome(NotImplemented, Incomplete, PartValue);
```

Consumers switch exhaustively — no `default`, no sentinel strings:

```csharp
string Describe(PartOutcome outcome) => outcome switch
{
    NotImplemented => "[purple]Not Implemented[/]",
    Incomplete => "[red]Incomplete[/]",
    PartValue v => v.Text
};
```

### 3.2 `PuzzleRunner`

```csharp
public sealed class PuzzleRunner
{
    public PartRun Run(Func<IPuzzle, object> part, IPuzzle puzzle, int iterations)
    {
        var totalMicroseconds = 0d;
        object result = string.Empty;

        for (var i = 0; i < iterations; i++)
        {
            var start = Stopwatch.GetTimestamp();
            result = part(puzzle);
            totalMicroseconds += Stopwatch.GetElapsedTime(start).TotalMicroseconds;
        }

        return new PartRun(Classify(result), TimeSpan.FromMicroseconds(totalMicroseconds / iterations));
    }

    private static PartOutcome Classify(object result) => result switch
    {
        string s when string.IsNullOrEmpty(s) => new Incomplete(),
        _ => new PartValue(result.ToString() ?? string.Empty)
    };
}

public readonly record struct PartRun(PartOutcome Outcome, TimeSpan Elapsed);
```

`NotImplementedException` is caught once in `Application` (or wrapped in `Run`) and mapped to
`new NotImplemented()`.

### 3.3 `ExpectedResults`

```csharp
public sealed class ExpectedResults
{
    private readonly Dictionary<int, Dictionary<int, DayResult>> _cache = [];

    public DayResult? Get(int year, int day)
    {
        var yearResults = _cache.TryGetValue(year, out var cached)
            ? cached
            : _cache[year] = Load(year);

        return yearResults.GetValueOrDefault(day);
    }

    private static Dictionary<int, DayResult> Load(int year)
    {
        var name = $"AdventOfCode.Input.Year{year:0000}.results.json";
        var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Embedded resource '{name}' not found.");

        using (stream)
        {
            return JsonSerializer.Deserialize<Dictionary<int, DayResult>>(stream) ?? [];
        }
    }
}
```

### 3.4 `ConsoleReporter`

- Takes `IAnsiConsole` (DI-injected; `AnsiConsole.Console` in `Program.cs`, `TestConsole` in tests).
- Owns all markup, colors, icons and thresholds as private constants.
- Uses `MarkupLineInterpolated` so interpolated values are escaped automatically.
- Exposes `WriteHeader(puzzle)`, `WritePart(Part part, PartOutcome outcome, TimeSpan elapsed, string? expected)`,
  `WriteNoPuzzles(year, day)`.

### 3.5 `Application`

```csharp
public sealed class Application(
    InputDownloader downloader,
    PuzzleRunner runner,
    ExpectedResults expectedResults,
    ConsoleReporter reporter)
{
    [PrimaryCommand]
    public async Task ExecutePuzzles(ApplicationParameters parameters, [Ignore] CancellationToken ct = default)
    {
        var puzzles = PuzzleRegistry.GetPuzzles(parameters.Year, parameters.Day).ToList();

        if (puzzles.Count == 0)
        {
            reporter.WriteNoPuzzles(parameters.Year, parameters.Day);
            return;
        }

        foreach (var puzzle in puzzles)
        {
            var input = await downloader.ReadOrDownload(puzzle.Year, puzzle.Day, ct);
            var expected = expectedResults.Get(puzzle.Year, puzzle.Day);

            reporter.WriteHeader(puzzle);
            reporter.WritePart(Part.One, RunPart(puzzle, Part.One), ...);
            reporter.WritePart(Part.Two, RunPart(puzzle, Part.Two), ...);
        }
    }
}
```

`Part` becomes an enum (`One`, `Two`) rather than `"Part 1"` strings.

## 4. C# 15 / .NET 11 opportunities in this refactor

| Feature | Where |
| --- | --- |
| **Union types** (`union PartOutcome(...)`) | Replaces the `"Incomplete"` sentinel + `NotImplementedException` protocol |
| **Collection expression arguments** `[with(capacity: ...)]` | If a timed-results list is kept; not needed once timing is a running sum |
| **Collection expressions** `[]` | `Dictionary` fallbacks in `ExpectedResults` |
| **Closed hierarchies** (alternative to union) | Only if outcomes later gain shared behaviour; union is the better fit now |
| **Union `PuzzleResult(int, long, ulong, string)`** | Implemented: `IPuzzle.Part1/Part2` return the union; 123 puzzle files codemodded; exhaustive switch in `PuzzleRunner.Classify` |

Already applied elsewhere during the .NET 11 upgrade (reference): labeled `continue`
(`Year2023/Day05.cs`), collection expression arguments with a comparer (`Year2022/Day15.cs`).

## 5. Phased plan

### Phase 1 — mechanical cleanup (no visible behaviour change) — ✅ implemented

1. Replace `ConcurrentDictionary` with a plain dictionary (or introduce `ExpectedResults` directly).
2. Use `[]` for dictionary fallbacks; fix `LoadResults` to throw a named exception when the
   resource is missing.
3. Escape markup — switch `AnsiConsole.MarkupLine` to interpolated variants with escaping.
4. Add a "no puzzles matched" message.
5. Validate `Iterations >= 1` (clamp or throw in `ApplicationParameters`).
6. Seal `Application`; make helper methods `private`.

Implementation notes (deviations and extras):

- **5** is implemented as `[Range(1, int.MaxValue)]` on `Iterations` — Cocona natively supports
  `System.ComponentModel.DataAnnotations` validation, so `--iterations 0` fails cleanly with
  `Error: Iterations must be at least 1` and exit code 1, without hand-rolled checks.
- **3** escapes the puzzle result via `Markup.Escape` (structural markup stays intact) and uses
  `MarkupLineInterpolated` for the header and the no-puzzles message, so `puzzle.Name` and other
  interpolated values are escaped automatically.
- Extras: `LoadResults` now disposes the manifest stream; `Application.cs` gained a trailing
  newline.

### Phase 2 — structural refactor — ✅ implemented

1. Add `PartOutcome` union + `PartRun`.
2. Extract `PuzzleRunner`, `ExpectedResults`, `ConsoleReporter`; inject `IAnsiConsole`.
3. Register new services in `Program.cs`; shrink `Application` to orchestration.
4. Delete dead code: `PuzzleContainer.FromType`, `PuzzleRegistry.AllPuzzles`, redundant
   `Point<T>.Deconstruct` if still unused.
5. Add tests: runner outcomes (value / empty / not-implemented), timing iterations, reporter
   output via `Spectre.Console.Testing`'s `TestConsole`, `ExpectedResults` cache and error path.

Implementation notes (deviations and extras):

- **Deviation:** `PuzzleRunner` takes a `TimeProvider` (registered as `TimeProvider.System`)
  instead of calling `Stopwatch` directly. This makes the timing tests deterministic — the test
  project uses `FakeTimeProvider` from `Microsoft.Extensions.TimeProvider.Testing` to assert the
  exact averaged elapsed time.
- `NotImplementedException` is caught in `PuzzleRunner` (not `Application`), so the runner is
  total and the orchestrator has no exception handling.
- The union case types are the top-level records `NotImplemented`, `Incomplete`, `PartValue` in
  `AdventOfCode.Execution`; `ConsoleReporter` switches over them exhaustively (no sentinel
  strings anywhere).
- Tests added (21): `Execution/PuzzleRunnerTests` (6), `Execution/ExpectedResultsTests` (4),
  `Presentation/ConsoleReporterTests` (11, including a markup-escaping regression that would throw
  without `Markup.Escape`). New test packages: `Spectre.Console.Testing`,
  `Microsoft.Extensions.TimeProvider.Testing`.
- `Application` shrank to ~39 lines: enumerate → download input → load expected → run both parts
  → report.

### Phase 3 — cross-cutting — ✅ implemented (3.2 evaluated, not adopted)

1. Introduce `PuzzleResult` union for `IPuzzle`; codemod puzzle signatures; simplify tests
   (the `As<int>()` casts remain valid).
2. Reconsider `DayResult` (`Part1`/`Part2` could become a `PartResult?` pair) if Phase 3.1 lands.

Implementation notes:

- Union cases are **`int, long, ulong, string`** — determined from the actual puzzle returns rather
  than the sketch's speculative `uint`/`BigInteger` (no puzzle returns either).
- Codemod: 123 files / 246 signatures `public object Part1|Part2` → `public PuzzleResult`.
- The compiler surfaced **12 helpers that were lazily typed `object`** (plus one `int?` return);
  each was given its real return type (`int`/`long`) — exactly the class of latent sloppiness the
  union is meant to catch. `Day25.PartOne` became `long`; `Day04.Part1` no longer returns `int?`.
- `PuzzleRunner.Classify` is now an exhaustive switch over the union cases, so adding a new case
  type forces a conscious display decision.
- Tests: the 182 `.As<T>()` call sites are unchanged — a one-line test extension
  `PuzzleResultExtensions.As<T>(PuzzleResult)` unwraps the union case (same cast semantics as
  AwesomeAssertions' `As<T>` for `object`). Six call sites that used a raw cast or a direct
  `Should().Be(...)` were updated (`Day15Tests`, `Day06Tests`, `Day07Tests`).
- **3.2 not adopted:** expected results are stored in `results.json` as strings in AoC's answer
  format and the comparison is intentionally textual (that is what AoC validates). A typed
  `PartResult` would require inferring types from string contents and would change comparison
  semantics (e.g. leading zeros), for no practical gain.

## 6. Testing strategy

- New test project references: `Spectre.Console.Testing` (for `TestConsole`).
- `PuzzleRunner`: assert outcomes for `42`, `""`, and a throwing part; assert iteration count and
  average timing shape.
- `ConsoleReporter`: golden-string assertions on `TestConsole` output, including a result
  containing `[` / `]` (regression for the escaping fix).
- `ExpectedResults`: cached second read; missing-resource exception; malformed JSON behaviour.
- Keep existing 422-test suite green (a `Microsoft.Z3` arm64 environment failure existed at the
  time — since resolved, see below).

## 7. Risks and non-goals

- **Output format is user-facing**: keep the current visual format; changes here should be
  deliberate, not incidental. Golden tests in Phase 2 pin it down.
- **Phase 3 touches ~400 puzzle files**; do it as a separate, mechanical commit after Phase 2 is
  merged, and verify with the full suite.
- Non-goal: changing puzzle implementations, the source generator contract, or the CLI surface.
- ~~Known environment issue: `Year2025/Day10Tests.Part2Test` fails on macOS arm64 because
  `Microsoft.Z3.dll` (4.11.2 and 4.12.2 alike) is x64-only.~~ **Resolved**: the `Microsoft.Z3`
  package was replaced with `Z3.Multiplatform` 4.12.2, which ships native binaries for all RIDs
  (`osx-arm64`, `linux-arm64`, …) and an AnyCPU managed assembly. This also removed the x64
  platform auto-detection in Rider that broke test runs on Apple Silicon.

## 8. Acceptance criteria

- [x] `dotnet build -c Release` clean (0 warnings).
- [x] `dotnet test` green — **442 passed / 1 skipped / 0 failed** (after the `Z3.Multiplatform`
      swap; 21 of those are new Phase 2 tests).
- [x] `dotnet run --year 2025 --day 12` output visually unchanged.
- [x] Result containing `[`/`]` renders literally (unit-tested).
- [x] `Application` has a single responsibility; no static `AnsiConsole` calls in it.
- [x] New unit tests cover runner outcomes and reporter escaping.
- [x] `IPuzzle` returns the `PuzzleResult` union; every puzzle return is compile-time checked.
