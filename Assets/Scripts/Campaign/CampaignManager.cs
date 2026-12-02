using System.Collections.Generic;
using UnityEngine;
using MagicLegends.Core.Data;
using MagicLegends.Core.Save;
using MagicLegends.Core.Battle;
using BattleFormationSlot = MagicLegends.Core.Battle.FormationSlot;

namespace MagicLegends.Campaign
{
    public class CampaignManager
    {
        readonly SaveData _save;
        readonly GameCatalog _catalog;

        public int CurrentChapter => _save.campaign.currentChapter;
        public int CurrentStage => _save.campaign.currentStage;

        public CampaignManager(SaveData save)
        {
            _save = save;
            _catalog = GameCatalog.Instance;
        }

        public StageData GetCurrentStage()
        {
            return _catalog.GetStage(CurrentChapter, CurrentStage);
        }

        public StageData GetStage(int chapter, int stageNumber)
        {
            return _catalog.GetStage(chapter, stageNumber);
        }

        public string GetNextStageId(string currentStageId)
        {
            var stage = _catalog.GetStage(currentStageId);
            if (stage == null) return null;

            int next = stage.stageNumber + 1;
            int chapter = stage.chapter;
            if (next > 20) { next = 1; chapter++; }

            var nextStage = _catalog.GetStage(chapter, next);
            return nextStage?.id;
        }

        public bool IsStageUnlocked(int chapter, int stageNumber)
        {
            if (chapter == 1 && stageNumber == 1) return true;

            var stage = _catalog.GetStage(chapter, stageNumber);
            if (stage != null && stage.requiredAccountLevel > 0)
            {
                if (_save.accountLevel < stage.requiredAccountLevel)
                    return false;
            }

            if (stageNumber > 1)
            {
                string prevKey = _save.campaign.MakeStageKey(chapter, stageNumber - 1);
                return _save.campaign.IsStageClearedCached(prevKey);
            }

            string lastOfPrev = _save.campaign.MakeStageKey(chapter - 1, 20);
            return _save.campaign.IsStageClearedCached(lastOfPrev);
        }

        public bool IsStageCleared(int chapter, int stageNumber)
        {
            string key = _save.campaign.MakeStageKey(chapter, stageNumber);
            return _save.campaign.IsStageClearedCached(key);
        }

        public List<BattleUnitSnapshot> BuildEnemyFormation(StageData stage)
        {
            var enemies = new List<BattleUnitSnapshot>();
            if (stage.enemyIds == null) return enemies;

            var enemyCatalog = LoadEnemyCatalog();

            for (int i = 0; i < stage.enemyIds.Length; i++)
            {
                string enemyId = stage.enemyIds[i];
                int level = (stage.enemyLevels != null && i < stage.enemyLevels.Length)
                    ? stage.enemyLevels[i] : 1;

                EnemyData template;
                if (!enemyCatalog.TryGetValue(enemyId, out template))
                {
                    Debug.LogWarning($"[CampaignManager] Ennemi introuvable : {enemyId}");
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

        public RewardData GetRewards(string stageId, bool firstClear)
        {
            var stage = _catalog.GetStage(stageId);
            if (stage == null) return null;
            return firstClear ? stage.firstClearRewards : stage.repeatRewards;
        }

        public void MarkStageCleared(int chapter, int stageNumber)
        {
            string key = _save.campaign.MakeStageKey(chapter, stageNumber);
            _save.campaign.MarkStageCleared(key);

            if (stageNumber >= _save.campaign.currentStage && chapter == _save.campaign.currentChapter)
            {
                if (stageNumber >= 20)
                {
                    _save.campaign.currentChapter = chapter + 1;
                    _save.campaign.currentStage = 1;
                }
                else
                {
                    _save.campaign.currentStage = stageNumber + 1;
                }
            }
        }

        public List<StageData> GetChapterStages(int chapter)
        {
            return _catalog.GetChapterStages(chapter);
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

        Dictionary<string, EnemyData> _enemyCatalogCache;

        Dictionary<string, EnemyData> LoadEnemyCatalog()
        {
            if (_enemyCatalogCache != null) return _enemyCatalogCache;

            _enemyCatalogCache = new Dictionary<string, EnemyData>();
            var enemies = DataLoader.LoadArray<EnemyData>("Data/Enemies/enemies_catalog");
            foreach (var e in enemies)
            {
                if (!string.IsNullOrEmpty(e.id))
                    _enemyCatalogCache[e.id] = e;
            }
            return _enemyCatalogCache;
        }
    }
}
