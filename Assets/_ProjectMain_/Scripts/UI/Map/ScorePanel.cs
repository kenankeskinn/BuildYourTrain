using BuildYourTrain.Core;
using BuildYourTrain.Gameplay;
using UnityEngine.UIElements;

namespace BuildYourTrain.UI
{
    public class ScorePanel
    {
        private readonly VisualElement overlay;
        private readonly VisualElement rows;

        public ScorePanel(VisualElement root)
        {
            overlay = root.Q("scores");
            rows = root.Q("scoreRows");
            root.Q<Button>("scoresButton").clicked += Open;
            root.Q<Button>("closeScoresButton").clicked += Close;
        }

        private void Open()
        {
            ScoreBoard board = ScoreStorage.Load();
            rows.Clear();

            if (board.Count == 0) rows.Add(CreateLabel("Henüz tamamlanan yolculuk yok.", "score__empty"));

            for (int rank = 0; rank < board.Count; rank++)
            {
                rows.Add(CreateRow(rank, board.Get(rank)));
            }

            overlay.style.display = DisplayStyle.Flex;
        }

        private void Close()
        {
            overlay.style.display = DisplayStyle.None;
        }

        private VisualElement CreateRow(int rank, ScoreEntry entry)
        {
            var row = new VisualElement();
            row.AddToClassList("score");
            row.EnableInClassList("score--first", rank == 0);
            row.Add(CreateLabel($"{rank + 1}.", "score__rank"));
            row.Add(CreateLabel($"{entry.level}. bölüm", "score__level"));
            row.Add(CreateLabel(entry.score.ToString(), "score__value"));

            var coin = new VisualElement();
            coin.AddToClassList("score__coin");
            coin.AddToClassList("icon-gold");
            row.Add(coin);
            return row;
        }

        private Label CreateLabel(string text, string className)
        {
            var label = new Label(text);
            label.AddToClassList(className);
            return label;
        }
    }
}
