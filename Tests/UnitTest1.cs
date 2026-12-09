using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TrembachVE_01_02;

namespace Tests
{
    [TestClass]
    public class Tests
    {
        //обычные для баз класса
        [TestMethod]
        public void Q_BaseClass_Norm()
        {
            var c = new Computer("Intel", 3200, 4096);
            Assert.AreEqual(5696.00, Math.Round(c.Q(), 2));
        }

        //дробные для баз класса
        [TestMethod]
        public void Q_BaseClass_Double()
        {
            var c = new Computer("AMD", 2500.5, 1024.25);
            Assert.AreEqual(2274.50, Math.Round(c.Q(), 2));
        }

        //p больше 1500
        [TestMethod]
        public void Qp_PersonalComputer_2000()
        {
            var pc = new PersonalComputer("Intel", 3200, 4096, 2000);
            Assert.AreEqual(4696.00, Math.Round(pc.Q(), 2));
        }

        //p меньше 1500
        [TestMethod]
        public void Qp_PersonalComputer_1000()
        {
            var pc = new PersonalComputer("Intel", 3200, 4096, 1000);
            Assert.AreEqual(6496.00, Math.Round(pc.Q(), 2));
        }

        //дробные для потомка
        [TestMethod]
        public void Qp_PersonalComputer_Double()
        {
            var pc = new PersonalComputer("AMD", 2500.5, 1024.25, 100.5);
            Assert.AreEqual(2354.90, Math.Round(pc.Q(), 2));
        }

        //p на границе (должен по +0.8)
        [TestMethod]
        public void Qp_PersonalComputer_1500()
        {
            var pc = new PersonalComputer("Intel", 3200, 4096, 1500);
            Assert.AreEqual(6896.00, Math.Round(pc.Q(), 2));
        }

        //некорректный винчестер
        [TestMethod]
        public void Constructor_0()
        {
            Assert.ThrowsException<ArgumentException>(() => new PersonalComputer("Intel", 3200, 4096, 0));
        }
    }
}
