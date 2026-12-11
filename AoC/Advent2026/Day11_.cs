using System.Drawing;
using static System.Net.Mime.MediaTypeNames;

namespace AoC.Advent2026;

public class Day11 : IPuzzle
{
    class Factory
    {
        static bool LtGt(long v1, char op, long v2)
        {
            if (op == '<') return v1 < v2;
            else if (op == '>') return v1 > v2;
            else throw new ArgumentException("unknown char");
        }

        [Regex(@"acc = ([+-]?\d+) - acc$")]
        public static Func<long, long> SubAccFrom(long v) => a => v - a;

        [Regex(@"acc = ([+-]?\d+) - acc if acc ([<>]) ([+-]?\d+)$")]
        public static Func<long, long> SubAccFromIf(long v, char op, long v2) => a => LtGt(a, op, v2) ? v - a : a;

        [Regex(@"acc = acc [+] ([+-]?\d+)$")]
        public static Func<long, long> AddToAcc(long v) => a => a + v;

        [Regex(@"acc = acc [+] ([+-]?\d+) if acc ([<>]) ([+-]?\d+)$")]
        public static Func<long, long> AddToAccIf(long v, char op, long v2) => a => LtGt(a, op, v2) ? a + v : a;
    }

    class Machine
    {
        Func<long, long>[] Instrs;
        public Machine(string input)
        {
            Instrs = Parser.Factory<Func<long, long>, Factory>(input).ToArray();
        }

        public long Run(long val)
        {
            long init = val;
            for (int i = 0; i < Instrs.Length; ++i)
            {
                val = Instrs[i](val);
            }

            //Console.WriteLine($"[{init}] = {val}");

            return val;
        }

        public (bool inside, long direction) CheckBoundary(long position)
        {
            //Console.WriteLine();

            long v1 = Run(position - 1) - 2026;
            long v2 = Run(position) - 2026;
            long v3 = Run(position + 1) - 2026;

            if (v1 != 0 && v2 == 0 && v3 == 0)
            {
                Console.WriteLine($"Lower boundary at {position}");
                return (true, 1);
            }
            else if (v1 == 0 && v2 == 0 && v3 != 0)
            {
                Console.WriteLine($"upper boundary at {position}");
                return (true, -1);
            }
            else if (v1 == v2 && v2 == v3)
            {
                //Console.WriteLine($"inside region at {position}");
                return (true, 0);
            }
            else if (v2 != 0)
            {
                if (v1 < v2)
                {
                    Console.WriteLine($"{v1}:{v2}:{v3} <<< ");
                    return (false, -v2);
                }
                else if (v2 > v3)
                {
                    Console.WriteLine($"{v1}:{v2}:{v3} >>> ");
                    return (false, v2);
                }
            }
            return (false, 1);
        }

        public (long low, long high) FindNextRegion(long initial = 0)
        {
            var check = CheckBoundary(initial);
            long start = -1;
            long end = -1;

            if (check.inside == false)
            {

                long next = check.direction + initial;

                var check2 = CheckBoundary(next);
                if (check2.inside && check2.direction == 1) // lower boundary
                {
                    start = next;
                }


                for (long i = 1000000; i < 10000000000; i += 1000000)
                {
                    var check3 = CheckBoundary(next + i);
                    if (check3.inside != true)
                    {

                        var check4 = CheckBoundary(next + i + check3.direction);
                        if (check4.inside && check4.direction == -1)
                        {
                            end = next + i + check3.direction;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("???");
                        }
                    }
                }
            }
            return (start, end);
        }

        public long SkipSpace((long low, long high) lastRegion)
        {
            //long current = initial;


            long jumpSize = 1;
            long last = 0;
            for (int i = 0; i < 1000; ++i)
            {
                var jump = lastRegion.high + jumpSize;
                var v2 = Run(jump);
                var v3 = v2 - 2026;
                //Console.WriteLine($"[{jump}] = {v2} ({jumpSize} : {v3})");

                if (v3 != jumpSize)
                {
                    var dir = CheckBoundary(jump);

                    var check = Run(jump);
                    var halfJump = (last + jump) / 2;
                    var check2 = Run(halfJump);

                    if (dir.direction > 0)
                    {
                        return jump;
                        //// found lead-in to next region
                        //Console.WriteLine($"{check - check2} {halfJump} {jump - halfJump}");
                        //if ((check - check2) == (halfJump - jump))
                        //{
                        //    return jump;
                        //}

                        //if (check-check2 < 0)
                        //{

                        //    var check3 = CheckBoundary(halfJump);

                        //    var check4 = CheckBoundary(halfJump + check3.direction);

                        //    return jump;
                        //}
                    }
                    else if (dir.direction == 0)
                    {
                        // landed inside next region

                        if (check == 2026 && check2 != 2026)
                        {
                            return halfJump;
                        }

                        Console.WriteLine("...");
                    }

                    throw new Exception("???");

                }
                last = jump;

                if (i < 30)
                {
                    jumpSize *= 2;
                }
                else
                {
                    jumpSize += (jumpSize / 100000);
                }
            }

            return 0;
            //throw new Exception("!!!");
        }
    }

    public static long Part1(string input)
    {
        var m = new Machine(input);

        return m.Run(2026);
    }

    public static long Part2(string input)
    {
        var m = new Machine(input);

        long count = 0;

        long search = 0;
        while (true)
        {

            var region = m.FindNextRegion(search);

            count += (region.high - region.low) + 1;

            Console.WriteLine($" ... {count} ... ");

            Console.WriteLine(region);

            search = m.SkipSpace(region);

            if (search == 0) return count;

            Console.WriteLine("---------------");
            
        }


        // ?  13839043575 -- too low
        // ?   7859232117  -- TOO LOW
        // ?   9388750967  -- still too low
        // ? 394269658145

        //   


        return count;
    }

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine("- Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}