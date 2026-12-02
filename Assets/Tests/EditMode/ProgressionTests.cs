using System.Collections.Generic;
using NUnit.Framework;
using MagicLegends.Progression;
using MagicLegends.Core.Save;

namespace MagicLegends.Tests
{
    [TestFixture]
    public class ProgressionTests
    {
        [TestCase(0, 0, ExpectedResult = 0)]
        [TestCase(1, 0, ExpectedResult = 20)]
        [TestCase(2, 0, ExpectedResult = 40)]
        [TestCase(3, 0, ExpectedResult = 60)]
        [TestCase(4, 0, ExpectedResult = 80)]
        [TestCase(5, 0, ExpectedResult = 100)]
        [TestCase(5, 1, ExpectedResult = 125)]
        [TestCase(5, 2, ExpectedResult = 150)]
        [TestCase(5, 3, ExpectedResult = 175)]
        [TestCase(5, 4, ExpectedResult = 200)]
        [TestCase(5, 5, ExpectedResult = 250)]
        public int LevelCap_ByStarCount(int yellowStars, int redStars)
        {
            return HeroProgression.GetLevelCap(yellowStars, redStars);
        }

        [Test]
        public void LevelCap_ClampedAboveFive()
        {
            int cap = HeroProgression.GetLevelCap(10, 10);
            Assert.AreEqual(250, cap);
        }

        [Test]
        public void Awakening_RequiresCorrectNaturalLevel()
        {
            var hero = new HeroSaveData { level = 49, yellowStars = 5, awakening = 0 };
            Assert.IsFalse(HeroProgression.CanAwaken(hero, 1));

            hero.level = 50;
            Assert.IsTrue(HeroProgression.CanAwaken(hero, 1));
        }

        [TestCase(1, 50)]
        [TestCase(2, 100)]
        [TestCase(3, 150)]
        [TestCase(4, 200)]
        [TestCase(5, 250)]
        public void Awakening_EachLevel_RequiresSpecificNaturalLevel(int targetAwakening, int requiredLevel)
        {
            var hero = new HeroSaveData
            {
                level = requiredLevel,
                yellowStars = 5,
                redStars = 5,
                awakening = targetAwakening - 1
            };
            Assert.IsTrue(HeroProgression.CanAwaken(hero, targetAwakening));

            hero.level = requiredLevel - 1;
            Assert.IsFalse(HeroProgression.CanAwaken(hero, targetAwakening));
        }

        [Test]
        public void Awakening_CannotSkipLevels()
        {
            var hero = new HeroSaveData { level = 250, yellowStars = 5, redStars = 5, awakening = 0 };
            Assert.IsFalse(HeroProgression.CanAwaken(hero, 3));
        }

        [Test]
        public void Awakening_CannotExceedFive()
        {
            var hero = new HeroSaveData { level = 250, yellowStars = 5, redStars = 5, awakening = 5 };
            Assert.IsFalse(HeroProgression.CanAwaken(hero, 6));
        }

        [Test]
        public void Transcendence_RequiresLevel250_10Stars_Awakening5()
        {
            var hero = new HeroSaveData
            {
                level = 250,
                yellowStars = 5,
                redStars = 5,
                awakening = 5,
                transcendence = 0
            };
            Assert.IsTrue(HeroProgression.CanTranscend(hero));
        }

        [Test]
        public void Transcendence_FailsWithout250()
        {
            var hero = new HeroSaveData
            {
                level = 249,
                yellowStars = 5,
                redStars = 5,
                awakening = 5
            };
            Assert.IsFalse(HeroProgression.CanTranscend(hero));
        }

        [Test]
        public void Transcendence_FailsWithoutTenStars()
        {
            var hero = new HeroSaveData
            {
                level = 250,
                yellowStars = 5,
                redStars = 4,
                awakening = 5
            };
            Assert.IsFalse(HeroProgression.CanTranscend(hero));
        }

        [Test]
        public void Transcendence_FailsWithoutAwakening5()
        {
            var hero = new HeroSaveData
            {
                level = 250,
                yellowStars = 5,
                redStars = 5,
                awakening = 4
            };
            Assert.IsFalse(HeroProgression.CanTranscend(hero));
        }

        [Test]
        public void Transcendence_CapsAtTen()
        {
            var hero = new HeroSaveData
            {
                level = 250,
                yellowStars = 5,
                redStars = 5,
                awakening = 5,
                transcendence = 10
            };
            Assert.IsFalse(HeroProgression.CanTranscend(hero));
        }

        [Test]
        public void TranscendencePassive_UnlocksAtPlus5()
        {
            Assert.IsFalse(HeroProgression.HasTranscendencePassive(4));
            Assert.IsTrue(HeroProgression.HasTranscendencePassive(5));
        }

        [Test]
        public void TranscendenceAura_UnlocksAtPlus10()
        {
            Assert.IsFalse(HeroProgression.HasTranscendenceAura(9));
            Assert.IsTrue(HeroProgression.HasTranscendenceAura(10));
        }

        [Test]
        public void GrimoireBonus_ZeroAtLevel1()
        {
            float bonus = HeroProgression.GrimoireBonusPercent(1);
            Assert.AreEqual(0f, bonus, 0.001f);
        }

        [Test]
        public void GrimoireBonus_PointOnePerLevelAfterFirst()
        {
            float bonus2 = HeroProgression.GrimoireBonusPercent(2);
            Assert.AreEqual(0.1f, bonus2, 0.001f);

            float bonus11 = HeroProgression.GrimoireBonusPercent(11);
            Assert.AreEqual(1.0f, bonus11, 0.001f);
        }

        [Test]
        public void GrimoireBonus_CapsAt9Point9()
        {
            float bonus100 = HeroProgression.GrimoireBonusPercent(100);
            Assert.AreEqual(9.9f, bonus100, 0.001f);

            float bonus200 = HeroProgression.GrimoireBonusPercent(200);
            Assert.AreEqual(9.9f, bonus200, 0.001f);
        }

        [Test]
        public void Resonance_MinOfTop5_CappedByStars()
        {
            var levels = new List<int> { 200, 180, 160, 140, 120, 100 };
            int result = HeroProgression.CalculateResonantLevel(levels, 50, 7);
            int starCap = HeroProgression.GetLevelCap(5, 2);
            Assert.LessOrEqual(result, starCap);
            Assert.GreaterOrEqual(result, 50);
        }

        [Test]
        public void Resonance_NeverBelowNaturalLevel()
        {
            var levels = new List<int> { 10, 10, 10, 10, 10 };
            int result = HeroProgression.CalculateResonantLevel(levels, 50, 10);
            Assert.AreEqual(50, result);
        }

        [Test]
        public void Resonance_EmptyList_ReturnsNaturalLevel()
        {
            int result = HeroProgression.CalculateResonantLevel(new List<int>(), 42, 5);
            Assert.AreEqual(42, result);
        }

        [Test]
        public void EquipmentVisualTier_CorrectMilestones()
        {
            Assert.AreEqual(0, HeroProgression.EquipmentVisualTier(0));
            Assert.AreEqual(0, HeroProgression.EquipmentVisualTier(24));
            Assert.AreEqual(1, HeroProgression.EquipmentVisualTier(25));
            Assert.AreEqual(1, HeroProgression.EquipmentVisualTier(49));
            Assert.AreEqual(2, HeroProgression.EquipmentVisualTier(50));
            Assert.AreEqual(2, HeroProgression.EquipmentVisualTier(74));
            Assert.AreEqual(3, HeroProgression.EquipmentVisualTier(75));
            Assert.AreEqual(3, HeroProgression.EquipmentVisualTier(99));
            Assert.AreEqual(4, HeroProgression.EquipmentVisualTier(100));
        }

        [Test]
        public void DiscoveryGems_MatchRarityTable()
        {
            Assert.AreEqual(10, HeroProgression.DiscoveryGems[HeroRarity.N]);
            Assert.AreEqual(20, HeroProgression.DiscoveryGems[HeroRarity.UC]);
            Assert.AreEqual(30, HeroProgression.DiscoveryGems[HeroRarity.R]);
            Assert.AreEqual(40, HeroProgression.DiscoveryGems[HeroRarity.SR]);
            Assert.AreEqual(50, HeroProgression.DiscoveryGems[HeroRarity.SSR]);
            Assert.AreEqual(75, HeroProgression.DiscoveryGems[HeroRarity.SSRPlus]);
            Assert.AreEqual(100, HeroProgression.DiscoveryGems[HeroRarity.UR]);
            Assert.AreEqual(150, HeroProgression.DiscoveryGems[HeroRarity.LR]);
        }

        [Test]
        public void InitialStars_MatchRarityTable()
        {
            Assert.AreEqual(1, HeroProgression.InitialYellowStars[HeroRarity.N]);
            Assert.AreEqual(2, HeroProgression.InitialYellowStars[HeroRarity.UC]);
            Assert.AreEqual(3, HeroProgression.InitialYellowStars[HeroRarity.R]);
            Assert.AreEqual(4, HeroProgression.InitialYellowStars[HeroRarity.SR]);
            Assert.AreEqual(5, HeroProgression.InitialYellowStars[HeroRarity.SSR]);
            Assert.AreEqual(5, HeroProgression.InitialYellowStars[HeroRarity.SSRPlus]);
            Assert.AreEqual(5, HeroProgression.InitialYellowStars[HeroRarity.UR]);
            Assert.AreEqual(5, HeroProgression.InitialYellowStars[HeroRarity.LR]);
        }

        [Test]
        public void GoldCost_IncreasesWithLevel()
        {
            long cost1to2 = HeroProgression.GoldCostForLevel(1, 2);
            long cost100to101 = HeroProgression.GoldCostForLevel(100, 101);
            Assert.Greater(cost100to101, cost1to2);
        }

        [Test]
        public void CanLevelUp_RespectsLevelCap()
        {
            var hero = new HeroSaveData { level = 19, yellowStars = 1, redStars = 0 };
            Assert.IsTrue(HeroProgression.CanLevelUp(hero, 20));
            Assert.IsFalse(HeroProgression.CanLevelUp(hero, 21));
        }
    }
}
