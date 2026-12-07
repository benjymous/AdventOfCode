namespace AoC.Advent2026;

public class Day07 : IPuzzle
{

    public class Location
    {
        public string Id;
        public (int x, int y)? Coordinates = null;
        public (int x, int y)? Offset = null;
        public string RelativeToA;
        public string RelativeToB;
        public string Equality;

        [Regex(@"(.+) is ([+-]\d+,[+-]\d+) from (.+)")]
        public Location(string id, (int, int) offset, string relativeTo)
        {
            Id = id;
            Offset = offset;
            RelativeToA = relativeTo;
        }

        [Regex(@"(.+) is between (.+) and (.+)")]
        public Location(string id, string relativeToA, string relativeToB)
        {
            Id = id;
            RelativeToA = relativeToA;
            RelativeToB = relativeToB;
        }

        [Regex(@"(.+) is at (.+)")]
        public Location(string id, (int, int) location)
        {
            Id = id;
            Coordinates = location;
        }

        public Location(string id, string other)
        {
            Id = id;
            Equality = other;
        }

        public override string ToString()
        {
            var res = $"[{Id}] ";

            if (Coordinates != null)
            {
                res += $" at {Coordinates}";
            }
            else if (RelativeToA != null && RelativeToB != null)
            {
                res += $" between {RelativeToA} and {RelativeToB}";
            }
            else if (Offset != null)
            {
                res += $" {Offset} away from {RelativeToA}";
            }
            else if (Equality != null)
            {
                res += $" == {Equality}";
            }

            return res;
        }

        public override int GetHashCode() => ToString().GetHashCode();

        public override bool Equals(object obj)
        {
            if (obj is Location)
            {
                return obj.ToString().Equals(ToString());
            }
            return false;
        }

        public bool MatchesOtherRelative(Location other)
        {
            return RelativeToA != null &&
                   RelativeToB != null &&
                   RelativeToA == other.RelativeToA &&
                   RelativeToB == other.RelativeToB;
        }

        public bool MatchesOtherOffset(Location other)
        {
            return RelativeToA != null &&
                   Offset != null &&
                   RelativeToA == other.RelativeToA &&
                   Offset == other.Offset;
        }

        Dictionary<string, HashSet<Location>> GetSubDict(Dictionary<string, HashSet<Location>> others)
        {
            var subOthers = others.ToDictionary(v => v.Key, v => v.Value.ToHashSet());
            //subOthers[Id].Remove(this);
            subOthers.Remove(Id);
            return subOthers;
        }

        public bool TryResolve(Dictionary<string, HashSet<Location>> others, string indent)
        {
            Console.WriteLine($"{indent}Trying to resolve {this}");
            var subOthers = GetSubDict(others);
            if (Coordinates != null)
            {
                Console.WriteLine($"{indent}{Id} is at {Coordinates}");
                return true;
            }

            if (Equality != null)
            {
                if (subOthers.ContainsKey(Equality))
                {
                    if (TryResolveAny(subOthers[Equality], subOthers, indent + " "))
                    {
                        Coordinates = subOthers[Equality].First().Coordinates.Value;
                        Console.WriteLine($"{indent}**{Id} is at {Coordinates}");
                        return true;
                    }
                }
            }

            if (RelativeToA != null && RelativeToB != null)
            {
                if (subOthers.ContainsKey(RelativeToA) && subOthers.ContainsKey(RelativeToB))
                {
                    if (TryResolveAny(subOthers[RelativeToA], subOthers, indent + " ") && TryResolveAny(subOthers[RelativeToB], subOthers, indent + " "))
                    {
                        var pos = subOthers[RelativeToA].First().Coordinates.Value.OffsetBy(subOthers[RelativeToB].First().Coordinates.Value);
                        Coordinates = (pos.x / 2, pos.y / 2);
                        Console.WriteLine($"{indent}**{Id} is at {Coordinates}");
                        return true;
                    }
                }
            }

            if (Offset != null)
            {
                if (subOthers.ContainsKey(RelativeToA) && TryResolveAny(subOthers[RelativeToA], subOthers, indent + " "))
                {
                    Coordinates = subOthers[RelativeToA].First().Coordinates.Value.OffsetBy(Offset.Value);
                    Console.WriteLine($"{indent}**{Id} is at {Coordinates}");
                    return true;
                }
            }

            Console.WriteLine($"{indent}Failed to resolve {Id}");

            return false;
        }
    }

    static bool TryResolveAny(HashSet<Location> these, Dictionary<string, HashSet<Location>> others, string indent)
    {
        foreach (var l in these)
        {
            if (l.TryResolve(others, indent))
            {
                foreach (var l1 in these)
                {
                    l1.Coordinates = l.Coordinates;
                }
                return true;
            }
        }
        return false;
    }

    public static (int x, int y) Part1(Parser.AutoArray<Location> input)
    {
        var entries = input.GroupBy(e => e.Id).ToDictionary(e => e.Key, e => e.ToHashSet());

        var shovel = entries["SHOVEL"].Single();

        shovel.TryResolve(entries, "");

        return shovel.Coordinates.Value;
    }

    public class Map
    {
        Dictionary<string, HashSet<Location>> entries = [];

        public HashSet<string> Keys() => entries.Keys.ToHashSet();

        public Map(Parser.AutoArray<Location> input)
        {
            var data = input.ToArray();

            HashSet<(string, string)> equalities = [];

            for(int i= 0; i < data.Length; ++i)
            {
                var e1 = data[i];
                for (int j=0; j < data.Length; ++j)
                {
                    if (i == j) continue;

                    var e2 = data[j];

                    if (e1.Id == e2.Id)
                    {
                        if (e1.RelativeToA != null && e2.RelativeToA != null &&
                            e1.RelativeToB != null && e2.RelativeToB != null)
                        {
                            string[] e1v = [e1.RelativeToA, e1.RelativeToB];
                            string[] e2v = [e2.RelativeToA, e2.RelativeToB];

                            var intersect = e1v.Intersect(e2v).ToArray();
                            if (intersect.Any())
                            {
                                var sub1 = e1v.Single(i => !intersect.Contains(i));
                                var sub2 = e2v.Single(i => !intersect.Contains(i));

                                Console.WriteLine($"{sub1} == {sub2}");
                                equalities.Add(EntrySort(sub1, sub2));
                            }
                        }
                        else if (e1.Offset != null && e1.Offset == e2.Offset)
                        {
                            Console.WriteLine($"{e1.RelativeToA} == {e2.RelativeToA}");
                            equalities.Add(EntrySort(e1.RelativeToA, e2.RelativeToA));
                        }
                    }
                    else
                    {
                        if ((e1.RelativeToA != null && e2.RelativeToA != null &&
                            e1.RelativeToB != null && e2.RelativeToB != null))
                        {
                            if ((e1.RelativeToA == e2.RelativeToA && e1.RelativeToB == e2.RelativeToB) ||
                                (e1.RelativeToA == e2.RelativeToB && e1.RelativeToB == e2.RelativeToA) )
                            {
                                Console.WriteLine($"{e1.Id} == {e2.Id}");
                                equalities.Add(EntrySort(e1.Id, e2.Id));
                            }
                        }
                        else if (e1.Offset != null && e1.Offset == e2.Offset && e1.RelativeToA == e2.RelativeToA)
                        {
                            Console.WriteLine($"{e1.Id} == {e2.Id}");
                            equalities.Add(EntrySort(e1.Id, e2.Id));
                        }
                    }
                    
                }
            }

            data = AddSkips(data);

            data = AddReversals(data);

            data = AddSkips(data);

            data = AddEqualities(data, equalities);

            entries = data.GroupBy(e => e.Id).ToDictionary(e => e.Key, e => e.ToHashSet());
        }

        private Location[] AddSkips(Location[] data)
        {
            var res = data.ToList();

            for (int i = 0; i < data.Length; ++i)
            {
                var e1 = data[i];
                for (int j = 0; j < data.Length; ++j)
                {
                    //if (i == j) continue;

                    var e2 = data[j];

                    if (e1.RelativeToB != null && e2.Offset != null)
                    {
                        if (e1.Id == e2.RelativeToA && e1.RelativeToA == e2.Id)
                        {
                            var skip = new Location(e1.Id, e2.Offset.Value, e1.RelativeToB);
                            res.Add(skip);
                        }
                    }

                    // A ->  B  -> C  -- e1
                    // A -> +10 -> C  -- e2

                    if (e1.Offset == null && e2.Offset != null)
                    {

                        if (e1.RelativeToA == e2.Id && e1.RelativeToB == e2.RelativeToB)
                        {
                            Console.WriteLine("??");

                            var halfOff = e2.Offset.Value.DivideBy(2);

                            var skip1 = new Location(e2.Id, halfOff, e1.Id);
                            res.Add(skip1);

                            var skip2 = new Location(e1.Id, halfOff, e1.RelativeToB);
                            res.Add(skip2);
                        }

                        if (e1.RelativeToB == e2.Id && e1.RelativeToA == e2.RelativeToA)
                        {
                            Console.WriteLine("??");

                            var halfOff = e2.Offset.Value.DivideBy(2);

                            var skip1 = new Location(e2.Id, halfOff, e1.Id);
                            res.Add(skip1);

                            var skip2 = new Location(e1.Id, halfOff, e1.RelativeToA);
                            res.Add(skip2);
                        }

                    }


                   
                }
            }

            return res.Distinct().ToArray();
        }

        private Location[] AddEqualities(Location[] data, HashSet<(string, string)> equalities)
        {
            var res = data.ToList();

            foreach (var e in equalities)
            {
                res.Add(new Location(e.Item1, e.Item2));
                res.Add(new Location(e.Item2, e.Item1));
            }

            return res.Distinct().ToArray();
        }

        private Location[] AddReversals(Location[] data)
        {
            var res = data.ToList();

            foreach (var e in data)
            {
                if (e.Offset != null)
                {
                    res.Add(new Location(e.RelativeToA, (-e.Offset.Value.x, -e.Offset.Value.y), e.Id));
                }
            }

            return res.Distinct().ToArray();
        }

        static (string,string) EntrySort (string s1, string s2)
        {
            if (s1.Length < s2.Length)
            {
                return (s2, s1);
            }
            else if (s2.Length < s1.Length)
            {
                return (s1, s2);
            }
            else 
            {
                List<string> vals = [s1, s2];
                vals.Sort();
                return (vals[1], vals[0]);
            }
        }

        public bool RemapEqual(string id1, string id2)
        {
            return (entries.ContainsKey(id1) && entries[id1].Any(v => v.Equality == id2)) || (entries.ContainsKey(id2) && entries[id2].Any(v => v.Equality == id1));
        }

        void AddEntry(Location l)
        {
            if (!entries.ContainsKey(l.Id)) entries[l.Id] = [];
            entries[l.Id].Add(l);
        }

        public (int, int) Resolve(string id)
        {
            Console.WriteLine($"{entries.Sum(v => v.Value.Count)} entries");
            if (TryResolveAny(entries[id], entries, ""))
            {
                return entries[id].First().Coordinates.Value;
            }

            //bool reduced = false, anyReduced = false;

            //do
            //{
            //    reduced = false;
            //    foreach (var e in entries)
            //    {
            //        var temp = e.Value;
            //        if (TryResolveAny(temp, entries, ""))
            //        {
            //            if (temp.Count > 1)
            //            {
            //                entries[e.Key] = [e.Value.First()];
            //                reduced = true;
            //                anyReduced = true;
            //            }
            //        }
            //    }
            //}
            //while (reduced);

            //if (anyReduced) return Resolve(id);

            return (0, 0);
        }
    }

    public static (int, int) Part2(string input)
    {
        var map = new Map(input);

        //Console.ReadKey();

        var test = map.Resolve("KSM");

        return (0, 0);

        

        //return map.Resolve("X");

    }

    public void Run(string input, ILogger logger)
    {
        logger.WriteLine(" - Pt1 - " + Part1(input));
        logger.WriteLine("- Pt2 - " + Part2(input));
    }
}