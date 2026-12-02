using static System.Net.Mime.MediaTypeNames;

namespace AoC.Advent2026;

public class Day02 : IPuzzle
{
    private class Robot(string input, QuestionPart part)
    {
        readonly static string road = "roygbvroygbv";
        readonly static string searchKey = road.Substring(1, 6).Reverse().AsString();

        public int Run() => Moves().Aggregate((distance: 0, pos: 'r'), 
            (state, move) => (state.distance + road.Skip(road.IndexOf(state.pos) + 1).IndexOf(move) + 1, move))
            .distance;

        IEnumerable<char> Moves()
            => part.One ? input : input.Trim().OrderBy(searchKey.IndexOf);
    }

    public static int Part1(string input) => new Robot(input, QuestionPart.Part1).Run();

    public static int Part2(string input) => new Robot(input, QuestionPart.Part2).Run();

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}