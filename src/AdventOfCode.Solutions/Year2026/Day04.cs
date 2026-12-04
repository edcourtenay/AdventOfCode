namespace AdventOfCode.Solutions.Year2026;

[Description("Perilous Pier")]
public class Day04 : IPuzzle
{
    public PuzzleResult Part1(string input)
    {
        return input.ToLines()
            .Select(CountInstructions)
            .Sum();
    }

    public PuzzleResult Part2(string input)
    {
        return CountInstructions(input.ReplaceLineEndings(""));
    }
    
    public static long CountInstructions(string input)
    {
        var n = input.Length;
        
        nextPeriod: for (int length = 1; length <= n; length++)
        {
            var slot = new char[length];
            
            for (int i = 0; i < n; i++)
            {
                var c = input[i];
                var r = i % length;
                
                switch (c)
                {
                    case '?':
                        continue;
                }
                if (slot[r] is '\0')
                {
                    slot[r] = c;
                }
                else if (slot[r] != c)
                {
                    continue nextPeriod;
                }
            }

            return length;
        }
        
        return n;
    }
}