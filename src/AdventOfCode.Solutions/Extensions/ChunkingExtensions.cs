namespace AdventOfCode.Solutions.Extensions;

/// <summary>
/// Provides extension methods for breaking sequences into chunks delimited by a predicate.
/// </summary>
public static class ChunkingExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// Splits the sequence into chunks that each end with the first element matching <paramref name="predicate"/>.
        /// </summary>
        /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <param name="source">The sequence to split.</param>
        /// <param name="predicate">A function that identifies chunk-separating elements.</param>
        /// <param name="dropChunkSeparator">
        /// <see langword="true"/> (default) to exclude the separator element from the chunk it terminates;
        /// <see langword="false"/> to include it as the final element of its chunk.
        /// </param>
        /// <returns>
        /// A sequence of chunks, each materialized as a <see cref="List{T}"/>. Each chunk ends at (and,
        /// by default, excludes) an element matching <paramref name="predicate"/>. A trailing chunk without
        /// a terminating separator is still yielded.
        /// </returns>
        /// <remarks>
        /// Chunks are eagerly materialized so they can be enumerated independently of the source.
        /// </remarks>
        public IEnumerable<IEnumerable<T>> ChunkBy(Func<T, bool> predicate, bool dropChunkSeparator = true)
        {
            using var enumerator = source.GetEnumerator();

            while (enumerator.MoveNext())
                yield return TakeUntilPredicate(enumerator, predicate, dropChunkSeparator).ToList();
        }

        /// <summary>
        /// Groups the elements of the sequence into subsequences, each terminated by an element
        /// matching <paramref name="predicate"/> (the separator element is excluded).
        /// </summary>
        /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <param name="source">The sequence to split.</param>
        /// <param name="predicate">A function that identifies subsequence-separating elements.</param>
        /// <returns>
        /// A sequence of subsequences, each materialized as a <see cref="List{T}"/>, with separators removed.
        /// </returns>
        /// <remarks>Equivalent to <see cref="ChunkBy"/> with <c>dropChunkSeparator: true</c>.</remarks>
        public IEnumerable<IEnumerable<T>> ToSequences(Func<T, bool> predicate)
        {
            using var enumerator = source.GetEnumerator();

            while (enumerator.MoveNext())
                yield return TakeUntilPredicate(enumerator, predicate, dropSeparator: true).ToList();
        }
    }

    /// <summary>
    /// Yields elements from the enumerator's current position until (and optionally including) the
    /// first element matching <paramref name="predicate"/>, leaving the enumerator positioned on that element.
    /// </summary>
    private static IEnumerable<T> TakeUntilPredicate<T>(IEnumerator<T> enumerator, Func<T, bool> predicate, bool dropSeparator)
    {
        do
        {
            var current = enumerator.Current;
            var matches = predicate(current);

            if (!matches || !dropSeparator)
                yield return current;

            if (matches)
                yield break;
        } while (enumerator.MoveNext());
    }
}
