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

        [ContextMenu("Detach Last Wagon")]
        public void DetachLast()
        {
            if (wagons.IsEmpty()) return;

            detachedWagons.Enqueue(wagons.RemoveLast());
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
