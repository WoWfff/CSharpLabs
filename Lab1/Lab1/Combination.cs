using System;

namespace Lab1
{
    public class Combination : ICombination
    {
        private int n;
        private int m;

        public int N
        {
            get { return n; }
            set
            {
                if (value < 0 || value < m)
                    throw new ArgumentOutOfRangeException(nameof(N), "n має бути >= 0 і >= m");
                n = value;
            }
        }

        public int M
        {
            get { return m; }
            set
            {
                if (value < 0 || value > n)
                    throw new ArgumentOutOfRangeException(nameof(M), "m має бути в межах [0; n]");
                m = value;
            }
        }

        public Combination() : this(0, 0) { }

        public Combination(int n, int m)
        {
            N = n;
            M = m;
        }

        public Combination(Combination other) : this(other.N, other.M) { }

        public long Count()
        {
            int k = Math.Min(m, n - m);
            long result = 1;
            for (int i = 1; i <= k; i++)
            {
                long g = Gcd(result, i);
                result = checked((result / g) * ((n - k + i) / (i / g)));
            }
            return result;
        }

        public int CompareTo(Combination other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            return Count().CompareTo(other.Count());
        }

        public override bool Equals(object obj)
        {
            return obj is Combination other && n == other.n && m == other.m;
        }

        public override int GetHashCode()
        {
            return n * 397 ^ m;
        }

        public override string ToString()
        {
            return $"C({n}, {m}) = {Count()}";
        }

        private static long Gcd(long a, long b)
        {
            while (b != 0)
            {
                long t = a % b;
                a = b;
                b = t;
            }
            return a;
        }
    }
}
