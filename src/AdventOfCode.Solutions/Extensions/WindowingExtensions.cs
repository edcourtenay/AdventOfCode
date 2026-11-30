namespace AdventOfCode.Solutions.Extensions;

/// <summary>
/// Provides extension methods for windowing operations over sequences: non-overlapping windows,
/// sliding windows, and consecutive pairs.
/// </summary>
public static class WindowingExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// Divides the sequence into consecutive non-overlapping windows of exactly <paramref name="size"/> elements.
        /// </summary>
        /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <param name="source">The sequence to divide into windows.</param>
        /// <param name="size">The number of elements per window. Must be at least 1.</param>
        /// <param name="allowPartialWindow">
        /// <see langword="true"/> to also yield a final, shorter window when the sequence length is not
        /// an exact multiple of <paramref name="size"/>; <see langword="false"/> (default) to drop it.
        /// </param>
        /// <returns>
        /// A sequence of windows, each a <see cref="Queue{T}"/> containing exactly <paramref name="size"/>
        /// elements (or fewer, for a partial final window). The returned windows are never mutated after
        /// being yielded, so they are safe to retain.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is less than 1.</exception>
        public IEnumerable<IEnumerable<T>> Window(int size, bool allowPartialWindow = false)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);

            return WindowCore(source, size, allowPartialWindow);
        }

        private static IEnumerable<IEnumerable<T>> WindowCore(IEnumerable<T> sequence, int size, bool allowPartialWindow)
        {
            using var enumerator = sequence.GetEnumerator();
            var queue = new Queue<T>();

            while (enumerator.MoveNext())
            {
                queue.Enqueue(enumerator.Current);

                if (queue.Count == size)
                {
                    yield return queue;
                    queue = new Queue<T>();
                }
            }

            if (allowPartialWindow && queue.Count > 0)
                yield return queue;
        }

        /// <summary>
        /// Returns all overlapping windows of exactly <paramref name="size"/> consecutive elements,
        /// advancing one element at a time.
        /// </summary>
        /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <param name="source">The sequence to slide the window over.</param>
        /// <param name="size">The number of elements per window. Must be at least 1.</param>
        /// <returns>
        /// A sequence of windows, each an array of exactly <paramref name="size"/> elements.
        /// Fewer windows than <paramref name="size"/> elements exist in the sequence result in an empty result.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is less than 1.</exception>
        public IEnumerable<IEnumerable<T>> SlidingWindow(int size)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);

            return SlidingWindowCore(source, size);
        }

        private static IEnumerable<IEnumerable<T>> SlidingWindowCore(IEnumerable<T> sequence, int size)
        {
            using var enumerator = sequence.GetEnumerator();
            var queue = new Queue<T>();

            while (enumerator.MoveNext())
            {
                queue.Enqueue(enumerator.Current);

                if (queue.Count < size)
                    continue;

                if (queue.Count > size)
                    queue.Dequeue();

                yield return queue.ToArray();
            }
        }

        /// <summary>
        /// Returns tuples of consecutive element pairs from the sequence.
        /// </summary>
        /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <param name="source">The sequence to pair.</param>
        /// <returns>
        /// A sequence of <c>(First, Second)</c> tuples where each tuple contains an element and its
        /// immediate successor. Sequences with fewer than two elements yield no pairs.
        /// </returns>
        public IEnumerable<(T First, T Second)> Pairwise()
        {
            using var enumerator = source.GetEnumerator();

            if (!enumerator.MoveNext())
                yield break;

            var previous = enumerator.Current;
            while (enumerator.MoveNext())
            {
                yield return (previous, enumerator.Current)!;
                previous = enumerator.Current;
            }
        }
    }
}
