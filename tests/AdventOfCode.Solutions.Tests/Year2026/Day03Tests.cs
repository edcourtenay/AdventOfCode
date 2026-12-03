using System.Runtime.InteropServices;

using AdventOfCode.Solutions.Year2026;

namespace AdventOfCode.Solutions.Tests.Year2026;

public class Day03Tests : IClassFixture<Day03>
{
    private readonly Day03 _sut;

    public Day03Tests(Day03 sut)
    {
        _sut = sut;
    }

    [Theory]
    [InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 1)]
    [InlineData("#...#\n.....\n..#.#\n.....\n#.#.#", 2)]
    [InlineData("#.#.#\n.....\n#.#.#\n.....\n#.#.#", 5)]
    [InlineData("#####\n#####\n#####\n#####\n#####", 30)]
    public void Part1Example(string input, int expected)
    {
        _sut.Part1(input).As<int>().Should().Be(expected);
    }

    [Theory]
    [InlineData("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", 6)]
    [InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 5)]
    [InlineData("#######\n#######\n#######\n#######\n#######\n#######\n#######", 196)]
    public void Part2Example(string input, int expected)
    {
        _sut.Part2(input).As<int>().Should().Be(expected);
    }
}