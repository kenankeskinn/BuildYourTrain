using System;
using BuildYourTrain.Core;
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
        [SerializeField] private float halfWheelBase = 0.95f;
        [SerializeField] private float fuelPerMeter = 0.5f;
        [SerializeField] private float coastDeceleration = 1.5f;
        [SerializeField] private float recoverAcceleration = 6f;

        [Header("Knockback")]
        [SerializeField] private float knockbackSpeed = 7f;
        [SerializeField] private float knockbackDeceleration = 12f;

        [Header("Station")]
        [SerializeField] private float stationDeceleration = 4f;
        [SerializeField] private float stationStopOffset = 13f;

        private float distance;
        private float speed;
        private float currentSpeed;
        private bool isStopped;
        private bool isKnockedBack;
        private bool isRewinding;

        public event Action Stopped;
        public event Action KnockbackEnded;
        public event Action Arrived;

        public FuelTank Fuel { get; set; }
        public float Distance => distance;
        public float CurrentSpeed => currentSpeed;
        public float SpeedMultiplier { get; set; } = 1f;
        public bool IsDriving => !isKnockedBack && !isStopped && !isRewinding;
        public float Progress => Mathf.Clamp01(distance / StopDistance);

        private float StopDistance => track.EndDistance + stationStopOffset;

        private void Update()
        {
            if (isKnockedBack) SlideBack();
            else if (IsDriving && Time.deltaTime > 0f) Drive();

            chain.Follow(distance, currentSpeed);
        }

        public void SetSpeed(float newSpeed)
        {
            speed = newSpeed;
            currentSpeed = newSpeed;
        }

        public void KnockBack()
        {
            currentSpeed = -knockbackSpeed;
            isKnockedBack = true;
        }

        public void BeginRewind()
        {
            isRewinding = true;
            currentSpeed = 0f;
        }

        public void RewindTo(float newDistance)
        {
            distance = newDistance;
            track.PlaceVehicle(locomotive, distance, halfWheelBase);
        }

        public void EndRewind(float restoredSpeed)
        {
            isRewinding = false;
            currentSpeed = restoredSpeed;
        }

        public void Halt()
        {
            currentSpeed = 0f;
            isStopped = true;
            Stopped?.Invoke();
        }

        private void Drive()
        {
            currentSpeed = Fuel.IsEmpty
                ? Mathf.MoveTowards(currentSpeed, 0f, coastDeceleration * Time.deltaTime)
                : Mathf.MoveTowards(currentSpeed, speed * SpeedMultiplier, recoverAcceleration * Time.deltaTime);

            float remaining = StopDistance - distance;
            currentSpeed = Mathf.Min(currentSpeed, Mathf.Sqrt(2f * stationDeceleration * remaining));

            float step = Mathf.Min(currentSpeed * Time.deltaTime, remaining);
            distance += step;
            Fuel.Consume(step * fuelPerMeter);
            track.PlaceVehicle(locomotive, distance, halfWheelBase);
            track.Advance(distance);

            if (StopDistance - distance <= 0.01f) Arrive();
            else if (currentSpeed <= 0f && !isKnockedBack) Halt();
        }

        private void Arrive()
        {
            currentSpeed = 0f;
            isStopped = true;
            Arrived?.Invoke();
        }

        private void SlideBack()
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, knockbackDeceleration * Time.deltaTime);
            distance += currentSpeed * Time.deltaTime;
            track.PlaceVehicle(locomotive, distance, halfWheelBase);

            if (currentSpeed < 0f) return;

            isKnockedBack = false;
            KnockbackEnded?.Invoke();
        }
    }
}
