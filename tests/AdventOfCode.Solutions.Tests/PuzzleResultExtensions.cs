using AdventOfCode.Solutions;

namespace AdventOfCode.Solutions.Tests;

internal static class PuzzleResultExtensions
{
    /// <summary>
    /// Unwraps the <see cref="PuzzleResult"/> case to the requested type, mirroring
    /// AwesomeAssertions' <c>As&lt;T&gt;</c> for plain <see cref="object"/> results.
    /// </summary>
    public static T As<T>(this PuzzleResult result) => (T)result.Value!;
}
