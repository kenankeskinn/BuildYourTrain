namespace BuildYourTrain.Core
{
    public class ScheduledEvent
    {
        public JourneyEvent Type { get; }
        public bool IsCancelled { get; private set; }

        public ScheduledEvent(JourneyEvent type)
        {
            Type = type;
        }

        public void Cancel()
        {
            IsCancelled = true;
        }
    }
}
