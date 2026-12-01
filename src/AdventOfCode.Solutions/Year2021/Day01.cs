namespace AdventOfCode.Solutions.Year2021;

[Description("Sonar Sweep")]
public class Day01 : IPuzzle
{
    public PuzzleResult Part1(string input)
    {
        return input
            .ParseLines<int>()
            .Pairwise()
            .Count(tuple => tuple.Second > tuple.First);
    }

    public PuzzleResult Part2(string input)
    {
        return input
            .ParseLines<int>()
            .SlidingWindow(3)
            .Select(ints => ints.Sum())
            .Pairwise()
            .Count(tuple => tuple.Second > tuple.First);
    }
}