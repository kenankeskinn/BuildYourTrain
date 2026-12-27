using BuildYourTrain.Gameplay;
using UnityEngine;
using UnityEngine.UIElements;

namespace BuildYourTrain.UI
{
    public class WagonOrderStrip
    {
        private const int SlotCount = 6;
        private const long HintInterval = 1400;
        private const long HintDuration = 350;

        private readonly VisualElement container;
        private readonly TrainUpgrades upgrades;
        private VisualElement[] tiles;
        private VisualElement dragged;
        private float grabOffset;
        private bool hasDragged;

        public WagonOrderStrip(VisualElement container, TrainUpgrades upgrades)
        {
            this.container = container;
            this.upgrades = upgrades;
            Rebuild();
            container.schedule.Execute(ShowHint).Every(HintInterval);
        }

        private float SlotWidth => container.layout.width / SlotCount;

        public void Rebuild()
        {
            container.Clear();
            dragged = null;
            Wagon[] wagons = upgrades.GetWagons();
            tiles = new VisualElement[wagons.Length];

            for (int i = 0; i < wagons.Length; i++)
            {
                tiles[i] = CreateTile(wagons[i]);
                container.Add(tiles[i]);
            }

            Arrange();
        }

        private VisualElement CreateTile(Wagon wagon)
        {
            var tile = new VisualElement();
            tile.AddToClassList("wagon-tile");

            var body = new VisualElement { pickingMode = PickingMode.Ignore };
            body.AddToClassList("wagon-tile__body");
            tile.Add(body);

            var icon = new VisualElement { pickingMode = PickingMode.Ignore };
            icon.AddToClassList("wagon-tile__icon");
            icon.AddToClassList(wagon.IconClass);
            body.Add(icon);

            var title = new Label(wagon.DisplayName) { pickingMode = PickingMode.Ignore };
            title.AddToClassList("wagon-tile__name");
            body.Add(title);

            tile.RegisterCallback<PointerDownEvent>(evt => StartDrag(evt, tile));
            tile.RegisterCallback<PointerMoveEvent>(Drag);
            tile.RegisterCallback<PointerUpEvent>(evt => tile.ReleasePointer(evt.pointerId));
            tile.RegisterCallback<PointerCaptureOutEvent>(evt => Drop());
            return tile;
        }

        private void StartDrag(PointerDownEvent evt, VisualElement tile)
        {
            if (dragged != null) return;

            dragged = tile;
            hasDragged = true;
            grabOffset = evt.position.x - tile.layout.x;
            tile.BringToFront();
            tile.AddToClassList("wagon-tile--dragged");
            tile.CapturePointer(evt.pointerId);
        }

        private void Drag(PointerMoveEvent evt)
        {
            if (evt.currentTarget != dragged) return;

            float left = Mathf.Clamp(evt.position.x - grabOffset, 0f, (tiles.Length - 1) * SlotWidth);
            dragged.style.left = left;

            int from = System.Array.IndexOf(tiles, dragged);
            int to = Mathf.RoundToInt(left / SlotWidth);
            if (from == to) return;

            int direction = to > from ? 1 : -1;
            for (int i = from; i != to; i += direction) tiles[i] = tiles[i + direction];
            tiles[to] = dragged;

            upgrades.MoveWagon(from, to);
            Arrange();
        }

        private void Drop()
        {
            if (dragged == null) return;

            dragged.RemoveFromClassList("wagon-tile--dragged");
            dragged = null;
            Arrange();
            upgrades.SaveWagonOrder();
        }

        private void Arrange()
        {
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i].EnableInClassList("wagon-tile--last", i == tiles.Length - 1);
                if (tiles[i] != dragged) tiles[i].style.left = Length.Percent(100f * i / SlotCount);
            }
        }

        private void ShowHint()
        {
            if (hasDragged) return;

            VisualElement tile = tiles[tiles.Length - 1];
            tile.AddToClassList("wagon-tile--hint");
            tile.schedule.Execute(() => tile.RemoveFromClassList("wagon-tile--hint")).StartingIn(HintDuration);
        }
    }
}
