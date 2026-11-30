namespace AdventOfCode.Solutions.Year2017;

[Description("Inverse Captcha")]
public class Day01 : IPuzzle
{
    public PuzzleResult Part1(string input)
    {
        return Solve(input, 1);
    }

    public PuzzleResult Part2(string input)
    {
        return Solve(input, input.Length / 2);
    }

    private static int Solve(string input, int offset)
    {
        var sum = 0;
        var chars = input.ToCharArray();

        for (int i = 0; i < chars.Length; i++)
        {
            var j = (i + offset) % chars.Length;
            if (chars[i] == chars[j])
            {
                sum += chars[i] - '0';
            }
        }

        return sum;
    }
}