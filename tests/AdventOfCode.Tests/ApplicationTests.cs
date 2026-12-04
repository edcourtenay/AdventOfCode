using System.Net;

using AdventOfCode.Execution;
using AdventOfCode.Presentation;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

using Spectre.Console.Testing;

namespace AdventOfCode.Tests;

public sealed class ApplicationTests : IDisposable
{
    private const int TestYear = 2016;

    private readonly TestConsole _console = new();
    private readonly Application _sut;

    public ApplicationTests()
    {
        Cleanup();
        var client = new HttpClient(new UnavailableHandler()) { BaseAddress = new Uri("https://adventofcode.test") };
        _sut = new Application(
            new InputDownloader(client, NullLogger<InputDownloader>.Instance),
            new PuzzleRunner(new FakeTimeProvider()),
            new ExpectedResults(),
            new ConsoleReporter(_console));
    }

    public void Dispose() => Cleanup();

    [Fact]
    public async Task ReportsInputErrorsAndContinuesWithRemainingPuzzles()
    {
        await _sut.ExecutePuzzles(new ApplicationParameters { Year = TestYear }, TestContext.Current.CancellationToken);

        _console.Output.Should()
            .Contain($"Could not load input for {TestYear:0000} day 01")
            .And.Contain($"Could not load input for {TestYear:0000} day 02");
    }

    private static void Cleanup()
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "input", $"{TestYear:0000}");
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private sealed class UnavailableHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
    }
}
