using BuildYourTrain.Core;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class EventSchedulerTests
    {
        [Test]
        public void DueEvents_ComeInTimeOrder()
        {
            var scheduler = new EventScheduler();
            scheduler.Schedule(JourneyEvent.PowerUpEnded, 6f);
            scheduler.Schedule(JourneyEvent.PowerUpEnding, 4f);

            scheduler.Advance(3f);
            Assert.That(scheduler.TryTakeDue(out _), Is.False);

            scheduler.Advance(5f);
            Assert.That(scheduler.TryTakeDue(out JourneyEvent first), Is.True);
            Assert.That(first, Is.EqualTo(JourneyEvent.PowerUpEnding));
            Assert.That(scheduler.TryTakeDue(out JourneyEvent second), Is.True);
            Assert.That(second, Is.EqualTo(JourneyEvent.PowerUpEnded));
            Assert.That(scheduler.TryTakeDue(out _), Is.False);
        }

        [Test]
        public void CancelledEvent_IsSkipped()
        {
            var scheduler = new EventScheduler();
            scheduler.Schedule(JourneyEvent.PowerUpEnded, 1f).Cancel();
            scheduler.Schedule(JourneyEvent.ProtectionEnded, 2f);
            scheduler.Advance(2f);

            Assert.That(scheduler.TryTakeDue(out JourneyEvent type), Is.True);
            Assert.That(type, Is.EqualTo(JourneyEvent.ProtectionEnded));
            Assert.That(scheduler.TryTakeDue(out _), Is.False);
        }
    }
}
