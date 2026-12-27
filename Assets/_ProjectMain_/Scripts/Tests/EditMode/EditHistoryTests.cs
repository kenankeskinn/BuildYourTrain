using System;
using BuildYourTrain.Core;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class EditHistoryTests
    {
        [Test]
        public void UndoThenRedo_WalksThroughEdits()
        {
            var history = new EditHistory<string>();
            history.Record("a");
            history.Record("b");

            Assert.That(history.Undo("c"), Is.EqualTo("b"));
            Assert.That(history.Undo("b"), Is.EqualTo("a"));
            Assert.That(history.CanUndo, Is.False);
            Assert.That(history.Redo("a"), Is.EqualTo("b"));
            Assert.That(history.Redo("b"), Is.EqualTo("c"));
            Assert.That(history.CanRedo, Is.False);
        }

        [Test]
        public void Record_AfterUndo_ClearsRedo()
        {
            var history = new EditHistory<string>();
            history.Record("a");
            history.Undo("b");
            history.Record("a");

            Assert.That(history.CanRedo, Is.False);
            Assert.That(history.Undo("c"), Is.EqualTo("a"));
        }

        [Test]
        public void EmptyHistory_RejectsUndoAndRedo()
        {
            var history = new EditHistory<string>();
            history.Record("a");
            history.Clear();

            Assert.Throws<Exception>(() => history.Undo("b"));
            Assert.Throws<Exception>(() => history.Redo("b"));
        }
    }
}
