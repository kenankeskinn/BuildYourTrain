using BuildYourTrain.Gameplay;
using UnityEngine;
using UnityEngine.UIElements;

namespace BuildYourTrain.UI
{
    public class PauseMenu : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private UIDocument document;
        [SerializeField] private Journey journey;

        private void OnEnable()
        {
            VisualElement root = document.rootVisualElement;
            root.Q<Label>("levelName").text = journey.LevelName;
            root.Q("goals").style.display = DisplayStyle.None;
            root.Q<Button>("mapButton").clicked += journey.OpenMap;
            root.Q<Button>("resumeButton").clicked += Resume;
            root.Q<Button>("restartButton").clicked += journey.Restart;
        }

        private void Resume()
        {
            gameObject.SetActive(false);
            journey.Resume();
        }
    }
}
