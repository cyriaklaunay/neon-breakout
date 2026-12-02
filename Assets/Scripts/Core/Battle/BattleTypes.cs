using System;
using System.Collections.Generic;

namespace MagicLegends.Core.Battle
{
    public enum HeroClass
    {
        Tank,
        Support,
        Mage,
        Assassin,
        Fighter
    }

    public enum Nature
    {
        Fire,
        Water,
        Wind,
        Earth,
        Light,
        Dark
    }

    public enum Rarity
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

    public enum FormationLine
    {
        Front,
        Mid,
        Back
    }

    public enum LinePosition
    {
        Left,
        Center,
        Right
    }

    public enum SkillPhase
    {
        T1,
        T2,
        T3
    }

    public enum BattleEventType
    {
        SkillUse,
        Damage,
        CriticalDamage,
        Heal,
        ShieldApply,
        ShieldAbsorb,
        BuffApply,
        BuffExpire,
        DebuffApply,
        DebuffExpire,
        Death,
        SupportTrigger,
        TurnStart,
        TurnEnd,
        BattleStart,
        BattleEnd
    }

    public enum BattleResult
    {
        InProgress,
        Victory,
        Defeat,
        Draw
    }

    public enum BattleMode
    {
        PvE,
        PvP
    }

    public enum TeamSide
    {
        Ally,
        Enemy
    }

    [Serializable]
    public struct StatBlock
    {
        public long HP;
        public long ATK;
        public long DEF;
        public long VIT;
        public long CritRate;   // basis points (0-10000 = 0%-100%)
        public long CritDmg;    // basis points (10000 = 100% = x2 damage)

        public static StatBlock operator +(StatBlock a, StatBlock b)
        {
            return new StatBlock
            {
                HP = SafeMath.Add(a.HP, b.HP),
                ATK = SafeMath.Add(a.ATK, b.ATK),
                DEF = SafeMath.Add(a.DEF, b.DEF),
                VIT = SafeMath.Add(a.VIT, b.VIT),
                CritRate = SafeMath.Add(a.CritRate, b.CritRate),
                CritDmg = SafeMath.Add(a.CritDmg, b.CritDmg),
            };
        }
    }

    [Serializable]
    public struct SkillData
    {
        public string Id;
        public string Name;
        public SkillPhase Phase;
        public long BasePower;          // percentage of ATK in basis points (10000 = 100%)
        public int TargetCount;         // number of targets (0 = all enemies for AoE)
        public bool TargetsAllies;
        public bool IsHeal;
        public long ShieldValue;        // flat shield HP; 0 = no shield
        public bool HasCinematic;       // T2 cinematic flag
        public Nature SkillNature;
    }

    [Serializable]
    public struct FormationSlot
    {
        public FormationLine Line;
        public LinePosition Position;

        public FormationSlot(FormationLine line, LinePosition position)
        {
            Line = line;
            Position = position;
        }
    }

    [Serializable]
    public class BattleUnitSnapshot
    {
        public string HeroId;
        public int CombatId;
        public string Name;
        public HeroClass Class;
        public Nature Nature;
        public Rarity Rarity;
        public StatBlock Stats;
        public FormationSlot Slot;
        public TeamSide Side;
        public SkillData T1;
        public SkillData T2;
        public SkillData T3;
    }

    public class BattleUnitState
    {
        public BattleUnitSnapshot Snapshot;
        public long CurrentHP;
        public long Shield;
        public bool IsAlive;
        public SkillPhase NextSkillPhase;
        public List<ActiveBuff> Buffs;
        public List<ActiveBuff> Debuffs;

        public BattleUnitState(BattleUnitSnapshot snapshot)
        {
            Snapshot = snapshot;
            CurrentHP = snapshot.Stats.HP;
            Shield = 0;
            IsAlive = true;
            NextSkillPhase = SkillPhase.T1;
            Buffs = new List<ActiveBuff>();
            Debuffs = new List<ActiveBuff>();
        }

        public SkillData GetCurrentSkill()
        {
            switch (NextSkillPhase)
            {
                case SkillPhase.T1: return Snapshot.T1;
                case SkillPhase.T2: return Snapshot.T2;
                case SkillPhase.T3: return Snapshot.T3;
                default: return Snapshot.T1;
            }
        }

        public void AdvanceSkillPhase()
        {
            switch (NextSkillPhase)
            {
                case SkillPhase.T1: NextSkillPhase = SkillPhase.T2; break;
                case SkillPhase.T2: NextSkillPhase = SkillPhase.T3; break;
                case SkillPhase.T3: NextSkillPhase = SkillPhase.T1; break;
            }
        }
    }

    [Serializable]
    public struct ActiveBuff
    {
        public string Id;
        public string Name;
        public int RemainingTurns;
        public long FlatATKBonus;
        public long FlatDEFBonus;
        public long PercentATKBonus;    // basis points
        public long PercentDEFBonus;    // basis points
    }

    [Serializable]
    public struct BattleEvent
    {
        public int Turn;
        public int ActionIndex;
        public BattleEventType Type;
        public int SourceCombatId;
        public int TargetCombatId;
        public string SkillId;
        public SkillPhase Phase;
        public long Value;
        public bool IsCritical;
        public Nature ElementUsed;
        public string Description;

        public static BattleEvent Create(BattleEventType type, int turn, int actionIndex,
            int sourceCombatId = -1, int targetCombatId = -1, long value = 0)
        {
            return new BattleEvent
            {
                Turn = turn,
                ActionIndex = actionIndex,
                Type = type,
                SourceCombatId = sourceCombatId,
                TargetCombatId = targetCombatId,
                Value = value,
                SkillId = null,
                Phase = SkillPhase.T1,
                IsCritical = false,
                ElementUsed = Nature.Fire,
                Description = null,
            };
        }
    }

    [Serializable]
    public class SupportSnapshot
    {
        public string SupportId;
        public string Name;
        public Nature Nature;
        public long BasePower;      // basis points of average team ATK
        public int TargetCount;     // 0 = all enemies
        public bool IsHeal;
        public bool AutoMode;

        public SupportSnapshot()
        {
            AutoMode = true;
        }
    }

    [Serializable]
    public class BattleConfig
    {
        public int MaxTurns = 20;
        public BattleMode Mode = BattleMode.PvE;
        public List<BattleUnitSnapshot> AllyUnits;
        public List<BattleUnitSnapshot> EnemyUnits;
        public SupportSnapshot AllySupport;
        public SupportSnapshot EnemySupport;
        public uint RandomSeed;

        public BattleConfig()
        {
            AllyUnits = new List<BattleUnitSnapshot>();
            EnemyUnits = new List<BattleUnitSnapshot>();
        }
    }

    public static class SafeMath
    {
        public static long Add(long a, long b)
        {
            if (b > 0 && a > long.MaxValue - b) return long.MaxValue;
            if (b < 0 && a < long.MinValue - b) return long.MinValue;
            return a + b;
        }

        public static long Subtract(long a, long b)
        {
            if (b < 0 && a > long.MaxValue + b) return long.MaxValue;
            if (b > 0 && a < long.MinValue + b) return long.MinValue;
            return a - b;
        }

        public static long Multiply(long a, long b)
        {
            if (a == 0 || b == 0) return 0;
            if (a > 0)
            {
                if (b > 0 && a > long.MaxValue / b) return long.MaxValue;
                if (b < 0 && b < long.MinValue / a) return long.MinValue;
            }
            else
            {
                if (b > 0 && a < long.MinValue / b) return long.MinValue;
                if (b < 0 && a < 0 && (-a) > long.MaxValue / (-b)) return long.MaxValue;
            }
            return a * b;
        }

        public static long Clamp(long value, long min, long max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        public static long BasisPoints(long value, long basisPoints)
        {
            long result = Multiply(value, basisPoints);
            return result / 10000L;
        }
    }
}
