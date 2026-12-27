using System;
using System.Collections.Generic;
using BuildYourTrain.Core;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    [CreateAssetMenu(menuName = "Build Your Train/Level Definition")]
    public class LevelDefinition : ScriptableObject
    {
        [Serializable]
        public struct Fork
        {
            public BranchContent left;
            public BranchContent right;
        }

        [Header("Settings")]
        [SerializeField] private int number = 1;
        [SerializeField] private string displayName;
        [SerializeField] private Fork[] forks;
        [SerializeField] private string arrivalTitle = "Köprübaşı'na vardın";
        [SerializeField] private int completionReward = 100;

        public int Number => number;
        public string DisplayName => displayName;
        public string ArrivalTitle => arrivalTitle;
        public int CompletionReward => completionReward;
        public IReadOnlyList<Fork> Forks => forks;
    }
}
