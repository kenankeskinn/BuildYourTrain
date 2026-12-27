using System;
using System.Collections;
using System.Collections.Generic;
using BuildYourTrain.Core;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class TrainUpgrades : MonoBehaviour
    {
        [Serializable]
        private struct PartSet
        {
            public GameObject[] parts;
        }

        [Serializable]
        private struct UpgradeView
        {
            public UpgradeCategory category;
            public PartSet[] levels;
        }

        [Serializable]
        private struct WagonUnlock
        {
            public Wagon wagon;
            public UpgradeCategory category;
            public int level;
        }

        [Header("References")]
        [SerializeField] private TrainChain chain;
        [SerializeField] private UpgradeDefinition[] definitions;
        [SerializeField] private UpgradeView[] views;
        [SerializeField] private WagonUnlock[] wagons;

        [Header("Settings")]
        [SerializeField] private float popDuration = 0.35f;
        [SerializeField] private float popScale = 1.25f;

        private readonly EditHistory<Wagon[]> history = new EditHistory<Wagon[]>();

        public bool CanUndo => history.CanUndo;
        public bool CanRedo => history.CanRedo;
        public IReadOnlyList<UpgradeDefinition> Definitions => definitions;
        public PlayerProgress Progress { get; private set; }

        public void Load()
        {
            Progress = ProgressStorage.Load();

            foreach (UpgradeView view in views)
            {
                ShowParts(view);
            }

            foreach (int index in Progress.WagonOrder)
            {
                if (IsUnlocked(wagons[index])) chain.AddLast(wagons[index].wagon);
            }

            for (int i = 0; i < wagons.Length; i++)
            {
                if (IsUnlocked(wagons[i]) && Array.IndexOf(Progress.WagonOrder, i) < 0) chain.AddLast(wagons[i].wagon);
            }
        }

        public Wagon[] GetWagons()
        {
            return chain.GetWagons();
        }

        public void MoveWagon(int from, int to)
        {
            chain.Move(from, to);
        }

        public void CommitWagonOrder(Wagon[] previous)
        {
            history.Record(previous);
            SaveWagonOrder();
        }

        public void ReverseWagons()
        {
            Wagon[] previous = chain.GetWagons();
            chain.Reverse();
            CommitWagonOrder(previous);
        }

        public void ArrangeWagons()
        {
            Wagon[] previous = chain.GetWagons();
            Wagon[] sorted = chain.GetWagons();
            int[] keys = Array.ConvertAll(sorted, wagon => wagon.ArrangeOrder);
            new MergeSort().Sort(sorted, keys);
            if (IsSameOrder(previous, sorted)) return;

            chain.SetOrder(sorted);
            CommitWagonOrder(previous);
        }

        public void UndoWagonOrder()
        {
            chain.SetOrder(history.Undo(chain.GetWagons()));
            SaveWagonOrder();
        }

        public void RedoWagonOrder()
        {
            chain.SetOrder(history.Redo(chain.GetWagons()));
            SaveWagonOrder();
        }

        private bool IsSameOrder(Wagon[] first, Wagon[] second)
        {
            for (int i = 0; i < first.Length; i++)
            {
                if (first[i] != second[i]) return false;
            }

            return true;
        }

        private void SaveWagonOrder()
        {
            Progress.WagonOrder = Array.ConvertAll(
                chain.GetWagons(), wagon => Array.FindIndex(wagons, unlock => unlock.wagon == wagon));
            ProgressStorage.Save(Progress);
        }

        private bool IsUnlocked(WagonUnlock unlock)
        {
            return Progress.GetUpgradeLevel(unlock.category) >= unlock.level;
        }

        public int GetValue(UpgradeCategory category)
        {
            foreach (UpgradeDefinition definition in definitions)
            {
                if (definition.Category == category) return definition.GetLevel(Progress.GetUpgradeLevel(category)).value;
            }

            throw new Exception("Upgrade is not defined");
        }

        public bool TryBuy(UpgradeDefinition definition)
        {
            int level = Progress.GetUpgradeLevel(definition.Category);
            if (level == definition.MaxLevel) return false;

            UpgradeDefinition.Level next = definition.GetLevel(level + 1);
            if (!Progress.TryUpgrade(definition.Category, next.goldCost, next.ironCost)) return false;

            foreach (UpgradeView view in views)
            {
                if (view.category != definition.Category) continue;

                ShowParts(view);
                foreach (GameObject part in view.levels[level].parts) StartCoroutine(Pop(part.transform));
            }

            foreach (WagonUnlock unlock in wagons)
            {
                if (unlock.category != definition.Category || unlock.level != level + 1) continue;

                chain.AddLast(unlock.wagon);
                history.Clear();
                StartCoroutine(Pop(unlock.wagon.transform));
            }

            SaveWagonOrder();
            return true;
        }

        public void BreakChassis()
        {
            Progress.SetUpgradeLevel(UpgradeCategory.Chassis, Progress.GetUpgradeLevel(UpgradeCategory.Chassis) - 1);
            ProgressStorage.Save(Progress);

            foreach (UpgradeView view in views)
            {
                if (view.category == UpgradeCategory.Chassis) ShowParts(view);
            }
        }

        private void ShowParts(UpgradeView view)
        {
            int current = Progress.GetUpgradeLevel(view.category) - 1;

            for (int i = 0; i < view.levels.Length; i++)
            {
                foreach (GameObject part in view.levels[i].parts) part.SetActive(i == current);
            }
        }

        private IEnumerator Pop(Transform part)
        {
            for (float time = 0f; time < popDuration; time += Time.deltaTime)
            {
                part.localScale = Vector3.one * Mathf.Lerp(popScale, 1f, time / popDuration);
                yield return null;
            }

            part.localScale = Vector3.one;
        }
    }
}
