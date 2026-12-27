using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class TrainMovement : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TrackStreamer track;
        [SerializeField] private Transform locomotive;
        [SerializeField] private TrainChain chain;

        [Header("Settings")]
        [SerializeField] private float speed = 8f;
        [SerializeField] private float halfWheelBase = 0.95f;

        private float distance;

        private void Update()
        {
            distance += speed * Time.deltaTime;
            track.Advance(distance);
            track.PlaceVehicle(locomotive, distance, halfWheelBase);
            chain.Follow(distance, speed);
        }
    }
}
