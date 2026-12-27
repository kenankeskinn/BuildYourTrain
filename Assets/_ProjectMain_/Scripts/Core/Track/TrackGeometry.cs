using System;

namespace BuildYourTrain.Core
{
    public static class TrackGeometry
    {
        public const float SplitLength = 8f;
        public const float BranchLength = 4f;
        public const float MergeLength = 8f;
        public const float ConnectorLength = 4f;
        public const float SegmentLength = SplitLength + BranchLength + MergeLength + ConnectorLength;
        public const float BranchOffset = 2f;

        private const float MergeStart = SplitLength + BranchLength;

        public static float GetOffset(float distance, TrackSide side)
        {
            float spread = distance < MergeStart
                ? SmoothStep(distance / SplitLength)
                : SmoothStep(1f - (distance - MergeStart) / MergeLength);

            return (int)side * BranchOffset * spread;
        }

        private static float SmoothStep(float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return t * t * (3f - 2f * t);
        }
    }
}
