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
            public BranchContent[] moreLeft;
            public BranchContent[] moreRight;

            public bool IsLong => moreLeft.Length > 0;
            public int ContentCount => 1 + moreLeft.Length;
            public float Extension => IsLong ? TrackGeometry.LongBranchExtension : 0f;
            public float Length => TrackGeometry.SegmentLength + Extension;

            public BranchContent GetContent(TrackSide side, int index)
            {
                if (index == 0) return side == TrackSide.Left ? left : right;
                return (side == TrackSide.Left ? moreLeft : moreRight)[index - 1];
            }
        }

        [Header("Settings")]
        [SerializeField] private int number = 1;
        [SerializeField] private string displayName;
        [SerializeField] private Fork[] forks;
        [SerializeField] private int completionReward = 100;
        [SerializeField] private float speedBonus;

        public int Number => number;
        public string DisplayName => displayName;
        public int CompletionReward => completionReward;
        public float SpeedBonus => speedBonus;
        public IReadOnlyList<Fork> Forks => forks;

        public float GetLength()
        {
            float length = 0f;
            foreach (Fork fork in forks) length += fork.Length;
            return length;
        }
    }
}
