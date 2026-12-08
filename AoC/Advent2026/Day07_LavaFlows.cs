using Microsoft.Z3;

namespace AoC.Advent2026;

public class Day07 : IPuzzle
{
    public class Model : Context
    {   
        private readonly Dictionary<string, (ArithExpr x, ArithExpr y)> variables = [];
        private readonly Solver solv;
        public Model() => solv = MkSolver();

        public static Model Create(string input) => Parser.Factory<Model>(input);

        public string Resolve(string id) 
            => solv.Check() == Status.SATISFIABLE ? $"{solv.Model.Evaluate(variables[id].x)},{solv.Model.Evaluate(variables[id].y)}" : "--";

        private (ArithExpr x, ArithExpr y) MkNodeId(string name)
            => variables.GetOrCalculate(name, _ => (MkRealConst($"{name}.x"), MkRealConst($"{name}.y")));
        public (RatNum x, RatNum y) MkPair((int x, int y) p) => (MkReal(p.x), MkReal(p.y));
        public BoolExpr[] MkEq((Expr x, Expr y) v1, (Expr x, Expr y) v2) => [MkEq(v1.x, v2.x), MkEq(v1.y, v2.y)];
        public (ArithExpr, ArithExpr) MkAdd((ArithExpr x, ArithExpr y) v1, (ArithExpr x, ArithExpr y) v2) => (MkAdd(v1.x, v2.x), MkAdd(v1.y, v2.y));
        public (Expr, Expr) MkDiv((ArithExpr x, ArithExpr y) v1, ArithExpr d) => (MkDiv(v1.x, d), MkDiv(v1.y, d));

        [Regex(@"(.+) is ([+-]\d+,[+-]\d+) from (.+)")]
        public void Relative(string id, (int x, int y) offset, string other) 
            => solv.Add(MkEq(MkNodeId(id), MkAdd(MkNodeId(other), MkPair(offset))));

        [Regex(@"(.+) is between (.+) and (.+)")]
        public void Between(string id, string before, string after) 
            => solv.Add(MkEq(MkNodeId(id), MkDiv(MkAdd(MkNodeId(before), MkNodeId(after)), MkReal(2))));

        [Regex(@"(.+) is at (.+)")]
        public void Location(string id, (int x, int y) location) 
            => solv.Add(MkEq(MkNodeId(id), MkPair(location)));
    }

    public static string Part1(string input) => Model.Create(input).Resolve("SHOVEL");

    public static string Part2(string input) => Model.Create(input).Resolve("X");

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine(" - Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}