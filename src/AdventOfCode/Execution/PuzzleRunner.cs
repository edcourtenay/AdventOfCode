using AdventOfCode.Solutions;

namespace AdventOfCode.Execution;

public sealed class PuzzleRunner(TimeProvider timeProvider)
{
    // The part runs in up to this many batches and the fastest batch average is reported,
    // so JIT compilation, GC pauses and scheduling noise don't distort the measurement.
    // (The JIT's fastest tier only arrives after thousands of calls, so steady-state
    // comparisons still need a large iteration count.)
    private const int MaxBatches = 10;

    public PartRun Run(Func<IPuzzle, PuzzleResult> part, IPuzzle puzzle, int iterations)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iterations);

        var batchCount = Math.Min(iterations, MaxBatches);
        var baseSize = iterations / batchCount;
        var extra = iterations % batchCount;

        var fastest = TimeSpan.MaxValue;
        PuzzleResult result = string.Empty;

        for (var batch = 0; batch < batchCount; batch++)
        {
            var size = baseSize + (batch < extra ? 1 : 0);

            var start = timeProvider.GetTimestamp();
            try
            {
                for (var i = 0; i < size; i++)
                {
                    result = part(puzzle);
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                // Report the failure as a part outcome instead of letting it abort the run,
                // so one broken solution doesn't stop the remaining puzzles.
                return new PartRun(new PartFailed(exception), TimeSpan.Zero);
            }

            var perIteration = timeProvider.GetElapsedTime(start) / size;
            fastest = perIteration < fastest ? perIteration : fastest;
        }

        return new PartRun(Classify(result), fastest);
    }

    private static PartOutcome Classify(PuzzleResult result) =>
        result switch
        {
            string s => new PartValue(s),
            int i => new PartValue(i.ToString()),
            long l => new PartValue(l.ToString()),
            ulong u => new PartValue(u.ToString()),
            PartStatus status => status
        };
}
