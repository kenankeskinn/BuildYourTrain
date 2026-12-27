using BuildYourTrain.Core;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class PlayerProgressTests
    {
        [Test]
        public void TryUpgrade_SpendsCostAndRaisesOnlyThatCategory()
        {
            var progress = new PlayerProgress(150, 5, 0);

            Assert.That(progress.TryUpgrade(UpgradeCategory.Boiler, 100, 2), Is.True);
            Assert.That(progress.Gold, Is.EqualTo(50));
            Assert.That(progress.Iron, Is.EqualTo(3));
            Assert.That(progress.GetUpgradeLevel(UpgradeCategory.Boiler), Is.EqualTo(2));
            Assert.That(progress.GetUpgradeLevel(UpgradeCategory.Engine), Is.EqualTo(1));
        }

        [TestCase(99, 5)]
        [TestCase(150, 1)]
        public void TryUpgrade_ChangesNothingWhenNotAffordable(int gold, int iron)
        {
            var progress = new PlayerProgress(gold, iron, 0);

            Assert.That(progress.TryUpgrade(UpgradeCategory.Boiler, 100, 2), Is.False);
            Assert.That(progress.Gold, Is.EqualTo(gold));
            Assert.That(progress.Iron, Is.EqualTo(iron));
            Assert.That(progress.GetUpgradeLevel(UpgradeCategory.Boiler), Is.EqualTo(1));
        }

        [Test]
        public void TryCompleteLevel_SucceedsOnlyFirstTime()
        {
            var progress = new PlayerProgress(0, 0, 0);

            Assert.That(progress.TryCompleteLevel(1), Is.True);
            Assert.That(progress.TryCompleteLevel(1), Is.False);
        }
    }
}
