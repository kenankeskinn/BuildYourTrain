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
        [SerializeField] private string displayName;
        [SerializeField] private Fork[] forks;

        public string DisplayName => displayName;
        public IReadOnlyList<Fork> Forks => forks;
    }
}
