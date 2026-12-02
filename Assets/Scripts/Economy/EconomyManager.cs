using System;
using UnityEngine;
using MagicLegends.Core.Save;
using MagicLegends.Progression;

namespace MagicLegends.Economy
{
    public enum CurrencyType
    {
        Gold,
        ManaStones,
        Gems
    }

    public class EconomyManager
    {
        private SaveData _save;

        public EconomyManager(SaveData save)
        {
            _save = save ?? throw new ArgumentNullException(nameof(save));
        }

        public long GetBalance(CurrencyType currency)
        {
            return currency switch
            {
                CurrencyType.Gold => _save.gold,
                CurrencyType.ManaStones => _save.manaStones,
                CurrencyType.Gems => _save.gems,
                _ => 0
            };
        }

        public void Add(CurrencyType currency, long amount)
        {
            if (amount <= 0) return;
            switch (currency)
            {
                case CurrencyType.Gold:
                    _save.gold = SafeAdd(_save.gold, amount);
                    break;
                case CurrencyType.ManaStones:
                    _save.manaStones = SafeAdd(_save.manaStones, amount);
                    break;
                case CurrencyType.Gems:
                    _save.gems = SafeAdd(_save.gems, amount);
                    break;
            }
        }

        public bool TrySpend(CurrencyType currency, long amount)
        {
            if (amount <= 0) return false;
            long balance = GetBalance(currency);
            if (balance < amount) return false;

            switch (currency)
            {
                case CurrencyType.Gold:
                    _save.gold -= amount;
                    break;
                case CurrencyType.ManaStones:
                    _save.manaStones -= amount;
                    break;
                case CurrencyType.Gems:
                    _save.gems -= amount;
                    break;
            }
            return true;
        }

        public bool CanAffordLevelUp(int fromLevel, int toLevel)
        {
            long goldCost = HeroProgression.GoldCostForLevel(fromLevel, toLevel);
            long manaCost = HeroProgression.ManaStoneCostForLevel(fromLevel, toLevel);
            return _save.gold >= goldCost && _save.manaStones >= manaCost;
        }

        public bool TryPayLevelUp(int fromLevel, int toLevel)
        {
            long goldCost = HeroProgression.GoldCostForLevel(fromLevel, toLevel);
            long manaCost = HeroProgression.ManaStoneCostForLevel(fromLevel, toLevel);

            if (_save.gold < goldCost || _save.manaStones < manaCost)
                return false;

            _save.gold -= goldCost;
            _save.manaStones -= manaCost;
            return true;
        }

        public bool CanAffordStarUpgrade(string heroId, int currentStars, bool isRedStar,
            System.Func<string, int> getFragments)
        {
            int required = isRedStar
                ? HeroProgression.FragmentsForRedStar(currentStars)
                : HeroProgression.FragmentsForYellowStar(currentStars);
            return getFragments(heroId) >= required;
        }

        public static string FormatCurrency(long value)
        {
            if (value < 1_000) return value.ToString();
            if (value < 1_000_000) return $"{value / 1_000f:F1}K".Replace(".0K", "K");
            if (value < 1_000_000_000) return $"{value / 1_000_000f:F1}M".Replace(".0M", "M");
            if (value < 1_000_000_000_000L) return $"{value / 1_000_000_000f:F1}B".Replace(".0B", "B");
            return $"{value / 1_000_000_000_000f:F1}T".Replace(".0T", "T");
        }

        public static string FormatCurrencyFR(long value)
        {
            if (value < 1_000) return value.ToString();
            if (value < 1_000_000) return $"{(value / 1_000f).ToString("F1").Replace('.', ',')}K";
            if (value < 1_000_000_000) return $"{(value / 1_000_000f).ToString("F1").Replace('.', ',')}M";
            if (value < 1_000_000_000_000L) return $"{(value / 1_000_000_000f).ToString("F1").Replace('.', ',')}B";
            return $"{(value / 1_000_000_000_000f).ToString("F1").Replace('.', ',')}T";
        }

        private static long SafeAdd(long a, long b)
        {
            if (b > 0 && a > long.MaxValue - b) return long.MaxValue;
            return a + b;
        }
    }
}
