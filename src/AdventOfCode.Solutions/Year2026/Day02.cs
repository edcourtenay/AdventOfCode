namespace AdventOfCode.Solutions.Year2026;

[Description("Fulminating Farmland")]
public class Day02 : IPuzzle
{
    private readonly static char[] Waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];

    private readonly static IDictionary<char, IDictionary<char, int>> Lookup =
        CreateLookup(Waypoints);


    public PuzzleResult Part1(string input)
    {
        return CalculateDistance(input.Trim());
    }

    public PuzzleResult Part2(string input)
    {
        return CalculateDistance(RearrangeProgram(input.Trim()));
    }

    private static PuzzleResult CalculateDistance(IEnumerable<char> input)
    {
        var distance = 0;
        var current = Waypoints[0];

        foreach (var c in input)
        {
            distance += Lookup[current][c];
            current = c;
        }

        return distance;
    }

    private static IDictionary<char, IDictionary<char, int>> CreateLookup(
        IReadOnlyList<char> waypoints)
    {
        var lookup = new Dictionary<char, IDictionary<char, int>>(waypoints.Count);

        for (var sourceIndex = 0; sourceIndex < waypoints.Count; sourceIndex++)
        {
            var row = new Dictionary<char, int>(waypoints.Count);

            for (var targetIndex = 0; targetIndex < waypoints.Count; targetIndex++)
            {
                var distance =
                    ((targetIndex - sourceIndex - 1 + waypoints.Count)
                     % waypoints.Count) + 1;

                row.Add(waypoints[targetIndex], distance);
            }

            lookup.Add(waypoints[sourceIndex], row);
        }

        return lookup;
    }

    public static IEnumerable<char> RearrangeProgram(IEnumerable<char> input)
    {
        var current = Waypoints[0];
        var chars = CountCharacters(input);
        
        while (chars.Count > 0)
        {
            var candidates = Lookup[current].OrderByDescending(kvp => kvp.Value);
            foreach (var candidate in candidates)
            {
                if (!chars.TryGetValue(candidate.Key, out var count))
                {
                    continue;
                }

                for (var i = 0; i < count; i++)
                {
                    yield return candidate.Key;
                }
                
                chars.Remove(candidate.Key);
                break;
            }
            
        }
    }
    
    private static Dictionary<char, int> CountCharacters(IEnumerable<char> input)
    {
        var counts = new Dictionary<char, int>();

        foreach (var character in input)
        {
            counts.TryGetValue(character, out var currentCount);
            counts[character] = currentCount + 1;
        }

        return counts;
    }
}