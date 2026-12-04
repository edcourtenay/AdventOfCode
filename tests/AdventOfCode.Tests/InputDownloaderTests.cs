using System.Net;

using Microsoft.Extensions.Logging.Abstractions;

namespace AdventOfCode.Tests;

public sealed class InputDownloaderTests : IDisposable
{
    private const int TestYear = 2999;

    public InputDownloaderTests() => Cleanup();

    public void Dispose() => Cleanup();

    [Fact]
    public async Task ReadsCachedInputWhenItExists()
    {
        await WriteCachedInput(day: 1, "cached input");
        using var client = CreateClient(new HttpResponseMessage(HttpStatusCode.InternalServerError));
        var downloader = new InputDownloader(client, NullLogger<InputDownloader>.Instance);

        var result = await downloader.ReadOrDownload(TestYear, day: 1, TestContext.Current.CancellationToken);

        result.Value.Should().BeOfType<string>().Which.Should().Be("cached input");
    }

    [Fact]
    public async Task DownloadsAndCachesInputWhenNoCachedInputExists()
    {
        using var client = CreateClient(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("downloaded input")
        });
        var downloader = new InputDownloader(client, NullLogger<InputDownloader>.Instance);

        var result = await downloader.ReadOrDownload(TestYear, day: 2, TestContext.Current.CancellationToken);

        result.Value.Should().BeOfType<string>().Which.Should().Be("downloaded input");
        File.ReadAllText(InputPath(day: 2)).Should().Be("downloaded input");
    }

    [Fact]
    public async Task ReturnsUnavailableErrorWhenDownloadFails()
    {
        using var client = CreateClient(new HttpResponseMessage(HttpStatusCode.Unauthorized));
        var downloader = new InputDownloader(client, NullLogger<InputDownloader>.Instance);

        var result = await downloader.ReadOrDownload(TestYear, day: 3, TestContext.Current.CancellationToken);

        var error = result.Value.Should().BeOfType<InputError.Unavailable>().Which;
        error.Year.Should().Be(TestYear);
        error.Day.Should().Be(3);
        error.Reason.Should().NotBeNullOrWhiteSpace();
    }

    private static HttpClient CreateClient(HttpResponseMessage response) =>
        new(new StubHandler(response)) { BaseAddress = new Uri("https://adventofcode.test") };

    private static async Task WriteCachedInput(int day, string content)
    {
        var path = InputPath(day);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, content);
    }

    private static string InputPath(int day) =>
        Path.Combine(AppContext.BaseDirectory, "input", $"{TestYear:0000}", $"{day:00}.txt");

    private static void Cleanup()
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "input", $"{TestYear:0000}");
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private sealed class StubHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(response);
    }
}
