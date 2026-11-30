using System.Runtime.CompilerServices;

namespace AdventOfCode.Solutions.Extensions;

/// <summary>
/// Provides extension methods for general sequence operations: recursive flattening,
/// predicate-bounded taking, transposition, and single-item sequences.
/// </summary>
public static class SequenceExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// Flattens a forest represented by <paramref name="source"/> and <paramref name="children"/>
        /// depth-first with post-order semantics (children before their parent), without recursion.
        /// </summary>
        /// <typeparam name="T">The type of the tree nodes.</typeparam>
        /// <param name="source">The root nodes of the forest.</param>
        /// <param name="children">
        /// A function returning the direct children of a node. May return <see langword="null"/> or an
        /// empty sequence for leaves, in which case the node is yielded immediately.
        /// </param>
        /// <returns>All nodes of the forest in post-order: a node is yielded after all of its descendants.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="children"/> is <see langword="null"/>.</exception>
        /// <remarks>
        /// Implemented with an explicit stack of enumerators, so arbitrarily deep forests cannot overflow
        /// the call stack. All child enumerators are disposed even if enumeration stops early.
        /// </remarks>
        public IEnumerable<T> Flatten(Func<T, IEnumerable<T>> children)
        {
            if (children is null) throw new ArgumentNullException(nameof(children));

            // Each frame holds an enumerator to advance and, optionally, a node to yield
            // after that enumerator completes (post-order semantics)
            var frames = new Stack<(IEnumerator<T> e, T node, bool returnNode)>();
            var enumerator = source.GetEnumerator();
            frames.Push((enumerator, default!, false));

            try
            {
                while (frames.Count > 0)
                {
                    var frame = frames.Peek();
                    if (frame.e.MoveNext())
                    {
                        var node = frame.e.Current;
                        var childEnumerable = children(node);

                        if (childEnumerable is null)
                        {
                            // No children; yield node immediately
                            yield return node;
                            continue;
                        }

                        var childEnumerator = childEnumerable.GetEnumerator();
                        frames.Push((childEnumerator, node, true));
                    }
                    else
                    {
                        frames.Pop();
                        frame.e.Dispose();
                        if (frame.returnNode)
                            yield return frame.node;
                    }
                }
            }
            finally
            {
                // Ensure we dispose any remaining enumerators if enumeration stops early
                while (frames.Count > 0)
                {
                    var f = frames.Pop();
                    f.e.Dispose();
                }
            }
        }

        /// <summary>
        /// Yields elements from the start of the sequence, <b>including</b> the first element that
        /// matches <paramref name="predicate"/>, then stops.
        /// </summary>
        /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <param name="source">The sequence to take from.</param>
        /// <param name="predicate">A function that determines the (inclusive) stopping element.</param>
        /// <returns>
        /// All elements up to and including the first match of <paramref name="predicate"/>.
        /// If no element matches, the entire sequence is returned.
        /// </returns>
        /// <remarks>
        /// Unlike <see cref="Enumerable.TakeWhile{TSource}(IEnumerable{TSource}, Func{TSource,bool})"/>,
        /// the terminating element is included in the result.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IEnumerable<T> TakeUntil(Func<T, bool> predicate)
        {
            if (predicate is null) throw new ArgumentNullException(nameof(predicate));
            foreach (var item in source)
            {
                yield return item;
                if (predicate(item))
                    yield break;
            }
        }
    }

    extension<T>(IEnumerable<IEnumerable<T>> source)
    {
        /// <summary>
        /// Transposes a two-dimensional sequence: rows become columns and columns become rows.
        /// </summary>
        /// <typeparam name="T">The type of the elements.</typeparam>
        /// <param name="source">A sequence of rows, each a sequence of the same length.</param>
        /// <returns>
        /// A sequence of rows (each a <typeparamref name="T"/> array) representing the transpose of
        /// <paramref name="source"/>. Enumeration stops at the shortest inner sequence.
        /// </returns>
        /// <remarks>
        /// All inner enumerators are created up front and disposed when enumeration completes or stops early.
        /// An empty outer sequence yields an empty result.
        /// </remarks>
        public IEnumerable<IEnumerable<T>> Pivot()
        {
            var enumerators = source.Select(e => e.GetEnumerator()).ToArray();
            try
            {
                if (enumerators.Length == 0)
                    yield break; // avoid infinite loop on empty input

                while (true)
                {
                    for (int i = 0; i < enumerators.Length; i++)
                    {
                        if (!enumerators[i].MoveNext())
                            yield break;
                    }

                    var row = new T[enumerators.Length];
                    for (int i = 0; i < enumerators.Length; i++)
                        row[i] = enumerators[i].Current;

                    yield return row;
                }
            }
            finally
            {
                for (int i = 0; i < enumerators.Length; i++)
                    enumerators[i].Dispose();
            }
        }
    }

    /// <summary>
    /// Wraps a single item in a single-element <see cref="IEnumerable{T}"/> sequence.
    /// </summary>
    /// <typeparam name="T">The type of the item.</typeparam>
    /// <param name="item">The item to wrap.</param>
    /// <returns>A sequence containing exactly <paramref name="item"/>.</returns>
    public static IEnumerable<T> ToEnumerable<T>(this T item)
    {
        yield return item;
    }
}
