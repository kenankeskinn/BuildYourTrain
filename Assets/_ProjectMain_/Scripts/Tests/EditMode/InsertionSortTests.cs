using BuildYourTrain.Core;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class InsertionSortTests
    {
        [TestCase(new int[0], new int[0])]
        [TestCase(new[] { 4 }, new[] { 4 })]
        [TestCase(new[] { 5, 2, 9, 1, 5, 6 }, new[] { 1, 2, 5, 5, 6, 9 })]
        public void Sort_OrdersValues(int[] values, int[] expected)
        {
            new InsertionSort().Sort(values, (a, b) => a.CompareTo(b));

            Assert.That(values, Is.EqualTo(expected));
        }

        [Test]
        public void Sort_KeepsOrderOfEqualItems()
        {
            string[] words = { "bb", "a", "cc", "d", "aa" };

            new InsertionSort().Sort(words, (a, b) => a.Length.CompareTo(b.Length));

            Assert.That(words, Is.EqualTo(new[] { "a", "d", "bb", "cc", "aa" }));
        }
    }
}
