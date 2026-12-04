namespace AoC.Advent2026;
public class Day03 : IPuzzle
{

    private static int FindSquares(string input, bool tilted)
    {
        var data = Util.ParseSparseMatrix<char>(input, new Util.Convertomatic.SkipChars('.'));
        var grid = data.Keys.ToHashSet();
        var size = data.Width;
        var tiltsize = tilted ? size : 0;
        int count = 0;

        for (int ay = 0; ay <= tiltsize; ++ay)
        {
            for (int ax = 1; ax <= size; ++ax)
            {
                for (int y = 0; y <= size - ax - ay; ++y)
                {
                    for (int x = 0; x <= size - ax; ++x)
                    {
                        if (grid.Contains((x, y)) &&            // top left
                            grid.Contains((x + ax, y + ay)) &&  // top right
                            grid.Contains((x - ay, y + ax)) &&  // bottom left
                            grid.Contains((x + ax - ay, y + ax + ay)))
                            count++;
                    }
                }
            }
        }

        return count;
    }

    public static int Part1(string input) => FindSquares(input, false);

    public static int Part2(string input) => FindSquares(input, true);

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}