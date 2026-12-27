using System;

namespace BuildYourTrain.Core
{
    public class ScoreBoard
    {
        public const int Capacity = 10;

        private ScoreEntry[] entries;

        public ScoreBoard(ScoreEntry[] entries)
        {
            this.entries = entries;
            SortByScore();
        }

        public int Count => entries.Length;

        public ScoreEntry Get(int rank)
        {
            return entries[rank];
        }

        public void Add(ScoreEntry entry)
        {
            Array.Resize(ref entries, entries.Length + 1);
            entries[entries.Length - 1] = entry;
            SortByScore();

            if (entries.Length > Capacity) Array.Resize(ref entries, Capacity);
        }

        private void SortByScore()
        {
            int[] keys = new int[entries.Length];
            for (int i = 0; i < entries.Length; i++) keys[i] = -entries[i].score;

            new QuickSort().Sort(entries, keys);
        }
    }
}
