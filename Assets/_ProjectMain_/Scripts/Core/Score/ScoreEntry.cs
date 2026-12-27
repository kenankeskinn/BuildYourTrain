namespace BuildYourTrain.Core
{
    public readonly struct ScoreEntry
    {
        public readonly int score;
        public readonly int level;

        public ScoreEntry(int score, int level)
        {
            this.score = score;
            this.level = level;
        }
    }
}
