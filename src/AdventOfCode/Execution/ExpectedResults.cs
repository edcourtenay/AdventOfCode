using System.Reflection;
using System.Text.Json;

namespace AdventOfCode.Execution;

public sealed class ExpectedResults
{
    private readonly Dictionary<int, Dictionary<int, DayResult>> _cache = [];

    public DayResult? Get(int year, int day)
    {
        if (!_cache.TryGetValue(year, out var yearResults))
        {
            yearResults = Load(year);
            _cache[year] = yearResults;
        }

        return yearResults.GetValueOrDefault(day);
    }

    private static Dictionary<int, DayResult> Load(int year)
    {
        var resourceName = $"AdventOfCode.Input.Year{year:0000}.results.json";

        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' was not found.");

        return JsonSerializer.Deserialize<Dictionary<int, DayResult>>(stream) ?? [];
    }
}
