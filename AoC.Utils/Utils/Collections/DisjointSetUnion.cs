namespace AoC.Utils.Collections
{
    public class DisjointSetUnion
    {
        private readonly int[] parent;
        private readonly int[] size;

        public int Count { get; private set; }

        public DisjointSetUnion(int count)
        {
            parent = new int[count];
            size = new int[count];

            for (var i = 0; i < count; i++)
            {
                parent[i] = i;
                size[i] = 1;
            }

            Count = count;
        }

        public int Find(int x)
        {
            // Path compression
            while (parent[x] != x)
            {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }

            return x;
        }

        public bool Union(int a, int b)
        {
            a = Find(a);
            b = Find(b);

            if (a == b)
                return false;

            // Union by size: attach the smaller tree to the larger.
            if (size[a] < size[b])
                (a, b) = (b, a);

            parent[b] = a;
            size[a] += size[b];

            Count--;

            return true;
        }

        public bool Connected(int a, int b) => Find(a) == Find(b);

        public int Size(int x) => size[Find(x)];

        public IEnumerable<int> Roots
        {
            get
            {
                for (var i = 0; i < parent.Length; i++)
                    if (parent[i] == i)
                        yield return i;
            }
        }

        public IEnumerable<int> Sizes => Roots.Select(root => size[root]);
    }
}
