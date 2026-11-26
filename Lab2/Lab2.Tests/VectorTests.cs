using System;
using VectorLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab2.Tests
{
    [TestClass]
    public class VectorTests
    {
        // Тест 1: (1; 2; 3) + (4; -1; 2) = (5; 1; 5)
        [TestMethod]
        public void Add_SameDimension_ReturnsSum()
        {
            // Arrange
            var a = new Vector(new double[] { 1, 2, 3 });
            var b = new Vector(new double[] { 4, -1, 2 });
            // Act
            Vector result = a + b;
            // Assert
            Assert.IsTrue(result == new Vector(new double[] { 5, 1, 5 }));
        }

        // Тест 2: додавання векторів різної розмірності — ArgumentException
        [TestMethod]
        public void Add_DifferentDimensions_Throws()
        {
            // Arrange
            var a = new Vector(new double[] { 1, 2, 3 });
            var b = new Vector(new double[] { 1, 2 });
            // Act
            Action act = () => { var r = a + b; };
            // Assert
            Assert.ThrowsExactly<ArgumentException>(act);
        }

        // Тест 3: (1; 2; 3) - (4; -1; 2) = (-3; 3; 1)
        [TestMethod]
        public void Subtract_SameDimension_ReturnsDifference()
        {
            // Arrange
            var a = new Vector(new double[] { 1, 2, 3 });
            var b = new Vector(new double[] { 4, -1, 2 });
            // Act
            Vector result = a - b;
            // Assert
            Assert.IsTrue(result == new Vector(new double[] { -3, 3, 1 }));
        }

        // Тест 4: (1; 2; 3) * 2 = (2; 4; 6)
        [TestMethod]
        public void MultiplyByNumber_Right_ReturnsScaled()
        {
            // Arrange
            var a = new Vector(new double[] { 1, 2, 3 });
            // Act
            Vector result = a * 2;
            // Assert
            Assert.IsTrue(result == new Vector(new double[] { 2, 4, 6 }));
        }

        // Тест 5: 0.5 * (4; -1; 2) = (2; -0.5; 1)
        [TestMethod]
        public void MultiplyByNumber_Left_ReturnsScaled()
        {
            // Arrange
            var b = new Vector(new double[] { 4, -1, 2 });
            // Act
            Vector result = 0.5 * b;
            // Assert
            Assert.IsTrue(result == new Vector(new double[] { 2, -0.5, 1 }));
        }

        // Тест 6: (1; 2; 3) * (4; -1; 2) = 8
        [TestMethod]
        public void DotProduct_SameDimension_ReturnsScalar()
        {
            // Arrange
            var a = new Vector(new double[] { 1, 2, 3 });
            var b = new Vector(new double[] { 4, -1, 2 });
            // Act
            double result = a * b;
            // Assert
            Assert.AreEqual(8.0, result, 1e-9);
        }

        // Тест 7: скалярний добуток векторів різної розмірності — ArgumentException
        [TestMethod]
        public void DotProduct_DifferentDimensions_Throws()
        {
            // Arrange
            var a = new Vector(new double[] { 1, 2, 3 });
            var b = new Vector(new double[] { 1, 2 });
            // Act
            Action act = () => { double r = a * b; };
            // Assert
            Assert.ThrowsExactly<ArgumentException>(act);
        }

        // Тест 8: ненульовий вектор інтерпретується як true
        [TestMethod]
        public void True_NonZeroVector_IsTrue()
        {
            // Arrange
            var a = new Vector(new double[] { 0, 0, 1 });
            // Act
            bool result = a ? true : false;
            // Assert
            Assert.IsTrue(result);
        }

        // Тест 9: нульовий вектор інтерпретується як false
        [TestMethod]
        public void False_ZeroVector_IsFalse()
        {
            // Arrange
            var zero = new Vector(3);
            // Act
            bool result = zero ? true : false;
            // Assert
            Assert.IsFalse(result);
        }

        // Тест 10: неявне приведення double[] -> Vector
        [TestMethod]
        public void ImplicitConversion_FromArray_CreatesVector()
        {
            // Arrange
            double[] arr = { 1, 2, 3 };
            // Act
            Vector v = arr;
            // Assert
            Assert.AreEqual(3, v.Dimension);
            Assert.AreEqual(2.0, v[1]);
        }

        // Тест 11: явне приведення Vector -> double дає довжину: |(3; 4)| = 5
        [TestMethod]
        public void ExplicitConversion_ToDouble_ReturnsLength()
        {
            // Arrange
            var v = new Vector(new double[] { 3, 4 });
            // Act
            double result = (double)v;
            // Assert
            Assert.AreEqual(5.0, result, 1e-9);
        }

        // Тест 12: вектори з однаковими координатами рівні
        [TestMethod]
        public void Equality_SameCoordinates_ReturnsTrue()
        {
            // Arrange
            var a = new Vector(new double[] { 1, 2, 3 });
            var b = new Vector(new double[] { 1, 2, 3 });
            // Act
            bool result = a == b;
            // Assert
            Assert.IsTrue(result);
        }

        // Тест 13: вектори різної розмірності не рівні
        [TestMethod]
        public void Inequality_DifferentDimensions_ReturnsTrue()
        {
            // Arrange
            var a = new Vector(new double[] { 1, 2 });
            var b = new Vector(new double[] { 1, 2, 0 });
            // Act
            bool result = a != b;
            // Assert
            Assert.IsTrue(result);
        }

        // Тест 14: порівняння з null
        [TestMethod]
        public void Equality_WithNull_ReturnsFalse()
        {
            // Arrange
            var a = new Vector(new double[] { 1, 2, 3 });
            // Act
            bool result = a == null;
            // Assert
            Assert.IsFalse(result);
        }

        // Тест 15: |(3; 4)| = 5 > |(1; 1)|
        [TestMethod]
        public void Greater_LongerVector_ReturnsTrue()
        {
            // Arrange
            var a = new Vector(new double[] { 3, 4 });
            var b = new Vector(new double[] { 1, 1 });
            // Act
            bool result = a > b;
            // Assert
            Assert.IsTrue(result);
        }

        // Тест 16: |(1; 1)| < |(3; 4)|
        [TestMethod]
        public void Less_ShorterVector_ReturnsTrue()
        {
            // Arrange
            var a = new Vector(new double[] { 1, 1 });
            var b = new Vector(new double[] { 3, 4 });
            // Act
            bool result = a < b;
            // Assert
            Assert.IsTrue(result);
        }

        // Тест 17: індексатор із запису та читання координати
        [TestMethod]
        public void Indexer_SetAndGet_ReturnsValue()
        {
            // Arrange
            var v = new Vector(3);
            // Act
            v[2] = 7;
            // Assert
            Assert.AreEqual(7.0, v[2]);
        }

        // Тест 18: індекс поза межами — IndexOutOfRangeException
        [TestMethod]
        public void Indexer_OutOfRange_Throws()
        {
            // Arrange
            var v = new Vector(3);
            // Act
            Action act = () => { double x = v[3]; };
            // Assert
            Assert.ThrowsExactly<IndexOutOfRangeException>(act);
        }

        // Тест 19: розмірність менше 1 — ArgumentOutOfRangeException
        [TestMethod]
        public void Constructor_ZeroDimension_Throws()
        {
            // Arrange
            int dimension = 0;
            // Act
            Action act = () => new Vector(dimension);
            // Assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(act);
        }

        // Тест 20: конструктор копіювання створює незалежну копію
        [TestMethod]
        public void CopyConstructor_ChangeCopy_OriginalUnchanged()
        {
            // Arrange
            var a = new Vector(new double[] { 1, 2, 3 });
            // Act
            var c = new Vector(a);
            c[0] = 10;
            // Assert
            Assert.AreEqual(1.0, a[0]);
        }

        // Тест 21: ToString
        [TestMethod]
        public void ToString_Vector_ReturnsCoordinates()
        {
            // Arrange
            var v = new Vector(new double[] { 1, -2, 3 });
            // Act
            string result = v.ToString();
            // Assert
            Assert.AreEqual("(1; -2; 3)", result);
        }
    }
}
