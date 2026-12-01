namespace AdventOfCode.Solutions.Year2018;

[Description("Chronal Calibration")]
public class Day01 : IPuzzle
{
    public PuzzleResult Part1(string input) =>
        input.ParseLines<int>().Sum();

    public PuzzleResult Part2(string input)
    {
        var linkedList = new LinkedList<int>(input.ParseLines<int>());
        var set = new HashSet<int>();
        var sum = 0;

        var node = linkedList.First;
        while (true)
        {
            sum += node!.Value;
            if (!set.Add(sum))
                return sum;

            node = node.NextOrFirst();
        }
    }
}