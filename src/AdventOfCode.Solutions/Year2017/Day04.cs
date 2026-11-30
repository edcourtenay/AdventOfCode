namespace AdventOfCode.Solutions.Year2017;

[Description("High-Entropy Passphrases")]
public class Day04 : IPuzzle
{
    private static readonly Func<string, string> SortWord = word =>
        new string(word.ToCharArray().OrderBy(c => c).ToArray());

    public PuzzleResult Part1(string input)
    {
        return input
            .ToLines()
            .Count(s => ValidateLine(s, word => word));
    }

    public PuzzleResult Part2(string input)
    {
        return input
            .ToLines()
            .Count(s => ValidateLine(s, SortWord));
    }

    public bool ValidateLine(string input, Func<string, string> selector)
    {
        var words = input.Split(' ')
            .Select(selector)
            .ToArray();

        return words.Distinct().Count() == words.Length;
    }
}