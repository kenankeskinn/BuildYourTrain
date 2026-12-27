using System;
using System.Collections.Generic;
using BuildYourTrain.Core;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    [CreateAssetMenu(menuName = "Build Your Train/Rail Map")]
    public class RailMap : ScriptableObject
    {
        [Serializable]
        public struct Station
        {
            public string name;
            public string arrivalTitle;
            public Vector2 position;
        }

        [Serializable]
        public struct Line
        {
            public LevelDefinition level;
            public int first;
            public int second;
        }

        [Header("Settings")]
        [SerializeField] private Station[] stations;
        [SerializeField] private Line[] lines;

        public IReadOnlyList<Station> Stations => stations;
        public IReadOnlyList<Line> Lines => lines;

        public bool IsOpen(int line, int highestCompletedLevel)
        {
            LevelDefinition level = lines[line].level;
            return level != null && level.Number <= highestCompletedLevel + 1;
        }

        public StationGraph CreateGraph(int highestCompletedLevel)
        {
            var graph = new StationGraph(stations.Length);

            for (int i = 0; i < lines.Length; i++)
            {
                if (!IsOpen(i, highestCompletedLevel)) continue;
                graph.AddLine(i, lines[i].first, lines[i].second, lines[i].level.GetLength());
            }

            return graph;
        }

        public int FindLine(int levelNumber)
        {
            return Array.FindIndex(lines, line => line.level != null && line.level.Number == levelNumber);
        }
    }
}
