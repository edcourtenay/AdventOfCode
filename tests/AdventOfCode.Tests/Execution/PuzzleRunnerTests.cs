using AdventOfCode.Execution;

using Microsoft.Extensions.Time.Testing;

namespace AdventOfCode.Tests.Execution;

public class PuzzleRunnerTests
{
    private readonly FakeTimeProvider _time = new();
    private readonly PuzzleRunner _sut;

    public PuzzleRunnerTests() => _sut = new PuzzleRunner(_time);

    [Fact]
    public void ReturnsValueOutcomeForPuzzleResult()
    {
        var run = _sut.Run(_ => 42, new StubPuzzle(), 1);

        run.Outcome.Value.Should().BeOfType<PartValue>().Which.Text.Should().Be("42");
    }

    [Fact]
    public void ReturnsIncompleteOutcomeForEmptyStringResult()
    {
        var run = _sut.Run(_ => "", new StubPuzzle(), 1);

        run.Outcome.Value.Should().BeOfType<Incomplete>();
    }

    [Fact]
    public void ReturnsNotImplementedOutcomeForNotImplementedException()
    {
        var run = _sut.Run(_ => throw new NotImplementedException(), new StubPuzzle(), 1);

        run.Outcome.Value.Should().BeOfType<NotImplemented>();
    }

    [Fact]
    public void RunsThePartTheRequestedNumberOfTimes()
    {
        var calls = 0;

        _sut.Run(_ => ++calls, new StubPuzzle(), 5);

        calls.Should().Be(5);
    }

    [Fact]
    public void ReturnsAverageElapsedTimeAcrossIterations()
    {
        var run = _sut.Run(
            _ =>
            {
                _time.Advance(TimeSpan.FromMilliseconds(10));
                return 42;
            },
            new StubPuzzle(),
            3);

        run.Elapsed.Should().Be(TimeSpan.FromMilliseconds(10));
    }

    [Fact]
    public void ReturnsZeroElapsedForNotImplementedPart()
    {
        var run = _sut.Run(_ => throw new NotImplementedException(), new StubPuzzle(), 1);

        run.Elapsed.Should().Be(TimeSpan.Zero);
    }
}
