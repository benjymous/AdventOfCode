using System.Linq;

namespace AoC.Advent2026;

public class Day06 : IPuzzle
{
   
    public record class Entry(int From, int[] To)
    {
        [Regex(@"(\d+)-(\d+)$")] public Entry(int from, int to) : this(from, [to]) { }
        [Regex(@"(\d+)-(\d+),(.+)")] public Entry(int from, int to, int[] more) : this(from, [to, .. more]) { }
    }

    public class Mesh : IMap<int>
    {
        public Mesh(Parser.AutoArray<Entry> input)
        {
            foreach (var (line, to) in input.SelectMany(line => line.To.Select(to => (line, to))))
            {
                AddLink(line.From, to);
            }
        }

        public Dictionary<int, HashSet<int>> links = [];
        public void AddLink(int from, int to)
        {
            if (links.GetOrCalculate(from, _ => []).Add(to)) AddLink(to, from);
        }

        public IEnumerable<int> Corners => links.Where(g => g.Value.Count == 2).Select(g => g.Key);
        public IEnumerable<int> Edges => links.Where(g => g.Value.Count == 3).Select(g => g.Key);

        public IEnumerable<int> GetNeighbours(int location) => links[location];
    }

    public static (int, int) SolvePart2(string input, Dictionary<int, (int x, int y)> knownPositions, int findNode)
    {
        var mesh = new Mesh(input);

        var corners = mesh.Corners.ToHashSet();
        var edges = mesh.Edges.ToHashSet();
        var edgeGroups = new List<List<int>>();
        int current = corners.First();

        HashSet<int> seen = [current];
        var group = new List<int>();
        while (edges.Count != 0)
        {
            var potentials = mesh.links[current];
            if (corners.Contains(current))
            {
                current = potentials.First(edges.Contains);
                if (group.Count != 0)
                {
                    edgeGroups.Add(group);
                    group = [];
                }
            }
            else
            {
                var canCorner = potentials.Where(n => corners.Contains(n) && !seen.Contains(n));
                current = canCorner.Any() ? canCorner.First() : potentials.First(edges.Contains);                
            }
            group.Add(current);
            edges.Remove(current);
            seen.Add(current);
        }
        edgeGroups.Add(group);

        int dx = 0, dy = 0;
        List<int> edgeX = null, edgeY = null;

        foreach (var edge in edgeGroups)
        {
            List<(int dx, int dy)> test = [];

            foreach (var n in knownPositions)
            {
                var offset = FindEdgeOffset(mesh, edge, n.Key);

                test.Add((n.Value.x - offset, n.Value.y - offset));
            }

            if (test.All(v => v.dx == test[0].dx)) (dx, edgeX) = (test[0].dx, edge);
            if (test.All(v => v.dy == test[0].dy)) (dy, edgeY) = (test[0].dy, edge);            
        }

        if (edgeX != null && edgeY != null)
        {
            return (FindEdgeOffset(mesh, edgeX, findNode), FindEdgeOffset(mesh, edgeY, findNode)).OffsetBy((dx, dy));
        }

        return (0, 0);
    }

    private static int FindEdgeOffset(Mesh mesh, List<int> edge, int findPos) => edge.Index().Select(e => (e.Index, Distance: mesh.MeasurePath(findPos, e.Item))).MinBy(e => e.Distance).Index;

    public static int Part1(string input)
    {
        var mesh = new Mesh(input);
        return mesh.links.Where(n => n.Value.Count == 4).Select(n => n.Key)
            .Single(n => mesh.Corners.AllEqual(c => mesh.MeasurePath(c, n)));
    }

    public static (int, int) Part2(string input) => SolvePart2(input, new Dictionary<int, (int, int)> { { 1, (47, 30) }, { 2, (29, 59) }, { 3, (56, 35) } }, 2026);

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}