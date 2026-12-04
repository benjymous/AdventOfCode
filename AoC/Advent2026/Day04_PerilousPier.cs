namespace AoC.Advent2026;

public class Day04 : IPuzzle
{

    public static bool TestPattern(string line, char[] pattern)
    {
        for (int i = 0, j = 0; i < line.Length; ++i, j = (j + 1) % pattern.Length)
        {
            if (line[i] != '?' && line[i] != pattern[j]) return false;
        }
        return true;
    }

    public static char[] MergeParts(char[][] parts)
    {
        var result = parts[0];

        for (int i = 0; i < result.Length; ++i)
        {
            char r = result[i];
            for (int j=1; j<parts.Length; ++j)
            {
                var p = parts[j];
                if (i < p.Length && p[i] != r)
                {                   
                    if (r == '?')
                        r = p[i];
                    else if (p[i] != '?')
                        return null;
                }                
            }
            result[i] = r;
        }

        return result;
    }

    public static int SolvePattern(string line) //=> Memoize(line, _ =>
    {
        // single char repeated
        if (line.All(c => c == line[0])) return 1;
        else
        {
            if (line.Contains('?'))
            {
                var nonblank = line.First(c => c != '?');
                if (line.All(c => c == nonblank || c == '?')) return 1;
            }
        }

        for (int i = 2; i < line.Length; ++i)
        {
            var parts = line.Chunk(i).ToArray();
            var fullpart = parts.FirstOrDefault(v => v.Length == i && !v.Contains('?'));
            if (fullpart != null)
            {
                // theres a full section in here, and it matches
                if (TestPattern(line, fullpart)) return i;
            }
            else
            {
                // no complete parts, so try and merge the gappy parts and see if they fit
                var merged = MergeParts(parts);
                if (merged != null && TestPattern(line, merged))
                    return i;
            }
        }

        return line.Length;
    }//);

    public static int Part1(string input) => Util.Split(input).Sum(SolvePattern);

    public static int Part2(string input) => SolvePattern(input.Replace("\n", ""));

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}