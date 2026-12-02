using System.Collections.Generic;
using UnityEngine;
using MagicLegends.Core.Battle;

namespace MagicLegends.Combat3D
{
    public class BattleSceneManager : MonoBehaviour
    {
        [Header("Arena")]
        [SerializeField] private Transform arenaRoot;

        [Header("Formation Anchors — Allies (left side)")]
        [SerializeField] private Transform[] allyFrontAnchors = new Transform[3];
        [SerializeField] private Transform[] allyMiddleAnchors = new Transform[3];
        [SerializeField] private Transform[] allyBackAnchors = new Transform[3];

        [Header("Formation Anchors — Enemies (right side)")]
        [SerializeField] private Transform[] enemyFrontAnchors = new Transform[3];
        [SerializeField] private Transform[] enemyMiddleAnchors = new Transform[3];
        [SerializeField] private Transform[] enemyBackAnchors = new Transform[3];

        [Header("Defaults")]
        [SerializeField] private GameObject defaultUnitPrefab;

        private readonly Dictionary<int, BattleUnitView> unitViews = new();
        private bool battleInProgress;

        public void SetupField(BattleConfig config)
        {
            ClearField();
            battleInProgress = true;

            SpawnUnits(config.AllyUnits, allyFrontAnchors, allyMiddleAnchors, allyBackAnchors, true);
            SpawnUnits(config.EnemyUnits, enemyFrontAnchors, enemyMiddleAnchors, enemyBackAnchors, false);
        }

        public BattleUnitView GetUnitView(int combatId)
        {
            unitViews.TryGetValue(combatId, out var view);
            return view;
        }

        public IReadOnlyCollection<BattleUnitView> GetAllUnitViews()
        {
            return unitViews.Values;
        }

        public void ReturnToHome()
        {
            if (arenaRoot != null)
                arenaRoot.gameObject.SetActive(false);
        }

        public void ShowField()
        {
            if (arenaRoot != null)
                arenaRoot.gameObject.SetActive(true);
        }

        public void ClearField()
        {
            foreach (var kv in unitViews)
            {
                if (kv.Value != null)
                    Destroy(kv.Value.gameObject);
            }
            unitViews.Clear();
            battleInProgress = false;
        }

        private void SpawnUnits(List<BattleUnitSnapshot> units, Transform[] front, Transform[] mid, Transform[] back, bool isAlly)
        {
            if (units == null) return;

            var byLine = new Dictionary<FormationLine, List<BattleUnitSnapshot>>
            {
                { FormationLine.Front, new List<BattleUnitSnapshot>() },
                { FormationLine.Mid, new List<BattleUnitSnapshot>() },
                { FormationLine.Back, new List<BattleUnitSnapshot>() },
            };

            foreach (var u in units)
                byLine[u.Slot.Line].Add(u);

            SpawnLine(byLine[FormationLine.Front], front, isAlly);
            SpawnLine(byLine[FormationLine.Mid], mid, isAlly);
            SpawnLine(byLine[FormationLine.Back], back, isAlly);
        }

        private void SpawnLine(List<BattleUnitSnapshot> units, Transform[] anchors, bool isAlly)
        {
            if (units == null || units.Count == 0) return;

            int[] slotOrder = units.Count switch
            {
                1 => new[] { 1 },
                2 => new[] { 0, 2 },
                3 => new[] { 0, 1, 2 },
                _ => System.Array.Empty<int>()
            };

            for (int i = 0; i < units.Count && i < slotOrder.Length; i++)
            {
                int slotIdx = slotOrder[i];
                if (slotIdx >= anchors.Length) continue;

                var unit = units[i];
                Transform anchor = anchors[slotIdx];

                GameObject prefab = Resources.Load<GameObject>($"Prefabs/Battle/Hero_{unit.HeroId}");
                if (prefab == null) prefab = defaultUnitPrefab;
                if (prefab == null)
                {
                    Debug.LogError($"[BattleScene] Pas de prefab pour {unit.HeroId}");
                    continue;
                }

                var go = Instantiate(prefab, anchor.position, anchor.rotation, arenaRoot);
                var view = go.GetComponent<BattleUnitView>();
                if (view == null) view = go.AddComponent<BattleUnitView>();

                view.Init(unit.CombatId, isAlly, unit.Stats.HP, isAlly);
                unitViews[unit.CombatId] = view;
            }
        }
    }
}
