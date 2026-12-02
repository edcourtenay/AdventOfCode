using System.ComponentModel.DataAnnotations;

using Cocona;

using JetBrains.Annotations;

namespace AdventOfCode;

[UsedImplicitly]
public record ApplicationParameters : ICommandParameterSet
{
    [Option(Description = "Year to run")]
    [HasDefaultValue]
    public required int Year { get; init; } = DateTime.Today switch
    {
        { Month: >= 1 and <= 11, Year: var currentYear } => currentYear - 1,
        { Year: var currentYear } => currentYear
    };

    [Option(Description = "Day to run, or blank for all available days for a year")]
    [HasDefaultValue]
    public int? Day { get; init; }

    [Option(Description = "Number of times to run each puzzle; timing reports the fastest of up to 10 batches")]
    [HasDefaultValue]
    [Range(1, int.MaxValue, ErrorMessage = "Iterations must be at least 1")]
    public int Iterations { get; init; } = 10;

    [Option(Description = "Hide results from runs")]
    public bool HideResults { get; init; } = false;
}