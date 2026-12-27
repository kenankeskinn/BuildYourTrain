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
        [SerializeField] private ContentSlot leftSlot;
        [SerializeField] private ContentSlot rightSlot;

        [Header("Settings")]
        [SerializeField] private float arrowAngle = 35f;
        [SerializeField] private float leverAngle = 30f;
        [SerializeField] private float arrowScale = 1.6f;
        [SerializeField] private float lockedArrowScale = 1f;

        private readonly SwitchState switchState = new SwitchState();
        private LevelDefinition.Fork fork;

        public float StartDistance { get; private set; }
        public float EndDistance => StartDistance + TrackGeometry.SegmentLength;
        public bool IsLocked => switchState.IsLocked;
        public Collider SwitchCollider => switchCollider;

        public void Place(float startDistance, TrackSide side, LevelDefinition.Fork newFork)
        {
            StartDistance = startDistance;
            fork = newFork;
            RestoreContent();
            transform.localPosition = new Vector3(0f, 0f, startDistance);
            switchState.Reset(side);
            arrow.localScale = Vector3.one * arrowScale;
            ShowSide();
        }

        public void RestoreContent()
        {
            leftSlot.Show(fork.left);
            rightSlot.Show(fork.right);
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

        public BranchContent TakeContent()
        {
            return (switchState.Side == TrackSide.Left ? leftSlot : rightSlot).Take();
        }

        public BranchContent PullOtherContent(Transform target)
        {
            ContentSlot slot = switchState.Side == TrackSide.Left ? rightSlot : leftSlot;
            return IsResource(slot.Content) ? slot.PullTo(target) : BranchContent.None;
        }

        private bool IsResource(BranchContent content)
        {
            return content >= BranchContent.Coal && content <= BranchContent.RareCrate;
        }

        public float GetOffset(float distance)
        {
            return TrackGeometry.GetOffset(distance - StartDistance, switchState.Side);
        }

        private void ShowSide()
        {
            int direction = (int)switchState.Side;
            arrow.localRotation = Quaternion.Euler(0f, direction * arrowAngle, 0f);
            lever.localRotation = Quaternion.Euler(0f, 0f, -direction * leverAngle);
        }
    }
}
