using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicLegends.Core.Save
{
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;

        public int saveVersion = CurrentVersion;
        public string playerId;
        public string playerName;
        public int accountLevel = 1;
        public long accountExp;
        public long gold;
        public long manaStones;
        public long gems;

        public List<HeroSaveEntry> ownedHeroesList = new List<HeroSaveEntry>();
        public List<FragmentEntry> fragmentsList = new List<FragmentEntry>();
        public List<ItemEntry> itemsList = new List<ItemEntry>();
        public List<string> discoveredHeroIds = new List<string>();

        public CampaignSaveData campaign = new CampaignSaveData();
        public FormationSaveData[] savedFormations = new FormationSaveData[10];
        public string activeSupportId;
        public int supportLevel = 1;

        public SettingsSaveData settings = new SettingsSaveData();
        public long lastLoginTimestamp;
        public long afkAccumulatorStart;

        public Dictionary<string, HeroSaveData> BuildHeroDict()
        {
            var dict = new Dictionary<string, HeroSaveData>();
            foreach (var entry in ownedHeroesList)
                dict[entry.heroId] = entry.data;
            return dict;
        }

        public void SyncFromHeroDict(Dictionary<string, HeroSaveData> dict)
        {
            ownedHeroesList.Clear();
            foreach (var kvp in dict)
                ownedHeroesList.Add(new HeroSaveEntry { heroId = kvp.Key, data = kvp.Value });
        }

        public Dictionary<string, int> BuildFragmentDict()
        {
            var dict = new Dictionary<string, int>();
            foreach (var entry in fragmentsList)
                dict[entry.heroId] = entry.count;
            return dict;
        }

        public void SyncFromFragmentDict(Dictionary<string, int> dict)
        {
            fragmentsList.Clear();
            foreach (var kvp in dict)
                fragmentsList.Add(new FragmentEntry { heroId = kvp.Key, count = kvp.Value });
        }

        public Dictionary<string, int> BuildItemDict()
        {
            var dict = new Dictionary<string, int>();
            foreach (var entry in itemsList)
                dict[entry.itemId] = entry.count;
            return dict;
        }

        public void SyncFromItemDict(Dictionary<string, int> dict)
        {
            itemsList.Clear();
            foreach (var kvp in dict)
                itemsList.Add(new ItemEntry { itemId = kvp.Key, count = kvp.Value });
        }
    }

    [Serializable]
    public class HeroSaveEntry
    {
        public string heroId;
        public HeroSaveData data;
    }

    [Serializable]
    public class HeroSaveData
    {
        public int level = 1;
        public int yellowStars;
        public int redStars;
        public int awakening;
        public int transcendence;
        public int grimoireLevel = 1;
        public int[] relicLevels = new int[3] { 1, 1, 1 };
        public string[] equippedItemIds = new string[6];
    }

    [Serializable]
    public class FragmentEntry
    {
        public string heroId;
        public int count;
    }

    [Serializable]
    public class ItemEntry
    {
        public string itemId;
        public int count;
    }

    [Serializable]
    public class CampaignSaveData
    {
        public int currentChapter = 1;
        public int currentStage = 1;
        public List<string> clearedStagesList = new List<string>();

        public bool IsStageClearedCached(string stageKey)
        {
            return clearedStagesList.Contains(stageKey);
        }

        public void MarkStageCleared(string stageKey)
        {
            if (!clearedStagesList.Contains(stageKey))
                clearedStagesList.Add(stageKey);
        }

        public string MakeStageKey(int chapter, int stage)
        {
            return $"{chapter}-{stage}";
        }
    }

    [Serializable]
    public class FormationSaveData
    {
        public string formationName;
        public FormationSlot[] slots = new FormationSlot[5];
        public string supportId;
    }

    [Serializable]
    public class FormationSlot
    {
        public string heroId;
        public int line;
        public int position;
    }

    [Serializable]
    public class SettingsSaveData
    {
        public float musicVolume = 0.8f;
        public float sfxVolume = 1.0f;
        public bool reducedAnimations;
        public int qualityLevel = 1;
        public int battleSpeed = 1;
        public bool autoSupport = true;
    }
}
