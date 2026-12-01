namespace AdventOfCode.Solutions.Year2022;

[Description("Calorie Counting")]
public class Day01 : IPuzzle
{
    public PuzzleResult Part1(string input)
    {
        return Solve(input, 1);
    }

    public PuzzleResult Part2(string input)
    {
        return Solve(input, 3);
    }

    private static int Solve(string input, int topCount)
    {
        return input.ToLines().ChunkBy((Func<string, bool>)string.IsNullOrEmpty)
            .Select(set => set.Select(int.Parse).Sum())
            .OrderDescending().Take(topCount).Sum();
    }
}