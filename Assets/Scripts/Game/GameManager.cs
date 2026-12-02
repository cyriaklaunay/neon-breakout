using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using MagicLegends.Core.Data;
using MagicLegends.Core.Save;
using MagicLegends.Core.Battle;
using MagicLegends.Economy;
using MagicLegends.Progression;

namespace MagicLegends
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        private EconomyManager _economy;
        private AccountProgression _account;
        private ActiveBattleState _activeBattle;

        public string PlayerName => SaveManager.Instance.Current?.playerName ?? "Joueur";
        public int AccountLevel => _account?.AccountLevel ?? 1;
        public long Gold => _account?.Gold ?? 0;
        public long ManaStones => _account?.ManaStones ?? 0;
        public long Gems => SaveManager.Instance.Current?.gems ?? 0;
        public int HighestChapterCleared => SaveManager.Instance.Current?.campaign?.currentChapter ?? 0;
        public bool HasActiveBattle => _activeBattle != null && _activeBattle.InProgress;
        public EconomyManager Economy => _economy;
        public AccountProgression Account => _account;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            GameCatalog.Instance.LoadFromResources();
        }

        public void LoadSave()
        {
            var mgr = SaveManager.Instance;
            if (mgr.HasSave())
            {
                mgr.Load();
            }
            else
            {
                mgr.NewGame("Joueur");
                GrantStarterHeroes(mgr.Current);
                mgr.Save();
            }
            RebuildManagers();
        }

        private void RebuildManagers()
        {
            var save = SaveManager.Instance.Current;
            _economy = new EconomyManager(save);
            _account = new AccountProgression(save);
        }

        private void GrantStarterHeroes(SaveData save)
        {
            var ids = new[] { "hero_001_aldric", "hero_005_ember" };
            foreach (var id in ids)
            {
                var hero = GameCatalog.Instance.GetHero(id);
                if (hero == null) continue;

                int stars = InitialStarsForRarity(hero.rarity);
                save.ownedHeroesList.Add(new HeroSaveEntry
                {
                    heroId = id,
                    data = new HeroSaveData { level = 1, yellowStars = stars, grimoireLevel = 1 }
                });

                if (!save.discoveredHeroIds.Contains(id))
                {
                    save.discoveredHeroIds.Add(id);
                    save.gems += hero.DiscoveryGems;
                }
            }
        }

        private int InitialStarsForRarity(Core.Data.Rarity rarity)
        {
            return rarity switch
            {
                Core.Data.Rarity.N => 1,
                Core.Data.Rarity.UC => 2,
                Core.Data.Rarity.R => 3,
                Core.Data.Rarity.SR => 4,
                _ => 5
            };
        }

        public List<HeroDisplayData> GetAllHeroDisplayData()
        {
            var catalog = GameCatalog.Instance;
            var save = SaveManager.Instance.Current;
            var result = new List<HeroDisplayData>();
            if (!catalog.IsLoaded) return result;

            var heroDict = save?.BuildHeroDict();

            foreach (var kvp in catalog.Heroes)
            {
                var hero = kvp.Value;
                bool owned = heroDict != null && heroDict.ContainsKey(hero.id);
                HeroSaveData sd = null;
                if (owned) heroDict.TryGetValue(hero.id, out sd);

                result.Add(new HeroDisplayData
                {
                    HeroId = hero.id,
                    Name = hero.nameKey,
                    Level = sd?.level ?? 1,
                    RarityIndex = (int)hero.rarity,
                    YellowStars = sd?.yellowStars ?? InitialStarsForRarity(hero.rarity),
                    RedStars = sd?.redStars ?? 0,
                    AwakeningStars = sd?.awakening ?? 0,
                    Owned = owned,
                });
            }
            return result;
        }

        public List<HeroDisplayData> GetOwnedHeroDisplayData()
        {
            var all = GetAllHeroDisplayData();
            var owned = new List<HeroDisplayData>();
            for (int i = 0; i < all.Count; i++)
                if (all[i].Owned) owned.Add(all[i]);
            return owned;
        }

        public FormationSaveData GetFormation(int index)
        {
            var save = SaveManager.Instance.Current;
            if (save == null || index < 0 || index >= save.savedFormations.Length)
                return new FormationSaveData();
            return save.savedFormations[index] ?? new FormationSaveData();
        }

        public void SaveFormation(int index, FormationSaveData data)
        {
            var save = SaveManager.Instance.Current;
            if (save == null || index < 0 || index >= save.savedFormations.Length) return;
            save.savedFormations[index] = data;
        }

        public void StartBattle(BattleConfig config, string stageId)
        {
            if (HasActiveBattle)
            {
                Debug.LogWarning("[GameManager] Un combat est déjà en cours.");
                return;
            }
            _activeBattle = new ActiveBattleState
            {
                InProgress = true,
                StageId = stageId,
                Config = config
            };

            BattleBridge.PendingConfig = config;
            BattleBridge.PendingStageId = stageId;
            BattleBridge.OnBattleFinished = HandleBattleFinished;

            SceneManager.LoadScene("BattleScene", LoadSceneMode.Additive);
        }

        void HandleBattleFinished(BattleResult result, BattleReport report)
        {
            if (_activeBattle == null) return;
            _activeBattle.InProgress = false;
            _activeBattle.Result = result;
            _activeBattle.Report = report;

            if (result == BattleResult.Victory && !string.IsNullOrEmpty(_activeBattle.StageId))
                ApplyStageRewards(_activeBattle.StageId);

            _account?.SyncToSave();
            SaveManager.Instance.Save();
            BattleBridge.Clear();
        }

        public void OnBattleFinished(BattleResult result, BattleReport report)
        {
            HandleBattleFinished(result, report);
        }

        public ActiveBattleState GetActiveBattleState() => _activeBattle;

        public void ClearActiveBattle() { _activeBattle = null; }

        public string GetNextStageId()
        {
            if (_activeBattle == null || string.IsNullOrEmpty(_activeBattle.StageId)) return null;
            var stage = GameCatalog.Instance.GetStage(_activeBattle.StageId);
            if (stage == null) return null;

            int nextStage = stage.stageNumber + 1;
            int nextChapter = stage.chapter;
            if (nextStage > 20) { nextStage = 1; nextChapter++; }

            return GameCatalog.Instance.GetStage(nextChapter, nextStage)?.id;
        }

        private void ApplyStageRewards(string stageId)
        {
            var stage = GameCatalog.Instance.GetStage(stageId);
            if (stage == null || _account == null) return;

            var save = SaveManager.Instance.Current;
            string key = save.campaign.MakeStageKey(stage.chapter, stage.stageNumber);
            bool firstClear = !save.campaign.IsStageClearedCached(key);

            var rewards = firstClear ? stage.firstClearRewards : stage.repeatRewards;
            _account.AddGold(rewards.gold);
            _account.AddManaStones(rewards.manaStones);
            _account.AddAccountExp(rewards.accountExp);

            if (rewards.items != null)
                foreach (var item in rewards.items)
                    _account.AddItem(item.itemId, item.quantity);

            if (firstClear)
            {
                save.campaign.MarkStageCleared(key);
                if (stage.stageNumber == 20 && stage.chapter >= save.campaign.currentChapter)
                    save.campaign.currentChapter = stage.chapter + 1;
            }
        }

        public void SaveGame()
        {
            _account?.SyncToSave();
            SaveManager.Instance.Save();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveGame();
        }

        private void OnApplicationQuit()
        {
            SaveGame();
        }
    }

    public class ActiveBattleState
    {
        public bool InProgress;
        public string StageId;
        public BattleConfig Config;
        public BattleResult Result;
        public BattleReport Report;
    }
}
