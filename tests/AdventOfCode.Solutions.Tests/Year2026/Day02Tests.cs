using AdventOfCode.Solutions.Year2026;

namespace AdventOfCode.Solutions.Tests.Year2026;

public class Day02Tests : IClassFixture<Day02>
{
    private readonly Day02 _sut;
    
    public Day02Tests(Day02 sut)
    {
        _sut = sut;
    }

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Part1Example(string input, int expected)
    {
        _sut.Part1(input).As<int>().Should().Be(expected);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void Part2Example(string input, int expected)
    {
        _sut.Part2(input).As<int>().Should().Be(expected);
    }
    
    [Theory]
    [InlineData("rybryb", "rrbbyy")]
    [InlineData("vrvbvg", "rvvvbg")]
    public void RearrangeProgram(string input, string expected)
    {
        new string(Day02.RearrangeProgram(input).ToArray()).Should().Be(expected);
    }
}