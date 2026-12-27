using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public static class Itinerary
    {
        public static bool HasDeparted { get; private set; }
        public static int Line { get; private set; }
        public static int Destination { get; private set; }

        public static void Depart(int line, int destination)
        {
            HasDeparted = true;
            Line = line;
            Destination = destination;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Clear()
        {
            HasDeparted = false;
            Line = 0;
            Destination = 0;
        }
    }
}
