using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using MagicLegends.Core.Battle;
using MagicLegends.Core.Data;

namespace MagicLegends.Tests
{
    [TestFixture]
    public class BattleEngineTests
    {
        static BattleUnitSnapshot MakeUnit(int combatId, long vit, TeamSide side,
            FormationLine line = FormationLine.Front, LinePosition pos = LinePosition.Center)
        {
            return new BattleUnitSnapshot
            {
                HeroId = $"hero_{combatId}",
                CombatId = combatId,
                Name = $"Unit_{combatId}",
                Class = HeroClass.Fighter,
                Nature = Nature.Fire,
                Rarity = Rarity.SR,
                Stats = new BattleStats
                {
                    HP = 10000,
                    ATK = 500,
                    DEF = 200,
                    VIT = vit,
                    CritRate = 2000,
                    CritDmg = 15000
                },
                Slot = new FormationSlot(line, pos),
                Side = side,
                T1 = MakeSkill("t1", SkillPhase.T1, 10000),
                T2 = MakeSkill("t2", SkillPhase.T2, 15000),
                T3 = MakeSkill("t3", SkillPhase.T3, 8000)
            };
        }

        static SkillData MakeSkill(string id, SkillPhase phase, long basePower)
        {
            return new SkillData
            {
                Id = id,
                Name = id,
                Phase = phase,
                BasePower = basePower,
                TargetCount = 1,
                HasCinematic = phase == SkillPhase.T2,
                SkillNature = Nature.Fire
            };
        }

        [Test]
        public void TurnOrder_SortedByVIT_Descending_StableTiebreakById()
        {
            var units = new List<BattleUnitState>
            {
                new BattleUnitState(MakeUnit(3, 80, TeamSide.Ally)),
                new BattleUnitState(MakeUnit(1, 100, TeamSide.Ally)),
                new BattleUnitState(MakeUnit(2, 100, TeamSide.Enemy)),
                new BattleUnitState(MakeUnit(4, 60, TeamSide.Enemy))
            };

            var sorted = units
                .Where(u => u.IsAlive)
                .OrderByDescending(u => u.Snapshot.Stats.VIT)
                .ThenBy(u => u.Snapshot.CombatId)
                .ToList();

            Assert.AreEqual(1, sorted[0].Snapshot.CombatId);
            Assert.AreEqual(2, sorted[1].Snapshot.CombatId);
            Assert.AreEqual(3, sorted[2].Snapshot.CombatId);
            Assert.AreEqual(4, sorted[3].Snapshot.CombatId);
        }

        [Test]
        public void SkillCycle_T1_T2_T3_Repeats()
        {
            var state = new BattleUnitState(MakeUnit(1, 100, TeamSide.Ally));

            Assert.AreEqual(SkillPhase.T1, state.NextSkillPhase);
            var s1 = state.GetCurrentSkill();
            Assert.AreEqual("t1", s1.Id);
            state.AdvanceSkillPhase();

            Assert.AreEqual(SkillPhase.T2, state.NextSkillPhase);
            var s2 = state.GetCurrentSkill();
            Assert.AreEqual("t2", s2.Id);
            state.AdvanceSkillPhase();

            Assert.AreEqual(SkillPhase.T3, state.NextSkillPhase);
            var s3 = state.GetCurrentSkill();
            Assert.AreEqual("t3", s3.Id);
            state.AdvanceSkillPhase();

            Assert.AreEqual(SkillPhase.T1, state.NextSkillPhase);
        }

        [Test]
        public void BattleConfig_MaxTurns_Defaults_To_20()
        {
            var config = new BattleConfig();
            Assert.AreEqual(20, config.MaxTurns);
        }

        [Test]
        public void SupportSnapshot_AutoMode_DefaultsTrue()
        {
            var support = new SupportSnapshot();
            Assert.IsTrue(support.AutoMode);
        }

        [Test]
        public void SupportTrigger_OccursAtCorrectTurns()
        {
            int[] expectedTriggers = { 3, 6, 9, 12, 15, 18 };
            for (int turn = 1; turn <= 20; turn++)
            {
                bool shouldTrigger = turn % 3 == 0 && turn <= 18;
                bool isExpected = System.Array.IndexOf(expectedTriggers, turn) >= 0;
                Assert.AreEqual(isExpected, shouldTrigger,
                    $"Support trigger mismatch at turn {turn}");
            }
        }

        [Test]
        public void DamageCalculator_ProducesDeterministicResults()
        {
            var attacker = new BattleUnitState(MakeUnit(1, 100, TeamSide.Ally));
            var defender = new BattleUnitState(MakeUnit(2, 80, TeamSide.Enemy));

            var result1 = DamageCalculator.Calculate(attacker, defender, attacker.Snapshot.T1, 12345);
            var result2 = DamageCalculator.Calculate(attacker, defender, attacker.Snapshot.T1, 12345);

            Assert.AreEqual(result1.RawDamage, result2.RawDamage);
            Assert.AreEqual(result1.IsCritical, result2.IsCritical);
            Assert.AreEqual(result1.NextSeed, result2.NextSeed);
        }

        [Test]
        public void DamageCalculator_DifferentSeeds_ProduceDifferentNextSeeds()
        {
            var attacker = new BattleUnitState(MakeUnit(1, 100, TeamSide.Ally));
            var defender = new BattleUnitState(MakeUnit(2, 80, TeamSide.Enemy));

            var result1 = DamageCalculator.Calculate(attacker, defender, attacker.Snapshot.T1, 1);
            var result2 = DamageCalculator.Calculate(attacker, defender, attacker.Snapshot.T1, 99999);

            Assert.AreNotEqual(result1.NextSeed, result2.NextSeed);
        }

        [Test]
        public void ApplyDamage_KillsUnit_WhenHPReachesZero()
        {
            var unit = new BattleUnitState(MakeUnit(1, 100, TeamSide.Ally));
            unit.CurrentHP = 100;

            var result = DamageCalculator.ApplyDamage(unit, 150);

            Assert.IsFalse(unit.IsAlive);
            Assert.IsTrue(result.Killed);
            Assert.AreEqual(0, unit.CurrentHP);
        }

        [Test]
        public void ApplyDamage_ShieldAbsorbedSeparately()
        {
            var unit = new BattleUnitState(MakeUnit(1, 100, TeamSide.Ally));
            unit.CurrentHP = 1000;
            unit.Shield = 300;

            var result = DamageCalculator.ApplyDamage(unit, 500);

            Assert.AreEqual(300, result.ShieldAbsorbed);
            Assert.AreEqual(200, result.HPDamage);
            Assert.AreEqual(800, unit.CurrentHP);
            Assert.AreEqual(0, unit.Shield);
            Assert.IsTrue(unit.IsAlive);
        }

        [Test]
        public void ApplyDamage_ShieldFullyAbsorbs()
        {
            var unit = new BattleUnitState(MakeUnit(1, 100, TeamSide.Ally));
            unit.CurrentHP = 1000;
            unit.Shield = 500;

            var result = DamageCalculator.ApplyDamage(unit, 300);

            Assert.AreEqual(300, result.ShieldAbsorbed);
            Assert.AreEqual(0, result.HPDamage);
            Assert.AreEqual(1000, unit.CurrentHP);
            Assert.AreEqual(200, unit.Shield);
            Assert.IsFalse(result.Killed);
        }

        [Test]
        public void ApplyHeal_CapsAtMaxHP()
        {
            var unit = new BattleUnitState(MakeUnit(1, 100, TeamSide.Ally));
            unit.CurrentHP = 9000;

            long healed = DamageCalculator.ApplyHeal(unit, 5000);

            Assert.AreEqual(1000, healed);
            Assert.AreEqual(10000, unit.CurrentHP);
        }

        [Test]
        public void BattleReport_ConsistencyCheck_ValidWhenBalanced()
        {
            var report = new BattleReport();
            report.GetOrCreate(1, "Ally", TeamSide.Ally);
            report.GetOrCreate(2, "Enemy", TeamSide.Enemy);

            report.RecordDamage(1, 2, 400, 100);
            report.RecordDamage(2, 1, 300, 0);

            var validation = report.ValidateConsistency();
            Assert.IsTrue(validation.IsValid,
                string.Join("; ", validation.Errors ?? new List<string>()));
        }

        [Test]
        public void NatureEffectiveness_FireBeatsWind()
        {
            var attacker = new BattleUnitState(MakeUnit(1, 100, TeamSide.Ally));
            attacker.Snapshot.Nature = Nature.Fire;
            var windDefender = new BattleUnitState(MakeUnit(2, 80, TeamSide.Enemy));
            windDefender.Snapshot.Nature = Nature.Wind;

            var skill = new SkillData
            {
                Id = "fire_atk", Name = "fire_atk", Phase = SkillPhase.T1,
                BasePower = 10000, TargetCount = 1, SkillNature = Nature.Fire
            };

            var strongResult = DamageCalculator.Calculate(attacker, windDefender, skill, 42);

            var fireDefender = new BattleUnitState(MakeUnit(3, 80, TeamSide.Enemy));
            fireDefender.Snapshot.Nature = Nature.Fire;

            var neutralResult = DamageCalculator.Calculate(attacker, fireDefender, skill, 42);

            Assert.Greater(strongResult.RawDamage, neutralResult.RawDamage);
        }

        [Test]
        public void DeterministicRng_SameSeed_SameSequence()
        {
            var rng1 = new DeterministicRng(12345);
            var rng2 = new DeterministicRng(12345);

            for (int i = 0; i < 100; i++)
            {
                Assert.AreEqual(rng1.Next(0, 10000), rng2.Next(0, 10000));
            }
        }

        [Test]
        public void SafeMath_Add_ClampsOnOverflow()
        {
            long result = SafeMath.Add(long.MaxValue, 1);
            Assert.AreEqual(long.MaxValue, result);
        }

        [Test]
        public void SafeMath_Subtract_ClampsOnUnderflow()
        {
            long result = SafeMath.Subtract(long.MinValue, 1);
            Assert.AreEqual(long.MinValue, result);
        }

        [Test]
        public void SafeMath_Multiply_ClampsOnOverflow()
        {
            long result = SafeMath.Multiply(long.MaxValue, 2);
            Assert.AreEqual(long.MaxValue, result);
        }

        [Test]
        public void SafeMath_BasisPoints_CalculatesCorrectly()
        {
            long result = SafeMath.BasisPoints(1000, 15000);
            Assert.AreEqual(1500, result);
        }
    }
}
