namespace AdventOfCode.Solutions.Year2025;

[Description("Factory")]
public sealed class Day10 : IPuzzle
{
    public PuzzleResult Part1(string input)
    {
        var machines = input.ToLines(Machine.Parse);
        int totalSum = 0;

        foreach (var machine in machines)
        {
            var target = machine.LightMask;
            // Pre-allocate with reasonable capacity based on typical state space
            var visited = new HashSet<int>(capacity: 1024);
            var queue = new Queue<(int Mask, int Presses)>(capacity: 256);
            queue.Enqueue((0, 0));

            while (queue.Count > 0)
            {
                var (mask, presses) = queue.Dequeue();
                if (mask == target)
                {
                    totalSum += presses;
                    break;
                }

                foreach (var buttonMask in machine.ButtonMasks)
                {
                    var nextMask = mask ^ buttonMask;
                    if (visited.Add(nextMask))
                    {
                        queue.Enqueue((nextMask, presses + 1));
                    }
                }
            }
        }

        return totalSum;
    }

    public PuzzleResult Part2(string input)
    {
        var machines = input.ToLines(Machine.Parse);
        int totalSum = 0;

        foreach (var machine in machines)
        {
            totalSum += machine.MinimumJoltagePresses();
        }

        return totalSum;
    }

    public record Machine(string Lights, List<int[]> Buttons, int[] Joltage)
    {
        // Compute light mask efficiently using bitwise operations
        public int LightMask { get; } = ComputeLightMask(Lights);

        // Pre-compute button masks for XOR operations in Part1
        public int[] ButtonMasks { get; } = ComputeButtonMasks(Buttons);

        // Every contribution to a counter is non-negative, so no button can be pressed more
        // times than the smallest target among the counters it affects.
        public int[] ButtonPressLimits { get; } = ComputeButtonPressLimits(Buttons, Joltage);

        /// <summary>
        /// Minimises the total button presses needed to satisfy the joltage requirements, i.e.
        /// min Σx subject to Ax = b, x ≥ 0 integer, where A[j, b] = 1 when button b affects
        /// counter j. The augmented matrix is reduced to RREF over the rationals; every integer
        /// solution then has the non-pivot (free) variables as its only degrees of freedom:
        ///
        ///     x_pivot = rhs - Σ coefficient * x_free
        ///
        /// The free variables are enumerated within their press limits — every feasible solution
        /// lies inside those bounds, so no candidate is missed — and each pivot value is accepted
        /// only when it is a non-negative integer. With a handful of free variables per machine
        /// this is a tiny, exhaustive search, no external solver required.
        /// </summary>
        public int MinimumJoltagePresses()
        {
            var counters = Joltage.Length;
            var buttons = Buttons.Count;

            // Augmented matrix [A | b]: one row per counter, one column per button plus the target.
            var matrix = new Fraction[counters, buttons + 1];
            for (var j = 0; j < counters; j++)
            {
                for (var b = 0; b < buttons; b++)
                {
                    matrix[j, b] = Buttons[b].Contains(j) ? Fraction.One : Fraction.Zero;
                }

                matrix[j, buttons] = new Fraction(Joltage[j], 1);
            }

            var pivotColumns = ReduceToRref(matrix, counters, buttons);

            var isPivot = new bool[buttons];
            foreach (var pivotColumn in pivotColumns)
            {
                isPivot[pivotColumn] = true;
            }

            var freeColumns = Enumerable.Range(0, buttons).Where(b => !isPivot[b]).ToArray();

            // Re-express each pivot row as x_p = (numerator - Σ coefficient * x_free) / divisor
            // using integers only, so the enumeration needs no rational arithmetic.
            var rank = pivotColumns.Count;
            var numerators = new long[rank];
            var divisors = new long[rank];
            var coefficients = new long[rank, freeColumns.Length];
            for (var i = 0; i < rank; i++)
            {
                var divisor = 1L;
                foreach (var freeColumn in freeColumns)
                {
                    divisor = Maths.LeastCommonMultiple(divisor, matrix[i, freeColumn].Denominator);
                }

                divisor = Maths.LeastCommonMultiple(divisor, matrix[i, buttons].Denominator);

                divisors[i] = divisor;
                numerators[i] = matrix[i, buttons].ScaleBy(divisor);
                for (var f = 0; f < freeColumns.Length; f++)
                {
                    coefficients[i, f] = matrix[i, freeColumns[f]].ScaleBy(divisor);
                }
            }

            var freeValues = new long[freeColumns.Length];
            var best = long.MaxValue;

            Search(0, 0);

            if (best == long.MaxValue)
            {
                throw new InvalidOperationException("The joltage requirements cannot be satisfied.");
            }

            return (int)best;

            void Search(int index, long presses)
            {
                // Every candidate adds at least the free variable presses already committed.
                if (presses >= best)
                {
                    return;
                }

                if (index == freeColumns.Length)
                {
                    var total = presses;
                    for (var i = 0; i < rank; i++)
                    {
                        var numerator = numerators[i];
                        for (var f = 0; f < freeColumns.Length; f++)
                        {
                            numerator -= coefficients[i, f] * freeValues[f];
                        }

                        if (numerator < 0 || numerator % divisors[i] != 0)
                        {
                            return;
                        }

                        total += numerator / divisors[i];
                    }

                    best = Math.Min(best, total);
                    return;
                }

                var limit = ButtonPressLimits[freeColumns[index]];
                for (var value = 0; value <= limit; value++)
                {
                    freeValues[index] = value;
                    Search(index + 1, presses + value);
                }
            }
        }

        private static List<int> ReduceToRref(Fraction[,] matrix, int rows, int columns)
        {
            var pivotColumns = new List<int>();
            var pivotRow = 0;

            for (var column = 0; column < columns && pivotRow < rows; column++)
            {
                var pivot = -1;
                for (var row = pivotRow; row < rows; row++)
                {
                    if (!matrix[row, column].IsZero)
                    {
                        pivot = row;
                        break;
                    }
                }

                if (pivot < 0)
                {
                    continue;
                }

                if (pivot != pivotRow)
                {
                    for (var c = 0; c <= columns; c++)
                    {
                        (matrix[pivotRow, c], matrix[pivot, c]) = (matrix[pivot, c], matrix[pivotRow, c]);
                    }
                }

                var pivotValue = matrix[pivotRow, column];
                for (var c = 0; c <= columns; c++)
                {
                    matrix[pivotRow, c] /= pivotValue;
                }

                for (var row = 0; row < rows; row++)
                {
                    if (row == pivotRow || matrix[row, column].IsZero)
                    {
                        continue;
                    }

                    var factor = matrix[row, column];
                    for (var c = 0; c <= columns; c++)
                    {
                        matrix[row, c] -= factor * matrix[pivotRow, c];
                    }
                }

                pivotColumns.Add(column);
                pivotRow++;
            }

            return pivotColumns;
        }

        private static int ComputeLightMask(string lights)
        {
            int mask = 0;
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] == '#')
                {
                    mask |= 1 << i;
                }
            }
            return mask;
        }

        private static int[] ComputeButtonMasks(List<int[]> buttons)
        {
            var masks = new int[buttons.Count];
            for (int b = 0; b < buttons.Count; b++)
            {
                int mask = 0;
                foreach (var index in buttons[b])
                {
                    mask |= 1 << index;
                }
                masks[b] = mask;
            }
            return masks;
        }

        private static int[] ComputeButtonPressLimits(List<int[]> buttons, int[] joltage)
        {
            var limits = new int[buttons.Count];
            for (int b = 0; b < buttons.Count; b++)
            {
                var limit = int.MaxValue;
                foreach (var counter in buttons[b])
                {
                    limit = Math.Min(limit, joltage[counter]);
                }
                limits[b] = limit == int.MaxValue ? 0 : limit;
            }
            return limits;
        }

        public static Machine Parse(string line)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            
            var lights = parts[0][1..^1];
            
            var buttons = new List<int[]>(parts.Length - 2);
            for (int i = 1; i < parts.Length - 1; i++)
            {
                var buttonStr = parts[i][1..^1];
                var indices = Array.ConvertAll(buttonStr.Split(','), int.Parse);
                buttons.Add(indices);
            }
            
            var joltageStr = parts[^1][1..^1];
            var joltage = Array.ConvertAll(joltageStr.Split(','), int.Parse);

            return new Machine(lights, buttons, joltage);
        }
    }

    /// <summary>Exact rational number used by the RREF reduction; always kept in lowest terms.</summary>
    private readonly struct Fraction
    {
        public Fraction(long numerator, long denominator)
        {
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            var divisor = Maths.GreatestCommonDivisor(Math.Abs(numerator), denominator);
            if (divisor > 1)
            {
                numerator /= divisor;
                denominator /= divisor;
            }

            Numerator = numerator;
            Denominator = denominator;
        }

        public static Fraction Zero => new(0, 1);

        public static Fraction One => new(1, 1);

        public long Numerator { get; }

        public long Denominator { get; }

        public bool IsZero => Numerator == 0;

        /// <summary>Multiplies by an integer, which must be a multiple of the denominator.</summary>
        public long ScaleBy(long factor) => Numerator * (factor / Denominator);

        public static Fraction operator +(Fraction a, Fraction b) =>
            new(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);

        public static Fraction operator -(Fraction a, Fraction b) =>
            new(a.Numerator * b.Denominator - b.Numerator * a.Denominator, a.Denominator * b.Denominator);

        public static Fraction operator *(Fraction a, Fraction b) =>
            new(a.Numerator * b.Numerator, a.Denominator * b.Denominator);

        public static Fraction operator /(Fraction a, Fraction b) =>
            new(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
    }
}
