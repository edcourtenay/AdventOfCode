using System.Numerics;
using System.Runtime.CompilerServices;

namespace AdventOfCode.Solutions.Extensions;

/// <summary>
/// Provides extension methods for interval arithmetic over inclusive
/// <c>(from, to)</c> ranges of binary integer types: containment, intersection,
/// subtraction, and merging.
/// </summary>
public static class RangeExtensions
{
    extension<T>((T from, T to) range) where T : IBinaryInteger<T>
    {
        /// <summary>
        /// Determines whether <paramref name="value"/> lies within the inclusive range.
        /// </summary>
        /// <typeparam name="T">The integer type of the range bounds and value.</typeparam>
        /// <param name="range">The inclusive range to test against.</param>
        /// <param name="value">The value to locate.</param>
        /// <returns><see langword="true"/> if <paramref name="from"/> ≤ <paramref name="value"/> ≤ <paramref name="to"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(T value)
        {
            return range.from <= value && value <= range.to;
        }

        /// <summary>
        /// Determines whether this range and <paramref name="other"/> share at least one point.
        /// </summary>
        /// <typeparam name="T">The integer type of the range bounds.</typeparam>
        /// <param name="range">The first range.</param>
        /// <param name="other">The second range.</param>
        /// <returns>
        /// <see langword="true"/> if the ranges overlap (bounds are inclusive, so adjacent ranges
        /// such as <c>(1,2)</c> and <c>(3,4)</c> do not intersect).
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Intersects((T from, T to) other)
        {
            return range.from <= other.to && other.from <= range.to;
        }

        /// <summary>
        /// Subtracts <paramref name="exclude"/> from this range, yielding zero, one, or two
        /// remaining pieces.
        /// </summary>
        /// <typeparam name="T">The integer type of the range bounds.</typeparam>
        /// <param name="range">The range to subtract from.</param>
        /// <param name="exclude">The range to remove.</param>
        /// <returns>
        /// The portions of <paramref name="range"/> not covered by <paramref name="exclude"/>:
        /// the original range when there is no overlap; nothing when <paramref name="exclude"/>
        /// covers it entirely; otherwise the left piece, the right piece, or both.
        /// </returns>
        /// <remarks>Allocation-free; yields tuples directly.</remarks>
        public IEnumerable<(T from, T to)> ExcludeRange((T from, T to) exclude)
        {
            // Fast path without allocations: subtract a single exclude from a single range
            var (rf, rt) = range;
            var (ef, et) = exclude;

            // No intersection
            if (et < rf || ef > rt)
            {
                yield return (rf, rt);
                yield break;
            }

            // Exclude fully covers the range -> nothing remains
            if (ef <= rf && et >= rt)
            {
                yield break;
            }

            // Left piece
            if (ef > rf)
            {
                var leftTo = T.Min((ef - T.One), rt);
                if (rf <= leftTo)
                    yield return (rf, leftTo);
            }

            // Right piece
            if (et < rt)
            {
                var rightFrom = T.Max((et + T.One), rf);
                if (rightFrom <= rt)
                    yield return (rightFrom, rt);
            }
        }

        /// <summary>
        /// Returns the inclusive length of the range: <c>to - from + 1</c>.
        /// </summary>
        /// <typeparam name="T">The integer type of the range bounds.</typeparam>
        /// <param name="range">The inclusive range to measure.</param>
        /// <returns>The number of integer values the range spans.</returns>
        /// <remarks>
        /// May overflow for very wide ranges of small integer types (e.g. ranges spanning most of <see cref="sbyte"/>).
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T RangeLength()
        {
            return range.to - range.from + T.One;
        }
    }

    extension<T>(IEnumerable<(T from, T to)> source) where T : IBinaryInteger<T>
    {
        /// <summary>
        /// Subtracts a single range from every range in the sequence.
        /// </summary>
        /// <typeparam name="T">The integer type of the range bounds.</typeparam>
        /// <param name="source">The sequence of ranges to subtract from.</param>
        /// <param name="exclude">The range to remove from each.</param>
        /// <returns>The remaining pieces of each source range after subtraction.</returns>
        /// <seealso cref="ExcludeRanges"/>
        public IEnumerable<(T from, T to)> ExcludeRange((T from, T to) exclude)
        {
            return source.ExcludeRanges(exclude.ToEnumerable());
        }

        /// <summary>
        /// Subtracts a set of exclusion ranges from a set of source ranges.
        /// </summary>
        /// <typeparam name="T">The integer type of the range bounds.</typeparam>
        /// <param name="source">The sequence of ranges to subtract from.</param>
        /// <param name="exclude">The ranges to remove.</param>
        /// <returns>
        /// All portions of the source ranges not covered by any exclusion range,
        /// produced in ascending order of <c>from</c>. Overlapping source or exclusion ranges
        /// are handled correctly.
        /// </returns>
        /// <remarks>
        /// Inputs are materialized once and sorted internally on copies — caller-supplied
        /// arrays are never mutated. Uses a two-pointer sweep over the sorted ranges.
        /// </remarks>
        public IEnumerable<(T from, T to)> ExcludeRanges(IEnumerable<(T from, T to)> exclude)
        {
            // Materialize and sort inputs once to avoid repeated enumerations, allocations,
            // and mutating a caller-supplied array in place
            var srcArr = source.ToArray();
            var exArr = exclude.ToArray();

            if (srcArr.Length == 0)
                yield break;

            if (exArr.Length == 0)
            {
                for (int k = 0; k < srcArr.Length; k++)
                    yield return srcArr[k];
                yield break;
            }

            Array.Sort(srcArr, static (a, b) => a.from.CompareTo(b.from));
            Array.Sort(exArr, static (a, b) => a.from.CompareTo(b.from));

            int j = 0; // index into exArr
            for (int i = 0; i < srcArr.Length; i++)
            {
                var (sf, st) = srcArr[i];
                var start = sf;
                var end = st;

                // Skip all excludes that end before current start
                while (j < exArr.Length && exArr[j].to < start)
                    j++;

                int jj = j;
                var covered = false;
                while (jj < exArr.Length && exArr[jj].from <= end)
                {
                    var (ef, et) = exArr[jj];

                    // Left piece before this exclude
                    if (ef > start)
                    {
                        var leftTo = T.Min(ef - T.One, end);
                        if (start <= leftTo)
                            yield return (start, leftTo);
                    }

                    // If this exclude reaches or passes the end, the remainder is fully covered
                    if (et >= end)
                    {
                        covered = true;
                        break;
                    }

                    // Move start to the right of the exclude (safe: et < end ensures no overflow on +1)
                    var s = et + T.One;
                    if (s > start)
                        start = s;

                    if (start > end)
                        break;

                    jj++;
                }

                if (!covered && start <= end)
                    yield return (start, end);
            }
        }

        /// <summary>
        /// Merges overlapping and adjacent ranges into their minimal disjoint cover,
        /// ordered by <c>from</c>.
        /// </summary>
        /// <typeparam name="T">The integer type of the range bounds.</typeparam>
        /// <param name="source">The ranges to merge.</param>
        /// <returns>
        /// A sequence of disjoint ranges covering exactly the same set of points as the input,
        /// with adjacent ranges (e.g. <c>(1,2)</c> and <c>(3,4)</c>) coalesced into one.
        /// </returns>
        /// <remarks>
        /// The input is materialized once and sorted on a copy — caller-supplied arrays are
        /// never mutated. Adjacency checks are overflow-safe.
        /// </remarks>
        public IEnumerable<(T from, T to)> Merge()
        {
            var arr = source.ToArray();
            if (arr.Length == 0)
                yield break;

            Array.Sort(arr, static (a, b) => a.from.CompareTo(b.from));

            var curFrom = arr[0].from;
            var curTo = arr[0].to;

            for (int i = 1; i < arr.Length; i++)
            {
                var r = arr[i];
                // Overlap or adjacency; compute adjacency safely without overflow
                var overlaps = r.from <= curTo;
                var next = curTo + T.One;
                var adjacent = next > curTo && r.from == next;
                if (overlaps || adjacent)
                {
                    if (r.to > curTo)
                        curTo = r.to;
                }
                else
                {
                    yield return (curFrom, curTo);
                    curFrom = r.from;
                    curTo = r.to;
                }
            }

            yield return (curFrom, curTo);
        }
    }
}
