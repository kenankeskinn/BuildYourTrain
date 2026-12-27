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

        private void OnEnable()
        {
            VisualElement root = document.rootVisualElement;
            fuel = root.Q("fuel");
            fuelFill = root.Q("fuelFill");
            iron = root.Q("iron");
            cargo = root.Q("cargo");
            ironValue = root.Q<Label>("ironValue");
            cargoValue = root.Q<Label>("cargoValue");
            armor = root.Q("armor");
            armorValue = root.Q<Label>("armorValue");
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

        private void Start()
        {
            UpdateCounters();
        }

        private void Update()
        {
            fuelFill.style.width = Length.Percent(journey.FuelRatio * 100f);
            fuel.EnableInClassList("fuel--low", journey.FuelRatio <= lowFuelRatio);
            routeDone.style.width = Length.Percent(journey.Progress * 100f);
            routeTrain.style.left = Length.Percent(journey.Progress * 100f);
            if (powerUps.Duration > 0f) UpdatePowerTime();
        }

        private void UpdatePowerTime()
        {
            powerTime.text = $"{Mathf.CeilToInt(powerUps.TimeLeft)} sn";
            powerFill.style.width = Length.Percent(100f * powerUps.TimeLeft / powerUps.Duration);
        }

        private void ShowPowerUp()
        {
            BranchContent active = powerUps.Active;
            power.style.display = active == BranchContent.None ? DisplayStyle.None : DisplayStyle.Flex;
            power.EnableInClassList("power--turbo", active == BranchContent.Turbo);
            power.EnableInClassList("power--magnet", active == BranchContent.Magnet);
            power.EnableInClassList("power--shield", active == BranchContent.Shield);
            power.EnableInClassList("power--cargo", active == BranchContent.CargoGuard);
            power.EnableInClassList("power--rewind", active == BranchContent.Rewind);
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
            if (journey.IsFailed || journey.IsCompleted) return;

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
