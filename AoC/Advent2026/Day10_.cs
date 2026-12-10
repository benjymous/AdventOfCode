namespace AoC.Advent2026;
public class Day10 : IPuzzle
{
    public class Map(string input) : IMap<(int x, int y)>
    {
        readonly Util.SparseMatrix<(int x, int y), char> data = Util.ParseSparseMatrix<char>(input);

        private readonly (int dx, int dy)[] Neighbours = [(-1, 0), (1, 0), (0, 1), (0, -1)];

        public virtual IEnumerable<(int x, int y)> GetNeighbours((int x, int y) center) => Neighbours.Select(n => center.OffsetBy(n)).Where(IsValidNeighbour);

        private bool IsValidNeighbour((int x, int y) pt) => data[pt] != '#';

        public IEnumerable<(int x, int y)> Robots => data.Where(kvp => kvp.Value == '@').Select(kvp => kvp.Key);
        public IEnumerable<(int x, int y)> Shelters => data.Where(kvp => kvp.Value == 'S').Select(kvp => kvp.Key);

        public int FindPaths() => Robots.Zip(Shelters).Sum(v => this.MeasurePath(v.First, v.Second));

        public int GetKey((int x, int y)[] positions)
        {
            return positions.Aggregate(0, (current, pos) => HashCode.Combine(current, pos.GetHashCode()));
        }

        public int Distance((int, int) p1, (int, int) p2) => Memoize((p1, p2), _ => {
            return this.MeasurePath(p1, p2);
        });

        public int GetPriority((int, int)[] r, (int, int)[] s)
        {
            return r.Zip(s).Sum(e => Distance(e.First, e.Second));
        }

        public bool BetterMove(Dictionary<int, int> seen, (int, int)[] positions, int steps)
        {
            var key = GetKey(positions);

            if (seen.TryGetValue(key, out var seenBefore))
            {
                if (seenBefore <= steps) return false;
            }
            seen[key] = steps;
            return true;
        }

        public int BroadcastMode(int id)
        {
            var r = Robots.ToArray();
            var s = Shelters.ToArray();

            Dictionary<int, int> seen = [];
            PriorityQueue<((int, int)[] positions, int steps), int> toProcess = new();
            toProcess.Enqueue((r, 0), 0);

            seen[GetKey(r)] = 0;

            int best = int.MaxValue;

            while (toProcess.TryDequeue(out var state, out var p))
            {
                //Console.WriteLine($" ... {toProcess.Count}");
                if (state.positions.Index().All(pair => pair.Item == s[pair.Index]))
                {
                    Console.WriteLine($"[{id}]   {state.steps}");
                    if (state.steps < best)
                    { 
                        best = state.steps;                        
                    }
                }
                if (state.steps+1 >= best)  continue;

                foreach (var dir in Neighbours)
                {
                    var nextPositions = state.positions.ToArray();
                    bool moved = false;
                    for (int i=0; i< nextPositions.Length; i++)
                    {
                        var tryPosition = nextPositions[i].OffsetBy(dir);
                        if (IsValidNeighbour(tryPosition))
                        {
                            nextPositions[i] = tryPosition;
                            moved = true;
                        }
                    }

                    if (moved && BetterMove(seen, nextPositions, state.steps+1))
                    {
                        toProcess.Enqueue((nextPositions, state.steps + 1), GetPriority(nextPositions, s)+state.steps);
                    }          
                }
            }

            Console.WriteLine($"[{id}]** {best}");
            return best;
        }
    }

    public static long Part1(string input)
    {
        var maps = input.SplitSections().Select(r => new Map(r)).ToArray();

        long total = 1;
        foreach (var region in maps)
        {
            total *= region.FindPaths();
        }

        return total;
    }

    public static long Part2(string input)
    {
        var maps = input.SplitSections().Select(r => new Map(r)).ToArray();

        //for (int i=0; i<maps.Length; ++i)
        //int i = 0;
        //    Console.WriteLine($"{i} : {maps[i].BroadcastMode()}");

        // 0 = 33
        // 1 = ??
        // 2 = 34
        // 3 = 72
        // 4 = 533

        //  43057872 * [1]  

        // 36? X
        // 35? X


        var res = maps.Index().AsParallel().Select(m => m.Item.BroadcastMode(m.Index)).ToArray();

        return res.Product();

        //long total = 1;
        //foreach (var region in maps)
        //{
        //    total *= region.BroadcastMode();
       // }

        //return total;
    }

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}