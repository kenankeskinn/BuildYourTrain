using System;
using BuildYourTrain.Core;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class ScoreBoardTests
    {
        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(9, 3)]
        [TestCase(200, 1000)]
        [TestCase(200, 3)]
        public void QuickSort_MatchesArraySort(int length, int range)
        {
            var random = new Random(length + range);
            var values = new int[length];
            for (int i = 0; i < length; i++) values[i] = random.Next(range);

            var expected = (int[])values.Clone();
            Array.Sort(expected);
            new QuickSort().Sort(values, (int[])values.Clone());

            Assert.That(values, Is.EqualTo(expected));
        }

        [Test]
        public void Add_KeepsBestScoresInDescendingOrder()
        {
            var board = new ScoreBoard(new ScoreEntry[0]);

            for (int score = 1; score <= ScoreBoard.Capacity + 3; score++) board.Add(new ScoreEntry(score * 10, 1));
            board.Add(new ScoreEntry(5, 2));

            Assert.That(board.Count, Is.EqualTo(ScoreBoard.Capacity));
            Assert.That(board.Get(0).score, Is.EqualTo(130));
            Assert.That(board.Get(ScoreBoard.Capacity - 1).score, Is.EqualTo(40));
        }
    }
}
