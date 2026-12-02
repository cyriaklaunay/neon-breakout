using System.Collections.Generic;
using NUnit.Framework;
using MagicLegends.Core.Battle;
using MagicLegends.Core.Data;

namespace MagicLegends.Tests
{
    [TestFixture]
    public class FormationValidatorTests
    {
        static BattleUnitSnapshot MakeUnit(int combatId, FormationLine line, LinePosition pos)
        {
            return new BattleUnitSnapshot
            {
                HeroId = $"hero_{combatId}",
                CombatId = combatId,
                Name = $"Unit_{combatId}",
                Class = HeroClass.Fighter,
                Nature = Nature.Fire,
                Rarity = Rarity.SR,
                Stats = new BattleStats { HP = 1000, ATK = 100, DEF = 100, VIT = 50 },
                Slot = new FormationSlot(line, pos),
                Side = TeamSide.Ally,
                T1 = MakeSkill("t1", SkillPhase.T1),
                T2 = MakeSkill("t2", SkillPhase.T2),
                T3 = MakeSkill("t3", SkillPhase.T3)
            };
        }

        static SkillData MakeSkill(string id, SkillPhase phase)
        {
            return new SkillData
            {
                Id = id,
                Name = id,
                Phase = phase,
                BasePower = 10000,
                TargetCount = 1,
                SkillNature = Nature.Fire
            };
        }

        [Test]
        public void SingleUnit_CenterFront_IsValid()
        {
            var units = new List<BattleUnitSnapshot>
            {
                MakeUnit(1, FormationLine.Front, LinePosition.Center)
            };
            var result = FormationValidator.Validate(units);
            Assert.IsTrue(result.IsValid, string.Join("; ", result.Errors ?? new List<string>()));
        }

        [Test]
        public void FiveUnits_Layout_3_2_0_IsValid()
        {
            var units = new List<BattleUnitSnapshot>
            {
                MakeUnit(1, FormationLine.Front, LinePosition.Left),
                MakeUnit(2, FormationLine.Front, LinePosition.Center),
                MakeUnit(3, FormationLine.Front, LinePosition.Right),
                MakeUnit(4, FormationLine.Mid, LinePosition.Left),
                MakeUnit(5, FormationLine.Mid, LinePosition.Right)
            };
            var result = FormationValidator.Validate(units);
            Assert.IsTrue(result.IsValid, string.Join("; ", result.Errors ?? new List<string>()));
        }

        [Test]
        public void FourUnits_Layout_2_2_0_IsValid()
        {
            var units = new List<BattleUnitSnapshot>
            {
                MakeUnit(1, FormationLine.Front, LinePosition.Left),
                MakeUnit(2, FormationLine.Front, LinePosition.Right),
                MakeUnit(3, FormationLine.Mid, LinePosition.Left),
                MakeUnit(4, FormationLine.Mid, LinePosition.Right)
            };
            var result = FormationValidator.Validate(units);
            Assert.IsTrue(result.IsValid, string.Join("; ", result.Errors ?? new List<string>()));
        }

        [Test]
        public void FiveUnits_Layout_3_1_1_IsValid()
        {
            var units = new List<BattleUnitSnapshot>
            {
                MakeUnit(1, FormationLine.Front, LinePosition.Left),
                MakeUnit(2, FormationLine.Front, LinePosition.Center),
                MakeUnit(3, FormationLine.Front, LinePosition.Right),
                MakeUnit(4, FormationLine.Mid, LinePosition.Center),
                MakeUnit(5, FormationLine.Back, LinePosition.Center)
            };
            var result = FormationValidator.Validate(units);
            Assert.IsTrue(result.IsValid, string.Join("; ", result.Errors ?? new List<string>()));
        }

        [Test]
        public void FiveUnits_Layout_2_2_1_IsValid()
        {
            var units = new List<BattleUnitSnapshot>
            {
                MakeUnit(1, FormationLine.Front, LinePosition.Left),
                MakeUnit(2, FormationLine.Front, LinePosition.Right),
                MakeUnit(3, FormationLine.Mid, LinePosition.Left),
                MakeUnit(4, FormationLine.Mid, LinePosition.Right),
                MakeUnit(5, FormationLine.Back, LinePosition.Center)
            };
            var result = FormationValidator.Validate(units);
            Assert.IsTrue(result.IsValid, string.Join("; ", result.Errors ?? new List<string>()));
        }

        [Test]
        public void EmptyFormation_IsInvalid()
        {
            var result = FormationValidator.Validate(new List<BattleUnitSnapshot>());
            Assert.IsFalse(result.IsValid);
        }

        [Test]
        public void NullFormation_IsInvalid()
        {
            var result = FormationValidator.Validate(null);
            Assert.IsFalse(result.IsValid);
        }

        [Test]
        public void SixUnits_IsInvalid()
        {
            var units = new List<BattleUnitSnapshot>
            {
                MakeUnit(1, FormationLine.Front, LinePosition.Left),
                MakeUnit(2, FormationLine.Front, LinePosition.Center),
                MakeUnit(3, FormationLine.Front, LinePosition.Right),
                MakeUnit(4, FormationLine.Mid, LinePosition.Left),
                MakeUnit(5, FormationLine.Mid, LinePosition.Right),
                MakeUnit(6, FormationLine.Back, LinePosition.Center)
            };
            var result = FormationValidator.Validate(units);
            Assert.IsFalse(result.IsValid);
        }

        [Test]
        public void DuplicateCombatIds_IsInvalid()
        {
            var units = new List<BattleUnitSnapshot>
            {
                MakeUnit(1, FormationLine.Front, LinePosition.Left),
                MakeUnit(1, FormationLine.Front, LinePosition.Right)
            };
            var result = FormationValidator.Validate(units);
            Assert.IsFalse(result.IsValid);
        }

        [Test]
        public void FourUnitsOnSameLine_IsInvalid()
        {
            var units = new List<BattleUnitSnapshot>
            {
                MakeUnit(1, FormationLine.Front, LinePosition.Left),
                MakeUnit(2, FormationLine.Front, LinePosition.Center),
                MakeUnit(3, FormationLine.Front, LinePosition.Right),
                MakeUnit(4, FormationLine.Front, LinePosition.Left)
            };
            var result = FormationValidator.Validate(units);
            Assert.IsFalse(result.IsValid);
        }

        [Test]
        public void SingleUnit_NotCenter_IsInvalid()
        {
            var units = new List<BattleUnitSnapshot>
            {
                MakeUnit(1, FormationLine.Front, LinePosition.Left)
            };
            var result = FormationValidator.Validate(units);
            Assert.IsFalse(result.IsValid);
        }

        [Test]
        public void TwoUnitsOnLine_NotSymmetric_IsInvalid()
        {
            var units = new List<BattleUnitSnapshot>
            {
                MakeUnit(1, FormationLine.Front, LinePosition.Left),
                MakeUnit(2, FormationLine.Front, LinePosition.Center)
            };
            var result = FormationValidator.Validate(units);
            Assert.IsFalse(result.IsValid);
        }

        [Test]
        public void AutoAssign_ReturnsCorrectSlotCount()
        {
            for (int count = 1; count <= 5; count++)
            {
                var slots = FormationValidator.AutoAssign(count);
                Assert.AreEqual(count, slots.Count, $"AutoAssign({count}) returned {slots.Count} slots");
            }
        }

        [Test]
        public void AutoAssigned_Formation_IsValid()
        {
            for (int count = 1; count <= 5; count++)
            {
                var slots = FormationValidator.AutoAssign(count);
                var units = new List<BattleUnitSnapshot>();
                for (int i = 0; i < count; i++)
                {
                    var unit = MakeUnit(i + 1, slots[i].Line, slots[i].Position);
                    units.Add(unit);
                }
                var result = FormationValidator.Validate(units);
                Assert.IsTrue(result.IsValid,
                    $"AutoAssign({count}) produced invalid formation: {string.Join("; ", result.Errors ?? new List<string>())}");
            }
        }
    }
}
