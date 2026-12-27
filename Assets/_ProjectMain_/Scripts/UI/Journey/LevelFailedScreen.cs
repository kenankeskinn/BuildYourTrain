using BuildYourTrain.Gameplay;
using UnityEngine;
using UnityEngine.UIElements;

namespace BuildYourTrain.UI
{
    public class LevelFailedScreen : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private UIDocument document;
        [SerializeField] private Journey journey;

        private void OnEnable()
        {
            VisualElement root = document.rootVisualElement;
            root.Q("levelFailed").EnableInClassList("fail--crash", journey.HasCrashed);
            root.Q<Label>("ironKept").text = $"Trendeki {journey.IronCount} demir sende kaldı.";
            root.Q(className: "kept").style.display = journey.IronCount > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            root.Q<Label>("wagonsLost").text = journey.WagonsLost.ToString();
            root.Q<Label>("cratesLost").text = journey.CratesLost.ToString();
            root.Q("workshopButton").style.display = DisplayStyle.None;
            root.Q<Button>("mapButton").clicked += journey.OpenMap;
            root.Q<Button>("retryButton").clicked += journey.Restart;
        }
    }
}
