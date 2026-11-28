using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeLibrary
{
    public class Staff : IEnumerable<Employee>
    {
        private readonly List<Employee> employees = new List<Employee>();

        public int Count
        {
            get { return employees.Count; }
        }

        public Employee this[int index]
        {
            get { return employees[index]; }
        }

        public void Add(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));
            employees.Add(employee);
        }

        public void RemoveAt(int index)
        {
            employees.RemoveAt(index);
        }

        public decimal TotalSalary()
        {
            return employees.Sum(e => e.Salary());
        }

        public decimal AverageSalary()
        {
            return employees.Count == 0 ? 0 : TotalSalary() / employees.Count;
        }

        public Employee HighestPaid()
        {
            return employees.OrderByDescending(e => e.Salary()).FirstOrDefault();
        }

        public void SortBySalary()
        {
            employees.Sort((a, b) => b.Salary().CompareTo(a.Salary()));
        }

        public IEnumerator<Employee> GetEnumerator()
        {
            return employees.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public override string ToString()
        {
            Employee highest = HighestPaid();
            string highestText = highest == null ? "—" : $"{highest.Name}, {highest.Salary():N2} грн";
            string result = $"Кількість працівників: {Count}\n";
            result += $"Фонд заробітної плати: {TotalSalary():N2} грн\n";
            result += $"Середня заробітна плата: {AverageSalary():N2} грн\n";
            return result + $"Найбільша заробітна плата: {highestText}";
        }
    }
}
