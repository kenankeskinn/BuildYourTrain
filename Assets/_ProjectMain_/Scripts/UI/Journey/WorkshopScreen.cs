using BuildYourTrain.Core;
using BuildYourTrain.Gameplay;
using UnityEngine;
using UnityEngine.UIElements;

namespace BuildYourTrain.UI
{
    public class WorkshopScreen : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private UIDocument document;
        [SerializeField] private UIDocument hud;
        [SerializeField] private VisualTreeAsset cardTemplate;
        [SerializeField] private Journey journey;
        [SerializeField] private TrainUpgrades upgrades;

        private UpgradeDefinition[] definitions;
        private VisualElement[] cards;
        private Label gold;
        private Label iron;
        private Button locomotiveTab;
        private Button wagonsTab;
        private VisualElement locomotivePage;
        private VisualElement wagonsPage;
        private WagonOrderStrip orderStrip;

        private void OnEnable()
        {
            VisualElement root = document.rootVisualElement;
            gold = root.Q<Label>("goldBalance");
            iron = root.Q<Label>("ironBalance");
            root.Q<Button>("departButton").clicked += journey.Restart;
            hud.rootVisualElement.style.display = DisplayStyle.None;

            journey.EnterWorkshop();
            locomotivePage = root.Q("locomotivePage");
            wagonsPage = root.Q("wagonsPage");
            locomotiveTab = root.Q<Button>("locomotiveTab");
            wagonsTab = root.Q<Button>("wagonsTab");
            locomotiveTab.clicked += () => ShowPage(false);
            wagonsTab.clicked += () => ShowPage(true);
            orderStrip = new WagonOrderStrip(root.Q("order"), upgrades);

            CreateCards();
            Refresh();
            ShowPage(false);
        }

        private void ShowPage(bool showWagons)
        {
            locomotivePage.style.display = showWagons ? DisplayStyle.None : DisplayStyle.Flex;
            wagonsPage.style.display = showWagons ? DisplayStyle.Flex : DisplayStyle.None;
            locomotiveTab.EnableInClassList("tab--selected", !showWagons);
            wagonsTab.EnableInClassList("tab--selected", showWagons);
        }

        private void CreateCards()
        {
            definitions = new UpgradeDefinition[upgrades.Definitions.Count];
            cards = new VisualElement[definitions.Length];
            int[] costs = new int[definitions.Length];

            for (int i = 0; i < definitions.Length; i++)
            {
                definitions[i] = upgrades.Definitions[i];
                costs[i] = GetNextCost(definitions[i]);
            }

            new InsertionSort().Sort(definitions, costs);

            for (int i = 0; i < definitions.Length; i++)
            {
                UpgradeDefinition definition = definitions[i];
                VisualElement card = cardTemplate.Instantiate();
                card.Q("icon").AddToClassList(definition.IconClass);
                card.Q<Label>("name").text = definition.DisplayName;
                card.Q<Button>("buyButton").clicked += () => Buy(definition);
                (IsWagon(definition) ? wagonsPage : locomotivePage).Add(card);
                cards[i] = card;
            }
        }

        private bool IsWagon(UpgradeDefinition definition)
        {
            return definition.Category == UpgradeCategory.CargoWagon || definition.Category == UpgradeCategory.MiningWagon;
        }

        private int GetNextCost(UpgradeDefinition definition)
        {
            int level = upgrades.Progress.GetUpgradeLevel(definition.Category);
            return level == definition.MaxLevel ? int.MaxValue : definition.GetLevel(level + 1).goldCost;
        }

        private void Buy(UpgradeDefinition definition)
        {
            if (!upgrades.TryBuy(definition)) return;

            Refresh();
            orderStrip.Rebuild();
        }

        private void Refresh()
        {
            gold.text = upgrades.Progress.Gold.ToString();
            iron.text = upgrades.Progress.Iron.ToString();

            for (int i = 0; i < cards.Length; i++)
            {
                RefreshCard(cards[i], definitions[i]);
            }
        }

        private void RefreshCard(VisualElement card, UpgradeDefinition definition)
        {
            PlayerProgress progress = upgrades.Progress;
            int level = progress.GetUpgradeLevel(definition.Category);
            bool isMaxed = level == definition.MaxLevel;
            int value = definition.GetLevel(level).value;

            card.Q<Label>("level").text = $"Seviye {level}/{definition.MaxLevel}";
            card.Q("cost").style.display = isMaxed ? DisplayStyle.None : DisplayStyle.Flex;
            card.Q("maxed").style.display = isMaxed ? DisplayStyle.Flex : DisplayStyle.None;

            if (isMaxed)
            {
                card.Q<Label>("effect").text = $"{definition.EffectName} {value}";
                card.Q<Label>("note").text = string.Empty;
                card.Q<Button>("buyButton").SetEnabled(false);
                return;
            }

            UpgradeDefinition.Level next = definition.GetLevel(level + 1);
            Label goldCost = card.Q<Label>("goldCost");
            Label ironCost = card.Q<Label>("ironCost");
            card.Q<Label>("effect").text = $"{definition.EffectName} {value} → {next.value}";
            card.Q<Label>("note").text = next.note;
            goldCost.text = next.goldCost.ToString();
            ironCost.text = next.ironCost.ToString();
            goldCost.EnableInClassList("upgrade__price--missing", progress.Gold < next.goldCost);
            ironCost.EnableInClassList("upgrade__price--missing", progress.Iron < next.ironCost);
            card.Q<Button>("buyButton").SetEnabled(progress.CanAfford(next.goldCost, next.ironCost));
        }
    }
}
