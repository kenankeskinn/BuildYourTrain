using BuildYourTrain.Core.DataStructures;

namespace BuildYourTrain.Core
{
    public class EventScheduler
    {
        private readonly MinHeap<ScheduledEvent> events = new MinHeap<ScheduledEvent>(8);

        public float Time { get; private set; }

        public ScheduledEvent Schedule(JourneyEvent type, float delay)
        {
            var scheduled = new ScheduledEvent(type);
            events.Push(scheduled, Time + delay);
            return scheduled;
        }

        public void Advance(float deltaTime)
        {
            Time += deltaTime;
        }

        public bool TryTakeDue(out JourneyEvent type)
        {
            while (!events.IsEmpty() && events.PeekPriority() <= Time)
            {
                ScheduledEvent due = events.Pop();
                if (due.IsCancelled) continue;

                type = due.Type;
                return true;
            }

            type = default;
            return false;
        }
    }
}
