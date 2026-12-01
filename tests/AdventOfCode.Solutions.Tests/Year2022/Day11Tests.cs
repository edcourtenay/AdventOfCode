using AdventOfCode.Solutions.Year2022;

namespace AdventOfCode.Solutions.Tests.Year2022;

public class Day11Tests : IClassFixture<Day11>
{
    private const string TestData = """
                                    Monkey 0:
                                      Starting items: 79, 98
                                      Operation: new = old * 19
                                      Test: divisible by 23
                                        If true: throw to monkey 2
                                        If false: throw to monkey 3

                                    Monkey 1:
                                      Starting items: 54, 65, 75, 74
                                      Operation: new = old + 6
                                      Test: divisible by 19
                                        If true: throw to monkey 2
                                        If false: throw to monkey 0

                                    Monkey 2:
                                      Starting items: 79, 60, 97
                                      Operation: new = old * old
                                      Test: divisible by 13
                                        If true: throw to monkey 1
                                        If false: throw to monkey 3

                                    Monkey 3:
                                      Starting items: 74
                                      Operation: new = old + 3
                                      Test: divisible by 17
                                        If true: throw to monkey 0
                                        If false: throw to monkey 1
                                    """;

    private readonly Day11 _sut;

    public Day11Tests(Day11 sut)
    {
        _sut = sut;
    }

    [Fact(DisplayName = "Part1 should return expected results from example data")]
    public void Part1Example()
    {
        _sut.Part1(TestData).As<long>().Should().Be(10605);
    }

    [Fact(DisplayName = "Part2 should return expected results from example data")]
    public void Part2Example()
    {
        _sut.Part2(TestData).As<long>().Should().Be(2713310158);
    }
}