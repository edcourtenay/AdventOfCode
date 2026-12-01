namespace AdventOfCode.Solutions.Year2026;

[Description("Dusty Shed")]
public class Day01 : IPuzzle 
{
    public PuzzleResult Part1(string input)
    {
        return PuzzleResult(input, Enumerable.OrderByDescending);
    }
    
    public PuzzleResult Part2(string input)
    {
        return PuzzleResult(input, Enumerable.OrderBy);
    }
    
    private static PuzzleResult PuzzleResult(string input, Func<IEnumerable<IGrouping<int, int>>, Func<IGrouping<int, int>, int>, IOrderedEnumerable<IGrouping<int, int>>> func)
    {
        var sum = func(((int[])[.. input.ParseLines<int>()]).GroupBy(x => x), x => x.Count())
            .Take(3)
            .Aggregate(1, (acc, item) => acc * item.Key);    
        
        return sum;
    }
}