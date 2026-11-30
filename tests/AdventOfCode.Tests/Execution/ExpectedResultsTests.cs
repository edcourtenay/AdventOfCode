using AdventOfCode.Execution;

namespace AdventOfCode.Tests.Execution;

public class ExpectedResultsTests
{
    private readonly ExpectedResults _sut = new();

    [Fact]
    public void ReturnsExpectedResultForKnownPuzzle()
    {
        var result = _sut.Get(2025, 12);

        result.Should().NotBeNull();
        result.Part1.Should().Be("440");
        result.Part2.Should().BeNull();
    }

    [Fact]
    public void ReturnsNullForUnknownDay()
    {
        _sut.Get(2025, 13).Should().BeNull();
    }

    [Fact]
    public void CachesYearResults()
    {
        _sut.Get(2025, 12).Should().BeSameAs(_sut.Get(2025, 12));
    }

    [Fact]
    public void ThrowsForUnknownYear()
    {
        var act = () => _sut.Get(9999, 1);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*AdventOfCode.Input.Year9999.results.json*");
    }
}
