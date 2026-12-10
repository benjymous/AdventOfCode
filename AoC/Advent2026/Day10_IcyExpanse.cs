namespace AoC.Advent2026;
public class Day10 : IPuzzle
{
    public class Map(string input) : IMap<PackedPos32>
    {
        readonly Util.SparseMatrix<PackedPos32, char> data = Util.ParseSparseMatrix<PackedPos32, char>(input, new Util.Convertomatic.SkipChars('#'));

        private readonly PackedPos32[] Neighbours = [(-1, 0), (1, 0), (0, 1), (0, -1)];

        public virtual IEnumerable<PackedPos32> GetNeighbours(PackedPos32 center) 
            => Neighbours.Select(n => center + n).Where(IsValidNeighbour);

        bool IsValidNeighbour(PackedPos32 pt) => data.ContainsKey(pt);

        IEnumerable<PackedPos32> Robots => data.Where(kvp => kvp.Value == '@').Select(kvp => kvp.Key);
        IEnumerable<PackedPos32> Shelters => data.Where(kvp => kvp.Value == 'S').Select(kvp => kvp.Key);

        public int FindPaths() => Robots.Zip(Shelters).Sum(v => this.MeasurePath(v.First, v.Second));

        static int GetKey(PackedPos32[] positions) 
            => positions.Aggregate(0, (current, pos) => HashCode.Combine(current, pos.GetHashCode()));

        static int GetPriority(PackedPos32[] r, PackedPos32[] s) => r.Zip(s).Max(e => e.First.Distance(e.Second));     

        static bool BetterMove(Dictionary<int, int> seen, PackedPos32[] positions, int steps)
        {
            var key = GetKey(positions);

            if (seen.TryGetValue(key, out var seenBefore) && seenBefore <= steps) return false;
            seen[key] = steps;
            return true;
        }

        public PackedPos32 TryMove(PackedPos32 current, PackedPos32 to) => IsValidNeighbour(to) ? to : current;

        public int BroadcastMode()
        {
            var r = Robots.ToArray();
            var s = Shelters.ToArray();

            Dictionary<int, int> seen = [];
            PriorityQueue<(PackedPos32[] positions, int steps), int> toProcess = new();
            toProcess.Enqueue((r, 0), 0);

            seen[GetKey(r)] = 0;

            while (toProcess.TryDequeue(out var state, out var p))
            {
                if (state.positions.SequenceEqual(s))
                {
                    return state.steps;
                }
                else foreach (var dir in Neighbours)
                {
                    var nextPositions = state.positions.Select(p => TryMove(p, p + dir)).ToArray();

                    if (BetterMove(seen, nextPositions, state.steps + 1))
                    {
                        toProcess.Enqueue((nextPositions, state.steps + 1), GetPriority(nextPositions, s) + (state.steps+1));
                    }
                }
            }
            return 0;
        }
    }

    public static long Part1(string input) 
        => input.SplitSections().Select(s => new Map(s)).Product(r => r.FindPaths());

    public static long Part2(string input) 
        => input.SplitSections().Select(s => new Map(s)).AsParallel().Product(r => r.BroadcastMode());

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}