using System;

namespace Lab3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var light = new TrafficLight();
            Console.WriteLine($"t = 0 с: {light}");
            for (int t = 1; t <= 63; t++)
            {
                string before = light.Signal;
                light.Tick(1);
                if (light.Signal != before)
                    Console.WriteLine($"t = {t} с: {light}");
            }
            Console.WriteLine();

            light.Tick(40);
            Console.WriteLine($"Tick(40): {light}");
            light.Switch();
            Console.WriteLine($"Switch(): {light}");
            Console.WriteLine();

            var green = new TrafficLight(new GreenState());
            Console.WriteLine($"new TrafficLight(new GreenState()): {green}");
            green.Tick(28);
            Console.WriteLine($"Tick(28): {green}");
            Console.WriteLine();

            try
            {
                green.Tick(-5);
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Tick(-5): {e.Message}");
            }
        }
    }
}
