using System;
using BuildYourTrain.Core;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public static class ProgressStorage
    {
        private const string GoldKey = "Progress.Gold";
        private const string IronKey = "Progress.Iron";
        private const string CompletedLevelKey = "Progress.CompletedLevel";
        private const string StationKey = "Progress.Station";
        private const string UpgradeKey= "Progress.Upgrade.";
        private const string WagonOrderKey = "Progress.WagonOrder";

        public static bool HasSave => PlayerPrefs.HasKey(GoldKey);

        public static void Clear()
        {
            PlayerPrefs.DeleteKey(GoldKey);
            PlayerPrefs.DeleteKey(IronKey);
            PlayerPrefs.DeleteKey(CompletedLevelKey);
            PlayerPrefs.DeleteKey(StationKey);
            PlayerPrefs.DeleteKey(WagonOrderKey);

            foreach (UpgradeCategory category in Enum.GetValues(typeof(UpgradeCategory)))
            {
                PlayerPrefs.DeleteKey(UpgradeKey + category);
            }

            PlayerPrefs.Save();
        }

        public static PlayerProgress Load()
        {
            var progress = new PlayerProgress(
                PlayerPrefs.GetInt(GoldKey), PlayerPrefs.GetInt(IronKey), PlayerPrefs.GetInt(CompletedLevelKey));
            progress.Station = PlayerPrefs.GetInt(StationKey, progress.HighestCompletedLevel);

            foreach (UpgradeCategory category in Enum.GetValues(typeof(UpgradeCategory)))
            {
                progress.SetUpgradeLevel(category, PlayerPrefs.GetInt(UpgradeKey + category, 1));
            }

            string order = PlayerPrefs.GetString(WagonOrderKey);
            if (order.Length > 0) progress.WagonOrder = Array.ConvertAll(order.Split(','), int.Parse);

            return progress;
        }

        public static void Save(PlayerProgress progress)
        {
            PlayerPrefs.SetInt(GoldKey, progress.Gold);
            PlayerPrefs.SetInt(IronKey, progress.Iron);
            PlayerPrefs.SetInt(CompletedLevelKey, progress.HighestCompletedLevel);
            PlayerPrefs.SetInt(StationKey, progress.Station);

            foreach (UpgradeCategory category in Enum.GetValues(typeof(UpgradeCategory)))
            {
                PlayerPrefs.SetInt(UpgradeKey + category, progress.GetUpgradeLevel(category));
            }

            PlayerPrefs.SetString(WagonOrderKey, string.Join(",", progress.WagonOrder));
            PlayerPrefs.Save();
        }
    }
}
