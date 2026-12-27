using BuildYourTrain.Core;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class CargoManifestTests
    {
        private static readonly BranchContent[] Crates =
        {
            BranchContent.CommonCrate, BranchContent.RareCrate, BranchContent.ValuableCrate, BranchContent.CommonCrate
        };

        [Test]
        public void Gold_SumsCrateValues()
        {
            Assert.That(new CargoManifest(Crates).Gold, Is.EqualTo(105));
        }

        [Test]
        public void ByValue_PutsMostValuableFirstAndKeepsPickupOrder()
        {
            var manifest = new CargoManifest(Crates);

            Assert.That(manifest.ByValue(), Is.EqualTo(new[]
            {
                BranchContent.RareCrate, BranchContent.ValuableCrate, BranchContent.CommonCrate, BranchContent.CommonCrate
            }));
            Assert.That(manifest.InPickupOrder(), Is.EqualTo(Crates));
        }
    }
}
