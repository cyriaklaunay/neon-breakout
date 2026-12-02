using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MagicLegends.Core.Save;

namespace MagicLegends.Progression
{
    public enum HeroRarity
    {
        N,
        UC,
        R,
        SR,
        SSR,
        SSRPlus,
        UR,
        LR
    }

    public enum AwakeningUnlock
    {
        Stats = 1,
        T1 = 2,
        Passive = 3,
        T2 = 4,
        T3AndAura = 5
    }

    public static class HeroProgression
    {
        private static readonly int[] YellowStarLevelCaps = { 0, 20, 40, 60, 80, 100 };
        private static readonly int[] RedStarLevelCaps = { 0, 125, 150, 175, 200, 250 };
        private static readonly int[] AwakeningLevelReqs = { 0, 50, 100, 150, 200, 250 };

        public static readonly Dictionary<HeroRarity, int> DiscoveryGems = new Dictionary<HeroRarity, int>
        {
            { HeroRarity.N, 10 },
            { HeroRarity.UC, 20 },
            { HeroRarity.R, 30 },
            { HeroRarity.SR, 40 },
            { HeroRarity.SSR, 50 },
            { HeroRarity.SSRPlus, 75 },
            { HeroRarity.UR, 100 },
            { HeroRarity.LR, 150 }
        };

        public static readonly Dictionary<HeroRarity, int> InitialYellowStars = new Dictionary<HeroRarity, int>
        {
            { HeroRarity.N, 1 },
            { HeroRarity.UC, 2 },
            { HeroRarity.R, 3 },
            { HeroRarity.SR, 4 },
            { HeroRarity.SSR, 5 },
            { HeroRarity.SSRPlus, 5 },
            { HeroRarity.UR, 5 },
            { HeroRarity.LR, 5 }
        };

        public static int GetLevelCap(int yellowStars, int redStars)
        {
            int ys = Mathf.Clamp(yellowStars, 0, 5);
            int rs = Mathf.Clamp(redStars, 0, 5);

            if (rs > 0)
                return RedStarLevelCaps[rs];

            return YellowStarLevelCaps[ys];
        }

        public static int TotalStars(int yellowStars, int redStars)
        {
            return Mathf.Clamp(yellowStars, 0, 5) + Mathf.Clamp(redStars, 0, 5);
        }

        public static bool CanLevelUp(HeroSaveData hero, int targetLevel)
        {
            int cap = GetLevelCap(hero.yellowStars, hero.redStars);
            return targetLevel <= cap && targetLevel > hero.level && targetLevel <= 250;
        }

        public static long GoldCostForLevel(int fromLevel, int toLevel)
        {
            long total = 0;
            for (int i = fromLevel; i < toLevel; i++)
            {
                long cost = 100L + (long)(i * i * 0.5);
                total = SafeAdd(total, cost);
            }
            return total;
        }

        public static long ManaStoneCostForLevel(int fromLevel, int toLevel)
        {
            long total = 0;
            for (int i = fromLevel; i < toLevel; i++)
            {
                long cost = 10L + (long)(i * 0.8);
                total = SafeAdd(total, cost);
            }
            return total;
        }

        public static int FragmentsForYellowStar(int currentYellowStars)
        {
            return currentYellowStars switch
            {
                0 => 5,
                1 => 10,
                2 => 20,
                3 => 40,
                4 => 80,
                _ => int.MaxValue
            };
        }

        public static int FragmentsForRedStar(int currentRedStars)
        {
            return currentRedStars switch
            {
                0 => 100,
                1 => 150,
                2 => 200,
                3 => 300,
                4 => 500,
                _ => int.MaxValue
            };
        }

        public static bool CanAwaken(HeroSaveData hero, int targetAwakening)
        {
            if (targetAwakening < 1 || targetAwakening > 5) return false;
            if (hero.awakening >= targetAwakening) return false;
            if (hero.awakening != targetAwakening - 1) return false;
            return hero.level >= AwakeningLevelReqs[targetAwakening];
        }

        public static bool CanTranscend(HeroSaveData hero)
        {
            if (hero.level < 250) return false;
            if (TotalStars(hero.yellowStars, hero.redStars) < 10) return false;
            if (hero.awakening < 5) return false;
            if (hero.transcendence >= 10) return false;
            return true;
        }

        public static bool HasTranscendencePassive(int transcendence) => transcendence >= 5;
        public static bool HasTranscendenceAura(int transcendence) => transcendence >= 10;

        public static float GrimoireBonusPercent(int grimoireLevel)
        {
            if (grimoireLevel <= 1) return 0f;
            int levelsAboveFirst = Mathf.Clamp(grimoireLevel - 1, 0, 99);
            return Mathf.Min(levelsAboveFirst * 0.1f, 9.9f);
        }

        public static int EquipmentForgeStatGain(int forgeLevel)
        {
            float gain = 0f;
            for (int i = 1; i <= forgeLevel; i++)
                gain += Mathf.Max(1f, 10f - (i * 0.08f));
            return Mathf.RoundToInt(gain);
        }

        public static int EquipmentVisualTier(int forgeLevel)
        {
            if (forgeLevel >= 100) return 4;
            if (forgeLevel >= 75) return 3;
            if (forgeLevel >= 50) return 2;
            if (forgeLevel >= 25) return 1;
            return 0;
        }

        public static int CalculateResonantLevel(List<int> allHeroNaturalLevels, int beneficiaryNaturalLevel, int beneficiaryTotalStars)
        {
            if (allHeroNaturalLevels == null || allHeroNaturalLevels.Count == 0)
                return beneficiaryNaturalLevel;

            var sorted = allHeroNaturalLevels.OrderByDescending(l => l).ToList();
            int topCount = Mathf.Min(5, sorted.Count);
            int minOfTop5 = sorted[topCount - 1];

            int starCap = GetLevelCap(Mathf.Min(beneficiaryTotalStars, 5),
                                       Mathf.Max(0, beneficiaryTotalStars - 5));

            int resonant = Mathf.Min(minOfTop5, starCap);
            return Mathf.Max(resonant, beneficiaryNaturalLevel);
        }

        public static long CalculateHeroPower(HeroSaveData hero, int baseAtk, int baseDef, int baseHp)
        {
            float levelMult = 1f + (hero.level - 1) * 0.04f;
            float awakeMult = 1f + hero.awakening * 0.1f;
            float transMult = 1f + hero.transcendence * 0.03f;
            float grimBonus = 1f + GrimoireBonusPercent(hero.grimoireLevel) / 100f;

            long atk = (long)(baseAtk * levelMult * awakeMult * transMult * grimBonus);
            long def = (long)(baseDef * levelMult * awakeMult * transMult * grimBonus);
            long hp = (long)(baseHp * levelMult * awakeMult * transMult * grimBonus);

            return atk + def + hp;
        }

        private static long SafeAdd(long a, long b)
        {
            if (b > 0 && a > long.MaxValue - b) return long.MaxValue;
            if (b < 0 && a < long.MinValue - b) return long.MinValue;
            return a + b;
        }
    }
}
