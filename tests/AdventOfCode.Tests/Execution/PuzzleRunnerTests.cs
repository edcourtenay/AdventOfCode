using AdventOfCode.Execution;
using AdventOfCode.Solutions;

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
    public void ReturnsNotImplementedOutcomeForNotImplementedResult()
    {
        var run = _sut.Run(_ => new NotImplemented(), new StubPuzzle(), 1);

        run.Outcome.Value.Should().BeOfType<NotImplemented>();
    }

    [Fact]
    public void ReturnsNotSetOutcomeForNotSetResult()
    {
        var run = _sut.Run(_ => new PartNotSet(), new StubPuzzle(), 1);

        run.Outcome.Value.Should().BeOfType<PartNotSet>();
    }

    [Fact]
    public void ReturnsFailedOutcomeWhenPuzzleThrows()
    {
        var error = new InvalidOperationException("boom");

        var run = _sut.Run(_ => throw error, new StubPuzzle(), 1);

        run.Outcome.Value.Should().BeOfType<PartFailed>().Which.Error.Should().BeSameAs(error);
    }

    [Fact]
    public void ReportsZeroElapsedForFailedPart()
    {
        var run = _sut.Run(_ => throw new InvalidOperationException("boom"), new StubPuzzle(), 1);

        run.Elapsed.Should().Be(TimeSpan.Zero);
    }

    [Fact]
    public void StopsRunningAfterFirstFailure()
    {
        var calls = 0;

        _sut.Run(
            _ =>
            {
                calls++;
                throw new InvalidOperationException("boom");
            },
            new StubPuzzle(),
            5);

        calls.Should().Be(1);
    }

    [Fact]
    public void PropagatesCancellationFromPuzzle()
    {
        var act = () => _sut.Run(_ => throw new OperationCanceledException(), new StubPuzzle(), 1);

        act.Should().Throw<OperationCanceledException>();
    }

    [Fact]
    public void RunsThePartTheRequestedNumberOfTimes()
    {
        var calls = 0;

        _sut.Run(_ => ++calls, new StubPuzzle(), 5);

        calls.Should().Be(5);
    }

    [Fact]
    public void ReportsElapsedTimePerIteration()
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
    public void ReportsFastestBatchWhenEarlierBatchesAreSlower()
    {
        var first = true;

        var run = _sut.Run(
            _ =>
            {
                _time.Advance(first ? TimeSpan.FromMilliseconds(100) : TimeSpan.FromMilliseconds(10));
                first = false;
                return 42;
            },
            new StubPuzzle(),
            3);

        run.Elapsed.Should().Be(TimeSpan.FromMilliseconds(10));
    }

    [Fact]
    public void ReportsSingleIterationTimeWhenRunOnce()
    {
        var run = _sut.Run(
            _ =>
            {
                _time.Advance(TimeSpan.FromMilliseconds(10));
                return 42;
            },
            new StubPuzzle(),
            1);

        run.Elapsed.Should().Be(TimeSpan.FromMilliseconds(10));
    }

    [Fact]
    public void ReturnsZeroElapsedForNotImplementedPart()
    {
        var run = _sut.Run(_ => new NotImplemented(), new StubPuzzle(), 1);

        run.Elapsed.Should().Be(TimeSpan.Zero);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ThrowsForNonPositiveIterations(int iterations)
    {
        var act = () => _sut.Run(_ => 42, new StubPuzzle(), iterations);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
