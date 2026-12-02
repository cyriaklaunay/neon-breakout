using System.Collections.Generic;
using System.Linq;

namespace MagicLegends.Core.Battle
{
    public class UnitReport
    {
        public int CombatId;
        public string Name;
        public TeamSide Side;
        public long TotalDamageDealt;
        public long TotalHealingDone;
        public long TotalDamageTaken;
        public long TotalShieldAbsorbed;
        public int Kills;
        public bool Died;
        public int TurnOfDeath;

        public long TotalEffectiveDamage => SafeMath.Add(TotalDamageTaken, TotalShieldAbsorbed);
    }

    public class TurnLog
    {
        public int TurnNumber;
        public List<BattleEvent> Events;

        public TurnLog(int turn)
        {
            TurnNumber = turn;
            Events = new List<BattleEvent>();
        }
    }

    public class BattleReport
    {
        public BattleResult Result;
        public int TotalTurns;
        public int MvpCombatId;
        public string MvpName;
        public List<UnitReport> UnitReports;
        public List<TurnLog> TurnLogs;

        public BattleReport()
        {
            UnitReports = new List<UnitReport>();
            TurnLogs = new List<TurnLog>();
        }

        public UnitReport GetOrCreate(int combatId, string name, TeamSide side)
        {
            var existing = UnitReports.Find(r => r.CombatId == combatId);
            if (existing != null) return existing;

            var report = new UnitReport
            {
                CombatId = combatId,
                Name = name,
                Side = side
            };
            UnitReports.Add(report);
            return report;
        }

        public TurnLog GetOrCreateTurn(int turn)
        {
            var existing = TurnLogs.Find(t => t.TurnNumber == turn);
            if (existing != null) return existing;

            var log = new TurnLog(turn);
            TurnLogs.Add(log);
            return log;
        }

        public void RecordDamage(int sourceCombatId, int targetCombatId, long hpDamage, long shieldAbsorbed)
        {
            var source = UnitReports.Find(r => r.CombatId == sourceCombatId);
            var target = UnitReports.Find(r => r.CombatId == targetCombatId);

            if (source != null)
                source.TotalDamageDealt = SafeMath.Add(source.TotalDamageDealt, SafeMath.Add(hpDamage, shieldAbsorbed));

            if (target != null)
            {
                target.TotalDamageTaken = SafeMath.Add(target.TotalDamageTaken, hpDamage);
                target.TotalShieldAbsorbed = SafeMath.Add(target.TotalShieldAbsorbed, shieldAbsorbed);
            }
        }

        public void RecordHeal(int sourceCombatId, long amount)
        {
            var source = UnitReports.Find(r => r.CombatId == sourceCombatId);
            if (source != null)
                source.TotalHealingDone = SafeMath.Add(source.TotalHealingDone, amount);
        }

        public void RecordKill(int killerCombatId, int victimCombatId, int turn)
        {
            var killer = UnitReports.Find(r => r.CombatId == killerCombatId);
            var victim = UnitReports.Find(r => r.CombatId == victimCombatId);

            if (killer != null) killer.Kills++;
            if (victim != null)
            {
                victim.Died = true;
                victim.TurnOfDeath = turn;
            }
        }

        public void DetermineMvp(TeamSide winningSide)
        {
            var candidates = UnitReports.Where(r => r.Side == winningSide).ToList();
            if (candidates.Count == 0)
            {
                candidates = UnitReports;
            }

            UnitReport mvp = null;
            long bestScore = -1;

            foreach (var c in candidates)
            {
                long score = SafeMath.Add(c.TotalDamageDealt, c.TotalHealingDone);
                if (score > bestScore)
                {
                    bestScore = score;
                    mvp = c;
                }
            }

            if (mvp != null)
            {
                MvpCombatId = mvp.CombatId;
                MvpName = mvp.Name;
            }
        }

        public ValidationResult ValidateConsistency()
        {
            var errors = new List<string>();

            long totalDealt = 0;
            long totalTaken = 0;
            long totalAbsorbed = 0;

            foreach (var r in UnitReports)
            {
                totalDealt = SafeMath.Add(totalDealt, r.TotalDamageDealt);
                totalTaken = SafeMath.Add(totalTaken, r.TotalDamageTaken);
                totalAbsorbed = SafeMath.Add(totalAbsorbed, r.TotalShieldAbsorbed);
            }

            long totalReceived = SafeMath.Add(totalTaken, totalAbsorbed);

            if (totalDealt != totalReceived)
            {
                errors.Add($"Incohérence : dégâts infligés ({totalDealt}) != dégâts subis ({totalTaken}) + boucliers absorbés ({totalAbsorbed}) = {totalReceived}");
            }

            return errors.Count == 0 ? ValidationResult.Success() : ValidationResult.Failure(errors);
        }

        public string ToSummaryFrench()
        {
            string resultText;
            switch (Result)
            {
                case BattleResult.Victory: resultText = "Victoire"; break;
                case BattleResult.Defeat: resultText = "Défaite"; break;
                case BattleResult.Draw: resultText = "Égalité"; break;
                default: resultText = "En cours"; break;
            }

            var lines = new List<string>();
            lines.Add($"=== Rapport de combat ===");
            lines.Add($"Résultat : {resultText} en {TotalTurns} tour(s)");
            if (MvpName != null) lines.Add($"MVP : {MvpName}");
            lines.Add("");

            foreach (var r in UnitReports)
            {
                string side = r.Side == TeamSide.Ally ? "Allié" : "Ennemi";
                lines.Add($"[{side}] {r.Name} (#{r.CombatId})");
                lines.Add($"  Dégâts infligés : {FormatNumber(r.TotalDamageDealt)}");
                lines.Add($"  Soins effectués : {FormatNumber(r.TotalHealingDone)}");
                lines.Add($"  Dégâts subis    : {FormatNumber(r.TotalDamageTaken)}");
                lines.Add($"  Bouclier absorbé: {FormatNumber(r.TotalShieldAbsorbed)}");
                lines.Add($"  Éliminations    : {r.Kills}");
                if (r.Died) lines.Add($"  Éliminé au tour : {r.TurnOfDeath}");
                lines.Add("");
            }

            return string.Join("\n", lines);
        }

        static string FormatNumber(long value)
        {
            if (value >= 1_000_000_000_000L) return $"{value / 1_000_000_000_000.0:F1}T";
            if (value >= 1_000_000_000L) return $"{value / 1_000_000_000.0:F1}B";
            if (value >= 1_000_000L) return $"{value / 1_000_000.0:F1}M";
            if (value >= 1_000L) return $"{value / 1_000.0:F1}K";
            return value.ToString();
        }
    }
}
