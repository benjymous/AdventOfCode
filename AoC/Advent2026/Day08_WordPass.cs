namespace AoC.Advent2026;
public class Day08 : IPuzzle
{
    public class Generator(string Seed)
    {
        public char GetAt(long i) => Seed[CalcIndex(i)];

        public string GetPassword(long index, int length) 
            => Enumerable.Range(0, length).Select(i => GetAt(i + index - 1)).AsString();

        public int CalcIndex(long i) 
        {
            if (i < Seed.Length) return (int)i;

            long j = i - Seed.Length;

            long n = (long)((1 + Math.Sqrt(8 * j + 1)) / 2); // calc cycle
            long x = n * (n + 3) / 2 - j - 2; // calc index

            return CalcIndex(x);
        }
    }

    static (string seed, int start, int length) Parse(string input)
    {
        var lines = input.Split('\n');
        return (lines[0][6..], 
                int.Parse(lines[1][16..]), 
                int.Parse(lines[2][16..]));
    }

    public static string Solve(string input, long additional = 0)
    {
        var (seed, start, length) = Parse(input);
        return new Generator(seed).GetPassword(additional + start, length);
    }

    public static string Part1(string input) => Solve(input);

    public static string Part2(string input) => Solve(input, 100000000000000);

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}