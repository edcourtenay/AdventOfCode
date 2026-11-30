namespace AdventOfCode.Solutions.Extensions;

/// <summary>
/// Provides extension methods for single-pass aggregation operations that combine
/// minimum and maximum computation.
/// </summary>
public static class AggregationExtensions
{
    extension<T>(IEnumerable<T> source) where T : IComparable<T>
    {
        /// <summary>
        /// Finds the minimum and maximum elements of the sequence in a single pass,
        /// using the default comparer for <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <param name="source">A non-empty sequence of values.</param>
        /// <returns>A tuple containing the smallest (<c>Min</c>) and largest (<c>Max</c>) elements.</returns>
        /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> is empty.</exception>
        /// <remarks>
        /// Equivalent to calling <see cref="Enumerable.Min{TSource}(IEnumerable{TSource})"/> and
        /// <see cref="Enumerable.Max{TSource}(IEnumerable{TSource})"/> separately, but enumerates the
        /// sequence only once.
        /// </remarks>
        public (T Min, T Max) MinMax() => MinMax(source, Comparer<T>.Default);
    }

    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// Finds the minimum and maximum elements of the sequence in a single pass,
        /// using the specified <see cref="IComparer{T}"/>.
        /// </summary>
        /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <param name="source">A non-empty sequence of values.</param>
        /// <param name="comparer">The comparer used to order elements.</param>
        /// <returns>A tuple containing the smallest (<c>Min</c>) and largest (<c>Max</c>) elements.</returns>
        /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> is empty.</exception>
        /// <remarks>Enumerates the sequence exactly once.</remarks>
        public (T Min, T Max) MinMax(IComparer<T> comparer)
        {
            using var enumerator = source.GetEnumerator();

            if (!enumerator.MoveNext())
                throw new InvalidOperationException("Sequence contains no elements.");

            var min = enumerator.Current;
            var max = enumerator.Current;

            while (enumerator.MoveNext())
            {
                var current = enumerator.Current;
                if (comparer.Compare(current, min) < 0)
                    min = current;
                if (comparer.Compare(current, max) > 0)
                    max = current;
            }

            return (min, max);
        }

        /// <summary>
        /// Projects each element via <paramref name="selector"/> and returns both the smallest and
        /// largest projected values in a single pass.
        /// </summary>
        /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <typeparam name="TValue">The type of the projected values, which must be comparable.</typeparam>
        /// <param name="source">A non-empty sequence of values.</param>
        /// <param name="selector">A transform function applied to each element before comparison.</param>
        /// <returns>
        /// A tuple containing the smallest (<c>Min</c>) and largest (<c>Max</c>) <b>projected</b> values.
        /// The source elements that produced them are not returned.
        /// </returns>
        /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> is empty.</exception>
        /// <remarks>
        /// Unlike <see cref="Enumerable.MinBy{TSource,TKey}(IEnumerable{TSource}, Func{TSource,TKey})"/>,
        /// this method returns the projected values themselves, not the source elements that produced them.
        /// </remarks>
        public (TValue Min, TValue Max) MinMaxBy<TValue>(Func<T, TValue> selector) where TValue : IComparable<TValue>
        {
            using var enumerator = source.GetEnumerator();

            if (!enumerator.MoveNext())
                throw new InvalidOperationException("Sequence contains no elements.");

            var min = selector(enumerator.Current);
            var max = min;

            while (enumerator.MoveNext())
            {
                var value = selector(enumerator.Current);

                if (Comparer<TValue>.Default.Compare(value, min) < 0)
                    min = value;
                if (Comparer<TValue>.Default.Compare(value, max) > 0)
                    max = value;
            }

            return (min, max);
        }
    }
}
