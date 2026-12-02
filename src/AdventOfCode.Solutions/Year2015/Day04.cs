using System.Buffers.Text;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;

namespace AdventOfCode.Solutions.Year2015;

[SuppressMessage("ReSharper", "UnusedType.Global")]
[Description("The Ideal Stocking Stuffer")]
public class Day04 : IPuzzle
{
    private const int HashLength = 16;
    private const int MaxNumberDigits = 10; // int.MaxValue has 10 digits
    private const int BlockSize = 1 << 18;

    public PuzzleResult Part1(string input)
    {
        return FindSeed(input, Part1Test);
    }

    public PuzzleResult Part2(string input)
    {
        return FindSeed(input, Part2Test);
    }

    /// <summary>
    /// Finds the lowest positive number which, appended to <paramref name="prefix"/>, produces
    /// an MD5 hash matching <paramref name="isMatch"/>. Candidates are searched in ascending
    /// blocks so the lowest match is always returned, even though each block is searched in
    /// parallel. <paramref name="isMatch"/> is called concurrently with a reused hash buffer,
    /// so it must be thread-safe and must not retain the buffer.
    /// </summary>
    public int FindSeed(string prefix, Func<byte[], bool> isMatch)
    {
        var prefixBytes = Encoding.ASCII.GetBytes(prefix);

        for (var blockStart = 1L; blockStart <= int.MaxValue; blockStart += BlockSize)
        {
            var blockEnd = Math.Min(blockStart + BlockSize, (long)int.MaxValue + 1);
            var best = long.MaxValue;

            Parallel.For(
                blockStart,
                blockEnd,
                () => new Miner(prefixBytes),
                (candidate, _, miner) =>
                {
                    if (miner.IsMatch(candidate, isMatch))
                    {
                        UpdateMinimum(ref best, candidate);
                    }

                    return miner;
                },
                miner => miner.Dispose());

            if (best != long.MaxValue)
            {
                return (int)best;
            }
        }

        throw new InvalidOperationException($"No seed found for prefix '{prefix}'.");
    }

    public bool CheckMD5(Func<byte[], bool> func, byte[] bytes)
    {
        return func(MD5.HashData(bytes));
    }

    public static readonly Func<byte[], bool> Part1Test = bytes => bytes[0] == 0 && bytes[1] == 0 && (bytes[2] & 0xF0) == 0;
    public static readonly Func<byte[], bool> Part2Test = bytes => bytes[0] == 0 && bytes[1] == 0 && bytes[2] == 0;

    private static void UpdateMinimum(ref long target, long value)
    {
        long current;
        while (value < (current = Volatile.Read(ref target)))
        {
            if (Interlocked.CompareExchange(ref target, value, current) == current)
            {
                return;
            }
        }
    }

    private sealed class Miner : IDisposable
    {
        private readonly MD5 _md5 = MD5.Create();
        private readonly byte[] _message;
        private readonly byte[] _hash = new byte[HashLength];
        private readonly int _prefixLength;

        public Miner(byte[] prefix)
        {
            _prefixLength = prefix.Length;
            _message = new byte[prefix.Length + MaxNumberDigits];
            prefix.CopyTo(_message, 0);
        }

        public bool IsMatch(long candidate, Func<byte[], bool> isMatch)
        {
            if (!Utf8Formatter.TryFormat(candidate, _message.AsSpan(_prefixLength), out var digitsWritten))
            {
                throw new InvalidOperationException($"Candidate {candidate} does not fit the message buffer.");
            }

            _md5.TryComputeHash(_message.AsSpan(0, _prefixLength + digitsWritten), _hash, out _);
            return isMatch(_hash);
        }

        public void Dispose() => _md5.Dispose();
    }
}
