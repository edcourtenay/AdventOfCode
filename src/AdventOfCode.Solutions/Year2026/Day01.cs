
using System.Numerics;

namespace AdventOfCode.Solutions.Year2026;

[Description("Dusty Shed")]
public class Day01 : IPuzzle 
{
    public PuzzleResult Part1(string input)
    {
        return Calculate<int>(input, Enumerable.OrderByDescending);
    }
    
    public PuzzleResult Part2(string input)
    {
        return Calculate<int>(input, Enumerable.OrderBy);
    }
    
    private static T Calculate<T>(string input, Func<IEnumerable<IGrouping<T, T>>, Func<IGrouping<T, T>, int>, IOrderedEnumerable<IGrouping<T, T>>> func) where T : INumber<T>
    {
        return func(input.ParseLines<T>().GroupBy(x => x), x => x.Count())
            .Take(3)
            .Aggregate(T.One, (acc, item) => acc * item.Key);
    }
}