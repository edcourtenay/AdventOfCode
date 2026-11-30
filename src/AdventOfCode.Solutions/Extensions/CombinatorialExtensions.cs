namespace AdventOfCode.Solutions.Extensions;

/// <summary>
/// Provides combinatorial extension methods: generating combinations and permutations of a sequence.
/// </summary>
public static class CombinatorialExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// Generates all combinations of <paramref name="width"/> elements from the sequence,
        /// in lexicographic order of source positions, without repetition.
        /// </summary>
        /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <param name="source">The sequence to draw from. It is materialized once.</param>
        /// <param name="width">The number of elements per combination. Must be at least 1.</param>
        /// <returns>
        /// All <c>C(n, width)</c> combinations, each a lazily projected subsequence of the source.
        /// If <paramref name="width"/> exceeds the number of elements, the result is empty.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> is less than 1.</exception>
        /// <remarks>
        /// Duplicate elements in the source produce duplicate combinations; the source is not deduplicated.
        /// </remarks>
        public IEnumerable<IEnumerable<T>> Combinations(int width)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);

            var arr = source as T[] ?? source.ToArray();

            return GenerateCombinations(arr.Length, width)
                .Select(indexes => indexes.Select(i => arr[i - 1]));

            static IEnumerable<int[]> GenerateCombinations(int n, int k)
            {
                var result = new int[k];
                var stack = new Stack<int>();
                stack.Push(1);

                while (stack.Count > 0)
                {
                    var index = stack.Count - 1;
                    var value = stack.Pop();

                    while (value <= n)
                    {
                        result[index++] = value++;
                        stack.Push(value);

                        if (index != k)
                        {
                            continue;
                        }

                        yield return result.ToArray();
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Generates all permutations of the sequence, each as an independent array.
        /// </summary>
        /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <param name="source">The sequence to permute. It is materialized once.</param>
        /// <returns>
        /// All <c>n!</c> permutations of the source elements. An empty source yields a single
        /// empty permutation. The original sequence is never modified.
        /// </returns>
        /// <remarks>
        /// Uses Heap-style swapping on an internal copy; each yielded array is a distinct snapshot,
        /// so results can be retained safely.
        /// </remarks>
        public IEnumerable<T[]> Permutations()
        {
            var array = source as T[] ?? source.ToArray();
            return GeneratePermutations(array, 0);

            static IEnumerable<T[]> GeneratePermutations(T[] array, int i)
            {
                if (i == array.Length)
                {
                    yield return array.ToArray();
                    yield break;
                }

                for (var j = i; j < array.Length; j++)
                {
                    (array[i], array[j]) = (array[j], array[i]);

                    foreach (var perm in GeneratePermutations(array, i + 1))
                        yield return perm;

                    (array[i], array[j]) = (array[j], array[i]);
                }
            }
        }
    }
}
