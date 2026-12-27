using System;
using BuildYourTrain.Core.DataStructures;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class StackTests
    {
        [Test]
        public void Pop_ReturnsNewestFirst()
        {
            var stack = new Stack<int>();
            for (int i = 1; i <= 3; i++) stack.Push(i);

            for (int i = 3; i >= 1; i--) Assert.That(stack.Pop(), Is.EqualTo(i));
            Assert.That(stack.IsEmpty(), Is.True);
        }

        [Test]
        public void EmptyStack_RejectsPop()
        {
            var stack = new Stack<int>();

            Assert.Throws<Exception>(() => stack.Pop());
        }

        [Test]
        public void Clear_LeavesStackUsable()
        {
            var stack = new Stack<int>();
            stack.Push(1);
            stack.Clear();
            stack.Push(2);

            Assert.That(stack.Count, Is.EqualTo(1));
            Assert.That(stack.Top.value, Is.EqualTo(2));
        }
    }
}
