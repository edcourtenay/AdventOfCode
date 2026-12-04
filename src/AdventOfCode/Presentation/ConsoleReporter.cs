using AdventOfCode.Execution;
using AdventOfCode.Solutions;
using Spectre.Console;

namespace AdventOfCode.Presentation;

public sealed class ConsoleReporter(IAnsiConsole console)
{
    private const string UnknownStatusIcon = "[purple]‽[/]";
    private const string SuccessStatusIcon = "[green]✓[/]";
    private const string FailureStatusIcon = "[red]✕[/]";
    private const string NotImplementedText = "[purple]Not Implemented[/]";
    private const string NotSetText = "[grey]Not Set[/]";
    private const double SlowThresholdMilliseconds = 1000;
    private const double MediumThresholdMilliseconds = 500;

    public void WriteHeader(PuzzleContainer puzzle) =>
        console.MarkupLineInterpolated($"[bold]{puzzle.Year:0000} Day {puzzle.Day:00}[/]: [link=https://adventofcode.com/{puzzle.Year}/day/{puzzle.Day}][dim]{puzzle.Name}[/][/]");

    public void WriteNoPuzzles(int year, int? day)
    {
        var target = day is { } value ? $"year {year:0000} day {value:00}" : $"year {year:0000}";

        console.MarkupLineInterpolated($"[yellow]No puzzles found for {target}.[/]");
    }

    public void WriteInputError(InputError error) =>
        console.MarkupLineInterpolated(error switch
        {
            InputError.Unavailable unavailable =>
                $"[red]Could not load input for {unavailable.Year:0000} day {unavailable.Day:00}: {unavailable.Reason}[/]"
        });

    public void WritePart(Part part, PartRun run, string? expected, bool hideResult)
    {
        var label = $"\t[bold]Part {(int)part}[/]";

        var line = run.Outcome switch
        {
            PartNotSet => $"{label}: {NotSetText}",
            NotImplemented => $"{label}: {NotImplementedText}",
            PartValue value => $"{label}: {FormatTiming(run.Elapsed)} [cyan]{DisplayText(value, hideResult)}[/] {StatusIcon(expected, run.Outcome)}",
            PartFailed failure => $"{label}: {FormatFailure(failure)}"
        };

        console.MarkupLine(line);

        if (run.Outcome is PartFailed failed)
        {
            WriteExceptionDetails(failed.Error);
        }
    }

    public void WriteSummary(int puzzles, TimeSpan elapsed) =>
        console.MarkupLine($"\n[bold]Total[/]: [bold]{GetTimeDisplay(elapsed).Trim()}[/] across {puzzles} puzzles");

    private void WriteExceptionDetails(Exception error)
    {
        foreach (var traceLine in error.ToString().Split('\n'))
        {
            console.MarkupLine($"\t[dim]{Markup.Escape(traceLine.TrimEnd('\r'))}[/]");
        }
    }

    private static string DisplayText(PartValue value, bool hideResult) =>
        hideResult ? "" : Markup.Escape(value.Text);

    private static string FormatFailure(PartFailed failure) =>
        $"[red]Failed: {Markup.Escape(failure.Error.GetType().Name)}: {Markup.Escape(failure.Error.Message)}[/]";

    private static string StatusIcon(string? expected, PartOutcome outcome) =>
        outcome switch
        {
            PartNotSet => "",
            NotImplemented => "",
            PartFailed => "",
            PartValue value => expected switch
            {
                null => UnknownStatusIcon,
                _ when expected == value.Text => SuccessStatusIcon,
                _ => FailureStatusIcon
            }
        };

    private static string FormatTiming(TimeSpan elapsed) => $"[[{FormatTime(elapsed)}]]";

    private static string FormatTime(TimeSpan elapsed) => $"[{GetTimeColor(elapsed)}]{GetTimeDisplay(elapsed),12}[/]";

    private static string GetTimeColor(TimeSpan elapsed) =>
        elapsed.TotalMilliseconds switch
        {
            > SlowThresholdMilliseconds => "red",
            > MediumThresholdMilliseconds => "yellow",
            _ => "green"
        };

    private static string GetTimeDisplay(TimeSpan elapsed) =>
        elapsed switch
        {
            { TotalSeconds: >= 1 } => $"{elapsed.TotalSeconds:#,##0.00}s ",
            { TotalMilliseconds: >= 1 } => $"{elapsed.TotalMilliseconds:#,##0.00}ms",
            { TotalMicroseconds: >= 1 } => $"{elapsed.TotalMicroseconds:N2}μs",
            _ => $"{elapsed.TotalNanoseconds:N0}ns"
        };
}
