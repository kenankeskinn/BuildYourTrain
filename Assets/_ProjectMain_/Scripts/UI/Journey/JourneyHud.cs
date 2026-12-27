using BuildYourTrain.Core;
using BuildYourTrain.Gameplay;
using UnityEngine;
using UnityEngine.UIElements;

namespace BuildYourTrain.UI
{
    public class JourneyHud : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private UIDocument document;
        [SerializeField] private Journey journey;
        [SerializeField] private PowerUps powerUps;
        [SerializeField] private GameObject pauseMenu;
        [SerializeField] private GameObject levelFailed;
        [SerializeField] private GameObject levelComplete;

        [Header("Settings")]
        [SerializeField] private float lowFuelRatio = 0.25f;
        [SerializeField] private float resultDelay = 1.2f;
        [SerializeField] private float rewindPulseInterval = 0.45f;

        private Button rewindButton;
        private VisualElement rewindDim;
        private VisualElement rewindTime;

        private VisualElement fuel;
        private VisualElement fuelFill;
        private VisualElement iron;
        private VisualElement cargo;
        private VisualElement armor;
        private Label armorValue;
        private Label ironValue;
        private Label cargoValue;
        private VisualElement power;
        private VisualElement powerFill;
        private Label powerName;
        private Label powerTime;
        private VisualElement routeDone;
        private VisualElement routeTrain;
        private VisualElement special;
        private VisualElement specialLeft;
        private VisualElement specialRight;
        private TrackSegment shownSpecial;

        private void OnEnable()
        {
            VisualElement root = document.rootVisualElement;
            special = root.Q("special");
            specialLeft = root.Q("specialLeft");
            specialRight = root.Q("specialRight");
            fuel = root.Q("fuel");
            fuelFill = root.Q("fuelFill");
            iron = root.Q("iron");
            cargo = root.Q("cargo");
            ironValue = root.Q<Label>("ironValue");
            cargoValue = root.Q<Label>("cargoValue");
            armor = root.Q("armor");
            armorValue = root.Q<Label>("armorValue");
            rewindButton = root.Q<Button>("rewindButton");
            rewindDim = root.Q("rewindDim");
            rewindTime = root.Q("rewindTime");
            rewindButton.clicked += journey.UseRewind;
            power = root.Q("power");
            powerFill = root.Q("powerFill");
            powerName = root.Q<Label>("powerName");
            powerTime = root.Q<Label>("powerTime");
            ShowPowerUp();
            routeDone = root.Q("routeDone");
            routeTrain = root.Q("routeTrain");
            root.Q<Button>("pauseButton").clicked += OpenPauseMenu;

            powerUps.Changed += ShowPowerUp;
            journey.CargoChanged += UpdateCounters;
            journey.Failed += ShowFailure;
            journey.Completed += ScheduleResult;
        }

        private void OnDisable()
        {
            powerUps.Changed -= ShowPowerUp;
            journey.CargoChanged -= UpdateCounters;
            journey.Failed -= ShowFailure;
            journey.Completed -= ScheduleResult;
        }

        private void UpdateSpecialSwitch()
        {
            TrackSegment segment = journey.SpecialSegment;

            if (segment != shownSpecial)
            {
                shownSpecial = segment;
                special.style.display = segment == null ? DisplayStyle.None : DisplayStyle.Flex;
                if (segment != null) ShowSpecialIcons(segment.Fork);
            }

            if (segment == null) return;

            specialLeft.EnableInClassList("special__side--selected", segment.Side == TrackSide.Left);
            specialRight.EnableInClassList("special__side--selected", segment.Side == TrackSide.Right);
        }

        private void ShowSpecialIcons(LevelDefinition.Fork fork)
        {
            for (int i = 0; i < fork.ContentCount; i++)
            {
                SetIcon(specialLeft[i], fork.GetContent(TrackSide.Left, i));
                SetIcon(specialRight[i], fork.GetContent(TrackSide.Right, i));
            }
        }

        private void SetIcon(VisualElement icon, BranchContent content)
        {
            icon.ClearClassList();
            icon.AddToClassList("special__icon");
            icon.AddToClassList(ContentIcons.GetClass(content));
        }

        private void Start()
        {
            UpdateCounters();
        }

        private void Update()
        {
            UpdateSpecialSwitch();
            fuelFill.style.width = Length.Percent(journey.FuelRatio * 100f);
            fuel.EnableInClassList("fuel--low", journey.FuelRatio <= lowFuelRatio);
            routeDone.style.width = Length.Percent(journey.Progress * 100f);
            routeTrain.style.left = Length.Percent(journey.Progress * 100f);
            if (powerUps.Duration > 0f) UpdatePowerTime();
            UpdateRewind();
        }

        private void UpdateRewind()
        {
            bool isOffered = journey.IsRewindOffered;
            rewindDim.style.display = isOffered ? DisplayStyle.Flex : DisplayStyle.None;
            rewindButton.EnableInClassList("rewind--offer", isOffered);
            if (isOffered) rewindTime.style.width = Length.Percent(journey.RewindOfferRatio * 100f);

            bool canRewind = journey.CanRewind;
            rewindButton.SetEnabled(canRewind);
            bool isPulsing = canRewind && Mathf.Repeat(Time.unscaledTime, rewindPulseInterval * 2f) < rewindPulseInterval;
            rewindButton.EnableInClassList("rewind--pulse", isPulsing);
        }

        private void UpdatePowerTime()
        {
            powerTime.text = $"{Mathf.CeilToInt(powerUps.TimeLeft)} sn";
            powerFill.style.width = Length.Percent(100f * powerUps.TimeLeft / powerUps.Duration);
        }

        private void ShowPowerUp()
        {
            BranchContent active = powerUps.Active;
            bool isRewind = active == BranchContent.Rewind;
            rewindButton.style.display = isRewind ? DisplayStyle.Flex : DisplayStyle.None;
            power.style.display = active == BranchContent.None || isRewind ? DisplayStyle.None : DisplayStyle.Flex;
            power.EnableInClassList("power--turbo", active == BranchContent.Turbo);
            power.EnableInClassList("power--magnet", active == BranchContent.Magnet);
            power.EnableInClassList("power--shield", active == BranchContent.Shield);
            power.EnableInClassList("power--cargo", active == BranchContent.CargoGuard);
            power.EnableInClassList("power--ending", powerUps.IsEnding);
            powerName.text = GetName(active);
            powerTime.text = "Hazır";
            powerFill.style.width = Length.Percent(100f);
        }

        private string GetName(BranchContent powerUp)
        {
            switch (powerUp)
            {
                case BranchContent.Turbo: return "Turbo";
                case BranchContent.Magnet: return "Mıknatıs";
                case BranchContent.Shield: return "Kalkan";
                case BranchContent.CargoGuard: return "Yük koruması";
                case BranchContent.Rewind: return "Geri sarma";
                default: return string.Empty;
            }
        }

        private void UpdateCounters()
        {
            ironValue.text = $"{journey.IronCount}/{journey.IronCapacity}";
            cargoValue.text = $"{journey.CrateCount}/{journey.CrateCapacity}";
            armorValue.text = journey.Armor.ToString();
            armor.style.display = journey.MaxArmor > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            iron.EnableInClassList("counter--lost", journey.IronCapacity + journey.IronCount == 0);
            cargo.EnableInClassList("counter--lost", journey.CrateCapacity + journey.CrateCount == 0);
            cargo.EnableInClassList("cargo--full", journey.CrateCapacity > 0 && journey.CrateCount >= journey.CrateCapacity);
        }

        private void OpenPauseMenu()
        {
            if (journey.IsFailed || journey.IsCompleted || journey.IsRewindOffered) return;

            journey.Pause();
            pauseMenu.SetActive(true);
        }

        private void ShowFailure()
        {
            levelFailed.SetActive(true);
        }

        private void ScheduleResult()
        {
            Invoke(nameof(ShowResult), resultDelay);
        }

        private void ShowResult()
        {
            levelComplete.SetActive(true);
        }
    }
}
