using System;

namespace EmployeeLibrary
{
    public static class EmployeeFactory
    {
        public static readonly string[] Kinds = { "Погодинна оплата", "Посадовий оклад", "Відрядна оплата" };

        public static string[] ParameterNames(int kind)
        {
            switch (kind)
            {
                case 0: return new[] { "Кількість годин:", "Ставка за годину, грн:" };
                case 1: return new[] { "Оклад, грн:" };
                case 2: return new[] { "Кількість виробів, шт.:", "Ціна за виріб, грн:" };
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        public static Employee Create(int kind, string name, decimal first, decimal second)
        {
            switch (kind)
            {
                case 0: return new HourlyEmployee(name, first, second);
                case 1: return new SalariedEmployee(name, first);
                case 2: return new PieceworkEmployee(name, first, second);
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }
    }
}
