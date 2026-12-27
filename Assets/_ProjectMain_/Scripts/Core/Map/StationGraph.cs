using System;
using BuildYourTrain.Core.DataStructures;

namespace BuildYourTrain.Core
{
    public class StationGraph
    {
        private readonly Queue<RailLine>[] lines;

        public int StationCount => lines.Length;

        public StationGraph(int stationCount)
        {
            lines = new Queue<RailLine>[stationCount];
            for (int i = 0; i < stationCount; i++) lines[i] = new Queue<RailLine>();
        }

        public void AddLine(int id, int first, int second, float length)
        {
            if (length < 0f) throw new Exception("Line length cannot be negative");

            lines[first].Enqueue(new RailLine(id, second, length));
            lines[second].Enqueue(new RailLine(id, first, length));
        }

        public Node<RailLine> GetLines(int station)
        {
            return lines[station].Front;
        }
    }
}
