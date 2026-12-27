using System;
using BuildYourTrain.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BuildYourTrain.Gameplay
{
    public class Journey : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RailMap map;
        [SerializeField] private TrackStreamer track;
        [SerializeField] private TrainMovement movement;
        [SerializeField] private TrainChain chain;
        [SerializeField] private TrainUpgrades upgrades;
        [SerializeField] private PowerUps powerUps;
        [SerializeField] private TimeRewind timeRewind;
        [SerializeField] private TapInput tapInput;
        [SerializeField] private FollowCamera followCamera;
        [SerializeField] private Transform workshopView;

        [Header("Settings")]
        [SerializeField] private float fuelPerCoal = 25f;
        [SerializeField, Range(0f, 1f)] private float startingFuelRatio = 0.6f;
        [SerializeField] private float rewindOfferDuration = 3f;

        private float fullFuel;
        private float offerTimeLeft;

        public event Action CargoChanged;
        public event Action Failed;
        public event Action Completed;

        public string LevelName => track.Level.DisplayName;
        public string ArrivalTitle => map.Stations[Itinerary.Destination].arrivalTitle;
        public TrackSegment SpecialSegment => track.SpecialSegment;
        public float Progress => movement.Progress;
        public float FuelRatio => movement.Fuel.Amount / fullFuel;
        public int IronCount => chain.GetIronCount();
        public int IronCapacity => chain.GetIronCapacity();
        public int CrateCount => chain.GetCrateCount();
        public int CrateCapacity => chain.GetCrateCapacity();
        public int MaxArmor { get; private set; }
        public int Armor { get; private set; }
        public int WagonsLost { get; private set; }
        public int CratesLost { get; private set; }
        public CargoManifest Manifest { get; private set; }
        public int CompletionReward { get; private set; }
        public bool HasOpenedLine { get; private set; }
        public bool HasCrashed { get; private set; }
        public bool IsFailed { get; private set; }
        public bool IsCompleted { get; private set; }
        public bool IsRewindOffered { get; private set; }
        public float RewindOfferRatio => offerTimeLeft / rewindOfferDuration;
        public bool CanRewind => !IsFailed && !IsCompleted && powerUps.Active == BranchContent.Rewind
            && movement.IsDriving && timeRewind.HasHistory;

        private void Update()
        {
            if (!IsRewindOffered) return;

            offerTimeLeft -= Time.unscaledDeltaTime;
            if (offerTimeLeft > 0f) return;

            CloseRewindOffer();
            LoseWagon();
        }

        public void UseRewind()
        {
            if (!CanRewind) return;

            if (IsRewindOffered) CloseRewindOffer();
            timeRewind.Begin();
        }

        private void OfferRewind()
        {
            IsRewindOffered = true;
            offerTimeLeft = rewindOfferDuration;
            Pause();
        }

        private void CloseRewindOffer()
        {
            IsRewindOffered = false;
            Resume();
        }

        private void OnEnable()
        {
            track.ContentReached += HandleContent;
            movement.KnockbackEnded += TakeHit;
            movement.Stopped += Fail;
            movement.Arrived += Complete;
            timeRewind.Ended += NotifyCargoChanged;
        }

        private void OnDisable()
        {
            track.ContentReached -= HandleContent;
            movement.KnockbackEnded -= TakeHit;
            movement.Stopped -= Fail;
            movement.Arrived -= Complete;
            timeRewind.Ended -= NotifyCargoChanged;
        }

        private void NotifyCargoChanged()
        {
            CargoChanged?.Invoke();
        }

        private void Start()
        {
            upgrades.Load();
            MaxArmor = upgrades.GetValue(UpgradeCategory.Chassis);
            Armor = MaxArmor;
            movement.SetSpeed(upgrades.GetValue(UpgradeCategory.Engine) + track.Level.SpeedBonus);
            fullFuel = upgrades.GetValue(UpgradeCategory.Boiler) + chain.GetFuelCapacity();
            movement.Fuel = new FuelTank(fullFuel);
            movement.Fuel.Consume(fullFuel * (1f - startingFuelRatio));
            CargoChanged?.Invoke();
            if (!Itinerary.HasDeparted) OpenMap();
        }

        public void OpenMap()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("StationMap");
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

        public void EnterWorkshop()
        {
            chain.Restore();
            followCamera.MoveTo(workshopView);
        }

        private void Complete()
        {
            IsCompleted = true;
            powerUps.Clear();
            tapInput.enabled = false;
            Manifest = new CargoManifest(chain.GetCrates());
            bool isFirstCompletion = upgrades.Progress.TryCompleteLevel(track.Level.Number);
            CompletionReward = isFirstCompletion ? track.Level.CompletionReward : 0;
            HasOpenedLine = isFirstCompletion && map.FindLine(track.Level.Number + 1) >= 0;
            upgrades.Progress.Station = Itinerary.Destination;
            Bank(Manifest.Gold + CompletionReward);
            ScoreStorage.Record(new ScoreEntry(Manifest.Gold, track.Level.Number));
            Completed?.Invoke();
        }

        private void Bank(int gold)
        {
            upgrades.Progress.Earn(gold, IronCount);
            ProgressStorage.Save(upgrades.Progress);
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
                    if (!powerUps.TryBlockCrash()) movement.KnockBack();
                    break;
                case BranchContent.Turbo:
                case BranchContent.Magnet:
                case BranchContent.Shield:
                case BranchContent.CargoGuard:
                case BranchContent.Rewind:
                    powerUps.Activate(content);
                    break;
            }
        }

        private void TakeHit()
        {
            if (Armor > 0)
            {
                powerUps.Protect();
                upgrades.BreakChassis();
                Armor = upgrades.GetValue(UpgradeCategory.Chassis);
                CargoChanged?.Invoke();
                return;
            }

            if (powerUps.Active == BranchContent.Rewind && timeRewind.HasHistory)
            {
                OfferRewind();
                return;
            }

            LoseWagon();
        }

        private void LoseWagon()
        {
            if (chain.Count == 0)
            {
                HasCrashed = true;
                movement.Halt();
                return;
            }

            powerUps.Protect();
            Wagon wagon = chain.DetachLast();
            if (powerUps.Active == BranchContent.CargoGuard) chain.SecureCargo(wagon);
            WagonsLost++;
            CratesLost += wagon.CrateCount;
            movement.Fuel.RemoveCapacity(wagon.FuelCapacity);
            CargoChanged?.Invoke();
        }

        private void Fail()
        {
            IsFailed = true;
            powerUps.Clear();
            tapInput.enabled = false;
            Bank(0);
            Failed?.Invoke();
        }
    }
}
