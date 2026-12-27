using BuildYourTrain.Core;
using BuildYourTrain.Gameplay;
using UnityEngine;
using UnityEngine.UIElements;

namespace BuildYourTrain.UI
{
    public class LevelCompleteScreen : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private UIDocument document;
        [SerializeField] private Journey journey;
        [SerializeField] private GameObject workshop;

        private CargoManifest manifest;
        private VisualElement crates;
        private Button sortByValue;
        private Button sortByOrder;
        private Button topFive;

        private void OnEnable()
        {
            VisualElement root = document.rootVisualElement;
            manifest = journey.Manifest;
            crates = root.Q("crates");
            sortByValue = root.Q<Button>("sortByValue");
            sortByOrder = root.Q<Button>("sortByOrder");

            root.Q<Label>("title").text = journey.ArrivalTitle;
            root.Q<Label>("goldValue").text = (manifest.Gold + journey.CompletionReward).ToString();
            root.Q<Label>("goldDetail").text = journey.CompletionReward > 0
                ? $"Yük {manifest.Gold} + bölüm ödülü {journey.CompletionReward}"
                : "Teslim edilen yükten";
            root.Q<Label>("ironTally").text = $"+{journey.IronCount}";
            root.Q<Label>("wagonTally").text = journey.WagonsLost.ToString();
            root.Q<Label>("crateTally").text = journey.CratesLost.ToString();

            root.Q("goals").style.display = DisplayStyle.None;
            root.Q("goalsDivider").style.display = DisplayStyle.None;
            root.Q("unlock").style.display = journey.HasOpenedLine ? DisplayStyle.Flex : DisplayStyle.None;

            topFive = root.Q<Button>("topFive");
            sortByValue.clicked += ShowByValue;
            sortByOrder.clicked += ShowByOrder;
            topFive.clicked += ShowTopFive;
            root.Q<Button>("workshopButton").clicked += OpenWorkshop;
            root.Q<Button>("mapButton").clicked += journey.OpenMap;

            ShowByValue();
        }

        private void OpenWorkshop()
        {
            workshop.SetActive(true);
            gameObject.SetActive(false);
        }

        private void ShowByValue()
        {
            Select(sortByValue);
            ShowCrates(manifest.ByValue());
        }

        private void ShowByOrder()
        {
            Select(sortByOrder);
            ShowCrates(manifest.InPickupOrder());
        }

        private void ShowTopFive()
        {
            Select(topFive);
            ShowCrates(manifest.MostValuable(5));
        }

        private void Select(Button selected)
        {
            sortByValue.EnableInClassList("sort__option--selected", selected == sortByValue);
            sortByOrder.EnableInClassList("sort__option--selected", selected == sortByOrder);
            topFive.EnableInClassList("sort__option--selected", selected == topFive);
        }

        private void ShowCrates(BranchContent[] contents)
        {
            crates.Clear();

            if (contents.Length == 0) crates.Add(CreateLabel("Kasa teslim edilmedi", "crate__name"));

            foreach (BranchContent content in contents)
            {
                crates.Add(CreateCrate(content));
            }
        }

        private VisualElement CreateCrate(BranchContent content)
        {
            (string icon, string title) = Describe(content);

            var crate = new VisualElement();
            crate.AddToClassList("crate");

            var image = new VisualElement();
            image.AddToClassList("crate__icon");
            image.AddToClassList(icon);
            crate.Add(image);
            crate.Add(CreateLabel(title, "crate__name"));

            var row = new VisualElement();
            row.AddToClassList("row");
            var coin = new VisualElement();
            coin.AddToClassList("crate__coin");
            coin.AddToClassList("icon-gold");
            row.Add(coin);
            row.Add(CreateLabel(CargoManifest.ValueOf(content).ToString(), "crate__gold"));
            crate.Add(row);

            return crate;
        }

        private Label CreateLabel(string text, string className)
        {
            var label = new Label(text);
            label.AddToClassList(className);
            return label;
        }

        private (string icon, string title) Describe(BranchContent content)
        {
            switch (content)
            {
                case BranchContent.RareCrate: return ("icon-crate-rare", "nadir");
                case BranchContent.ValuableCrate: return ("icon-crate-valuable", "değerli");
                default: return ("icon-crate-common", "sıradan");
            }
        }
    }
}
