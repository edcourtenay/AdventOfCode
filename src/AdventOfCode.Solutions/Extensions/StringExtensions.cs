using System.Runtime.CompilerServices;

namespace AdventOfCode.Solutions.Extensions;

/// <summary>
/// Projects a span of characters to a value. Used by span-based parsing APIs, because
/// <see cref="Func{T,TResult}"/> cannot accept a <see cref="ReadOnlySpan{T}"/> parameter
/// (ref structs cannot be used as generic type arguments).
/// </summary>
/// <typeparam name="TResult">The type produced by the projection.</typeparam>
/// <param name="span">The characters to project.</param>
public delegate TResult SpanFunc<out TResult>(ReadOnlySpan<char> span);

/// <summary>
/// Provides extension methods for parsing strings into lines and converting them to typed sequences.
/// </summary>
public static class StringExtensions
{
    extension(string input)
    {
        /// <summary>
        /// Splits the string into lines, handling <c>"\n"</c>, <c>"\r"</c>, and <c>"\r\n"</c> line breaks.
        /// </summary>
        /// <param name="input">The string to split. May be empty.</param>
        /// <returns>
        /// An <see cref="IEnumerable{T}"/> of lines with line breaks removed.
        /// Empty lines between consecutive breaks are preserved. A trailing line break
        /// does not produce a final empty line. An empty input yields no lines.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown when enumeration begins and <paramref name="input"/> is <see langword="null"/>.</exception>
        /// <remarks>
        /// This method is implemented with <see cref="ReadOnlySpan{T}"/>-based searching for performance
        /// and is lazy — lines are produced as the returned sequence is enumerated.
        /// </remarks>
        public IEnumerable<string> ToLines()
        {
            ArgumentNullException.ThrowIfNull(input);

            if (input.Length == 0)
            {
                yield break;
            }

            int start = 0;
            int length = input.Length;

            while (start < length)
            {
                // Find the next line break using optimized IndexOfAny on span
                int lineBreakIndex = input.AsSpan(start).IndexOfAny('\r', '\n');

                if (lineBreakIndex == -1)
                {
                    // No more line breaks - yield the rest of the string
                    yield return input[start..];
                    yield break;
                }

                // Calculate absolute position
                int absoluteIndex = start + lineBreakIndex;

                // Yield the line
                yield return input.Substring(start, lineBreakIndex);

                // Consume line break(s): \r\n or single \n or \r
                start = absoluteIndex + 1;
                if (absoluteIndex < length - 1 &&
                    input[absoluteIndex] == '\r' &&
                    input[absoluteIndex + 1] == '\n')
                {
                    start++; // Skip the \n in \r\n
                }
            }
        }

        /// <summary>
        /// Splits the string into lines and parses each line as <typeparamref name="T"/> using its
        /// <see cref="ISpanParsable{T}"/> implementation, avoiding a string allocation per line.
        /// </summary>
        /// <typeparam name="T">The span-parsable type to parse each line as.</typeparam>
        /// <param name="input">The string to split into lines.</param>
        /// <returns>A list of the parsed values.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="input"/> is <see langword="null"/>.</exception>
        /// <remarks>
        /// Line-splitting semantics match <see cref="ToLines()"/> exactly. Parsing uses the current
        /// culture, matching <c>T.Parse(string)</c>.
        /// </remarks>
        public IReadOnlyList<T> ParseLines<T>() where T : ISpanParsable<T>
        {
            return input.ParseLines<T>(static line => T.Parse(line, null));
        }

        /// <summary>
        /// Splits the string into lines and projects each line to a new value using a span-based
        /// <paramref name="selector"/>, avoiding a string allocation per line.
        /// </summary>
        /// <typeparam name="T">The type of the projected values.</typeparam>
        /// <param name="input">The string to split into lines.</param>
        /// <param name="selector">A transform function that receives each line as a character span.</param>
        /// <returns>
        /// A list of values produced by applying <paramref name="selector"/> to each line of <paramref name="input"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="input"/> or <paramref name="selector"/> is <see langword="null"/>.
        /// </exception>
        /// <remarks>
        /// Line-splitting semantics match <see cref="ToLines()"/> exactly, but lines are parsed eagerly —
        /// spans cannot be yielded from an iterator — and no line strings are allocated. Prefer
        /// <see cref="ParseLines{T}()"/> to parse each line as a single span-parsable value.
        /// </remarks>
        public IReadOnlyList<T> ParseLines<T>(SpanFunc<T> selector)
        {
            ArgumentNullException.ThrowIfNull(input);
            ArgumentNullException.ThrowIfNull(selector);

            var result = new List<T>();
            var span = input.AsSpan();
            var start = 0;

            while (start < span.Length)
            {
                var lineBreakIndex = span[start..].IndexOfAny('\r', '\n');

                if (lineBreakIndex == -1)
                {
                    result.Add(selector(span[start..]));
                    break;
                }

                var absoluteIndex = start + lineBreakIndex;
                result.Add(selector(span[start..absoluteIndex]));

                start = absoluteIndex + 1;
                if (absoluteIndex < span.Length - 1 &&
                    span[absoluteIndex] == '\r' &&
                    span[absoluteIndex + 1] == '\n')
                {
                    start++;
                }
            }

            return result;
        }

        /// <summary>
        /// Splits the string into lines and projects each line to a new value using <paramref name="selector"/>.
        /// </summary>
        /// <typeparam name="T">The type of the projected values.</typeparam>
        /// <param name="input">The string to split into lines.</param>
        /// <param name="selector">A transform function to apply to each line.</param>
        /// <returns>A sequence of values produced by applying <paramref name="selector"/> to each line of <paramref name="input"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
        /// <remarks>Equivalent to <c>input.ToLines().Select(selector)</c>.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IEnumerable<T> ToLines<T>(Func<string, T> selector) =>
            input.ToLines().Select(selector ?? throw new ArgumentNullException(nameof(selector)));

        /// <summary>
        /// Splits the string into lines and projects each line, together with its zero-based index, to a new value.
        /// </summary>
        /// <typeparam name="TResult">The type of the projected values.</typeparam>
        /// <param name="input">The string to split into lines.</param>
        /// <param name="selector">
        /// A transform function to apply to each line and its zero-based index within the sequence of lines.
        /// </param>
        /// <returns>
        /// A sequence of values produced by applying <paramref name="selector"/> to each line and its index.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
        /// <remarks>Equivalent to <c>input.ToLines().Select(selector)</c>.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IEnumerable<TResult> ToLines<TResult>(Func<string, int, TResult> selector) =>
            input.ToLines().Select(selector ?? throw new ArgumentNullException(nameof(selector)));
    }
}
