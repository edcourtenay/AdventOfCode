using AdventOfCode.Execution;
using AdventOfCode.Presentation;
using AdventOfCode.Solutions;
using Cocona;

namespace AdventOfCode;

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

        var totalElapsed = TimeSpan.Zero;

        foreach (var puzzle in puzzles)
        {
            // AoC inputs may end with a line break; strip it (and any CRs) before handing the
            // input to a puzzle. Only line endings are removed: trailing spaces can be
            // significant (e.g. the column pivot in 2025 day 6).
            var input = (await downloader.ReadOrDownload(puzzle.Year, puzzle.Day, ct)).TrimEnd('\r', '\n');
            var expected = expectedResults.Get(puzzle.Year, puzzle.Day);

            reporter.WriteHeader(puzzle);

            var part1 = runner.Run(p => p.Part1(input), puzzle.Puzzle, parameters.Iterations);
            reporter.WritePart(Part.One, part1, expected?.Part1, parameters.HideResults);
            totalElapsed += part1.Elapsed;

            var part2 = runner.Run(p => p.Part2(input), puzzle.Puzzle, parameters.Iterations);
            reporter.WritePart(Part.Two, part2, expected?.Part2, parameters.HideResults);
            totalElapsed += part2.Elapsed;
        }

        if (puzzles.Count > 1)
        {
            reporter.WriteSummary(puzzles.Count, totalElapsed);
        }
    }
}
