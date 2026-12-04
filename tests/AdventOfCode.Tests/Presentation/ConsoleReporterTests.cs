using AdventOfCode.Execution;
using AdventOfCode.Presentation;
using AdventOfCode.Solutions;

using Spectre.Console.Testing;

namespace AdventOfCode.Tests.Presentation;

public class ConsoleReporterTests
{
    private readonly TestConsole _console = new();
    private readonly ConsoleReporter _sut;

    public ConsoleReporterTests() => _sut = new ConsoleReporter(_console);

    [Fact]
    public void WritePartShowsValueAndSuccessStatus()
    {
        _sut.WritePart(Part.One, new PartRun(new PartValue("42"), TimeSpan.FromMilliseconds(3)), "42", hideResult: false);

        _console.Output.Should().Contain("Part 1").And.Contain("42").And.Contain("✓");
    }

    [Fact]
    public void WritePartShowsFailureStatusForMismatch()
    {
        _sut.WritePart(Part.One, new PartRun(new PartValue("41"), TimeSpan.Zero), "42", hideResult: false);

        _console.Output.Should().Contain("✕");
    }

    [Fact]
    public void WritePartShowsUnknownStatusWhenNoExpectedResult()
    {
        _sut.WritePart(Part.Two, new PartRun(new PartValue("42"), TimeSpan.Zero), null, hideResult: false);

        _console.Output.Should().Contain("‽");
    }

    [Fact]
    public void WritePartShowsNotImplementedWithoutTiming()
    {
        _sut.WritePart(Part.Two, new PartRun(new NotImplemented(), TimeSpan.Zero), null, hideResult: false);

        _console.Lines.Should().ContainSingle().Which.Should().Be("\tPart 2: Not Implemented");
    }

    [Fact]
    public void WritePartShowsNotSetWithoutTiming()
    {
        _sut.WritePart(Part.Two, new PartRun(new PartNotSet(), TimeSpan.Zero), null, hideResult: false);

        _console.Lines.Should().ContainSingle().Which.Should().Be("\tPart 2: Not Set");
    }

    [Fact]
    public void WritePartShowsMicrosecondsForSubMillisecondTiming()
    {
        _sut.WritePart(Part.One, new PartRun(new PartValue("42"), TimeSpan.FromMicroseconds(250)), "42", hideResult: false);

        _console.Output.Should().Contain("250.00μs");
    }

    [Fact]
    public void WritePartShowsNanosecondsForSubMicrosecondTiming()
    {
        _sut.WritePart(Part.One, new PartRun(new PartValue("42"), TimeSpan.FromTicks(5)), "42", hideResult: false);

        _console.Output.Should().Contain("500ns");
    }

    [Fact]
    public void WritePartHidesResultWhenRequested()
    {
        _sut.WritePart(Part.One, new PartRun(new PartValue("42"), TimeSpan.Zero), "42", hideResult: true);

        _console.Output.Should().Contain("✓").And.NotContain("42");
    }

    [Fact]
    public void WritePartEscapesMarkupInResult()
    {
        _sut.WritePart(Part.One, new PartRun(new PartValue("a[b]c"), TimeSpan.Zero), null, hideResult: false);

        _console.Output.Should().Contain("a[b]c");
    }

    [Fact]
    public void WritePartShowsFailureForFailedPart()
    {
        _sut.WritePart(Part.One, new PartRun(new PartFailed(new InvalidOperationException("boom")), TimeSpan.Zero), null, hideResult: false);

        _console.Output.Should().Contain("Failed").And.Contain("InvalidOperationException: boom");
    }

    [Fact]
    public void WritePartShowsExceptionDetailsUnderneathFailedPart()
    {
        var error = CaptureException();

        _sut.WritePart(Part.One, new PartRun(new PartFailed(error), TimeSpan.Zero), null, hideResult: false);

        _console.Output.Should().Contain("System.InvalidOperationException: boom").And.Contain("   at ");
    }

    [Fact]
    public void WritePartEscapesMarkupInFailureMessage()
    {
        _sut.WritePart(Part.One, new PartRun(new PartFailed(new Exception("Expected [42]")), TimeSpan.Zero), null, hideResult: false);

        _console.Output.Should().Contain("Expected [42]");
    }

    [Fact]
    public void WriteSummaryShowsTotalTimeAcrossPuzzles()
    {
        _sut.WriteSummary(12, TimeSpan.FromMilliseconds(1234.56));

        _console.Output.Should().Contain("Total").And.Contain("1.23s").And.Contain("12 puzzles");
    }

    [Fact]
    public void WriteHeaderShowsPuzzleDetails()
    {
        var puzzle = new PuzzleContainer
        {
            Puzzle = new StubPuzzle(),
            Year = 2025,
            Day = 12,
            Name = "Christmas Tree Farm"
        };

        _sut.WriteHeader(puzzle);

        _console.Output.Should().Contain("2025 Day 12").And.Contain("Christmas Tree Farm");
    }

    [Fact]
    public void WriteNoPuzzlesShowsYearAndDayWhenDayProvided()
    {
        _sut.WriteNoPuzzles(2025, 13);

        _console.Output.Should().Contain("No puzzles found for year 2025 day 13.");
    }

    [Fact]
    public void WriteNoPuzzlesShowsYearOnlyWhenDayOmitted()
    {
        _sut.WriteNoPuzzles(9999, null);

        _console.Output.Should().Contain("No puzzles found for year 9999.");
    }

    [Fact]
    public void WriteInputErrorShowsYearDayAndReason()
    {
        _sut.WriteInputError(new InputError.Unavailable(2026, 4, "404 (Not Found)"));

        _console.Output.Should().Contain("Could not load input for 2026 day 04").And.Contain("404 (Not Found)");
    }

    private static Exception CaptureException()
    {
        try
        {
            throw new InvalidOperationException("boom");
        }
        catch (Exception exception)
        {
            return exception;
        }
    }
}
