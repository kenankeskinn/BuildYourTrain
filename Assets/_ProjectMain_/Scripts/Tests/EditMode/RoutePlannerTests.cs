using System;
using System.Diagnostics;
using BuildYourTrain.Core;
using NUnit.Framework;

namespace BuildYourTrain.Tests
{
    public class RoutePlannerTests
    {
        [Test]
        public void FindReachable_SkipsDisconnectedStations()
        {
            var graph = new StationGraph(5);
            graph.AddLine(0, 0, 1, 10f);
            graph.AddLine(1, 1, 2, 10f);
            graph.AddLine(2, 3, 4, 10f);

            Assert.That(new RoutePlanner(graph).FindReachable(2), Is.EqualTo(new[] { true, true, true, false, false }));
        }

        [Test]
        public void FindShortest_PrefersShorterLengthOverFewerStops()
        {
            var graph = new StationGraph(4);
            graph.AddLine(0, 0, 3, 100f);
            graph.AddLine(1, 0, 1, 20f);
            graph.AddLine(2, 1, 2, 30f);
            graph.AddLine(3, 2, 3, 40f);

            Route route = new RoutePlanner(graph).FindShortest(0, 3);

            Assert.That(route.Length, Is.EqualTo(90f));
            Assert.That(route.Stations, Is.EqualTo(new[] { 1, 2, 3 }));
            Assert.That(route.Lines, Is.EqualTo(new[] { 1, 2, 3 }));
        }

        [Test]
        public void FindShortest_ToSameStation_IsEmpty()
        {
            Route route = new RoutePlanner(new StationGraph(1)).FindShortest(0, 0);

            Assert.That(route.Length, Is.Zero);
            Assert.That(route.Lines, Is.Empty);
        }

        [Test]
        public void FindShortest_RejectsUnreachableStation()
        {
            var planner = new RoutePlanner(new StationGraph(2));

            Assert.Throws<Exception>(() => planner.FindShortest(0, 1));
        }

        [Test]
        public void FindShortest_MatchesBellmanFordOnLargeMap()
        {
            const int stationCount = 200;
            const int lineCount = 600;
            var random = new Random(7);
            var graph = new StationGraph(stationCount);
            var ends = new (int first, int second, float length)[lineCount];

            for (int i = 0; i < lineCount; i++)
            {
                int first = i < stationCount - 1 ? i : random.Next(stationCount);
                int second = i < stationCount - 1 ? i + 1 : random.Next(stationCount);
                ends[i] = (first, second, random.Next(1, 100));
                graph.AddLine(i, first, second, ends[i].length);
            }

            var expected = new float[stationCount];
            Array.Fill(expected, float.PositiveInfinity);
            expected[0] = 0f;

            for (int round = 0; round < stationCount; round++)
            {
                foreach ((int first, int second, float length) in ends)
                {
                    expected[second] = Math.Min(expected[second], expected[first] + length);
                    expected[first] = Math.Min(expected[first], expected[second] + length);
                }
            }

            var planner = new RoutePlanner(graph);
            var stopwatch = Stopwatch.StartNew();
            for (int i = 0; i < stationCount; i++) Assert.That(planner.FindShortest(0, i).Length, Is.EqualTo(expected[i]));
            TestContext.WriteLine($"Average {stopwatch.Elapsed.TotalMilliseconds / stationCount:F3} ms");
        }
    }
}
