namespace AdventOfCode.Solutions.Year2020;

[Description("Report Repair")]
public class Day01 : IPuzzle
{
    public PuzzleResult Part1(string input)
    {
        return Solve(input, 2);
    }

    public PuzzleResult Part2(string input)
    {
        return Solve(input, 3);
    }

    private static int Solve(string input, int width)
    {
        var lines = input.ToLines(int.Parse).ToArray();

        return lines
            .Combinations(width)
            .First(ints => ((IEnumerable<int>)ints).Sum() == 2020)
            .Aggregate((i, j) => i * j);
    }
}