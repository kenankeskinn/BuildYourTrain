using System;
using BuildYourTrain.Core;
using BuildYourTrain.Gameplay;
using UnityEngine;
using UnityEngine.UIElements;

namespace BuildYourTrain.UI
{
    public class MapScreen : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private UIDocument document;
        [SerializeField] private RailMap map;
        [SerializeField] private SceneFader fader;

        [Header("Settings")]
        [SerializeField] private float lineWidth = 12f;
        [SerializeField] private float routeWidth = 26f;
        [SerializeField] private float tieSpacing = 34f;
        [SerializeField] private float tieLength = 38f;
        [SerializeField] private Color openColor = new Color(0.33f, 0.39f, 0.48f);
        [SerializeField] private Color closedColor = new Color(0.33f, 0.39f, 0.48f, 0.25f);
        [SerializeField] private Color routeColor = new Color(0.95f, 0.71f, 0.2f);

        private VisualElement canvas;
        private VisualElement[] stations;
        private Label stationName;
        private Label routeInfo;
        private Button departButton;
        private RoutePlanner planner;
        private bool[] isReachable;
        private Route route;
        private PlayerProgress progress;

        private void OnEnable()
        {
            VisualElement root = document.rootVisualElement;
            canvas = root.Q("canvas");
            stationName = root.Q<Label>("stationName");
            routeInfo = root.Q<Label>("routeInfo");
            departButton = root.Q<Button>("departButton");
            departButton.clicked += Depart;
            root.Q<Button>("menuButton").clicked += OpenMenu;
            new ScorePanel(root);

            progress = ProgressStorage.Load();
            planner = new RoutePlanner(map.CreateGraph(progress.HighestCompletedLevel));
            isReachable = planner.FindReachable(progress.Station);
            canvas.generateVisualContent += DrawLines;

            CreateBadges();
            CreateStations();
            Select(FindNextStation());
        }

        private int FindNextStation()
        {
            int index = map.FindLine(progress.HighestCompletedLevel + 1);
            if (index < 0) return progress.Station;

            RailMap.Line line = map.Lines[index];
            return line.second == progress.Station ? line.first : line.second;
        }

        private void CreateBadges()
        {
            for (int i = 0; i < map.Lines.Count; i++)
            {
                RailMap.Line line = map.Lines[i];
                if (line.level == null) continue;

                var badge = new Label(line.level.Number.ToString());
                badge.AddToClassList("badge");
                badge.EnableInClassList("badge--open", map.IsOpen(i, progress.HighestCompletedLevel));
                badge.EnableInClassList("badge--done", line.level.Number <= progress.HighestCompletedLevel);
                Place(badge, (map.Stations[line.first].position + map.Stations[line.second].position) * 0.5f);
            }
        }

        private void CreateStations()
        {
            stations = new VisualElement[map.Stations.Count];

            for (int i = 0; i < stations.Length; i++)
            {
                int index = i;
                var station = new Button(() => Select(index));
                station.AddToClassList("station");
                station.EnableInClassList("station--closed", !isReachable[i]);
                station.EnableInClassList("station--current", i == progress.Station);
                station.Add(CreateChild("station__icon", "icon-station"));
                station.Add(CreateChild("station__train", "icon-locomotive"));

                var label = new Label(map.Stations[i].name) { pickingMode = PickingMode.Ignore };
                label.AddToClassList("station__name");
                station.Add(label);

                Place(station, map.Stations[i].position);
                stations[i] = station;
            }
        }

        private VisualElement CreateChild(string className, string icon)
        {
            var child = new VisualElement { pickingMode = PickingMode.Ignore };
            child.AddToClassList(className);
            child.AddToClassList(icon);
            return child;
        }

        private void Place(VisualElement element, Vector2 position)
        {
            element.style.left = Length.Percent(position.x);
            element.style.top = Length.Percent(position.y);
            canvas.Add(element);
        }

        private void Select(int station)
        {
            route = isReachable[station] ? planner.FindShortest(progress.Station, station) : null;
            stationName.text = map.Stations[station].name;
            routeInfo.text = DescribeRoute(station);
            departButton.SetEnabled(route != null && route.Lines.Length > 0);

            for (int i = 0; i < stations.Length; i++)
            {
                stations[i].EnableInClassList("station--selected", i == station);
            }

            canvas.MarkDirtyRepaint();
        }

        private string DescribeRoute(int station)
        {
            if (route == null)
            {
                return IsUnderConstruction(station)
                    ? "Bu bölgeye hat henüz döşenmedi."
                    : "Buraya açık hat yok. Bölüm bitirdikçe yeni hatlar açılır.";
            }

            if (route.Lines.Length == 0) return "Tren bu istasyonda bekliyor.";

            int number = map.Lines[route.Lines[0]].level.Number;
            if (route.Lines.Length == 1) return $"{number}. bölüm, {route.Length:0} m";

            return $"En kısa rota {route.Lines.Length} hat, {route.Length:0} m. " +
                $"İlk durak {map.Stations[route.Stations[0]].name}, {number}. bölüm.";
        }

        private bool IsUnderConstruction(int station)
        {
            foreach (RailMap.Line line in map.Lines)
            {
                if (line.level != null && (line.first == station || line.second == station)) return false;
            }

            return true;
        }

        private void Depart()
        {
            Itinerary.Depart(route.Lines[0], route.Stations[0]);
            fader.Load(SceneFader.Journey);
        }

        private void OpenMenu()
        {
            fader.Load(SceneFader.MainMenu);
        }

        private void DrawLines(MeshGenerationContext context)
        {
            Painter2D painter = context.painter2D;

            for (int i = 0; i < map.Lines.Count; i++)
            {
                bool isOnRoute = route != null && Array.IndexOf(route.Lines, i) >= 0;
                Vector2 start = GetPoint(map.Lines[i].first);
                Vector2 end = GetPoint(map.Lines[i].second);
                Color color = map.IsOpen(i, progress.HighestCompletedLevel) ? openColor : closedColor;

                if (isOnRoute) DrawStroke(painter, start, end, routeWidth + tieLength, routeColor);
                DrawTies(painter, start, end, color);
                DrawStroke(painter, start, end, lineWidth, color);
            }
        }

        private void DrawTies(Painter2D painter, Vector2 start, Vector2 end, Color color)
        {
            Vector2 direction = (end - start).normalized;
            Vector2 side = new Vector2(-direction.y, direction.x) * tieLength * 0.5f;
            float length = Vector2.Distance(start, end);

            for (float distance = tieSpacing; distance < length; distance += tieSpacing)
            {
                Vector2 center = start + direction * distance;
                DrawStroke(painter, center - side, center + side, lineWidth * 0.7f, color);
            }
        }

        private void DrawStroke(Painter2D painter, Vector2 start, Vector2 end, float width, Color color)
        {
            painter.lineWidth = width;
            painter.strokeColor = color;
            painter.BeginPath();
            painter.MoveTo(start);
            painter.LineTo(end);
            painter.Stroke();
        }

        private Vector2 GetPoint(int station)
        {
            return map.Stations[station].position * 0.01f * canvas.contentRect.size;
        }
    }
}
