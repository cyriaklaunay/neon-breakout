using System.Collections.Generic;
using UnityEngine;

namespace MagicLegends.Core.Data
{
    public class GameCatalog
    {
        private static GameCatalog _instance;
        private static readonly object _lock = new object();

        public static GameCatalog Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new GameCatalog();
                    }
                }
                return _instance;
            }
        }

        private Dictionary<string, HeroData> _heroes = new Dictionary<string, HeroData>();
        private Dictionary<string, SupportData> _supports = new Dictionary<string, SupportData>();
        private Dictionary<string, RelicData> _relics = new Dictionary<string, RelicData>();
        private Dictionary<string, EquipmentData> _equipment = new Dictionary<string, EquipmentData>();
        private Dictionary<string, StageData> _stages = new Dictionary<string, StageData>();
        private Dictionary<string, EnemyData> _enemies = new Dictionary<string, EnemyData>();

        public IReadOnlyDictionary<string, HeroData> Heroes => _heroes;
        public IReadOnlyDictionary<string, SupportData> Supports => _supports;
        public IReadOnlyDictionary<string, RelicData> Relics => _relics;
        public IReadOnlyDictionary<string, EquipmentData> Equipment => _equipment;
        public IReadOnlyDictionary<string, StageData> Stages => _stages;
        public IReadOnlyDictionary<string, EnemyData> Enemies => _enemies;

        public bool IsLoaded { get; private set; }

        public void LoadFromResources()
        {
            _heroes.Clear();
            _supports.Clear();
            _relics.Clear();
            _equipment.Clear();
            _stages.Clear();
            _enemies.Clear();

            IndexArray(_heroes, DataLoader.LoadArray<HeroData>("Data/Heroes/heroes_catalog"), d => d.id, "Hero");
            IndexArray(_supports, DataLoader.LoadArray<SupportData>("Data/Supports/supports_catalog"), d => d.id, "Support");
            IndexArray(_relics, DataLoader.LoadArray<RelicData>("Data/Relics/relics_catalog"), d => d.id, "Relic");
            IndexArray(_equipment, DataLoader.LoadArray<EquipmentData>("Data/Config/equipment_catalog"), d => d.id, "Equipment");
            IndexArray(_stages, DataLoader.LoadArray<StageData>("Data/Stages/stages_chapter1"), d => d.id, "Stage");
            IndexArray(_enemies, DataLoader.LoadArray<EnemyData>("Data/Enemies/enemies_catalog"), d => d.id, "Enemy");

            Validate();
            IsLoaded = true;

            Debug.Log($"[GameCatalog] Loaded: {_heroes.Count} heroes, {_supports.Count} supports, " +
                      $"{_relics.Count} relics, {_equipment.Count} equipment, {_stages.Count} stages, " +
                      $"{_enemies.Count} enemies");
        }

        private void IndexArray<T>(Dictionary<string, T> dict, T[] array,
            System.Func<T, string> idSelector, string typeName)
        {
            foreach (var item in array)
            {
                string id = idSelector(item);
                if (string.IsNullOrEmpty(id))
                {
                    Debug.LogWarning($"[GameCatalog] {typeName} with null/empty ID skipped");
                    continue;
                }
                if (dict.ContainsKey(id))
                {
                    Debug.LogError($"[GameCatalog] Duplicate {typeName} ID: {id}");
                    continue;
                }
                dict[id] = item;
            }
        }

        private void Validate()
        {
            foreach (var kvp in _heroes)
            {
                var hero = kvp.Value;
                if (hero.skillIds == null || hero.skillIds.Length < 3)
                    Debug.LogWarning($"[GameCatalog] Hero {hero.id}: needs at least 3 skill IDs (T1/T2/T3)");

                if (!string.IsNullOrEmpty(hero.signatureWeaponId) && !_equipment.ContainsKey(hero.signatureWeaponId))
                    Debug.LogWarning($"[GameCatalog] Hero {hero.id}: signature weapon '{hero.signatureWeaponId}' not in catalog");
            }

            foreach (var kvp in _stages)
            {
                var stage = kvp.Value;
                if (stage.enemyIds != null)
                {
                    foreach (var enemyId in stage.enemyIds)
                    {
                        if (!string.IsNullOrEmpty(enemyId) && !_enemies.ContainsKey(enemyId))
                            Debug.LogWarning($"[GameCatalog] Stage {stage.id}: enemy '{enemyId}' not in enemy catalog");
                    }
                }
            }
        }

        public HeroData GetHero(string id)
        {
            _heroes.TryGetValue(id, out var data);
            return data;
        }

        public SupportData GetSupport(string id)
        {
            _supports.TryGetValue(id, out var data);
            return data;
        }

        public RelicData GetRelic(string id)
        {
            _relics.TryGetValue(id, out var data);
            return data;
        }

        public EquipmentData GetEquipment(string id)
        {
            _equipment.TryGetValue(id, out var data);
            return data;
        }

        public EnemyData GetEnemy(string id)
        {
            _enemies.TryGetValue(id, out var data);
            return data;
        }

        public StageData GetStage(string id)
        {
            _stages.TryGetValue(id, out var data);
            return data;
        }

        public StageData GetStage(int chapter, int stageNumber)
        {
            string id = $"stage_{chapter}_{stageNumber}";
            return GetStage(id);
        }

        public List<HeroData> GetHeroesByClass(HeroClass heroClass)
        {
            var result = new List<HeroData>();
            foreach (var kvp in _heroes)
            {
                if (kvp.Value.heroClass == heroClass)
                    result.Add(kvp.Value);
            }
            return result;
        }

        public List<HeroData> GetHeroesByRarity(Rarity rarity)
        {
            var result = new List<HeroData>();
            foreach (var kvp in _heroes)
            {
                if (kvp.Value.rarity == rarity)
                    result.Add(kvp.Value);
            }
            return result;
        }

        public List<StageData> GetChapterStages(int chapter)
        {
            var result = new List<StageData>();
            foreach (var kvp in _stages)
            {
                if (kvp.Value.chapter == chapter)
                    result.Add(kvp.Value);
            }
            result.Sort((a, b) => a.stageNumber.CompareTo(b.stageNumber));
            return result;
        }
    }
}
