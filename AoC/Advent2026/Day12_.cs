using System.Drawing;

namespace AoC.Advent2026;
public class Day12 : IPuzzle
{
    public class Room : IMap<(int x, int y)>
    {
        public Room(string input)
        {
            string[] sections = input.Split("\n\n");
            Name = sections[0][6];

            recurse = Util.ParseSparseMatrix<char>(sections[1]);
            mundane = Util.ParseSparseMatrix<char>(sections[2], new Util.Convertomatic.SkipChars('#')).Keys.ToHashSet();

            Level = 0;
            Size = recurse.Width;
            BaseSize = Size+1;
            Half = Size/2;


            foreach (var path in PossiblePaths)
            {
                var c1 = FindCoordinate(path[0]);
                var c2 = FindCoordinate(path[1]);
                var len = this.MeasurePath(c1, c2);
                if (len > 0)
                {
                    Paths[path] = len;
                }
            }
        }

        public Room(Room parent, Dictionary<char, Room> index)
        {
            Name = parent.Name;
            Size = ((parent.Size+1) * (parent.Size+1))-1;
            BaseSize = parent.BaseSize;
            Level = parent.Level + 1;
            Index = index;
            recurse = parent.recurse;
        }

        public IEnumerable<string> PossiblePaths = ["LR", "LU", "DL", "RU", "DR", "DU"];

        public (int,int) FindCoordinate(char side)
        {

            return side switch
            {
                'U' => (Half, 0),
                'D' => (Half, Size),
                'R' => (Size, Half),
                'L' => (0, Half),
                _ => throw new ArgumentException("wrong side"),
            };
        }

        public readonly char Name;

        Dictionary<char,  Room> Index;

        public string FullName => $"{Name}_{Level}";

        public readonly int Size;
        public readonly int BaseSize;
        public readonly int Half;
        public readonly int Level = 0;
        public readonly Util.SparseMatrix<(int,int),char> recurse;
        public readonly HashSet<(int, int)> mundane;

        Dictionary<string, int> Paths = [];

        public bool Blocker => Paths.Count == 0;

        private static readonly (int,int)[] Neighbours = [(1, 0), (0, 1), (-1, 0), (0, -1)];
        public IEnumerable<(int x, int y)> GetNeighbours((int x, int y) location) => Neighbours.Select(n => location.OffsetBy(n)).Where(n => At(n));

        public bool At((int x, int y) p)
        {
            if (Level == 0)
            {
                return mundane.Contains(p);
            }
            else
            {
                var cx = p.x / BaseSize;
                var cy = p.y / BaseSize;

                var x = p.x % BaseSize;
                var y = p.y % BaseSize;

                var cell = recurse[(cx, cy)];

                var room = Index[cell];

                if (room.Blocker) return false;

                if (cy == 0 && !room.Paths.Keys.Any(k => k.Contains('U')))
                    return false;

                if (cy == Size && !room.Paths.Keys.Any(k => k.Contains('D')))
                    return false;

                if (cx == 0 && !room.Paths.Keys.Any(k => k.Contains('L')))
                    return false;

                if (cx == Size && !room.Paths.Keys.Any(k => k.Contains('R')))
                    return false;

                return room.At((x, y));

            }

        }

        public void Print()
        {
            Console.WriteLine($"{FullName}:");
            for (int y = 0; y <= Size; y++)
            {
                for (int x = 0; x <= Size; x++)
                {
                    var c = At((x, y)) ? '.' : '#';
                    Console.Write(c);  
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        public Room Expand(Dictionary<char, Room> rooms)
        {
            var r = new Room(this, rooms);

            return r;
        }
    }

    public static int Part1(string input)
    {
        var rooms = input.Split("\n\n\n").Select(s => new Room(s)).ToDictionary(r => r.Name, r => r);

        var start = rooms['T'];
        start.Print();

        var level1 = start.Expand(rooms);
        level1.Print();

        return 0;
    }

    public static int Part2(string input)
    {
        Console.WriteLine(input);
        return 0;
    }

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}