namespace BuildYourTrain.Core
{
    public class CargoManifest
    {
        private readonly BranchContent[] crates;

        public CargoManifest(BranchContent[] crates)
        {
            this.crates = crates;
        }

        public int Gold
        {
            get
            {
                int gold = 0;

                foreach (BranchContent crate in crates)
                {
                    gold += ValueOf(crate);
                }

                return gold;
            }
        }

        public static int ValueOf(BranchContent crate)
        {
            switch (crate)
            {
                case BranchContent.CommonCrate: return 10;
                case BranchContent.ValuableCrate: return 25;
                case BranchContent.RareCrate: return 60;
                default: return 0;
            }
        }

        public BranchContent[] InPickupOrder()
        {
            return (BranchContent[])crates.Clone();
        }

        public BranchContent[] ByValue()
        {
            BranchContent[] sorted = InPickupOrder();
            new MergeSort().Sort(sorted, (a, b) => ValueOf(b).CompareTo(ValueOf(a)));
            return sorted;
        }
    }
}
