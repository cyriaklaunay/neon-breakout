using System;
using System.Collections.Generic;
using UnityEngine;
using MagicLegends.Core.Data;
using MagicLegends.Core.Save;

namespace MagicLegends.Progression
{
    public class AccountProgression
    {
        private SaveData _save;

        private Dictionary<string, HeroSaveData> _heroCache;
        private Dictionary<string, int> _fragmentCache;
        private Dictionary<string, int> _itemCache;

        public int AccountLevel => _save.accountLevel;
        public long AccountExp => _save.accountExp;
        public long Gold => _save.gold;
        public long ManaStones => _save.manaStones;
        public long Gems => _save.gems;

        public const int MaxAccountLevel = 2500;
        public const int FreeAccessChapter = 25;

        public AccountProgression(SaveData save)
        {
            _save = save ?? throw new ArgumentNullException(nameof(save));
            _heroCache = save.BuildHeroDict();
            _fragmentCache = save.BuildFragmentDict();
            _itemCache = save.BuildItemDict();
        }

        public void SyncToSave()
        {
            _save.SyncFromHeroDict(_heroCache);
            _save.SyncFromFragmentDict(_fragmentCache);
            _save.SyncFromItemDict(_itemCache);
        }

        public long ExpForLevel(int level)
        {
            return 100L + (long)(level * level * 1.2);
        }

        public void AddAccountExp(long amount)
        {
            if (amount <= 0) return;
            _save.accountExp = SafeAdd(_save.accountExp, amount);

            while (_save.accountLevel < MaxAccountLevel)
            {
                long required = ExpForLevel(_save.accountLevel);
                if (_save.accountExp < required) break;
                _save.accountExp -= required;
                _save.accountLevel++;
            }

            if (_save.accountLevel >= MaxAccountLevel)
                _save.accountLevel = MaxAccountLevel;
        }

        public int RequiredAccountLevelForChapter(int chapter)
        {
            if (chapter <= FreeAccessChapter) return 0;
            float ratio = (float)(chapter - FreeAccessChapter) / (250f - FreeAccessChapter);
            return Mathf.RoundToInt(Mathf.Lerp(1f, 1900f, ratio));
        }

        public bool CanAccessChapter(int chapter)
        {
            int required = RequiredAccountLevelForChapter(chapter);
            return _save.accountLevel >= required;
        }

        public bool OwnsHero(string heroId) => _heroCache.ContainsKey(heroId);

        public HeroSaveData GetHero(string heroId)
        {
            _heroCache.TryGetValue(heroId, out var data);
            return data;
        }

        public bool DiscoverHero(string heroId, Rarity rarity)
        {
            if (_heroCache.ContainsKey(heroId)) return false;

            var data = new HeroSaveData
            {
                level = 1,
                yellowStars = HeroProgression.InitialYellowStars[rarity],
                grimoireLevel = 1
            };
            _heroCache[heroId] = data;

            if (!_save.discoveredHeroIds.Contains(heroId))
            {
                _save.discoveredHeroIds.Add(heroId);
                int gemReward = HeroProgression.DiscoveryGems[rarity];
                _save.gems = SafeAdd(_save.gems, gemReward);
            }

            return true;
        }

        public void AddDuplicateAsFragments(string heroId, int fragmentCount)
        {
            if (!_fragmentCache.ContainsKey(heroId))
                _fragmentCache[heroId] = 0;
            _fragmentCache[heroId] += fragmentCount;
        }

        public int GetFragments(string heroId)
        {
            _fragmentCache.TryGetValue(heroId, out int count);
            return count;
        }

        public bool SpendFragments(string heroId, int amount)
        {
            if (!_fragmentCache.ContainsKey(heroId) || _fragmentCache[heroId] < amount)
                return false;
            _fragmentCache[heroId] -= amount;
            return true;
        }

        public int GetItemCount(string itemId)
        {
            _itemCache.TryGetValue(itemId, out int count);
            return count;
        }

        public void AddItem(string itemId, int amount)
        {
            if (!_itemCache.ContainsKey(itemId))
                _itemCache[itemId] = 0;
            _itemCache[itemId] += amount;
        }

        public bool SpendItem(string itemId, int amount)
        {
            if (!_itemCache.ContainsKey(itemId) || _itemCache[itemId] < amount)
                return false;
            _itemCache[itemId] -= amount;
            return true;
        }

        public bool TrySpendGold(long amount)
        {
            if (_save.gold < amount || amount < 0) return false;
            _save.gold -= amount;
            return true;
        }

        public void AddGold(long amount)
        {
            if (amount <= 0) return;
            _save.gold = SafeAdd(_save.gold, amount);
        }

        public bool TrySpendManaStones(long amount)
        {
            if (_save.manaStones < amount || amount < 0) return false;
            _save.manaStones -= amount;
            return true;
        }

        public void AddManaStones(long amount)
        {
            if (amount <= 0) return;
            _save.manaStones = SafeAdd(_save.manaStones, amount);
        }

        public bool TrySpendGems(long amount)
        {
            if (_save.gems < amount || amount < 0) return false;
            _save.gems -= amount;
            return true;
        }

        public void AddGems(long amount)
        {
            if (amount <= 0) return;
            _save.gems = SafeAdd(_save.gems, amount);
        }

        public List<string> GetUnlockedFeatures()
        {
            var features = new List<string> { "aventure", "heros", "formation" };
            int ch = _save.campaign.currentChapter;

            if (ch >= 3) features.Add("inventaire");
            if (ch >= 5) features.Add("support");
            if (ch >= 8) features.Add("donjons");
            if (ch >= 10) features.Add("arene");
            if (ch >= 12) features.Add("quetes");
            if (ch >= 15) features.Add("tour");
            if (ch >= 18) features.Add("compagnie");
            if (ch >= 20) features.Add("boss_mondial");

            return features;
        }

        private static long SafeAdd(long a, long b)
        {
            if (b > 0 && a > long.MaxValue - b) return long.MaxValue;
            if (b < 0 && a < long.MinValue - b) return long.MinValue;
            return a + b;
        }
    }
}
