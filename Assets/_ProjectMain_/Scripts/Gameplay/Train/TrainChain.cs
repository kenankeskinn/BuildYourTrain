using BuildYourTrain.Core;
using BuildYourTrain.Core.DataStructures;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class TrainChain : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TrackStreamer track;

        [Header("Settings")]
        [SerializeField] private float locomotiveBackLength = 1.75f;
        [SerializeField] private float detachedDeceleration = 6f;
        [SerializeField] private float detachedHideDistance = 19f;

        private readonly DoublyLinkedList<Wagon> wagons = new DoublyLinkedList<Wagon>();
        private readonly Queue<Wagon> detachedWagons = new Queue<Wagon>();
        private readonly Queue<Wagon> ownedWagons = new Queue<Wagon>();
        private readonly Queue<BranchContent> securedCrates = new Queue<BranchContent>();
        private int securedIron;

        public int Count => wagons.Count;

        public Wagon[] GetWagons()
        {
            Wagon[] result = new Wagon[wagons.Count];
            int index = 0;

            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                result[index++] = node.value;
            }

            return result;
        }

        public void Move(int from, int to)
        {
            if (from == to) return;

            DLNode<Wagon> target = to > from ? GetNode(to) : GetNode(to).prev;
            wagons.MoveAfter(GetNode(from), target);
            UpdateFollowDistances();
        }

        public void Reverse()
        {
            wagons.Reverse();
            UpdateFollowDistances();
        }

        public void SetOrder(Wagon[] order)
        {
            wagons.Clear();
            foreach (Wagon wagon in order) wagons.AddLast(wagon);
            UpdateFollowDistances();
        }

        private DLNode<Wagon> GetNode(int index)
        {
            DLNode<Wagon> node = wagons.Head;
            for (int i = 0; i < index; i++) node = node.next;
            return node;
        }

        public void AddLast(Wagon wagon)
        {
            ownedWagons.Enqueue(wagon);
            Attach(wagon);
            UpdateFollowDistances();
        }

        public void Restore()
        {
            wagons.Clear();
            detachedWagons.Clear();
            securedCrates.Clear();
            securedIron = 0;

            for (Node<Wagon> node = ownedWagons.Front; node != null; node = node.next)
            {
                node.value.Unload();
                Attach(node.value);
            }

            UpdateFollowDistances();
        }

        private void Attach(Wagon wagon)
        {
            wagon.gameObject.SetActive(true);
            wagons.AddLast(wagon);
        }

        public Wagon DetachLast()
        {
            Wagon wagon = wagons.RemoveLast();
            detachedWagons.Enqueue(wagon);
            return wagon;
        }

        public int GetCrateCount()
        {
            int crateCount = securedCrates.Count;

            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                crateCount += node.value.CrateCount;
            }

            return crateCount;
        }

        public BranchContent[] GetCrates()
        {
            BranchContent[] crates = new BranchContent[GetCrateCount()];
            int index = 0;

            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                for (int i = 0; i < node.value.CrateCount; i++)
                {
                    crates[index++] = node.value.GetCrate(i);
                }
            }

            for (Node<BranchContent> node = securedCrates.Front; node != null; node = node.next)
            {
                crates[index++] = node.value;
            }

            return crates;
        }

        public int GetIronCount()
        {
            int ironCount = securedIron;

            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                ironCount += node.value.IronCount;
            }

            return ironCount;
        }

        public int GetCrateCapacity()
        {
            int capacity = securedCrates.Count;

            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                capacity += node.value.CrateCapacity;
            }

            return capacity;
        }

        public int GetIronCapacity()
        {
            int capacity = securedIron;

            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                capacity += node.value.IronCapacity;
            }

            return capacity;
        }

        public bool TryLoadIron()
        {
            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                if (node.value.TryLoadIron()) return true;
            }

            return false;
        }

        public bool TryLoadCrate(BranchContent crate)
        {
            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                if (node.value.TryLoadCrate(crate)) return true;
            }

            return false;
        }

        public void SecureCargo(Wagon wagon)
        {
            for (int i = 0; i < wagon.CrateCount; i++) securedCrates.Enqueue(wagon.GetCrate(i));
            securedIron += wagon.IronCount;
            wagon.Unload();
        }

        public void TrimCargo(int crateCount, int ironCount)
        {
            int extraCrates = GetCrateCount() - crateCount;
            int extraIron = GetIronCount() - ironCount;

            for (DLNode<Wagon> node = wagons.Tail; node != null; node = node.prev)
            {
                for (; extraCrates > 0 && node.value.CrateCount > 0; extraCrates--) node.value.RemoveCrate();
                for (; extraIron > 0 && node.value.IronCount > 0; extraIron--) node.value.RemoveIron();
            }
        }

        public float GetFuelCapacity()
        {
            float capacity = 0f;

            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                capacity += node.value.FuelCapacity;
            }

            return capacity;
        }

        public void Follow(float locomotiveDistance, float speed)
        {
            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                node.value.Follow(track, locomotiveDistance, speed);
            }

            for (Node<Wagon> node = detachedWagons.Front; node != null; node = node.next)
            {
                node.value.RollFree(track, detachedDeceleration);
            }

            while (!detachedWagons.IsEmpty() && locomotiveDistance - detachedWagons.Front.value.Distance > detachedHideDistance)
            {
                detachedWagons.Dequeue().gameObject.SetActive(false);
            }
        }

        private void UpdateFollowDistances()
        {
            float followDistance = locomotiveBackLength;

            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                node.value.FollowDistance = followDistance + node.value.Length * 0.5f;
                followDistance += node.value.Length;
            }
        }
    }
}
