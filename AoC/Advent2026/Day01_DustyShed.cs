namespace AoC.Advent2026;
public class Day01 : IPuzzle
{
    static long Solve(Parser.AutoArray<int> input, QuestionPart part)
        => input.CountBy(i => i)
                .IfElse(part.One,
                        r => r.OrderByDescending(g => g.Value),
                        r => r.OrderBy(g => g.Value))
                .Take(3)
                .Product(g => g.Key);               

    public static long Part1(string input) => Solve(input, QuestionPart.Part1);

    public static long Part2(string input) => Solve(input, QuestionPart.Part2);

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}