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
        [SerializeField] private GameObject pauseMenu;
        [SerializeField] private GameObject levelFailed;

        [Header("Settings")]
        [SerializeField] private float lowFuelRatio = 0.25f;

        private VisualElement fuel;
        private VisualElement fuelFill;
        private VisualElement iron;
        private VisualElement cargo;
        private Label ironValue;
        private Label cargoValue;

        private void OnEnable()
        {
            VisualElement root = document.rootVisualElement;
            fuel = root.Q("fuel");
            fuelFill = root.Q("fuelFill");
            iron = root.Q("iron");
            cargo = root.Q("cargo");
            ironValue = root.Q<Label>("ironValue");
            cargoValue = root.Q<Label>("cargoValue");
            root.Q("armor").style.display = DisplayStyle.None;
            root.Q("power").style.display = DisplayStyle.None;
            root.Q(className: "route").style.display = DisplayStyle.None;
            root.Q<Button>("pauseButton").clicked += OpenPauseMenu;

            journey.CargoChanged += UpdateCounters;
            journey.Failed += ShowFailure;
        }

        private void OnDisable()
        {
            journey.CargoChanged -= UpdateCounters;
            journey.Failed -= ShowFailure;
        }

        private void Start()
        {
            UpdateCounters();
        }

        private void Update()
        {
            fuelFill.style.width = Length.Percent(journey.FuelRatio * 100f);
            fuel.EnableInClassList("fuel--low", journey.FuelRatio <= lowFuelRatio);
        }

        private void UpdateCounters()
        {
            ironValue.text = $"{journey.IronCount}/{journey.IronCapacity}";
            cargoValue.text = $"{journey.CrateCount}/{journey.CrateCapacity}";
            iron.EnableInClassList("counter--lost", journey.IronCapacity == 0);
            cargo.EnableInClassList("counter--lost", journey.CrateCapacity == 0);
            cargo.EnableInClassList("cargo--full", journey.CrateCapacity > 0 && journey.CrateCount == journey.CrateCapacity);
        }

        private void OpenPauseMenu()
        {
            if (journey.IsFailed) return;

            journey.Pause();
            pauseMenu.SetActive(true);
        }

        private void ShowFailure()
        {
            levelFailed.SetActive(true);
        }
    }
}
