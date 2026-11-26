using System;
using VectorLibrary;

namespace Lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Vector a = new double[] { 1, 2, 3 };
            var b = new Vector(new double[] { 4, -1, 2 });
            var c = new Vector(a);
            var zero = new Vector(3);

            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");
            Console.WriteLine($"c = new Vector(a) = {c}");
            Console.WriteLine($"zero = new Vector(3) = {zero}");
            Console.WriteLine();

            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * 2 = {a * 2}");
            Console.WriteLine($"0.5 * b = {0.5 * b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine();

            Console.WriteLine($"a == c: {a == c}");
            Console.WriteLine($"a != b: {a != b}");
            Console.WriteLine($"a > b: {a > b}");
            Console.WriteLine($"a < b: {a < b}");
            Console.WriteLine();

            Console.WriteLine(a ? "a — ненульовий вектор" : "a — нульовий вектор");
            Console.WriteLine(zero ? "zero — ненульовий вектор" : "zero — нульовий вектор");
            Console.WriteLine($"(double)a = |a| = {(double)a:F4}");
            Console.WriteLine();

            c[0] = 10;
            Console.WriteLine($"c[0] = 10 -> c = {c}, c[2] = {c[2]}");
            c.Dimension = 5;
            Console.WriteLine($"c.Dimension = 5 -> c = {c}");
            Console.WriteLine();

            try
            {
                Console.WriteLine(a + c);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"a + c: {e.Message}");
            }
            Console.WriteLine();

            var d = new Vector();
            Console.WriteLine("Введення вектора d:");
            d.Input();
            Console.WriteLine($"d = {d}");
            Console.WriteLine($"|d| = {(double)d:F4}");
        }
    }
}
