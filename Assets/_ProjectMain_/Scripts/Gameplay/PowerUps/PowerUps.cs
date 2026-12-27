using System;
using BuildYourTrain.Core;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class PowerUps : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TrainMovement movement;
        [SerializeField] private TrackStreamer track;
        [SerializeField] private Transform magnetTarget;

        [Header("Durations")]
        [SerializeField] private float turboDuration = 4f;
        [SerializeField] private float magnetDuration = 8f;
        [SerializeField] private float shieldDuration = 15f;
        [SerializeField] private float cargoGuardDuration = 12f;
        [SerializeField] private float warningTime = 2f;
        [SerializeField] private float protectionDuration = 1.5f;

        [Header("Settings")]
        [SerializeField] private float turboSpeedMultiplier = 1.5f;

        private readonly EventScheduler scheduler = new EventScheduler();
        private ScheduledEvent warningEvent;
        private ScheduledEvent endEvent;
        private ScheduledEvent protectionEvent;
        private float endTime;
        private bool isProtected;

        public event Action Changed;

        public BranchContent Active { get; private set; }
        public float Duration { get; private set; }
        public float TimeLeft => endTime - scheduler.Time;
        public bool IsEnding { get; private set; }

        private void Update()
        {
            scheduler.Advance(Time.deltaTime);
            while (scheduler.TryTakeDue(out JourneyEvent type)) Handle(type);
        }

        public void Activate(BranchContent powerUp)
        {
            Clear();
            Active = powerUp;
            Duration = GetDuration(powerUp);
            movement.SpeedMultiplier = powerUp == BranchContent.Turbo ? turboSpeedMultiplier : 1f;
            track.MagnetTarget = powerUp == BranchContent.Magnet ? magnetTarget : null;

            if (Duration > 0f)
            {
                endTime = scheduler.Time + Duration;
                warningEvent = scheduler.Schedule(JourneyEvent.PowerUpEnding, Duration - warningTime);
                endEvent = scheduler.Schedule(JourneyEvent.PowerUpEnded, Duration);
            }

            Changed?.Invoke();
        }

        public void Clear()
        {
            if (Active == BranchContent.Turbo) Protect();

            warningEvent?.Cancel();
            endEvent?.Cancel();
            Active = BranchContent.None;
            Duration = 0f;
            IsEnding = false;
            movement.SpeedMultiplier = 1f;
            track.MagnetTarget = null;
            Changed?.Invoke();
        }

        public void Protect()
        {
            protectionEvent?.Cancel();
            protectionEvent = scheduler.Schedule(JourneyEvent.ProtectionEnded, protectionDuration);
            isProtected = true;
        }

        public bool TryBlockCrash()
        {
            if (Active == BranchContent.Turbo || isProtected) return true;
            if (Active != BranchContent.Shield) return false;

            Clear();
            return true;
        }

        private void Handle(JourneyEvent type)
        {
            switch (type)
            {
                case JourneyEvent.PowerUpEnding:
                    IsEnding = true;
                    Changed?.Invoke();
                    break;
                case JourneyEvent.PowerUpEnded:
                    Clear();
                    break;
                case JourneyEvent.ProtectionEnded:
                    isProtected = false;
                    break;
            }
        }

        private float GetDuration(BranchContent powerUp)
        {
            switch (powerUp)
            {
                case BranchContent.Turbo: return turboDuration;
                case BranchContent.Magnet: return magnetDuration;
                case BranchContent.Shield: return shieldDuration;
                case BranchContent.CargoGuard: return cargoGuardDuration;
                default: return 0f;
            }
        }
    }
}
