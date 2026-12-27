using System;
using BuildYourTrain.Core;
using BuildYourTrain.Core.DataStructures;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class TimeRewind : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PowerUps powerUps;
        [SerializeField] private TrainMovement movement;
        [SerializeField] private TrainChain chain;
        [SerializeField] private TrackStreamer track;

        [Header("Settings")]
        [SerializeField] private float duration = 3.5f;
        [SerializeField] private float recordInterval = 0.05f;
        [SerializeField] private float rewindSpeed = 20f;

        private RingBuffer<JourneySnapshot> snapshots;
        private JourneySnapshot target;
        private float nextRecordTime;
        private bool isRewinding;

        public event Action Ended;

        public bool HasHistory => !snapshots.IsEmpty();

        private void Awake()
        {
            snapshots = new RingBuffer<JourneySnapshot>(Mathf.CeilToInt(duration / recordInterval));
        }

        private void Update()
        {
            if (isRewinding) PlayBack();
            else if (powerUps.Active == BranchContent.Rewind) Record();
            else if (!snapshots.IsEmpty()) snapshots.Clear();
        }

        public void Begin()
        {
            target = Capture();
            isRewinding = true;
            movement.BeginRewind();
            powerUps.Clear();
        }

        private void Record()
        {
            if (!movement.IsDriving || Time.time < nextRecordTime) return;

            nextRecordTime = Time.time + recordInterval;
            snapshots.Overwrite(Capture());
        }

        private JourneySnapshot Capture()
        {
            return new JourneySnapshot
            {
                distance = movement.Distance,
                speed = movement.CurrentSpeed,
                fuel = movement.Fuel.Amount,
                crateCount = chain.GetCrateCount(),
                ironCount = chain.GetIronCount()
            };
        }

        private void PlayBack()
        {
            float distance = movement.Distance - rewindSpeed * Time.deltaTime;
            while (!snapshots.IsEmpty() && target.distance > distance) target = snapshots.DequeueRear();

            if (target.distance <= distance)
            {
                movement.RewindTo(distance);
                return;
            }

            isRewinding = false;
            movement.RewindTo(target.distance);
            movement.EndRewind(target.speed);
            movement.Fuel.Restore(target.fuel);
            chain.TrimCargo(target.crateCount, target.ironCount);
            track.Rewind(target.distance);
            Ended?.Invoke();
        }
    }
}
