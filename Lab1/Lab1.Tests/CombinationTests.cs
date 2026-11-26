using System;
using Lab1;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab1.Tests
{
    [TestClass]
    public class CombinationTests
    {
        // Тест 1: C(5, 2) = 10 — звичайний випадок
        [TestMethod]
        public void Count_N5M2_Returns10()
        {
            // Arrange
            var c = new Combination(5, 2);
            // Act
            long result = c.Count();
            // Assert
            Assert.AreEqual(10L, result);
        }

        // Тест 2: C(7, 0) = 1 — вибір нуля елементів
        [TestMethod]
        public void Count_MIsZero_Returns1()
        {
            // Arrange
            var c = new Combination(7, 0);
            // Act
            long result = c.Count();
            // Assert
            Assert.AreEqual(1L, result);
        }

        // Тест 3: C(7, 7) = 1 — вибір усіх елементів
        [TestMethod]
        public void Count_MEqualsN_Returns1()
        {
            // Arrange
            var c = new Combination(7, 7);
            // Act
            long result = c.Count();
            // Assert
            Assert.AreEqual(1L, result);
        }

        // Тест 4: C(62, 31) = 465428353255261088 — результат вміщується в long,
        // проміжні обчислення не повинні спричиняти переповнення
        [TestMethod]
        public void Count_N62M31_ReturnsWithoutOverflow()
        {
            // Arrange
            var c = new Combination(62, 31);
            // Act
            long result = c.Count();
            // Assert
            Assert.AreEqual(465428353255261088L, result);
        }

        // Тест 5: C(100, 50) не вміщується в long — очікується OverflowException
        [TestMethod]
        public void Count_N100M50_ThrowsOverflowException()
        {
            // Arrange
            var c = new Combination(100, 50);
            // Act & Assert
            Assert.ThrowsExactly<OverflowException>(() => c.Count());
        }

        // Тест 6: m > n — сполучення не існує, очікується ArgumentOutOfRangeException
        [TestMethod]
        public void Constructor_MGreaterThanN_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            int n = 3, m = 5;
            // Act & Assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Combination(n, m));
        }

        // Тест 7: від'ємне n — очікується ArgumentOutOfRangeException
        [TestMethod]
        public void Constructor_NegativeN_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            int n = -1, m = 0;
            // Act & Assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Combination(n, m));
        }

        // Тест 8: C(5, 2) і C(5, 2) — однакові n та m, об'єкти рівні
        [TestMethod]
        public void Equals_SameNAndM_ReturnsTrue()
        {
            // Arrange
            var a = new Combination(5, 2);
            var b = new Combination(5, 2);
            // Act
            bool result = a.Equals(b);
            // Assert
            Assert.IsTrue(result);
        }

        // Тест 9: C(5, 2) і C(5, 3) — однакова кількість (10), але різні m, об'єкти не рівні
        [TestMethod]
        public void Equals_SameCountDifferentM_ReturnsFalse()
        {
            // Arrange
            var a = new Combination(5, 2);
            var b = new Combination(5, 3);
            // Act
            bool result = a.Equals(b);
            // Assert
            Assert.IsFalse(result);
        }

        // Тест 10: порівняння з null — об'єкти не рівні
        [TestMethod]
        public void Equals_Null_ReturnsFalse()
        {
            // Arrange
            var a = new Combination(5, 2);
            // Act
            bool result = a.Equals(null);
            // Assert
            Assert.IsFalse(result);
        }

        // Тест 11: C(4, 2) = 6 менше за C(5, 2) = 10 — від'ємний результат
        [TestMethod]
        public void CompareTo_SmallerCount_ReturnsNegative()
        {
            // Arrange
            var a = new Combination(4, 2);
            var b = new Combination(5, 2);
            // Act
            int result = a.CompareTo(b);
            // Assert
            Assert.IsLessThan(0, result);
        }

        // Тест 12: C(5, 2) і C(5, 3) мають однакову кількість — результат 0
        [TestMethod]
        public void CompareTo_SameCount_ReturnsZero()
        {
            // Arrange
            var a = new Combination(5, 2);
            var b = new Combination(5, 3);
            // Act
            int result = a.CompareTo(b);
            // Assert
            Assert.AreEqual(0, result);
        }

        // Тест 13: порівняння з null — очікується ArgumentNullException
        [TestMethod]
        public void CompareTo_Null_ThrowsArgumentNullException()
        {
            // Arrange
            var a = new Combination(5, 2);
            // Act & Assert
            Assert.ThrowsExactly<ArgumentNullException>(() => a.CompareTo(null));
        }

        // Тест 14: текстове подання сполучення
        [TestMethod]
        public void ToString_N5M2_ReturnsFormattedString()
        {
            // Arrange
            var c = new Combination(5, 2);
            // Act
            string result = c.ToString();
            // Assert
            Assert.AreEqual("C(5, 2) = 10", result);
        }
    }
}
