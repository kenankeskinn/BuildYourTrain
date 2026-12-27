using System;
using BuildYourTrain.Core.DataStructures;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class MinHeapTests
    {
        [Test]
        public void Pop_ReturnsSmallestPriorityFirst()
        {
            var heap = new MinHeap<int>(2);
            foreach (int value in new[] { 5, 2, 9, 1, 5, 6, 0 }) heap.Push(value, value);

            foreach (int expected in new[] { 0, 1, 2, 5, 5, 6, 9 })
            {
                Assert.That(heap.PeekPriority(), Is.EqualTo(expected));
                Assert.That(heap.Pop(), Is.EqualTo(expected));
            }

            Assert.That(heap.IsEmpty(), Is.True);
        }

        [Test]
        public void EmptyHeap_RejectsPopAndPeek()
        {
            var heap = new MinHeap<int>(0);

            Assert.Throws<Exception>(() => heap.Pop());
            Assert.Throws<Exception>(() => heap.PeekPriority());
        }

        [Test]
        public void PushAfterPop_KeepsOrder()
        {
            var heap = new MinHeap<string>(4);
            heap.Push("late", 8f);
            heap.Push("early", 1f);
            heap.Pop();
            heap.Push("middle", 4f);

            Assert.That(heap.Pop(), Is.EqualTo("middle"));
            Assert.That(heap.Pop(), Is.EqualTo("late"));
        }
    }
}
