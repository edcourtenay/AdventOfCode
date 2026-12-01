using AdventOfCode.Solutions.Year2022;

namespace AdventOfCode.Solutions.Tests.Year2022;

public class Day21Tests : IClassFixture<Day21>
{
    private const string TestData = """
                                    root: pppw + sjmn
                                    dbpl: 5
                                    cczh: sllz + lgvd
                                    zczc: 2
                                    ptdq: humn - dvpt
                                    dvpt: 3
                                    lfqf: 4
                                    humn: 5
                                    ljgn: 2
                                    sjmn: drzm * dbpl
                                    sllz: 4
                                    pppw: cczh / lfqf
                                    lgvd: ljgn * ptdq
                                    drzm: hmdt - zczc
                                    hmdt: 32
                                    """;

    private readonly Day21 _sut;

    public Day21Tests(Day21 sut)
    {
        _sut = sut;
    }

    [Fact(DisplayName = "Part1 should return expected results from example data")]
    public void Part1Example()
    {
        _sut.Part1(TestData).As<long>().Should().Be(152);
    }

    [Fact(DisplayName = "Part2 should return expected results from example data")]
    public void Part2Example()
    {
        _sut.Part2(TestData).As<long>().Should().Be(301);
    }
}