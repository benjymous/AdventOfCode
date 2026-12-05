namespace AoC.Advent2026;

using ButtFunc = Func<int, int>;
public class Day05 : IPuzzle
{
    public class ButtFactory
    {
        [Regex(@"\[(\d+)\]")] public static ButtFunc Number(int val) => current => (current * 10) + val;
        [Regex(@"\[\*(\d+)\]")] public static ButtFunc Multiply(int val) => current => current * val;
        [Regex(@"\[\/(\d+)\]")] public static ButtFunc Divide(int val) => current => current / val;
        [Regex(@"\[(\d+)\-\>(\d+)\]")] public static ButtFunc Substitute(string from, string to) => current => int.Parse(current.ToString().Replace(from, to));
        [Regex(@"\[oct\]")] public static ButtFunc Oct() => current => int.Parse(Convert.ToString(current, 8));
        [Regex(@"\[bksp\]")] public static ButtFunc Backspace() => current => int.TryParse(current.ToString()[..^1], out int res) ? res : 0;
    }

    public static int DoCombinations(string input, int steps = -1)
    {
        var instructions = Parser.Factory<ButtFunc, ButtFactory>(input, null, " ").ToArray();

        HashSet<int> seen = [0];
        Queue<(int, int)> toProcess = [(0, steps)];

        while (toProcess.TryDequeue(out (int val, int remaining) state))
        {
            if (state.remaining != 0) foreach (var b in instructions.Select(i => i(state.val)).Where(b => b < 10000 && seen.Add(b)))
            {
                toProcess.Enqueue((b, state.remaining - 1));
            }
        }

        return seen.Sum();
    }

    public static int Part1(string input) => DoCombinations(input, 3);

    public static int Part2(string input) => DoCombinations(input);

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}