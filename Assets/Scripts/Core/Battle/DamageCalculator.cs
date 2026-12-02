using MagicLegends.Core.Data;

namespace MagicLegends.Core.Battle
{
    public static class DamageCalculator
    {
        const long LineMultiplierFront = 11000;  // 110% in basis points
        const long LineMultiplierMid = 10000;    // 100%
        const long LineMultiplierBack = 9000;    // 90%

        const long NatureStrongMultiplier = 13000;  // 130%
        const long NatureWeakMultiplier = 7700;     // 77%
        const long NatureNeutralMultiplier = 10000;  // 100%

        public static DamageResult Calculate(BattleUnitState attacker, BattleUnitState defender,
            SkillData skill, uint seed)
        {
            var result = new DamageResult();
            var rng = new DeterministicRng(seed);

            long effectiveATK = GetEffectiveATK(attacker);
            long effectiveDEF = GetEffectiveDEF(defender);

            long baseDamage = SafeMath.BasisPoints(effectiveATK, skill.BasePower);
            long afterDef = ApplyDefenseReduction(baseDamage, effectiveDEF);

            long natureMultiplier = GetNatureMultiplier(skill.SkillNature, defender.Snapshot.Nature);
            long afterNature = SafeMath.BasisPoints(afterDef, natureMultiplier);

            long lineAttackMult = GetLineMultiplier(attacker.Snapshot.Slot.Line);
            long lineDefenseMult = GetLineDamageTakenMultiplier(defender.Snapshot.Slot.Line);
            long afterLine = SafeMath.BasisPoints(afterNature, lineAttackMult);
            afterLine = SafeMath.BasisPoints(afterLine, lineDefenseMult);

            long critRate = SafeMath.Clamp(attacker.Snapshot.Stats.CritRate, 0, 10000);
            int critRoll = rng.Next(0, 10000);
            result.IsCritical = critRoll < critRate;

            long finalDamage = afterLine;
            if (result.IsCritical)
            {
                long critMultiplier = SafeMath.Clamp(attacker.Snapshot.Stats.CritDmg, 10000, 50000);
                finalDamage = SafeMath.BasisPoints(finalDamage, critMultiplier);
            }

            finalDamage = SafeMath.Clamp(finalDamage, 1, long.MaxValue);

            result.RawDamage = finalDamage;
            result.NatureMultiplier = natureMultiplier;
            result.NextSeed = rng.State;

            return result;
        }

        public static long CalculateHeal(BattleUnitState healer, SkillData skill)
        {
            long effectiveATK = GetEffectiveATK(healer);
            long healAmount = SafeMath.BasisPoints(effectiveATK, skill.BasePower);
            return SafeMath.Clamp(healAmount, 0, long.MaxValue);
        }

        public static ApplyDamageResult ApplyDamage(BattleUnitState target, long rawDamage)
        {
            var result = new ApplyDamageResult();
            long remaining = rawDamage;

            if (target.Shield > 0)
            {
                if (target.Shield >= remaining)
                {
                    result.ShieldAbsorbed = remaining;
                    target.Shield = SafeMath.Subtract(target.Shield, remaining);
                    remaining = 0;
                }
                else
                {
                    result.ShieldAbsorbed = target.Shield;
                    remaining = SafeMath.Subtract(remaining, target.Shield);
                    target.Shield = 0;
                }
            }

            result.HPDamage = remaining;
            target.CurrentHP = SafeMath.Subtract(target.CurrentHP, remaining);

            if (target.CurrentHP <= 0)
            {
                target.CurrentHP = 0;
                target.IsAlive = false;
                result.Killed = true;
            }

            return result;
        }

        public static long ApplyHeal(BattleUnitState target, long healAmount)
        {
            long maxHeal = SafeMath.Subtract(target.Snapshot.Stats.HP, target.CurrentHP);
            long actualHeal = healAmount > maxHeal ? maxHeal : healAmount;
            if (actualHeal < 0) actualHeal = 0;
            target.CurrentHP = SafeMath.Add(target.CurrentHP, actualHeal);
            return actualHeal;
        }

        static long GetEffectiveATK(BattleUnitState unit)
        {
            long baseATK = unit.Snapshot.Stats.ATK;
            long flatBonus = 0;
            long percentBonus = 10000;

            foreach (var buff in unit.Buffs)
            {
                flatBonus = SafeMath.Add(flatBonus, buff.FlatATKBonus);
                percentBonus = SafeMath.Add(percentBonus, buff.PercentATKBonus);
            }
            foreach (var debuff in unit.Debuffs)
            {
                flatBonus = SafeMath.Add(flatBonus, debuff.FlatATKBonus);
                percentBonus = SafeMath.Add(percentBonus, debuff.PercentATKBonus);
            }

            long afterFlat = SafeMath.Add(baseATK, flatBonus);
            long afterPercent = SafeMath.BasisPoints(afterFlat, percentBonus);
            return SafeMath.Clamp(afterPercent, 1, long.MaxValue);
        }

        static long GetEffectiveDEF(BattleUnitState unit)
        {
            long baseDEF = unit.Snapshot.Stats.DEF;
            long flatBonus = 0;
            long percentBonus = 10000;

            foreach (var buff in unit.Buffs)
            {
                flatBonus = SafeMath.Add(flatBonus, buff.FlatDEFBonus);
                percentBonus = SafeMath.Add(percentBonus, buff.PercentDEFBonus);
            }
            foreach (var debuff in unit.Debuffs)
            {
                flatBonus = SafeMath.Add(flatBonus, debuff.FlatDEFBonus);
                percentBonus = SafeMath.Add(percentBonus, debuff.PercentDEFBonus);
            }

            long afterFlat = SafeMath.Add(baseDEF, flatBonus);
            long afterPercent = SafeMath.BasisPoints(afterFlat, percentBonus);
            return SafeMath.Clamp(afterPercent, 0, long.MaxValue);
        }

        static long ApplyDefenseReduction(long damage, long defense)
        {
            // damage * 10000 / (10000 + defense)
            long denominator = SafeMath.Add(10000, defense);
            if (denominator <= 0) denominator = 1;
            long numerator = SafeMath.Multiply(damage, 10000);
            return numerator / denominator;
        }

        static long GetLineMultiplier(FormationLine line)
        {
            switch (line)
            {
                case FormationLine.Front: return LineMultiplierFront;
                case FormationLine.Mid: return LineMultiplierMid;
                case FormationLine.Back: return LineMultiplierBack;
                default: return LineMultiplierMid;
            }
        }

        static long GetLineDamageTakenMultiplier(FormationLine line)
        {
            switch (line)
            {
                case FormationLine.Front: return LineMultiplierFront;
                case FormationLine.Mid: return LineMultiplierMid;
                case FormationLine.Back: return LineMultiplierBack;
                default: return LineMultiplierMid;
            }
        }

        static long GetNatureMultiplier(Nature attackNature, Nature defenderNature)
        {
            if (attackNature == defenderNature) return NatureNeutralMultiplier;

            // Fire > Wind > Earth > Water > Fire
            if (attackNature == Nature.Fire && defenderNature == Nature.Wind) return NatureStrongMultiplier;
            if (attackNature == Nature.Wind && defenderNature == Nature.Earth) return NatureStrongMultiplier;
            if (attackNature == Nature.Earth && defenderNature == Nature.Water) return NatureStrongMultiplier;
            if (attackNature == Nature.Water && defenderNature == Nature.Fire) return NatureStrongMultiplier;

            if (attackNature == Nature.Wind && defenderNature == Nature.Fire) return NatureWeakMultiplier;
            if (attackNature == Nature.Earth && defenderNature == Nature.Wind) return NatureWeakMultiplier;
            if (attackNature == Nature.Water && defenderNature == Nature.Earth) return NatureWeakMultiplier;
            if (attackNature == Nature.Fire && defenderNature == Nature.Water) return NatureWeakMultiplier;

            // Light <> Dark: mutual strong
            if (attackNature == Nature.Light && defenderNature == Nature.Dark) return NatureStrongMultiplier;
            if (attackNature == Nature.Dark && defenderNature == Nature.Light) return NatureStrongMultiplier;

            return NatureNeutralMultiplier;
        }
    }

    public struct DamageResult
    {
        public long RawDamage;
        public bool IsCritical;
        public long NatureMultiplier;
        public uint NextSeed;
    }

    public struct ApplyDamageResult
    {
        public long HPDamage;
        public long ShieldAbsorbed;
        public bool Killed;
    }

    public struct DeterministicRng
    {
        public uint State;

        public DeterministicRng(uint seed)
        {
            State = seed == 0 ? 1 : seed;
        }

        public int Next(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) return minInclusive;

            // xorshift32
            State ^= State << 13;
            State ^= State >> 17;
            State ^= State << 5;

            uint range = (uint)(maxExclusive - minInclusive);
            return (int)(State % range) + minInclusive;
        }
    }
}
