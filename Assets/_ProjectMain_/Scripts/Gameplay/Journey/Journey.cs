using System;
using BuildYourTrain.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BuildYourTrain.Gameplay
{
    public class Journey : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TrackStreamer track;
        [SerializeField] private TrainMovement movement;
        [SerializeField] private TrainChain chain;
        [SerializeField] private TapInput tapInput;

        [Header("Settings")]
        [SerializeField] private float locomotiveFuelCapacity = 60f;
        [SerializeField] private float fuelPerCoal = 20f;
        [SerializeField, Range(0f, 1f)] private float startingFuelRatio = 0.6f;

        private float fullFuel;

        public event Action CargoChanged;
        public event Action Failed;

        public string LevelName => track.Level.DisplayName;
        public float FuelRatio => movement.Fuel.Amount / fullFuel;
        public int IronCount => chain.GetIronCount();
        public int IronCapacity => chain.GetIronCapacity();
        public int CrateCount => chain.GetCrateCount();
        public int CrateCapacity => chain.GetCrateCapacity();
        public int WagonsLost { get; private set; }
        public int CratesLost { get; private set; }
        public bool HasCrashed { get; private set; }
        public bool IsFailed { get; private set; }

        private void OnEnable()
        {
            track.ContentReached += HandleContent;
            movement.KnockbackEnded += LoseLastWagon;
            movement.Stopped += Fail;
        }

        private void OnDisable()
        {
            track.ContentReached -= HandleContent;
            movement.KnockbackEnded -= LoseLastWagon;
            movement.Stopped -= Fail;
        }

        private void Start()
        {
            fullFuel = locomotiveFuelCapacity + chain.GetFuelCapacity();
            movement.Fuel = new FuelTank(fullFuel);
            movement.Fuel.Consume(fullFuel * (1f - startingFuelRatio));
        }

        public void Pause()
        {
            Time.timeScale = 0f;
            tapInput.enabled = false;
        }

        public void Resume()
        {
            Time.timeScale = 1f;
            tapInput.enabled = true;
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void HandleContent(BranchContent content)
        {
            switch (content)
            {
                case BranchContent.Coal:
                    movement.Fuel.Add(fuelPerCoal);
                    break;
                case BranchContent.Iron:
                    if (chain.TryLoadIron()) CargoChanged?.Invoke();
                    break;
                case BranchContent.CommonCrate:
                case BranchContent.ValuableCrate:
                case BranchContent.RareCrate:
                    if (chain.TryLoadCrate(content)) CargoChanged?.Invoke();
                    break;
                case BranchContent.Rock:
                case BranchContent.Log:
                case BranchContent.Barrier:
                    movement.KnockBack();
                    break;
            }
        }

        private void LoseLastWagon()
        {
            if (chain.Count == 0)
            {
                HasCrashed = true;
                movement.Halt();
                return;
            }

            Wagon wagon = chain.DetachLast();
            WagonsLost++;
            CratesLost += wagon.CrateCount;
            movement.Fuel.RemoveCapacity(wagon.FuelCapacity);
            CargoChanged?.Invoke();
        }

        private void Fail()
        {
            IsFailed = true;
            tapInput.enabled = false;
            Failed?.Invoke();
        }
    }
}
