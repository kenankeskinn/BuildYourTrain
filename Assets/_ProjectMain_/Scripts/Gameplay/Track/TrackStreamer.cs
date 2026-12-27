using System;
using BuildYourTrain.Core;
using BuildYourTrain.Core.DataStructures;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class TrackStreamer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TapInput tapInput;
        [SerializeField] private Camera viewCamera;
        [SerializeField] private TrackSegment[] segments;
        [SerializeField] private LevelDefinition level;
        [SerializeField] private Transform station;

        [Header("Settings")]
        [SerializeField] private float firstSwitchDistance = 24f;
        [SerializeField] private float lockDistance = 4f;
        [SerializeField] private float keepBehindDistance = 20f;
        [SerializeField] private float contentDistance = 8.2f;

        private readonly Queue<TrackSegment> activeSegments = new Queue<TrackSegment>();
        private readonly Queue<LevelDefinition.Fork> upcomingForks = new Queue<LevelDefinition.Fork>();
        private float nextStartDistance;
        private float nextContentDistance;
        private TrackSide nextSide = TrackSide.Left;

        public event Action<BranchContent> ContentReached;

        public Transform MagnetTarget { get; set; }
        public LevelDefinition Level => level;
        public float EndDistance => firstSwitchDistance + level.Forks.Count * TrackGeometry.SegmentLength;

        private void Awake()
        {
            station.localPosition = new Vector3(0f, 0f, EndDistance);
            nextStartDistance = firstSwitchDistance;
            nextContentDistance = firstSwitchDistance + contentDistance;

            foreach (LevelDefinition.Fork fork in level.Forks)
            {
                upcomingForks.Enqueue(fork);
            }

            foreach (TrackSegment segment in segments)
            {
                Append(segment);
            }
        }

        private void OnEnable()
        {
            tapInput.Tapped += ToggleSwitchAt;
        }

        private void OnDisable()
        {
            tapInput.Tapped -= ToggleSwitchAt;
        }

        public void Advance(float distance)
        {
            while (!activeSegments.IsEmpty() && activeSegments.Front.value.EndDistance < distance - keepBehindDistance)
            {
                Append(activeSegments.Dequeue());
            }

            for (Node<TrackSegment> node = activeSegments.Front; node != null; node = node.next)
            {
                TrackSegment segment = node.value;
                if (segment.StartDistance - distance > lockDistance) break;
                if (!segment.IsLocked) segment.Lock();
            }

            if (distance >= nextContentDistance) ReachContent(distance);
        }

        private void ReachContent(float distance)
        {
            nextContentDistance += TrackGeometry.SegmentLength;

            for (Node<TrackSegment> node = activeSegments.Front; node != null; node = node.next)
            {
                if (distance >= node.value.EndDistance) continue;

                BranchContent content = node.value.TakeContent();
                if (content != BranchContent.None) ContentReached?.Invoke(content);
                if (MagnetTarget != null) PullOtherContent(node.value);
                return;
            }
        }

        private void PullOtherContent(TrackSegment segment)
        {
            BranchContent content = segment.PullOtherContent(MagnetTarget);
            if (content != BranchContent.None) ContentReached?.Invoke(content);
        }

        public void Rewind(float distance)
        {
            for (Node<TrackSegment> node = activeSegments.Front; node != null; node = node.next)
            {
                TrackSegment segment = node.value;
                float contentStart = segment.StartDistance + contentDistance;
                if (contentStart <= distance) continue;

                nextContentDistance = Mathf.Min(nextContentDistance, contentStart);
                segment.RestoreContent();
                if (segment.StartDistance - distance > lockDistance) segment.Unlock();
            }
        }

        public void PlaceVehicle(Transform vehicle, float distance, float halfWheelBase)
        {
            Vector3 front = GetPosition(distance + halfWheelBase);
            Vector3 rear = GetPosition(distance - halfWheelBase);
            vehicle.SetPositionAndRotation((front + rear) * 0.5f, Quaternion.LookRotation(front - rear));
        }

        private Vector3 GetPosition(float distance)
        {
            return new Vector3(GetOffset(distance), 0f, distance);
        }

        private float GetOffset(float distance)
        {
            for (Node<TrackSegment> node = activeSegments.Front; node != null; node = node.next)
            {
                if (distance < node.value.EndDistance) return node.value.GetOffset(distance);
            }

            return 0f;
        }

        private void ToggleSwitchAt(Vector2 screenPosition)
        {
            if (!Physics.Raycast(viewCamera.ScreenPointToRay(screenPosition), out RaycastHit hit)) return;

            for (Node<TrackSegment> node = activeSegments.Front; node != null; node = node.next)
            {
                if (node.value.SwitchCollider != hit.collider) continue;

                node.value.Toggle();
                return;
            }
        }

        private void Append(TrackSegment segment)
        {
            if (upcomingForks.IsEmpty())
            {
                segment.gameObject.SetActive(false);
                return;
            }

            segment.Place(nextStartDistance, nextSide, upcomingForks.Dequeue());
            activeSegments.Enqueue(segment);
            nextStartDistance += TrackGeometry.SegmentLength;
            nextSide = nextSide == TrackSide.Left ? TrackSide.Right : TrackSide.Left;
        }
    }
}
