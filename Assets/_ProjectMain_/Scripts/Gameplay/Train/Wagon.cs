using BuildYourTrain.Core;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class Wagon : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ContentSlot[] crateSlots;
        [SerializeField] private Transform ironLoad;

        [Header("Settings")]
        [SerializeField] private string displayName;
        [SerializeField] private string iconClass;
        [SerializeField] private int arrangeOrder;
        [SerializeField] private int ironCapacity;
        [SerializeField] private float fuelCapacity;
        [SerializeField] private float length = 2.6f;
        [SerializeField] private float halfWheelBase = 0.62f;

        private float speed;

        public string DisplayName => displayName;
        public string IconClass => iconClass;
        public int ArrangeOrder => arrangeOrder;
        public float Length => length;
        public float Distance { get; private set; }
        public float FollowDistance { get; set; }
        public float FuelCapacity => fuelCapacity;
        public int CrateCapacity => crateSlots.Length;
        public int CrateCount { get; private set; }
        public int IronCapacity => ironCapacity;
        public int IronCount { get; private set; }

        private void Awake()
        {
            if (ironCapacity > 0) ShowIron();
        }

        public bool TryLoadIron()
        {
            if (IronCount == ironCapacity) return false;

            IronCount++;
            ShowIron();
            return true;
        }

        public void RemoveIron()
        {
            IronCount--;
            ShowIron();
        }

        public BranchContent RemoveCrate()
        {
            CrateCount--;
            return crateSlots[CrateCount].Take();
        }

        public BranchContent GetCrate(int index)
        {
            return crateSlots[index].Content;
        }

        public bool TryLoadCrate(BranchContent crate)
        {
            foreach (ContentSlot slot in crateSlots)
            {
                if (slot.Content != BranchContent.None) continue;

                slot.Show(crate);
                CrateCount++;
                return true;
            }

            return false;
        }

        public void Unload()
        {
            foreach (ContentSlot slot in crateSlots)
            {
                slot.Show(BranchContent.None);
            }

            CrateCount = 0;
            IronCount = 0;
            if (ironCapacity > 0) ShowIron();
        }

        public void Follow(TrackStreamer track, float locomotiveDistance, float locomotiveSpeed)
        {
            speed = locomotiveSpeed;
            Place(track, locomotiveDistance - FollowDistance);
        }

        public void RollFree(TrackStreamer track, float deceleration)
        {
            speed = Mathf.MoveTowards(speed, 0f, deceleration * Time.deltaTime);
            Place(track, Distance + speed * Time.deltaTime);
        }

        private void ShowIron()
        {
            ironLoad.gameObject.SetActive(IronCount > 0);
            ironLoad.localScale = new Vector3(1f, (float)IronCount / ironCapacity, 1f);
        }

        private void Place(TrackStreamer track, float distance)
        {
            Distance = distance;
            track.PlaceVehicle(transform, distance, halfWheelBase);
        }
    }
}
