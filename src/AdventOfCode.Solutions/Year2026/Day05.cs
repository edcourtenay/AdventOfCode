using System.Text.RegularExpressions;

namespace AdventOfCode.Solutions.Year2026;

[Description("Rhythmic Factory")]
public partial class Day05 : IPuzzle
{
    public PuzzleResult Part1(string input)
    {
        var buttons = input.Split(' ').Select(Button.Foo).ToArray();

        var results = GetAllArrangements(buttons, 3).
            Select(sequence => sequence.Aggregate(0, (acc, button) => button.Operation(acc)))
            .ToHashSet();

        return results.Sum();
    }

    public PuzzleResult Part2(string input)
    {
        var buttons = input.Split(' ').Select(Button.Foo).ToArray();
        var results = new HashSet<int> {0};

        foreach (Button button in buttons)
        {
            results.Add(button.Operation(0));
        }

        while (true)
        {
            var countBefore = results.Count;

            foreach (int i in results.ToArray())
            {
                foreach (Button button in buttons)
                {
                    var result = button.Operation(i);
                    if (result <= 9999)
                    {
                        results.Add(result);
                    }
                }
            }

            if (results.Count == countBefore)
            {
                break;
            }
        }

        return results.Sum();
    }

    public static IEnumerable<IReadOnlyList<T>> GetAllArrangements<T>(IEnumerable<T> source, int maxWidth)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (maxWidth < 0) yield break;

        yield return [];

        var items = source.ToArray();
        if (items.Length == 0) yield break;

        for (int length = 1; length <= maxWidth; length++)
        {
            var indices = new int[length];
            var current = new T[length];

            for (int i = 0; i < length; i++)
            {
                current[i] = items[0];
            }

            while (true)
            {
                var result = new T[length];
                Array.Copy(current, result, length);
                yield return result;

                int pos = length - 1;
                while (pos >= 0 && indices[pos] == items.Length - 1)
                {
                    indices[pos] = 0;
                    current[pos] = items[0];
                    pos--;
                }

                if (pos < 0) break;

                indices[pos]++;
                current[pos] = items[indices[pos]];
            }
        }
    }

    public closed record Button
    {
        private static readonly List<(Regex, Func<Match, Button>)> Operations =
        [
            (Append.Pattern, match => new Append(int.Parse(match.Groups[1].Value))),
            (Multiply.Pattern, match => new Multiply(int.Parse(match.Groups[1].Value))),
            (Divide.Pattern, match => new Divide(int.Parse(match.Groups[1].Value))),
            (Replace.Pattern, match => new Replace(int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value))),
            (Octal.Pattern, _ => new Octal()),
            (Backspace.Pattern, _ => new Backspace())
        ];

        public abstract int Operation(int input);

        public static Button Foo(string input)
        {
            foreach ((Regex pattern, Func<Match, Button> newMethod) in Operations)
            {
                var match = pattern.Match(input);
                if (match.Success)
                {
                    return newMethod(match);
                }
            }

            throw new InvalidOperationException($"No matching operation for input: {input}");
        }
    }

    public sealed partial record Append(int Value) : Button
    {
        [GeneratedRegex(@"^\[(\d)\]$")]
        public static partial Regex Pattern { get; }
        public override int Operation(int input) => (input * 10) + Value;
        public override string ToString() => $"[{Value}]";
    }

    public sealed partial record Multiply(int Value) : Button
    {
        [GeneratedRegex(@"^\[\*(\d)\]$")]
        public static partial Regex Pattern { get; }
        public override int Operation(int input) => input * Value;
        public override string ToString() => $"[*{Value}]";
    }

    public sealed partial record Divide(int Value) : Button
    {
        [GeneratedRegex(@"^\[/(\d)\]$")]
        public static partial Regex Pattern { get; }
        public override int Operation(int input) => input / Value;
        public override string ToString() => $"[/{Value}]";
    }

    public sealed partial record Replace(int Value, int Replacement) : Button
    {
        [GeneratedRegex(@"^\[(\d)->(\d)\]$")]
        public static partial Regex Pattern { get; }
        public override int Operation(int input) => int.Parse(input.ToString().Replace(Value.ToString(), Replacement.ToString()));
        public override string ToString() => $"[{Value}->{Replacement}]";
    }

    public sealed partial record Octal : Button
    {
        [GeneratedRegex(@"^\[oct\]$")]
        public static partial Regex Pattern { get; }
        public override int Operation(int input) => int.Parse(Convert.ToString(input, 8));
        public override string ToString() => $"[oct]";
    }

    public sealed partial record Backspace : Button
    {
        [GeneratedRegex(@"^\[bksp\]$")]
        public static partial Regex Pattern { get; }
        public override int Operation(int input) => input / 10;
        public override string ToString() => $"[bksp]";
    }
}