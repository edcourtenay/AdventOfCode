namespace AdventOfCode.Solutions.Year2018;

[Description("Chronal Calibration")]
public class Day01 : IPuzzle
{
    public PuzzleResult Part1(string input) =>
        ((IEnumerable<int>)input.ToLines(int.Parse)).Sum();

    public PuzzleResult Part2(string input)
    {
        var linkedList = new LinkedList<int>(input.ToLines(int.Parse));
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