using BuildYourTrain.Core;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class FuelTankTests
    {
        [Test]
        public void Add_StopsAtCapacity()
        {
            var tank = new FuelTank(50f);
            tank.Consume(10f);
            tank.Add(80f);

            Assert.That(tank.Amount, Is.EqualTo(50f));
        }

        [Test]
        public void Consume_StopsAtZero()
        {
            var tank = new FuelTank(50f);
            tank.Consume(80f);

            Assert.That(tank.Amount, Is.Zero);
            Assert.That(tank.IsEmpty, Is.True);
        }

        [TestCase(0f, 60f)]
        [TestCase(50f, 30f)]
        [TestCase(100f, 0f)]
        public void RemoveCapacity_TakesItsShareOfFuel(float consumed, float expected)
        {
            var tank = new FuelTank(100f);
            tank.Consume(consumed);
            tank.RemoveCapacity(40f);

            Assert.That(tank.Amount, Is.EqualTo(expected).Within(0.001f));
        }

        [Test]
        public void RemoveCapacity_LowersFillLimit()
        {
            var tank = new FuelTank(100f);
            tank.RemoveCapacity(40f);
            tank.Add(100f);

            Assert.That(tank.Amount, Is.EqualTo(60f));
        }
    }
}
