using AdventOfCode.Solutions.Year2026;

namespace AdventOfCode.Solutions.Tests.Year2026;

public class Day04Tests : IClassFixture<Day04>
{
    private readonly Day04 _sut;
    
    public Day04Tests(Day04 sut)
    {
        _sut = sut;
    }

    [Theory]
    [InlineData("rgbrgbrgbr\n?rv\no??v???y\n??bg?v??\n??b?????\n???", 16)]
    public void Part1Example(string input, long expected)
    {
        _sut.Part1(input).As<long>().Should().Be(expected);
    }
    
    
    [Theory]
    [InlineData("rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r", 16)]
    public void Part2Example(string input, long expected)
    {
        _sut.Part2(input).As<long>().Should().Be(expected);
    }

    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    public void CountInstructionsExample(string input, long expected)
    {
        Day04.CountInstructions(input).As<long>().Should().Be(expected);
    }
}