using System;
using BuildYourTrain.Core;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class TrackTests
    {
        [TestCase(TrackSide.Left)]
        [TestCase(TrackSide.Right)]
        public void Offset_IsCenteredAtEnds_AndFullOnBranch(TrackSide side)
        {
            float full = (int)side * TrackGeometry.BranchOffset;

            Assert.That(TrackGeometry.GetOffset(0f, side), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(TrackGeometry.GetOffset(8f, side), Is.EqualTo(full).Within(1e-5f));
            Assert.That(TrackGeometry.GetOffset(12f, side), Is.EqualTo(full).Within(1e-5f));
            Assert.That(TrackGeometry.GetOffset(20f, side), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(TrackGeometry.GetOffset(TrackGeometry.SegmentLength, side), Is.EqualTo(0f).Within(1e-5f));
        }

        [Test]
        public void Offset_HasNoJumpInPositionOrDirection()
        {
            const float step = 0.1f;
            float previousChange = 0f;

            for (float d = -1f; d < TrackGeometry.SegmentLength; d += step)
            {
                float change = TrackGeometry.GetOffset(d + step, TrackSide.Right) - TrackGeometry.GetOffset(d, TrackSide.Right);

                Assert.That(Math.Abs(change), Is.LessThan(0.04f), $"position at {d}");
                Assert.That(Math.Abs(change - previousChange), Is.LessThan(0.003f), $"direction at {d}");
                previousChange = change;
            }
        }

        [Test]
        public void LongBranch_StaysFullUntilExtendedMerge()
        {
            const float extension = TrackGeometry.LongBranchExtension;
            float full = TrackGeometry.BranchOffset;

            Assert.That(TrackGeometry.GetOffset(8f, TrackSide.Right, extension), Is.EqualTo(full).Within(1e-5f));
            Assert.That(TrackGeometry.GetOffset(12f + extension, TrackSide.Right, extension), Is.EqualTo(full).Within(1e-5f));
            Assert.That(TrackGeometry.GetOffset(20f + extension, TrackSide.Right, extension), Is.EqualTo(0f).Within(1e-5f));
        }

        [Test]
        public void Switch_TogglesBetweenSides()
        {
            var state = new SwitchState();
            state.Reset(TrackSide.Left);

            Assert.That(state.TryToggle(), Is.True);
            Assert.That(state.Side, Is.EqualTo(TrackSide.Right));
            Assert.That(state.TryToggle(), Is.True);
            Assert.That(state.Side, Is.EqualTo(TrackSide.Left));
        }

        [Test]
        public void LockedSwitch_KeepsSide_UntilReset()
        {
            var state = new SwitchState();
            state.Reset(TrackSide.Right);
            state.Lock();

            Assert.That(state.TryToggle(), Is.False);
            Assert.That(state.Side, Is.EqualTo(TrackSide.Right));

            state.Reset(TrackSide.Right);

            Assert.That(state.TryToggle(), Is.True);
            Assert.That(state.Side, Is.EqualTo(TrackSide.Left));
        }
    }
}
