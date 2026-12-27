using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class Wagon : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float length = 2.6f;
        [SerializeField] private float halfWheelBase = 0.62f;

        private float speed;

        public float Length => length;
        public float Distance { get; private set; }
        public float FollowDistance { get; set; }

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

        private void Place(TrackStreamer track, float distance)
        {
            Distance = distance;
            track.PlaceVehicle(transform, distance, halfWheelBase);
        }
    }
}
