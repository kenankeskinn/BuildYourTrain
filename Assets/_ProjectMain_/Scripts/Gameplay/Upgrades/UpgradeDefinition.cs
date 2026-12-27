using System;
using BuildYourTrain.Core;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    [CreateAssetMenu(menuName = "Build Your Train/Upgrade Definition")]
    public class UpgradeDefinition : ScriptableObject
    {
        [Serializable]
        public struct Level
        {
            public int value;
            public int goldCost;
            public int ironCost;
            public string note;
        }

        [Header("Settings")]
        [SerializeField] private UpgradeCategory category;
        [SerializeField] private string displayName;
        [SerializeField] private string effectName;
        [SerializeField] private string iconClass;
        [SerializeField] private Level[] levels;

        public UpgradeCategory Category => category;
        public string DisplayName => displayName;
        public string EffectName => effectName;
        public string IconClass => iconClass;
        public int MaxLevel => levels.Length;

        public Level GetLevel(int level)
        {
            return levels[level - 1];
        }
    }
}
