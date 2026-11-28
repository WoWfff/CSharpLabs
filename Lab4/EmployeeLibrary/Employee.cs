using System;

namespace EmployeeLibrary
{
    public abstract class Employee
    {
        private string name;

        protected Employee(string name)
        {
            Name = name;
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Не вказано прізвище та ініціали працівника");
                name = value.Trim();
            }
        }

        public abstract string PaymentDescription { get; }

        public abstract decimal Salary();

        public override string ToString()
        {
            return $"{Name} — {PaymentDescription} = {Salary():N2} грн";
        }

        protected static decimal CheckNotNegative(decimal value)
        {
            if (value < 0)
                throw new ArgumentException("Значення не може бути від'ємним");
            return value;
        }
    }
}
