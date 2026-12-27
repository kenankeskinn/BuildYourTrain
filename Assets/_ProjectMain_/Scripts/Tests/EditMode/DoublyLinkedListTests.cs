using System;
using BuildYourTrain.Core.DataStructures;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class DoublyLinkedListTests
    {
        [Test]
        public void AddFirstAndAddLast_KeepOrder()
        {
            var list = new DoublyLinkedList<int>();
            list.AddLast(2);
            list.AddLast(3);
            list.AddFirst(1);

            AssertOrder(list, 1, 2, 3);
        }

        [Test]
        public void RemoveLast_ReturnsLastValue()
        {
            var list = Create(1, 2);

            Assert.That(list.RemoveLast(), Is.EqualTo(2));
            AssertOrder(list, 1);
            Assert.That(list.RemoveLast(), Is.EqualTo(1));
            AssertOrder(list);
        }

        [Test]
        public void EmptyList_RejectsRemoveLast()
        {
            var list = new DoublyLinkedList<int>();

            Assert.Throws<Exception>(() => list.RemoveLast());
        }

        [Test]
        public void InsertAfter_WorksInMiddleAndAtEnd()
        {
            var list = Create(1, 3);
            list.InsertAfter(list.Head, 2);
            list.InsertAfter(list.Tail, 4);

            AssertOrder(list, 1, 2, 3, 4);
        }

        [Test]
        public void Remove_WorksAtMiddleHeadAndTail()
        {
            var list = Create(1, 2, 3, 4);

            list.Remove(list.Head.next);
            AssertOrder(list, 1, 3, 4);
            list.Remove(list.Head);
            AssertOrder(list, 3, 4);
            list.Remove(list.Tail);
            AssertOrder(list, 3);
        }

        [Test]
        public void MoveAfter_MovesNodeAndNullMeansFront()
        {
            var list = Create(1, 2, 3);

            list.MoveAfter(list.Head, list.Tail);
            AssertOrder(list, 2, 3, 1);
            list.MoveAfter(list.Tail, null);
            AssertOrder(list, 1, 2, 3);
            list.MoveAfter(list.Head, list.Head);
            AssertOrder(list, 1, 2, 3);
        }

        [Test]
        public void SplitAfterThenConcat_RestoresList()
        {
            var list = Create(1, 2, 3, 4);

            DoublyLinkedList<int> detached = list.SplitAfter(list.Head.next);
            AssertOrder(list, 1, 2);
            AssertOrder(detached, 3, 4);

            list.Concat(detached);
            AssertOrder(list, 1, 2, 3, 4);
            AssertOrder(detached);
        }

        [Test]
        public void SplitAfterTail_ReturnsEmptyList()
        {
            var list = Create(1, 2);

            DoublyLinkedList<int> detached = list.SplitAfter(list.Tail);
            list.Concat(detached);

            AssertOrder(list, 1, 2);
            AssertOrder(detached);
        }

        [Test]
        public void Reverse_FlipsOrder()
        {
            var list = Create(1, 2, 3);
            list.Reverse();

            AssertOrder(list, 3, 2, 1);
        }

        private static DoublyLinkedList<int> Create(params int[] values)
        {
            var list = new DoublyLinkedList<int>();
            foreach (int value in values) list.AddLast(value);
            return list;
        }

        private static void AssertOrder(DoublyLinkedList<int> list, params int[] expected)
        {
            Assert.That(list.Count, Is.EqualTo(expected.Length));
            Assert.That(list.IsEmpty(), Is.EqualTo(expected.Length == 0));

            DLNode<int> node = list.Head;
            for (int i = 0; i < expected.Length; i++, node = node.next) Assert.That(node.value, Is.EqualTo(expected[i]));
            Assert.That(node, Is.Null);

            node = list.Tail;
            for (int i = expected.Length - 1; i >= 0; i--, node = node.prev) Assert.That(node.value, Is.EqualTo(expected[i]));
            Assert.That(node, Is.Null);
        }
    }
}
