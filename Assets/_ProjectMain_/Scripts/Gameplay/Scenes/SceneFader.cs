using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace BuildYourTrain.Gameplay
{
    public class SceneFader : MonoBehaviour
    {
        public const string MainMenu = "MainMenu";
        public const string StationMap = "StationMap";
        public const string Journey = "Journey";

        private const float LongestStep = 0.05f;

        [Header("References")]
        [SerializeField] private UIDocument document;

        [Header("Settings")]
        [SerializeField] private float duration = 0.3f;

        private VisualElement cover;
        private string nextScene;
        private float opacity = 1f;

        private void Start()
        {
            cover = document.rootVisualElement.Q("cover");
        }

        private void Update()
        {
            float target = nextScene == null ? 0f : 1f;
            float step = Mathf.Min(Time.unscaledDeltaTime, LongestStep) / duration;
            opacity = Mathf.MoveTowards(opacity, target, step);
            cover.style.opacity = opacity;
            cover.style.display = opacity > 0f ? DisplayStyle.Flex : DisplayStyle.None;

            if (opacity != target) return;

            enabled = false;
            if (nextScene == null) return;

            Time.timeScale = 1f;
            SceneManager.LoadScene(nextScene);
        }

        public void Load(string sceneName)
        {
            nextScene = sceneName;
            enabled = true;
        }
    }
}
