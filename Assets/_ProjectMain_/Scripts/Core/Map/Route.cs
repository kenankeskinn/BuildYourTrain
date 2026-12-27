namespace BuildYourTrain.Core
{
    public class Route
    {
        public int[] Stations { get; }
        public int[] Lines { get; }
        public float Length { get; }

        public Route(int[] stations, int[] lines, float length)
        {
            Stations = stations;
            Lines = lines;
            Length = length;
        }
    }
}
