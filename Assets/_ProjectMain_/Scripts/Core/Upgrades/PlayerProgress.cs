using System;

namespace BuildYourTrain.Core
{
    public class PlayerProgress
    {
        private readonly int[] upgradeLevels = new int[Enum.GetValues(typeof(UpgradeCategory)).Length];

        public PlayerProgress(int gold, int iron, int highestCompletedLevel)
        {
            Gold = gold;
            Iron = iron;
            HighestCompletedLevel = highestCompletedLevel;
            Array.Fill(upgradeLevels, 1);
        }

        public int Gold { get; private set; }
        public int Iron { get; private set; }
        public int HighestCompletedLevel { get; private set; }
        public int Station { get; set; }
        public int[] WagonOrder { get; set; } = new int[0];

        public int GetUpgradeLevel(UpgradeCategory category)
        {
            return upgradeLevels[(int)category];
        }

        public void SetUpgradeLevel(UpgradeCategory category, int level)
        {
            if (level < 1) throw new Exception("Level must be at least 1");

            upgradeLevels[(int)category] = level;
        }

        public void Earn(int gold, int iron)
        {
            Gold += gold;
            Iron += iron;
        }

        public bool TryCompleteLevel(int number)
        {
            if (number <= HighestCompletedLevel) return false;

            HighestCompletedLevel = number;
            return true;
        }

        public bool CanAfford(int gold, int iron)
        {
            return Gold >= gold && Iron >= iron;
        }

        public bool TryUpgrade(UpgradeCategory category, int gold, int iron)
        {
            if (!CanAfford(gold, iron)) return false;

            Gold -= gold;
            Iron -= iron;
            upgradeLevels[(int)category]++;
            return true;
        }
    }
}
