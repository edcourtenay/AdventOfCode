using EdCourtenay.ROP;

using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.FileProviders.Physical;
using Microsoft.Extensions.Logging;

namespace AdventOfCode;

public partial class InputDownloader
{
    private readonly HttpClient _client;
    private readonly ILogger<InputDownloader> _logger;

    public InputDownloader(HttpClient client, ILogger<InputDownloader> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<Result<string, InputError>> ReadOrDownload(int year, int day, CancellationToken ct = default)
    {
        return await Result.TryAsync(
            () => ReadOrDownloadCore(year, day, ct),
            exception => ToInputError(year, day, exception));
    }

    private async Task<string> ReadOrDownloadCore(int year, int day, CancellationToken ct)
    {
        PhysicalFileProvider provider = new(AppContext.BaseDirectory,
            ExclusionFilters.Hidden | ExclusionFilters.System);

        string yearFolder = Path.Combine("input", $"{year:0000}");
        string inputFile = Path.Combine(yearFolder, $"{day:00}.txt");

        Directory.CreateDirectory(Path.Combine(provider.Root, yearFolder));

        IFileInfo fileInfo = provider.GetFileInfo(inputFile);
        if (fileInfo.Exists)
        {
            using StreamReader reader = new(fileInfo.CreateReadStream());
            return await reader.ReadToEndAsync(ct);
        }

        LogDownloadingPuzzleInput(year, day);
        string content = await _client.GetStringAsync($"/{year}/day/{day}/input", ct);
        await File.WriteAllTextAsync(fileInfo.PhysicalPath!, content, ct);
        return content;
    }

    private static InputError ToInputError(int year, int day, Exception exception) =>
        new InputError.Unavailable(year, day, exception.Message);

    [LoggerMessage(LogLevel.Information, "Downloading puzzle input for Year {year} Day {day}")]
    partial void LogDownloadingPuzzleInput(int year, int day);
}
