namespace AdventOfCode.Solutions.Year2026;

[Description("Foggy Forest")]
public class Day03 : IPuzzle
{
    public PuzzleResult Part1(string input)
    {
        var map = ParseInput(input);

        return CountSquares(map, d => d.X != 0 && d.Y != 0);
    }

    public PuzzleResult Part2(string input)
    {
        var map = ParseInput(input);

        return CountSquares(map);
    }

    private static int CountSquares(Map map, Func<Direction, bool>? filter = null)
    {
        var points = map.Points.ToArray();
        var count = 0;

        for (var i = 0; i < points.Length; i++)
        {
            for (var j = i + 1; j < points.Length; j++)
            {
                var direction = points[j] - points[i];

                if (filter?.Invoke(direction) ?? false)
                {
                    continue;
                }

                if (map.Points.Contains(points[i] + direction.RotateLeft) && map.Points.Contains(points[j] + direction.RotateLeft))
                {
                    count++;
                }

                if (map.Points.Contains(points[i] + direction.RotateRight) && map.Points.Contains(points[j] + direction.RotateRight))
                {
                    count++;
                }
            }
        }

        return count / 4;
    }

    private Map ParseInput(string input)
    {
        var span = input.AsSpan();
        int x = 0, y = 0;
        HashSet<Point> map = [];

        for (int index = 0; index < span.Length; index++)   
        {
            char c = span[index];
            switch (c)
            {
                case '#':
                    map.Add(new Point(x++, y));
                    break;

                case '\r' or '\n':
                    x = 0;
                    y++;
                    if (index < span.Length - 1 && input[index + 1] is '\n')
                    {
                        index++;
                    }
                    break;
                
                default:
                    x++;
                    break;
            }
        }
        
        return new Map(map);
    }
    
    private record Map(HashSet<Point> Points);
}

