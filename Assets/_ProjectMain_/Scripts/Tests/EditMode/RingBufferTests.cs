using System;
using BuildYourTrain.Core.DataStructures;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class RingBufferTests
    {
        [Test]
        public void Overwrite_DropsOldestWhenFull()
        {
            var buffer = new RingBuffer<int>(3);
            for (int i = 1; i <= 5; i++) buffer.Overwrite(i);

            Assert.That(buffer.Length, Is.EqualTo(3));
            Assert.That(buffer.Dequeue(), Is.EqualTo(3));
        }

        [Test]
        public void DequeueRear_ReturnsNewestFirst()
        {
            var buffer = new RingBuffer<int>(3);
            for (int i = 1; i <= 4; i++) buffer.Overwrite(i);

            Assert.That(buffer.DequeueRear(), Is.EqualTo(4));
            Assert.That(buffer.DequeueRear(), Is.EqualTo(3));
            Assert.That(buffer.DequeueRear(), Is.EqualTo(2));
            Assert.That(buffer.IsEmpty(), Is.True);
        }

        [Test]
        public void FullAndEmptyBuffer_RejectOperations()
        {
            var buffer = new RingBuffer<int>(1);

            Assert.Throws<Exception>(() => buffer.Dequeue());
            Assert.Throws<Exception>(() => buffer.DequeueRear());
            buffer.Enqueue(1);
            Assert.Throws<Exception>(() => buffer.Enqueue(2));
        }
    }
}
