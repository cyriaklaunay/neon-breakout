using System;
using System.Collections.Generic;
using System.Linq;

namespace MagicLegends.Core.Battle
{
    public class BattleEngine
    {
        readonly BattleConfig _config;
        readonly List<BattleUnitState> _allUnits;
        readonly List<BattleUnitState> _allyUnits;
        readonly List<BattleUnitState> _enemyUnits;
        readonly BattleReport _report;
        DeterministicRng _rng;

        int _currentTurn;
        int _actionIndex;
        BattleResult _result;
        bool _started;
        bool _finished;

        // Support tracking: turn numbers after which support triggers
        static readonly int[] SupportTriggerAfterTurns = { 3, 6, 9, 12, 15, 18 };
        bool _allySupportTriggeredThisCycle;
        bool _enemySupportTriggeredThisCycle;

        public BattleResult Result => _result;
        public BattleReport Report => _report;
        public int CurrentTurn => _currentTurn;
        public bool IsFinished => _finished;
        public IReadOnlyList<BattleUnitState> AllUnits => _allUnits;

        public BattleEngine(BattleConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _report = new BattleReport();
            _allUnits = new List<BattleUnitState>();
            _allyUnits = new List<BattleUnitState>();
            _enemyUnits = new List<BattleUnitState>();
            _rng = new DeterministicRng(config.RandomSeed == 0 ? 42u : config.RandomSeed);
            _result = BattleResult.InProgress;
        }

        public BattleReport Run()
        {
            if (_started) throw new InvalidOperationException("Le combat a déjà commencé.");
            _started = true;

            var validation = FormationValidator.Validate(_config.AllyUnits);
            if (!validation.IsValid)
            {
                _result = BattleResult.Defeat;
                _finished = true;
                _report.Result = _result;
                _report.TotalTurns = 0;
                return _report;
            }

            Initialize();
            EmitEvent(BattleEventType.BattleStart, -1, -1);

            for (_currentTurn = 1; _currentTurn <= _config.MaxTurns; _currentTurn++)
            {
                ExecuteTurn();

                if (_result != BattleResult.InProgress)
                    break;

                TryTriggerSupport(_currentTurn);

                if (_result != BattleResult.InProgress)
                    break;
            }

            if (_result == BattleResult.InProgress)
            {
                _result = _config.Mode == BattleMode.PvP ? BattleResult.Draw : BattleResult.Defeat;
            }

            _finished = true;
            _report.Result = _result;
            _report.TotalTurns = _currentTurn > _config.MaxTurns ? _config.MaxTurns : _currentTurn;

            TeamSide winningSide = _result == BattleResult.Victory ? TeamSide.Ally : TeamSide.Enemy;
            _report.DetermineMvp(winningSide);

            EmitEvent(BattleEventType.BattleEnd, -1, -1);

            return _report;
        }

        void Initialize()
        {
            int combatIdCounter = 0;

            foreach (var snapshot in _config.AllyUnits)
            {
                snapshot.Side = TeamSide.Ally;
                if (snapshot.CombatId == 0)
                    snapshot.CombatId = ++combatIdCounter;
                var state = new BattleUnitState(snapshot);
                _allUnits.Add(state);
                _allyUnits.Add(state);
                _report.GetOrCreate(snapshot.CombatId, snapshot.Name, TeamSide.Ally);
            }

            foreach (var snapshot in _config.EnemyUnits)
            {
                snapshot.Side = TeamSide.Enemy;
                if (snapshot.CombatId == 0)
                    snapshot.CombatId = ++combatIdCounter;
                var state = new BattleUnitState(snapshot);
                _allUnits.Add(state);
                _enemyUnits.Add(state);
                _report.GetOrCreate(snapshot.CombatId, snapshot.Name, TeamSide.Enemy);
            }
        }

        void ExecuteTurn()
        {
            _actionIndex = 0;
            EmitEvent(BattleEventType.TurnStart, -1, -1);

            TickBuffs();

            var turnOrder = _allUnits
                .Where(u => u.IsAlive)
                .OrderByDescending(u => u.Snapshot.Stats.VIT)
                .ThenBy(u => u.Snapshot.CombatId)
                .ToList();

            foreach (var unit in turnOrder)
            {
                if (!unit.IsAlive) continue;

                ExecuteUnitAction(unit);
                _actionIndex++;

                _result = CheckBattleEnd();
                if (_result != BattleResult.InProgress) return;
            }

            EmitEvent(BattleEventType.TurnEnd, -1, -1);
        }

        void ExecuteUnitAction(BattleUnitState actor)
        {
            var skill = actor.GetCurrentSkill();

            EmitSkillUse(actor, skill);

            if (skill.IsHeal && skill.TargetsAllies)
            {
                ExecuteHealAction(actor, skill);
            }
            else if (skill.ShieldValue > 0 && skill.TargetsAllies)
            {
                ExecuteShieldAction(actor, skill);
            }
            else
            {
                ExecuteAttackAction(actor, skill);
            }

            actor.AdvanceSkillPhase();
        }

        void ExecuteAttackAction(BattleUnitState actor, SkillData skill)
        {
            var enemies = actor.Snapshot.Side == TeamSide.Ally ? _enemyUnits : _allyUnits;
            var targets = SelectTargets(enemies, skill.TargetCount);

            foreach (var target in targets)
            {
                var dmgResult = DamageCalculator.Calculate(actor, target, skill, _rng.State);
                _rng = new DeterministicRng(dmgResult.NextSeed);

                var applyResult = DamageCalculator.ApplyDamage(target, dmgResult.RawDamage);
                _report.RecordDamage(actor.Snapshot.CombatId, target.Snapshot.CombatId,
                    applyResult.HPDamage, applyResult.ShieldAbsorbed);

                var evt = BattleEvent.Create(
                    dmgResult.IsCritical ? BattleEventType.CriticalDamage : BattleEventType.Damage,
                    _currentTurn, _actionIndex, actor.Snapshot.CombatId, target.Snapshot.CombatId,
                    dmgResult.RawDamage);
                evt.IsCritical = dmgResult.IsCritical;
                evt.SkillId = skill.Id;
                evt.Phase = skill.Phase;
                evt.ElementUsed = skill.SkillNature;
                RecordEvent(evt);

                if (applyResult.ShieldAbsorbed > 0)
                {
                    RecordEvent(BattleEvent.Create(BattleEventType.ShieldAbsorb,
                        _currentTurn, _actionIndex, actor.Snapshot.CombatId,
                        target.Snapshot.CombatId, applyResult.ShieldAbsorbed));
                }

                if (applyResult.Killed)
                {
                    _report.RecordKill(actor.Snapshot.CombatId, target.Snapshot.CombatId, _currentTurn);
                    RecordEvent(BattleEvent.Create(BattleEventType.Death,
                        _currentTurn, _actionIndex, actor.Snapshot.CombatId,
                        target.Snapshot.CombatId));
                }
            }
        }

        void ExecuteHealAction(BattleUnitState actor, SkillData skill)
        {
            var allies = actor.Snapshot.Side == TeamSide.Ally ? _allyUnits : _enemyUnits;
            var targets = SelectAllyTargets(allies, skill.TargetCount);

            foreach (var target in targets)
            {
                long healAmount = DamageCalculator.CalculateHeal(actor, skill);
                long actualHeal = DamageCalculator.ApplyHeal(target, healAmount);
                _report.RecordHeal(actor.Snapshot.CombatId, actualHeal);

                var evt = BattleEvent.Create(BattleEventType.Heal,
                    _currentTurn, _actionIndex, actor.Snapshot.CombatId,
                    target.Snapshot.CombatId, actualHeal);
                evt.SkillId = skill.Id;
                evt.Phase = skill.Phase;
                RecordEvent(evt);
            }
        }

        void ExecuteShieldAction(BattleUnitState actor, SkillData skill)
        {
            var allies = actor.Snapshot.Side == TeamSide.Ally ? _allyUnits : _enemyUnits;
            var targets = SelectAllyTargets(allies, skill.TargetCount);

            foreach (var target in targets)
            {
                target.Shield = SafeMath.Add(target.Shield, skill.ShieldValue);

                var evt = BattleEvent.Create(BattleEventType.ShieldApply,
                    _currentTurn, _actionIndex, actor.Snapshot.CombatId,
                    target.Snapshot.CombatId, skill.ShieldValue);
                evt.SkillId = skill.Id;
                evt.Phase = skill.Phase;
                RecordEvent(evt);
            }
        }

        void TryTriggerSupport(int afterTurn)
        {
            bool shouldTrigger = Array.IndexOf(SupportTriggerAfterTurns, afterTurn) >= 0;
            if (!shouldTrigger) return;

            if (_config.AllySupport != null && _config.AllySupport.AutoMode)
            {
                ExecuteSupportAction(_config.AllySupport, TeamSide.Ally);
            }

            if (_config.EnemySupport != null && _config.EnemySupport.AutoMode)
            {
                ExecuteSupportAction(_config.EnemySupport, TeamSide.Enemy);
            }
        }

        public void TriggerManualSupport(TeamSide side)
        {
            if (_finished) return;
            bool shouldTrigger = Array.IndexOf(SupportTriggerAfterTurns, _currentTurn) >= 0;
            if (!shouldTrigger) return;

            var support = side == TeamSide.Ally ? _config.AllySupport : _config.EnemySupport;
            if (support == null || support.AutoMode) return;

            ExecuteSupportAction(support, side);
        }

        void ExecuteSupportAction(SupportSnapshot support, TeamSide side)
        {
            var allies = side == TeamSide.Ally ? _allyUnits : _enemyUnits;
            var enemies = side == TeamSide.Ally ? _enemyUnits : _allyUnits;

            RecordEvent(BattleEvent.Create(BattleEventType.SupportTrigger,
                _currentTurn, _actionIndex, -1, -1));

            if (support.IsHeal)
            {
                long avgATK = Average(allies.Where(u => u.IsAlive).Select(u => u.Snapshot.Stats.ATK));
                long healPower = SafeMath.BasisPoints(avgATK, support.BasePower);

                var targets = SelectAllyTargets(allies, support.TargetCount);
                foreach (var target in targets)
                {
                    long actualHeal = DamageCalculator.ApplyHeal(target, healPower);
                    RecordEvent(BattleEvent.Create(BattleEventType.Heal,
                        _currentTurn, _actionIndex, -1, target.Snapshot.CombatId, actualHeal));
                }
            }
            else
            {
                long avgATK = Average(allies.Where(u => u.IsAlive).Select(u => u.Snapshot.Stats.ATK));
                long dmgPower = SafeMath.BasisPoints(avgATK, support.BasePower);

                var targets = SelectTargets(enemies, support.TargetCount);
                foreach (var target in targets)
                {
                    var applyResult = DamageCalculator.ApplyDamage(target, dmgPower);
                    _report.RecordDamage(-1, target.Snapshot.CombatId,
                        applyResult.HPDamage, applyResult.ShieldAbsorbed);

                    RecordEvent(BattleEvent.Create(BattleEventType.Damage,
                        _currentTurn, _actionIndex, -1, target.Snapshot.CombatId, dmgPower));

                    if (applyResult.Killed)
                    {
                        _report.RecordKill(-1, target.Snapshot.CombatId, _currentTurn);
                        RecordEvent(BattleEvent.Create(BattleEventType.Death,
                            _currentTurn, _actionIndex, -1, target.Snapshot.CombatId));
                    }
                }
            }

            _result = CheckBattleEnd();
        }

        List<BattleUnitState> SelectTargets(List<BattleUnitState> pool, int count)
        {
            var alive = pool.Where(u => u.IsAlive).ToList();
            if (alive.Count == 0) return alive;
            if (count <= 0) return alive; // AoE

            // Priority: front line first, then by lowest HP
            var ordered = alive
                .OrderBy(u => u.Snapshot.Slot.Line)
                .ThenBy(u => u.CurrentHP)
                .ThenBy(u => u.Snapshot.CombatId)
                .ToList();

            return ordered.Take(count > ordered.Count ? ordered.Count : count).ToList();
        }

        List<BattleUnitState> SelectAllyTargets(List<BattleUnitState> pool, int count)
        {
            var alive = pool.Where(u => u.IsAlive).ToList();
            if (alive.Count == 0) return alive;
            if (count <= 0) return alive; // All allies

            // Heal/shield priority: lowest HP ratio first
            var ordered = alive
                .OrderBy(u => u.Snapshot.Stats.HP == 0 ? 0 : (u.CurrentHP * 10000 / u.Snapshot.Stats.HP))
                .ThenBy(u => u.Snapshot.CombatId)
                .ToList();

            return ordered.Take(count > ordered.Count ? ordered.Count : count).ToList();
        }

        void TickBuffs()
        {
            foreach (var unit in _allUnits)
            {
                if (!unit.IsAlive) continue;

                for (int i = unit.Buffs.Count - 1; i >= 0; i--)
                {
                    var buff = unit.Buffs[i];
                    buff.RemainingTurns--;
                    if (buff.RemainingTurns <= 0)
                    {
                        RecordEvent(BattleEvent.Create(BattleEventType.BuffExpire,
                            _currentTurn, _actionIndex, unit.Snapshot.CombatId,
                            unit.Snapshot.CombatId));
                        unit.Buffs.RemoveAt(i);
                    }
                    else
                    {
                        unit.Buffs[i] = buff;
                    }
                }

                for (int i = unit.Debuffs.Count - 1; i >= 0; i--)
                {
                    var debuff = unit.Debuffs[i];
                    debuff.RemainingTurns--;
                    if (debuff.RemainingTurns <= 0)
                    {
                        RecordEvent(BattleEvent.Create(BattleEventType.DebuffExpire,
                            _currentTurn, _actionIndex, unit.Snapshot.CombatId,
                            unit.Snapshot.CombatId));
                        unit.Debuffs.RemoveAt(i);
                    }
                    else
                    {
                        unit.Debuffs[i] = debuff;
                    }
                }
            }
        }

        BattleResult CheckBattleEnd()
        {
            bool allAlliesDead = _allyUnits.All(u => !u.IsAlive);
            bool allEnemiesDead = _enemyUnits.All(u => !u.IsAlive);

            if (allEnemiesDead && allAlliesDead)
                return _config.Mode == BattleMode.PvP ? BattleResult.Draw : BattleResult.Defeat;
            if (allEnemiesDead) return BattleResult.Victory;
            if (allAlliesDead) return BattleResult.Defeat;
            return BattleResult.InProgress;
        }

        void EmitEvent(BattleEventType type, int sourceId, int targetId, long value = 0)
        {
            RecordEvent(BattleEvent.Create(type, _currentTurn, _actionIndex, sourceId, targetId, value));
        }

        void EmitSkillUse(BattleUnitState actor, SkillData skill)
        {
            var evt = BattleEvent.Create(BattleEventType.SkillUse,
                _currentTurn, _actionIndex, actor.Snapshot.CombatId, -1);
            evt.SkillId = skill.Id;
            evt.Phase = skill.Phase;
            evt.ElementUsed = skill.SkillNature;
            RecordEvent(evt);
        }

        void RecordEvent(BattleEvent evt)
        {
            var turnLog = _report.GetOrCreateTurn(_currentTurn);
            turnLog.Events.Add(evt);
        }

        long Average(IEnumerable<long> values)
        {
            long sum = 0;
            int count = 0;
            foreach (var v in values)
            {
                sum = SafeMath.Add(sum, v);
                count++;
            }
            return count == 0 ? 0 : sum / count;
        }
    }
}
