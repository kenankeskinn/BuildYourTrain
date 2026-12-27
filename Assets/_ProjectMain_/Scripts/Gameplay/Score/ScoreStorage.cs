using System;
using BuildYourTrain.Core;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public static class ScoreStorage
    {
        private const string ScoresKey = "Progress.Scores";

        public static ScoreBoard Load()
        {
            string[] rows = PlayerPrefs.GetString(ScoresKey).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            var entries = new ScoreEntry[rows.Length];

            for (int i = 0; i < rows.Length; i++)
            {
                string[] parts = rows[i].Split(':');
                entries[i] = new ScoreEntry(int.Parse(parts[0]), int.Parse(parts[1]));
            }

            return new ScoreBoard(entries);
        }

        public static void Record(ScoreEntry entry)
        {
            ScoreBoard board = Load();
            board.Add(entry);

            var rows = new string[board.Count];
            for (int i = 0; i < rows.Length; i++) rows[i] = $"{board.Get(i).score}:{board.Get(i).level}";

            PlayerPrefs.SetString(ScoresKey, string.Join(",", rows));
            PlayerPrefs.Save();
        }
    }
}
