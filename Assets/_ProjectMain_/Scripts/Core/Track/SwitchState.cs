namespace BuildYourTrain.Core
{
    public sealed class SwitchState
    {
        public TrackSide Side { get; private set; } = TrackSide.Left;
        public bool IsLocked { get; private set; }

        public bool TryToggle()
        {
            if (IsLocked) return false;

            Side = Side == TrackSide.Left ? TrackSide.Right : TrackSide.Left;
            return true;
        }

        public void Lock()
        {
            IsLocked = true;
        }

        public void Unlock()
        {
            IsLocked = false;
        }

        public void Reset(TrackSide side)
        {
            Side = side;
            IsLocked = false;
        }
    }
}
