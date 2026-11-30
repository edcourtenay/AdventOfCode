namespace AdventOfCode.Solutions;

public record PuzzleContainer
{
    public required IPuzzle Puzzle { get; init; }
    public required int Year { get; init; }
    public required int Day { get; init; }
    public required string Name { get; init; }
}
