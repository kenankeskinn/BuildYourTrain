using BuildYourTrain.Gameplay;
using UnityEngine;
using UnityEngine.UIElements;

namespace BuildYourTrain.UI
{
    public class MainMenuScreen : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private UIDocument document;
        [SerializeField] private SceneFader fader;

        private VisualElement confirm;

        private void OnEnable()
        {
            VisualElement root = document.rootVisualElement;
            bool hasSave = ProgressStorage.HasSave;
            confirm = root.Q("confirm");

            root.Q<Label>("playText").text = hasSave ? "Devam et" : "Oyna";
            root.Q<Button>("playButton").clicked += OpenMap;
            root.Q<Button>("quitButton").clicked += Application.Quit;
            root.Q<Button>("confirmButton").clicked += StartNewGame;
            root.Q<Button>("cancelButton").clicked += HideConfirm;

            Button newGameButton = root.Q<Button>("newGameButton");
            newGameButton.style.display = hasSave ? DisplayStyle.Flex : DisplayStyle.None;
            newGameButton.clicked += ShowConfirm;
        }

        private void ShowConfirm()
        {
            confirm.style.display = DisplayStyle.Flex;
        }

        private void HideConfirm()
        {
            confirm.style.display = DisplayStyle.None;
        }

        private void StartNewGame()
        {
            ProgressStorage.Clear();
            OpenMap();
        }

        private void OpenMap()
        {
            fader.Load(SceneFader.StationMap);
        }
    }
}
