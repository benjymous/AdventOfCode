namespace AoC.Advent2025;

public class Day11 : IPuzzle
{
    class TreeFactory()
    {
        public readonly Tree<string, object> Tree = new();

        [Regex("(...): (.+)")] public void Node(string key, [Split(" ")] string[] children) => Tree.AddChildren(key, children);
        
        public static TreeNode<string, object> Build(string input, string root) => Parser.Factory<TreeFactory>(input).Tree[root];
    }

    static long FindPathsToOut(TreeNode<string, object> node) => FindWorkingPathsToOut(node, false, false);
    static long FindWorkingPathsToOut(TreeNode<string, object> node, bool needsDac = true, bool needsFft = true) => node.Memoize((needsDac, needsFft), _ =>
    {
        if (node.Key == "dac") needsDac = false;
        else if (node.Key == "fft") needsFft = false;
        else if (node.Key == "out" && !needsDac && !needsFft) return 1;

        return node.Children.Sum(c => FindWorkingPathsToOut(c, needsDac, needsFft));
    });

    public static long Part1(string input) => FindPathsToOut(TreeFactory.Build(input, "you"));

    public static long Part2(string input) => FindWorkingPathsToOut(TreeFactory.Build(input, "svr"));

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}