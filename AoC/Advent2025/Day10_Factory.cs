using Microsoft.Z3;

namespace AoC.Advent2025;

public class Day10 : IPuzzle
{
    [Regex(@"\((.+)\)")] public record Button(HashSet<int> Values);

    [Regex(@"\[(.+)\] (\(.+\)) \{(.+)\}")]
    public class Machine(string l, [Split(" ")] Button[] b, int[] jolts) : Context
    {
        private readonly int[] TargetLights = [.. l.Select(c => c == '#' ? 1 : 0)];
        private readonly int[] TargetJolts = jolts;
        private readonly HashSet<int>[] ButtonActions = [.. b.Select(x => x.Values)];

        public int Solve(QuestionPart part)
        {
            var opt = MkOptimize();

            int numButtons = ButtonActions.Length;
            int numLights = TargetLights.Length;

            // Each button can be pressed 0 or more times, must be whole number
            var numPressesPerButton = new IntExpr[numButtons];
            var sortedButtonActions = new List<IntExpr>[numLights];
            for (int j = 0; j < numButtons; j++)
            {
                numPressesPerButton[j] = MkIntConst(MkSymbol(j));
                opt.Assert(numPressesPerButton[j] >= 0);
            }          
            
            for (int j=0; j<numLights; j++)
            {
                sortedButtonActions[j] = [.. ButtonActions.Zip(numPressesPerButton).Where(b => b.First.Contains(j)).Select(b => b.Second)];
            }

            // Define how button presses effect the target values
            // for each target, its value is the sum of all the button presses
            // that effect that target
            if (part.One)
            {
                // lights are toggled by presses
                for (int i=0; i<numLights; ++i)
                {
                    var termsSum = MkAdd(sortedButtonActions[i]) as IntExpr;

                    var lhs = MkMod(termsSum, MkInt(2)); // check odd (on) or even (off)
                    var rhs = MkInt(TargetLights[i]);

                    opt.Assert(MkEq(lhs, rhs));
                }
            }
            else
            {
                // jolts are incremented by presses
                for (int i=0;i<numLights; ++i) 
                {
                    var lhs = MkAdd(sortedButtonActions[i]);
                    var rhs = MkInt(TargetJolts[i]);

                    opt.Assert(MkEq(lhs, rhs));
                }
            }

            // Objective: minimize sum of press values  (total presses)
            var sumPresses = MkAdd(numPressesPerButton);
            opt.MkMinimize(sumPresses);

            if (opt.Check() != Status.SATISFIABLE) return 0; // No solution

            // result 
            return ((IntNum)opt.Model.Eval(sumPresses)).Int;
        }
    }

    private static int Solve(Parser.AutoArray<Machine> machines, QuestionPart part) => machines.AsParallel().Sum(m => m.Solve(part));

    public static int Part1(string input) => Solve(input, QuestionPart.Part1);
    public static int Part2(string input) => Solve(input, QuestionPart.Part2);

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}