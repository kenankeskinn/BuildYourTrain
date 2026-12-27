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
        [SerializeField] private float speed = 8f;
        [SerializeField] private float halfWheelBase = 0.95f;
        [SerializeField] private float fuelPerMeter = 0.5f;
        [SerializeField] private float coastDeceleration = 1.5f;
        [SerializeField] private float recoverAcceleration = 6f;

        [Header("Knockback")]
        [SerializeField] private float knockbackSpeed = 7f;
        [SerializeField] private float knockbackDeceleration = 12f;

        private float distance;
        private float currentSpeed;
        private bool isStopped;
        private bool isKnockedBack;

        public event Action Stopped;
        public event Action KnockbackEnded;

        public FuelTank Fuel { get; set; }

        private void Awake()
        {
            currentSpeed = speed;
        }

        private void Update()
        {
            if (isKnockedBack) SlideBack();
            else if (!isStopped) Drive();

            chain.Follow(distance, currentSpeed);
        }

        public void KnockBack()
        {
            currentSpeed = -knockbackSpeed;
            isKnockedBack = true;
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
                : Mathf.MoveTowards(currentSpeed, speed, recoverAcceleration * Time.deltaTime);

            float step = currentSpeed * Time.deltaTime;
            distance += step;
            Fuel.Consume(step * fuelPerMeter);
            track.PlaceVehicle(locomotive, distance, halfWheelBase);
            track.Advance(distance);

            if (currentSpeed <= 0f && !isKnockedBack) Halt();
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
