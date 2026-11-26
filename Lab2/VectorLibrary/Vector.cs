using System;

namespace VectorLibrary
{
    public class Vector
    {
        private int dimension;
        private double[] coordinates;

        public int Dimension
        {
            get { return dimension; }
            set
            {
                if (value < 1)
                    throw new ArgumentOutOfRangeException(nameof(Dimension), "Розмірність має бути >= 1");
                Array.Resize(ref coordinates, value);
                dimension = value;
            }
        }

        public double this[int index]
        {
            get
            {
                CheckIndex(index);
                return coordinates[index];
            }
            set
            {
                CheckIndex(index);
                coordinates[index] = value;
            }
        }

        public Vector() : this(1) { }

        public Vector(int dimension)
        {
            coordinates = new double[0];
            Dimension = dimension;
        }

        public Vector(double[] coordinates)
        {
            if (coordinates == null)
                throw new ArgumentNullException(nameof(coordinates));
            this.coordinates = new double[0];
            Dimension = coordinates.Length;
            Array.Copy(coordinates, this.coordinates, dimension);
        }

        public Vector(Vector other) : this(other.coordinates) { }

        public void Input()
        {
            Console.Write("Розмірність: ");
            Dimension = int.Parse(Console.ReadLine());
            for (int i = 0; i < dimension; i++)
            {
                Console.Write($"x[{i}] = ");
                coordinates[i] = double.Parse(Console.ReadLine());
            }
        }

        public override string ToString()
        {
            return "(" + string.Join("; ", coordinates) + ")";
        }

        public static Vector operator +(Vector a, Vector b)
        {
            CheckDimensions(a, b);
            var result = new Vector(a.dimension);
            for (int i = 0; i < a.dimension; i++)
                result.coordinates[i] = a.coordinates[i] + b.coordinates[i];
            return result;
        }

        public static Vector operator -(Vector a, Vector b)
        {
            CheckDimensions(a, b);
            var result = new Vector(a.dimension);
            for (int i = 0; i < a.dimension; i++)
                result.coordinates[i] = a.coordinates[i] - b.coordinates[i];
            return result;
        }

        public static Vector operator *(Vector v, double k)
        {
            var result = new Vector(v.dimension);
            for (int i = 0; i < v.dimension; i++)
                result.coordinates[i] = v.coordinates[i] * k;
            return result;
        }

        public static Vector operator *(double k, Vector v)
        {
            return v * k;
        }

        public static double operator *(Vector a, Vector b)
        {
            CheckDimensions(a, b);
            double result = 0;
            for (int i = 0; i < a.dimension; i++)
                result += a.coordinates[i] * b.coordinates[i];
            return result;
        }

        public static bool operator true(Vector v)
        {
            for (int i = 0; i < v.dimension; i++)
                if (v.coordinates[i] != 0)
                    return true;
            return false;
        }

        public static bool operator false(Vector v)
        {
            return v ? false : true;
        }

        public static implicit operator Vector(double[] coordinates)
        {
            return new Vector(coordinates);
        }

        public static explicit operator double(Vector v)
        {
            return Math.Sqrt(v * v);
        }

        public static bool operator ==(Vector a, Vector b)
        {
            if (ReferenceEquals(a, b))
                return true;
            if (a is null || b is null || a.dimension != b.dimension)
                return false;
            for (int i = 0; i < a.dimension; i++)
                if (a.coordinates[i] != b.coordinates[i])
                    return false;
            return true;
        }

        public static bool operator !=(Vector a, Vector b)
        {
            return !(a == b);
        }

        public static bool operator >(Vector a, Vector b)
        {
            return (double)a > (double)b;
        }

        public static bool operator <(Vector a, Vector b)
        {
            return (double)a < (double)b;
        }

        public override bool Equals(object obj)
        {
            return obj is Vector other && this == other;
        }

        public override int GetHashCode()
        {
            int hash = dimension;
            for (int i = 0; i < dimension; i++)
                hash = hash * 397 ^ coordinates[i].GetHashCode();
            return hash;
        }

        private void CheckIndex(int index)
        {
            if (index < 0 || index >= dimension)
                throw new IndexOutOfRangeException($"Індекс має бути в межах [0; {dimension - 1}]");
        }

        private static void CheckDimensions(Vector a, Vector b)
        {
            if (a.dimension != b.dimension)
                throw new ArgumentException("Вектори мають бути однакової розмірності");
        }
    }
}
