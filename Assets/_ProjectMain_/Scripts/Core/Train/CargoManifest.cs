using BuildYourTrain.Core.DataStructures;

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

        public BranchContent[] MostValuable(int limit)
        {
            var heap = new MinHeap<BranchContent>(limit + 1);

            foreach (BranchContent crate in crates)
            {
                heap.Push(crate, ValueOf(crate));
                if (heap.Count > limit) heap.Pop();
            }

            var result = new BranchContent[heap.Count];
            for (int i = result.Length - 1; i >= 0; i--) result[i] = heap.Pop();
            return result;
        }

        public BranchContent[] ByValue()
        {
            BranchContent[] sorted = InPickupOrder();
            int[] keys = new int[sorted.Length];

            for (int i = 0; i < sorted.Length; i++)
            {
                keys[i] = -ValueOf(sorted[i]);
            }

            new MergeSort().Sort(sorted, keys);
            return sorted;
        }
    }
}
