using System;
using BuildYourTrain.Core.DataStructures;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class QueueTests
    {
        [Test]
        public void Dequeue_ReturnsOldestFirst()
        {
            var queue = new Queue<int>();
            for (int i = 1; i <= 3; i++) queue.Enqueue(i);

            for (int i = 1; i <= 3; i++) Assert.That(queue.Dequeue(), Is.EqualTo(i));
            Assert.That(queue.IsEmpty(), Is.True);
        }

        [Test]
        public void EmptiedQueue_CanBeFilledAgain()
        {
            var queue = new Queue<int>();
            queue.Enqueue(1);
            queue.Dequeue();
            queue.Enqueue(2);
            queue.Enqueue(3);

            Assert.That(queue.Count, Is.EqualTo(2));
            Assert.That(queue.Front.value, Is.EqualTo(2));
            Assert.That(queue.Front.next.value, Is.EqualTo(3));
        }

        [Test]
        public void EmptyQueue_RejectsDequeue()
        {
            var queue = new Queue<int>();

            Assert.Throws<Exception>(() => queue.Dequeue());
        }

        [Test]
        public void Clear_EmptiesQueue()
        {
            var queue = new Queue<int>();
            queue.Enqueue(1);
            queue.Clear();

            Assert.That(queue.IsEmpty(), Is.True);
            Assert.That(queue.Count, Is.Zero);
        }
    }
}
