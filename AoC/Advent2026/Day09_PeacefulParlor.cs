namespace AoC.Advent2026;

public class Day09 : IPuzzle
{
    private static readonly Dictionary<char, (long score, bool isLink, (int x, int y)[] neighbours, (int x, int y)[] negs)> neighbourData = new()
    {
        ['|'] = (2, true, [(0, -1), (0, 1)], [(1, 0), (-1, 0)]),
        ['-'] = (3, true, [(1, 0), (-1, 0)], [(0, 1), (0, -1)]),
        ['F'] = (5, true, [(1, 0), (0, 1)], [(-1, 0), (0, -1)]),
        ['7'] = (7, true, [(-1, 0), (0, 1)], [(1, 0), (0, -1)]),
        ['L'] = (11, true, [(1, 0), (0, -1)], [(-1, 0), (0, 1)]),
        ['J'] = (13, true, [(-1, 0), (0, -1)], [(1, 0), (0, 1)]),
        ['#'] = (0, false, [], []),
        ['.'] = (0, false, [], []),
    };

    public static long CalcScore(char[,] board) => board.Entries().Sum(e => neighbourData[e.Value].score * ((e.Key.y + 1) + (e.Key.x * 1000)));

    static char GetCell(char[,] board, (int x, int y) pos) => !board.Contains(pos.x, pos.y) ? '#' : board[pos.x, pos.y];

    static bool EmptyOrConnect(char[,] board, (int x, int y) pos, int dx, int dy)
        => GetCell(board, (pos.x + dx, pos.y + dy)) == '.' || Connect(board, pos, dx, dy);

    static bool Connect(char[,] board, (int x, int y) pos, int dx, int dy)
        => neighbourData[GetCell(board, (pos.x + dx, pos.y + dy))].neighbours.Contains((-dx, -dy));

    public static void FixBoard(char[,] board)
    {
        bool changed = false;
        do
        {
            changed = false;
            foreach (var (position, _) in board.Entries().Where(e => e.Value == '.'))
            {
                bool C(int x, int y) => Connect(board, position, x, y);
                bool EorC(int x, int y) => EmptyOrConnect(board, position, x, y);

                bool r = EorC(1, 0), l = EorC(-1, 0);
                bool d = EorC(0, 1), u = EorC(0, -1);

                bool cr = C(1, 0), cl = C(-1, 0);
                bool cd = C(0, 1), cu = C(0, -1);

                char result =
                    ((r && d && !l && !u) || (cr && cd)) ? 'F' :
                    ((l && d && !r && !u) || (cl && cd)) ? '7' :
                    ((r && u && !l && !d) || (cr && cu)) ? 'L' :
                    ((l && u && !r && !d) || (cl && cu)) ? 'J' :
                    ((u && d && !l && !r) || (cu && cd)) ? '|' :
                    ((l && r && !u && !d) || (cl && cr)) ? '-' :
                    '.';

                if (result != '.')
                {
                    board[position.x, position.y] = result;
                    changed = true;
                }
            }
        }
        while (changed);
    }

    static char[,] Clone(char[,] board) => board.Clone() as char[,];

    static IEnumerable<char> GetPotentials(char[,] board, (int x, int y) pos)
    {
        bool C((int x, int y) v) => Connect(board, pos, v.x, v.y);
        bool EorC((int x, int y) v) => EmptyOrConnect(board, pos, v.x, v.y);

        bool LinkEither((int x1, int y1) a, (int x2, int y2) b)
            => (C(a) && EorC(b)) || (EorC(a) && C(b));

        foreach (var e in neighbourData)
        {
            if (e.Value.isLink && LinkEither(e.Value.neighbours[0], e.Value.neighbours[1])
                    && !C(e.Value.negs[0]) && !C(e.Value.negs[1]))
            {
                yield return e.Key;
            }
        }
    }

    static int CheckLoop(char[,] board, (int x, int y) start)
    {
        int count = 0;
        (int, int) current = start, prev = (-1, -1);
        while (true)
        {
            var c = GetCell(board, current);
            if (c == '.') return 0;
            foreach (var next in neighbourData[c].neighbours.Select(e => current.OffsetBy(e)).Where(next => (next != prev)))
            {
                count++;
                if (next == start) return count;
                (prev, current) = (current, next);

                break;
            }
        }
    }

    static char[,] CompleteBoard(char[,] board)
    {
        int MaxVisit = board.Width() * board.Height() - board.Values().Count(c => c == '#');

        bool changed = false;

        HashSet<(int x, int y, char v)> rejected = [];

        do
        {
            changed = false;
            foreach (var (position, _) in board.Entries().Where(e => e.Value == '.'))
            {
                List<char[,]> nonLoopers = [];

                foreach (var p in GetPotentials(board, position))
                {
                    var clone = Clone(board);
                    clone[position.x, position.y] = p;
                    FixBoard(clone);
                    int i = CheckLoop(clone, position);
                    if (i <= 0 || i >= MaxVisit)
                    {
                        nonLoopers.Add(clone);
                    }
                }

                if (nonLoopers.Count == 1)
                {
                    board = nonLoopers.Single();
                    changed = true;
                }
            }
        } while (changed);

        return board;
    }

    private static long SolveBoard(string input, QuestionPart part)
    {
        var board = Util.ParseMatrix<char>(input);
        FixBoard(board);

        if (part.Two)
        {
            board = CompleteBoard(board);
        }

        return CalcScore(board);
    }

    public static long Part1(string input) => SolveBoard(input, QuestionPart.Part1);

    public static long Part2(string input) => SolveBoard(input, QuestionPart.Part2);

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}