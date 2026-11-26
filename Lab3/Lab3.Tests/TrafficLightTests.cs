using System;
using Lab3;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab3.Tests
{
    [TestClass]
    public class TrafficLightTests
    {
        // Тест 1: світлофор за замовчуванням починає з червоного сигналу
        [TestMethod]
        public void Constructor_Default_StartsWithRed()
        {
            // Arrange
            // Act
            var light = new TrafficLight();
            // Assert
            Assert.IsInstanceOfType(light.State, typeof(RedState));
            Assert.AreEqual("Червоний", light.Signal);
            Assert.AreEqual(0, light.Elapsed);
        }

        // Тест 2: конструктор із заданим станом (зелений) встановлює відповідний сигнал
        [TestMethod]
        public void Constructor_GreenState_SignalIsGreen()
        {
            // Arrange
            var state = new GreenState();
            // Act
            var light = new TrafficLight(state);
            // Assert
            Assert.AreSame(state, light.State);
            Assert.AreEqual("Зелений", light.Signal);
        }

        // Тест 3: конструктор із null замість стану — ArgumentNullException
        [TestMethod]
        public void Constructor_NullState_Throws()
        {
            // Arrange
            ITrafficLightState state = null;
            // Act
            Action act = () => new TrafficLight(state);
            // Assert
            Assert.ThrowsExactly<ArgumentNullException>(act);
        }

        // Тест 4: Червоний -> Червоний та жовтий
        [TestMethod]
        public void Switch_FromRed_RedYellow()
        {
            // Arrange
            var light = new TrafficLight(new RedState());
            // Act
            light.Switch();
            // Assert
            Assert.IsInstanceOfType(light.State, typeof(RedYellowState));
            Assert.AreEqual("Червоний та жовтий", light.Signal);
        }

        // Тест 5: Червоний та жовтий -> Зелений
        [TestMethod]
        public void Switch_FromRedYellow_Green()
        {
            // Arrange
            var light = new TrafficLight(new RedYellowState());
            // Act
            light.Switch();
            // Assert
            Assert.IsInstanceOfType(light.State, typeof(GreenState));
            Assert.AreEqual("Зелений", light.Signal);
        }

        // Тест 6: Зелений -> Зелений блимаючий
        [TestMethod]
        public void Switch_FromGreen_GreenBlinking()
        {
            // Arrange
            var light = new TrafficLight(new GreenState());
            // Act
            light.Switch();
            // Assert
            Assert.IsInstanceOfType(light.State, typeof(GreenBlinkingState));
            Assert.AreEqual("Зелений блимаючий", light.Signal);
        }

        // Тест 7: Зелений блимаючий -> Жовтий
        [TestMethod]
        public void Switch_FromGreenBlinking_Yellow()
        {
            // Arrange
            var light = new TrafficLight(new GreenBlinkingState());
            // Act
            light.Switch();
            // Assert
            Assert.IsInstanceOfType(light.State, typeof(YellowState));
            Assert.AreEqual("Жовтий", light.Signal);
        }

        // Тест 8: Жовтий -> Червоний
        [TestMethod]
        public void Switch_FromYellow_Red()
        {
            // Arrange
            var light = new TrafficLight(new YellowState());
            // Act
            light.Switch();
            // Assert
            Assert.IsInstanceOfType(light.State, typeof(RedState));
            Assert.AreEqual("Червоний", light.Signal);
        }

        // Тест 9: Червоний, минуло 29 с із 30 — стан не змінюється
        [TestMethod]
        public void Tick_LessThanDuration_StateUnchanged()
        {
            // Arrange
            var light = new TrafficLight();
            // Act
            light.Tick(29);
            // Assert
            Assert.AreEqual("Червоний", light.Signal);
            Assert.AreEqual(29, light.Elapsed);
        }

        // Тест 10: Червоний, минуло рівно 30 с — перехід у «Червоний та жовтий», лічильник часу 0
        [TestMethod]
        public void Tick_EqualToDuration_SwitchesState()
        {
            // Arrange
            var light = new TrafficLight();
            // Act
            light.Tick(30);
            // Assert
            Assert.AreEqual("Червоний та жовтий", light.Signal);
            Assert.AreEqual(0, light.Elapsed);
        }

        // Тест 11: Червоний, минуло 33 с (30 + 2 + 1) — Зелений, 1 с у стані
        [TestMethod]
        public void Tick_OverSeveralDurations_CarriesRemainder()
        {
            // Arrange
            var light = new TrafficLight();
            // Act
            light.Tick(33);
            // Assert
            Assert.AreEqual("Зелений", light.Signal);
            Assert.AreEqual(1, light.Elapsed);
        }

        // Тест 12: повний цикл 63 с (30 + 2 + 25 + 3 + 3) — знову Червоний, 0 с
        [TestMethod]
        public void Tick_FullCycle_ReturnsToRed()
        {
            // Arrange
            var light = new TrafficLight();
            // Act
            light.Tick(63);
            // Assert
            Assert.IsInstanceOfType(light.State, typeof(RedState));
            Assert.AreEqual(0, light.Elapsed);
        }

        // Тест 13: від'ємний час — ArgumentOutOfRangeException
        [TestMethod]
        public void Tick_Negative_Throws()
        {
            // Arrange
            var light = new TrafficLight();
            // Act
            Action act = () => light.Tick(-1);
            // Assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(act);
        }

        // Тест 14: Червоний, минуло 10 с — "Червоний (10 з 30 с)"
        [TestMethod]
        public void ToString_RedAfter10Seconds_ReturnsSignalAndTime()
        {
            // Arrange
            var light = new TrafficLight();
            light.Tick(10);
            // Act
            string result = light.ToString();
            // Assert
            Assert.AreEqual("Червоний (10 з 30 с)", result);
        }
    }
}
