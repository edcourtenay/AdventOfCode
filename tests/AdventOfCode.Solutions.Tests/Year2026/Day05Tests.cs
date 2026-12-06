using AdventOfCode.Solutions.Year2026;

namespace AdventOfCode.Solutions.Tests.Year2026;

public class Day05Tests : IClassFixture<Day05>
{
    private readonly Day05 _sut;

    public Day05Tests(Day05 sut)
    {
        _sut = sut;
    }

    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", 4268)]
    public void Part1Example(string input, int expected)
    {
        _sut.Part1(input).As<int>().Should().Be(expected);
    }

    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", 35332647)]
    public void Part2Example(string input, int expected)
    {
        _sut.Part2(input).As<int>().Should().Be(expected);
    }

    [Theory]
    [InlineData(0, 3, 3)]
    [InlineData(3, 3, 33)]
    public void AppendTests(int start, int value, int expected)
    {
        var button = new Day05.Append(value);
        button.Operation(start).Should().Be(expected);
    }

    [Theory]
    [InlineData(0, 11, 0)]
    [InlineData(123, 11, 1353)]
    public void MultiplyTests(int start, int value, int expected)
    {
        var button = new Day05.Multiply(value);
        button.Operation(start).Should().Be(expected);
    }

    [Theory]
    [InlineData(118, 7, 16)]
    [InlineData(16, 7, 2)]
    public void DivideTests(int start, int value, int expected)
    {
        var button = new Day05.Divide(value);
        button.Operation(start).Should().Be(expected);
    }

    [Theory]
    [InlineData(123, 2, 1, 113)]
    [InlineData(123, 1, 9, 923)]
    public void ReplaceTests(int start, int value, int replacement, int expected)
    {
        var button = new Day05.Replace(value, replacement);
        button.Operation(start).Should().Be(expected);
    }

    [Theory]
    [InlineData(123, 173)]
    public void OctalTests(int start, int expected)
    {
        var button = new Day05.Octal();
        button.Operation(start).Should().Be(expected);
    }

    [Theory]
    [InlineData(26, 2)]
    [InlineData(2, 0)]
    [InlineData(0, 0)]
    public void BackspaceTests(int start, int expected)
    {
        var button = new Day05.Backspace();
        button.Operation(start).Should().Be(expected);
    }
}