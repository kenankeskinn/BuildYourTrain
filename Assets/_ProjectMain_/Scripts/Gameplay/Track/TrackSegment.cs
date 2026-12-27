using BuildYourTrain.Core;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class TrackSegment : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform arrow;
        [SerializeField] private Transform lever;
        [SerializeField] private Collider switchCollider;
        [SerializeField] private ContentSlot[] leftSlots;
        [SerializeField] private ContentSlot[] rightSlots;
        [SerializeField] private GameObject longSection;
        [SerializeField] private Transform endSection;

        [Header("Settings")]
        [SerializeField] private float arrowAngle = 35f;
        [SerializeField] private float leverAngle = 30f;
        [SerializeField] private float arrowScale = 1.6f;
        [SerializeField] private float lockedArrowScale = 1f;
        [SerializeField] private float contentDistance = 8.2f;
        [SerializeField] private float contentSpacing = 12f;

        private readonly SwitchState switchState = new SwitchState();
        private int nextContent;

        public LevelDefinition.Fork Fork { get; private set; }
        public float StartDistance { get; private set; }
        public float EndDistance => StartDistance + Fork.Length;
        public TrackSide Side => switchState.Side;
        public bool IsLocked => switchState.IsLocked;
        public Collider SwitchCollider => switchCollider;

        public void Place(float startDistance, TrackSide side, LevelDefinition.Fork fork)
        {
            StartDistance = startDistance;
            Fork = fork;
            transform.localPosition = new Vector3(0f, 0f, startDistance);
            longSection.SetActive(fork.IsLong);
            endSection.localPosition = new Vector3(0f, 0f, fork.Extension);
            RestoreContent(startDistance);
            switchState.Reset(side);
            arrow.localScale = Vector3.one * arrowScale;
            ShowSide();
        }

        public void RestoreContent(float distance)
        {
            nextContent = Fork.ContentCount;

            for (int i = Fork.ContentCount - 1; i >= 0 && GetContentDistance(i) > distance; i--)
            {
                leftSlots[i].Show(Fork.GetContent(TrackSide.Left, i));
                rightSlots[i].Show(Fork.GetContent(TrackSide.Right, i));
                nextContent = i;
            }
        }

        public void Unlock()
        {
            switchState.Unlock();
            arrow.localScale = Vector3.one * arrowScale;
        }

        public void Toggle()
        {
            if (switchState.TryToggle()) ShowSide();
        }

        public void Lock()
        {
            switchState.Lock();
            arrow.localScale = Vector3.one * lockedArrowScale;
        }

        public bool HasReachedContent(float distance)
        {
            return nextContent < Fork.ContentCount && distance >= GetContentDistance(nextContent);
        }

        public BranchContent TakeContent(Transform magnetTarget, out BranchContent pulled)
        {
            ContentSlot taken = (Side == TrackSide.Left ? leftSlots : rightSlots)[nextContent];
            ContentSlot other = (Side == TrackSide.Left ? rightSlots : leftSlots)[nextContent];
            nextContent++;
            pulled = magnetTarget != null && IsResource(other.Content) ? other.PullTo(magnetTarget) : BranchContent.None;
            return taken.Take();
        }

        private float GetContentDistance(int index)
        {
            return StartDistance + contentDistance + index * contentSpacing;
        }

        private bool IsResource(BranchContent content)
        {
            return content >= BranchContent.Coal && content <= BranchContent.RareCrate;
        }

        public float GetOffset(float distance)
        {
            return TrackGeometry.GetOffset(distance - StartDistance, Side, Fork.Extension);
        }

        private void ShowSide()
        {
            int direction = (int)Side;
            arrow.localRotation = Quaternion.Euler(0f, direction * arrowAngle, 0f);
            lever.localRotation = Quaternion.Euler(0f, 0f, -direction * leverAngle);
        }
    }
}
