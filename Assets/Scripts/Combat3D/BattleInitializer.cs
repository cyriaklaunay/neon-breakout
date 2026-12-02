using System;
using System.Collections.Generic;
using UnityEngine;
using MagicLegends.Core.Battle;
using MagicLegends.Core.Data;
using MagicLegends.Core.Save;
using BattleFormationSlot = MagicLegends.Core.Battle.FormationSlot;

namespace MagicLegends.Combat3D
{
    public class BattleInitializer : MonoBehaviour
    {
        [SerializeField] BattleFlowController flowController;

        public event Action<BattleResult, BattleReport> OnBattleCompleted;

        BattleConfig pendingConfig;
        string pendingStageId;

        void OnEnable()
        {
            if (flowController != null)
                flowController.OnBattleFinished += HandleBattleFinished;
        }

        void OnDisable()
        {
            if (flowController != null)
                flowController.OnBattleFinished -= HandleBattleFinished;
        }

        public void Initialize(BattleConfig config, string stageId)
        {
            pendingConfig = config;
            pendingStageId = stageId;

            if (flowController != null)
                flowController.StartBattle(config);
        }

        public static BattleConfig BuildConfigFromFormation(FormationSaveData formation,
            SaveData save, string supportId, StageData stage)
        {
            var catalog = GameCatalog.Instance;

            var config = new BattleConfig
            {
                Mode = BattleMode.PvE,
                MaxTurns = 20,
                RandomSeed = (uint)DateTime.UtcNow.Ticks
            };

            config.AllyUnits = BuildAllySnapshots(formation, save, catalog);
            config.EnemyUnits = BuildEnemySnapshots(stage);

            if (!string.IsNullOrEmpty(supportId))
            {
                var supportData = catalog.GetSupport(supportId);
                if (supportData != null)
                {
                    config.AllySupport = new SupportSnapshot
                    {
                        SupportId = supportData.id,
                        Name = supportData.nameKey,
                        Nature = supportData.nature,
                        BasePower = 12000L,
                        TargetCount = 0,
                        IsHeal = false,
                        AutoMode = save.settings.autoSupport
                    };
                }
            }

            return config;
        }

        static List<BattleUnitSnapshot> BuildAllySnapshots(FormationSaveData formation,
            SaveData save, GameCatalog catalog)
        {
            var allies = new List<BattleUnitSnapshot>();
            var heroDict = save.BuildHeroDict();
            int combatId = 1;

            if (formation.slots == null) return allies;

            foreach (var slot in formation.slots)
            {
                if (slot == null || string.IsNullOrEmpty(slot.heroId)) continue;

                var heroData = catalog.GetHero(slot.heroId);
                if (heroData == null) continue;

                HeroSaveData heroSave;
                if (!heroDict.TryGetValue(slot.heroId, out heroSave))
                    heroSave = new HeroSaveData();

                long levelMult = 1000 + (heroSave.level - 1) * 100;

                var snapshot = new BattleUnitSnapshot
                {
                    HeroId = heroData.id,
                    CombatId = combatId++,
                    Name = heroData.nameKey,
                    Class = heroData.heroClass,
                    Nature = heroData.nature,
                    Rarity = heroData.rarity,
                    Stats = new BattleStats
                    {
                        HP = SafeMath.BasisPoints(heroData.baseHP, levelMult),
                        ATK = SafeMath.BasisPoints(heroData.baseATK, levelMult),
                        DEF = SafeMath.BasisPoints(heroData.baseDEF, levelMult),
                        VIT = heroData.baseVIT,
                        CritRate = heroData.baseCritRate,
                        CritDmg = heroData.baseCritDmg
                    },
                    Slot = new BattleFormationSlot(
                        (FormationLine)slot.line,
                        (LinePosition)slot.position
                    ),
                    Side = TeamSide.Ally,
                    T1 = MakeHeroSkill(heroData, 0, SkillPhase.T1),
                    T2 = MakeHeroSkill(heroData, 1, SkillPhase.T2),
                    T3 = MakeHeroSkill(heroData, 2, SkillPhase.T3)
                };

                allies.Add(snapshot);
            }

            return allies;
        }

        static List<BattleUnitSnapshot> BuildEnemySnapshots(StageData stage)
        {
            var enemies = new List<BattleUnitSnapshot>();
            if (stage.enemyIds == null) return enemies;

            var enemyTemplates = LoadEnemyCatalog();

            for (int i = 0; i < stage.enemyIds.Length; i++)
            {
                string enemyId = stage.enemyIds[i];
                int level = (stage.enemyLevels != null && i < stage.enemyLevels.Length)
                    ? stage.enemyLevels[i] : 1;

                EnemyData template;
                if (!enemyTemplates.TryGetValue(enemyId, out template))
                {
                    Debug.LogWarning($"[BattleInitializer] Ennemi introuvable : {enemyId}");
                    continue;
                }

                long scaleFactor = 1000 + (level - 1) * 150;

                var snapshot = new BattleUnitSnapshot
                {
                    HeroId = template.id,
                    CombatId = 100 + i,
                    Name = template.nameKey,
                    Class = template.enemyClass,
                    Nature = template.nature,
                    Rarity = Rarity.N,
                    Stats = new BattleStats
                    {
                        HP = SafeMath.BasisPoints(template.baseHP, scaleFactor),
                        ATK = SafeMath.BasisPoints(template.baseATK, scaleFactor),
                        DEF = SafeMath.BasisPoints(template.baseDEF, scaleFactor),
                        VIT = template.baseVIT,
                        CritRate = template.baseCritRate,
                        CritDmg = template.baseCritDmg
                    },
                    Slot = AssignEnemySlot(i, stage.enemyIds.Length),
                    Side = TeamSide.Enemy,
                    T1 = MakeEnemySkill(template.skillT1Id, SkillPhase.T1, template.nature),
                    T2 = MakeEnemySkill(template.skillT2Id, SkillPhase.T2, template.nature),
                    T3 = MakeEnemySkill(template.skillT3Id, SkillPhase.T3, template.nature)
                };

                enemies.Add(snapshot);
            }

            return enemies;
        }

        void HandleBattleFinished(BattleReport report)
        {
            OnBattleCompleted?.Invoke(report.Result, report);
        }

        static SkillData MakeHeroSkill(HeroData hero, int skillIndex, SkillPhase phase)
        {
            string skillId = (hero.skillIds != null && skillIndex < hero.skillIds.Length)
                ? hero.skillIds[skillIndex] : $"skill_generic_{phase}";

            long basePower = phase switch
            {
                SkillPhase.T1 => 10000L,
                SkillPhase.T2 => 18000L,
                SkillPhase.T3 => 14000L,
                _ => 10000L
            };

            bool isSupport = hero.heroClass == HeroClass.Support;
            bool isHeal = isSupport && phase == SkillPhase.T2;

            return new SkillData
            {
                Id = skillId,
                Name = skillId,
                Phase = phase,
                BasePower = basePower,
                TargetCount = phase == SkillPhase.T2 ? 0 : 1,
                TargetsAllies = isHeal,
                IsHeal = isHeal,
                ShieldValue = 0,
                HasCinematic = phase == SkillPhase.T2,
                SkillNature = hero.nature
            };
        }

        static SkillData MakeEnemySkill(string skillId, SkillPhase phase, Nature nature)
        {
            bool isHeal = skillId != null && skillId.Contains("heal");
            long basePower = phase == SkillPhase.T2 ? 15000L : 10000L;

            return new SkillData
            {
                Id = skillId ?? "skill_enemy_generic",
                Name = skillId ?? "Attaque",
                Phase = phase,
                BasePower = basePower,
                TargetCount = phase == SkillPhase.T2 ? 0 : 1,
                TargetsAllies = isHeal,
                IsHeal = isHeal,
                ShieldValue = 0,
                HasCinematic = phase == SkillPhase.T2,
                SkillNature = nature
            };
        }

        static BattleFormationSlot AssignEnemySlot(int index, int total)
        {
            if (total == 1)
                return new BattleFormationSlot(FormationLine.Front, LinePosition.Center);

            FormationLine[] lines = { FormationLine.Front, FormationLine.Front, FormationLine.Mid,
                                      FormationLine.Mid, FormationLine.Back };
            LinePosition[] positions = { LinePosition.Left, LinePosition.Right, LinePosition.Center,
                                         LinePosition.Left, LinePosition.Right };

            int idx = index < lines.Length ? index : index % lines.Length;
            return new BattleFormationSlot(lines[idx], positions[idx]);
        }

        static Dictionary<string, EnemyData> LoadEnemyCatalog()
        {
            var dict = new Dictionary<string, EnemyData>();
            var enemies = DataLoader.LoadArray<EnemyData>("Data/Enemies/enemies_catalog");
            foreach (var e in enemies)
            {
                if (!string.IsNullOrEmpty(e.id))
                    dict[e.id] = e;
            }
            return dict;
        }
    }
}
