using System;
using EmployeeLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab4.Tests
{
    [TestClass]
    public class EmployeeTests
    {
        // Тест 1: погодинна оплата — кількість годин, помножена на ставку
        [TestMethod]
        public void Salary_HourlyEmployee_HoursTimesRate()
        {
            // Arrange
            var employee = new HourlyEmployee("Іваненко І.І.", 160, 150);
            // Act
            decimal salary = employee.Salary();
            // Assert
            Assert.AreEqual(24000m, salary);
        }

        // Тест 2: посадовий оклад — заробітна плата дорівнює окладу
        [TestMethod]
        public void Salary_SalariedEmployee_EqualsMonthlySalary()
        {
            // Arrange
            var employee = new SalariedEmployee("Петренко П.П.", 25000);
            // Act
            decimal salary = employee.Salary();
            // Assert
            Assert.AreEqual(25000m, salary);
        }

        // Тест 3: відрядна оплата — кількість виробів, помножена на ціну виробу
        [TestMethod]
        public void Salary_PieceworkEmployee_PiecesTimesPrice()
        {
            // Arrange
            var employee = new PieceworkEmployee("Сидоренко С.С.", 400, 52.5m);
            // Act
            decimal salary = employee.Salary();
            // Assert
            Assert.AreEqual(21000m, salary);
        }

        // Тест 4: порожнє ім'я працівника — ArgumentException
        [TestMethod]
        public void Constructor_EmptyName_Throws()
        {
            // Arrange
            string name = "   ";
            // Act
            Action act = () => new SalariedEmployee(name, 10000);
            // Assert
            Assert.ThrowsExactly<ArgumentException>(act);
        }

        // Тест 5: від'ємна кількість годин — ArgumentException
        [TestMethod]
        public void Constructor_NegativeHours_Throws()
        {
            // Arrange
            decimal hours = -1;
            // Act
            Action act = () => new HourlyEmployee("Іваненко І.І.", hours, 150);
            // Assert
            Assert.ThrowsExactly<ArgumentException>(act);
        }

        // Тест 6: фабрика за формою оплати 0 створює працівника з погодинною оплатою
        [TestMethod]
        public void Create_HourlyKind_ReturnsHourlyEmployee()
        {
            // Arrange
            int kind = 0;
            // Act
            Employee employee = EmployeeFactory.Create(kind, "Іваненко І.І.", 160, 150);
            // Assert
            Assert.IsInstanceOfType(employee, typeof(HourlyEmployee));
            Assert.AreEqual(24000m, employee.Salary());
        }

        // Тест 7: фабрика за формою оплати 1 створює працівника з окладом, другий параметр не використовується
        [TestMethod]
        public void Create_SalariedKind_IgnoresSecondParameter()
        {
            // Arrange
            int kind = 1;
            // Act
            Employee employee = EmployeeFactory.Create(kind, "Петренко П.П.", 25000, 999);
            // Assert
            Assert.IsInstanceOfType(employee, typeof(SalariedEmployee));
            Assert.AreEqual(25000m, employee.Salary());
        }

        // Тест 8: невідома форма оплати — ArgumentOutOfRangeException
        [TestMethod]
        public void Create_UnknownKind_Throws()
        {
            // Arrange
            int kind = 5;
            // Act
            Action act = () => EmployeeFactory.Create(kind, "Іваненко І.І.", 1, 1);
            // Assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(act);
        }

        // Тест 9: додавання null до контейнера — ArgumentNullException
        [TestMethod]
        public void Add_Null_Throws()
        {
            // Arrange
            var staff = new Staff();
            // Act
            Action act = () => staff.Add(null);
            // Assert
            Assert.ThrowsExactly<ArgumentNullException>(act);
        }

        // Тест 10: видалення працівника за індексом зменшує кількість і зсуває решту
        [TestMethod]
        public void RemoveAt_FirstEmployee_RemovesIt()
        {
            // Arrange
            var staff = CreateStaff();
            // Act
            staff.RemoveAt(0);
            // Assert
            Assert.AreEqual(2, staff.Count);
            Assert.AreEqual("Петренко П.П.", staff[0].Name);
        }

        // Тест 11: фонд заробітної плати — сума зарплат усіх працівників
        [TestMethod]
        public void TotalSalary_ThreeEmployees_SumOfSalaries()
        {
            // Arrange
            var staff = CreateStaff();
            // Act
            decimal total = staff.TotalSalary();
            // Assert
            Assert.AreEqual(70000m, total);
        }

        // Тест 12: середня зарплата порожнього контейнера дорівнює нулю
        [TestMethod]
        public void AverageSalary_EmptyStaff_Zero()
        {
            // Arrange
            var staff = new Staff();
            // Act
            decimal average = staff.AverageSalary();
            // Assert
            Assert.AreEqual(0m, average);
        }

        // Тест 13: найбільшу зарплату має працівник з окладом 25000
        [TestMethod]
        public void HighestPaid_ThreeEmployees_ReturnsMaxSalary()
        {
            // Arrange
            var staff = CreateStaff();
            // Act
            Employee highest = staff.HighestPaid();
            // Assert
            Assert.AreEqual("Петренко П.П.", highest.Name);
        }

        // Тест 14: сортування впорядковує працівників за спаданням зарплати
        [TestMethod]
        public void SortBySalary_ThreeEmployees_Descending()
        {
            // Arrange
            var staff = CreateStaff();
            // Act
            staff.SortBySalary();
            // Assert
            Assert.AreEqual(25000m, staff[0].Salary());
            Assert.AreEqual(24000m, staff[1].Salary());
            Assert.AreEqual(21000m, staff[2].Salary());
        }

        private static Staff CreateStaff()
        {
            var staff = new Staff();
            staff.Add(new HourlyEmployee("Іваненко І.І.", 160, 150));
            staff.Add(new SalariedEmployee("Петренко П.П.", 25000));
            staff.Add(new PieceworkEmployee("Сидоренко С.С.", 400, 52.5m));
            return staff;
        }
    }
}
