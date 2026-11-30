using AdventOfCode.Solutions;

namespace AdventOfCode.Execution;

public sealed class PuzzleRunner(TimeProvider timeProvider)
{
    public PartRun Run(Func<IPuzzle, PuzzleResult> part, IPuzzle puzzle, int iterations)
    {
        try
        {
            var totalMicroseconds = 0d;
            PuzzleResult result = string.Empty;

            for (var i = 0; i < iterations; i++)
            {
                var start = timeProvider.GetTimestamp();
                result = part(puzzle);
                totalMicroseconds += timeProvider.GetElapsedTime(start).TotalMicroseconds;
            }

            return new PartRun(Classify(result), TimeSpan.FromMicroseconds(totalMicroseconds / iterations));
        }
        catch (NotImplementedException)
        {
            return new PartRun(new NotImplemented(), TimeSpan.Zero);
        }
    }

    private static PartOutcome Classify(PuzzleResult result) =>
        result switch
        {
            string s when string.IsNullOrEmpty(s) => new Incomplete(),
            string s => new PartValue(s),
            int i => new PartValue(i.ToString()),
            long l => new PartValue(l.ToString()),
            ulong u => new PartValue(u.ToString())
        };
}
