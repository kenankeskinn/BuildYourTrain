namespace BuildYourTrain.Core
{
    public readonly struct RailLine
    {
        public readonly int id;
        public readonly int destination;
        public readonly float length;

        public RailLine(int id, int destination, float length)
        {
            this.id = id;
            this.destination = destination;
            this.length = length;
        }
    }
}
