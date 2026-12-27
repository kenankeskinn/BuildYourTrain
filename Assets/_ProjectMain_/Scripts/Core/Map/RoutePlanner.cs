using System;
using BuildYourTrain.Core.DataStructures;

namespace BuildYourTrain.Core
{
    public class RoutePlanner
    {
        private readonly StationGraph graph;

        public RoutePlanner(StationGraph graph)
        {
            this.graph = graph;
        }

        public bool[] FindReachable(int start)
        {
            var isReachable = new bool[graph.StationCount];
            var queue = new Queue<int>();
            isReachable[start] = true;
            queue.Enqueue(start);

            while (!queue.IsEmpty())
            {
                for (Node<RailLine> node = graph.GetLines(queue.Dequeue()); node != null; node = node.next)
                {
                    int next = node.value.destination;
                    if (isReachable[next]) continue;

                    isReachable[next] = true;
                    queue.Enqueue(next);
                }
            }

            return isReachable;
        }

        public Route FindShortest(int start, int destination)
        {
            var distances = new float[graph.StationCount];
            var isVisited = new bool[graph.StationCount];
            var previousStations = new int[graph.StationCount];
            var previousLines = new int[graph.StationCount];
            var heap = new MinHeap<int>(graph.StationCount);

            Array.Fill(distances, float.PositiveInfinity);
            distances[start] = 0f;
            heap.Push(start, 0f);

            while (!heap.IsEmpty())
            {
                int station = heap.Pop();
                if (isVisited[station]) continue;
                if (station == destination) break;

                isVisited[station] = true;

                for (Node<RailLine> node = graph.GetLines(station); node != null; node = node.next)
                {
                    int next = node.value.destination;
                    float distance = distances[station] + node.value.length;
                    if (distance >= distances[next]) continue;

                    distances[next] = distance;
                    previousStations[next] = station;
                    previousLines[next] = node.value.id;
                    heap.Push(next, distance);
                }
            }

            if (float.IsPositiveInfinity(distances[destination])) throw new Exception("Station is not reachable");

            return CreateRoute(start, destination, distances[destination], previousStations, previousLines);
        }

        private Route CreateRoute(int start, int destination, float length, int[] previousStations, int[] previousLines)
        {
            var stack = new Stack<int>();
            for (int station = destination; station != start; station = previousStations[station]) stack.Push(station);

            var stations = new int[stack.Count];
            var lines = new int[stack.Count];

            for (int i = 0; i < stations.Length; i++)
            {
                stations[i] = stack.Pop();
                lines[i] = previousLines[stations[i]];
            }

            return new Route(stations, lines, length);
        }
    }
}
