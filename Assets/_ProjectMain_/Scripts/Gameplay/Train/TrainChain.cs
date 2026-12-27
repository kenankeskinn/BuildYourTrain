using BuildYourTrain.Core;
using BuildYourTrain.Core.DataStructures;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class TrainChain : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TrackStreamer track;
        [SerializeField] private Wagon[] startingWagons;

        [Header("Settings")]
        [SerializeField] private float locomotiveBackLength = 1.75f;
        [SerializeField] private float detachedDeceleration = 6f;
        [SerializeField] private float detachedHideDistance = 19f;

        private readonly DoublyLinkedList<Wagon> wagons = new DoublyLinkedList<Wagon>();
        private readonly Queue<Wagon> detachedWagons = new Queue<Wagon>();

        public int Count => wagons.Count;

        private void Awake()
        {
            foreach (Wagon wagon in startingWagons)
            {
                AddLast(wagon);
            }
        }

        public void AddLast(Wagon wagon)
        {
            wagons.AddLast(wagon);
            UpdateFollowDistances();
        }

        public Wagon DetachLast()
        {
            Wagon wagon = wagons.RemoveLast();
            detachedWagons.Enqueue(wagon);
            return wagon;
        }

        public int GetCrateCount()
        {
            int crateCount = 0;

            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                crateCount += node.value.CrateCount;
            }

            return crateCount;
        }

        public int GetIronCount()
        {
            int ironCount = 0;

            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                ironCount += node.value.IronCount;
            }

            return ironCount;
        }

        public int GetCrateCapacity()
        {
            int capacity = 0;

            for (DLNode<Wagon> node = wagons.Head; node != null; node = node.next)
            {
                capacity += node.value.CrateCapacity;
            }

            return capacity;
        }

        public int GetIronCapacity()
        {
            int capacity = 0;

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
