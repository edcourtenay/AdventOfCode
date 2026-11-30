namespace AdventOfCode.Solutions.Year2022;

[Description("Tuning Trouble")]
public class Day06 : IPuzzle
{
    public PuzzleResult Part1(string input) => FindMarker(input, 4);

    public PuzzleResult Part2(string input) => FindMarker(input, 14);

    private static int FindMarker(string input, int size)
    {
        var first = input.SlidingWindow(size).Select((chars, index) => new { chars, index })
            .First(arg => arg.chars.Distinct().Count() == size);

        return first.index + size;
    }
}