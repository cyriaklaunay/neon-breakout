using System.Collections.Generic;
using System.Linq;

namespace MagicLegends.Core.Battle
{
    public struct ValidationResult
    {
        public bool IsValid;
        public List<string> Errors;

        public static ValidationResult Success()
        {
            return new ValidationResult { IsValid = true, Errors = new List<string>() };
        }

        public static ValidationResult Failure(List<string> errors)
        {
            return new ValidationResult { IsValid = false, Errors = errors };
        }
    }

    public static class FormationValidator
    {
        public const int MinUnits = 1;
        public const int MaxUnits = 5;
        public const int MaxPerLine = 3;

        public static ValidationResult Validate(List<BattleUnitSnapshot> units)
        {
            var errors = new List<string>();

            if (units == null || units.Count == 0)
            {
                errors.Add("La formation doit contenir au moins 1 héros.");
                return ValidationResult.Failure(errors);
            }

            if (units.Count > MaxUnits)
            {
                errors.Add($"La formation ne peut contenir que {MaxUnits} héros maximum (actuel : {units.Count}).");
            }

            var idSet = new HashSet<int>();
            foreach (var unit in units)
            {
                if (!idSet.Add(unit.CombatId))
                {
                    errors.Add($"ID de combat en double : {unit.CombatId} ({unit.Name}).");
                }
            }

            var lineGroups = units.GroupBy(u => u.Slot.Line);
            foreach (var group in lineGroups)
            {
                int count = group.Count();
                if (count > MaxPerLine)
                {
                    errors.Add($"La ligne {LineToFrench(group.Key)} contient {count} unités (max {MaxPerLine}).");
                }

                ValidateSymmetricPlacement(group.Key, group.ToList(), errors);
            }

            return errors.Count == 0 ? ValidationResult.Success() : ValidationResult.Failure(errors);
        }

        static void ValidateSymmetricPlacement(FormationLine line, List<BattleUnitSnapshot> unitsOnLine, List<string> errors)
        {
            int count = unitsOnLine.Count;
            if (count == 0) return;

            bool hasCenter = unitsOnLine.Any(u => u.Slot.Position == LinePosition.Center);
            bool hasLeft = unitsOnLine.Any(u => u.Slot.Position == LinePosition.Left);
            bool hasRight = unitsOnLine.Any(u => u.Slot.Position == LinePosition.Right);

            switch (count)
            {
                case 1:
                    if (!hasCenter)
                    {
                        errors.Add($"Ligne {LineToFrench(line)} : avec 1 unité, elle doit être au centre.");
                    }
                    break;
                case 2:
                    if (!hasLeft || !hasRight)
                    {
                        errors.Add($"Ligne {LineToFrench(line)} : avec 2 unités, elles doivent être à gauche et à droite.");
                    }
                    break;
                case 3:
                    if (!hasLeft || !hasCenter || !hasRight)
                    {
                        errors.Add($"Ligne {LineToFrench(line)} : avec 3 unités, les 3 positions doivent être occupées.");
                    }
                    break;
            }

            var positionSet = new HashSet<LinePosition>();
            foreach (var unit in unitsOnLine)
            {
                if (!positionSet.Add(unit.Slot.Position))
                {
                    errors.Add($"Ligne {LineToFrench(line)} : position {unit.Slot.Position} en double.");
                }
            }
        }

        static string LineToFrench(FormationLine line)
        {
            switch (line)
            {
                case FormationLine.Front: return "Avant";
                case FormationLine.Mid: return "Milieu";
                case FormationLine.Back: return "Arrière";
                default: return line.ToString();
            }
        }

        public static List<FormationSlot> AutoAssign(int unitCount)
        {
            var slots = new List<FormationSlot>();
            switch (unitCount)
            {
                case 1:
                    slots.Add(new FormationSlot(FormationLine.Front, LinePosition.Center));
                    break;
                case 2:
                    slots.Add(new FormationSlot(FormationLine.Front, LinePosition.Left));
                    slots.Add(new FormationSlot(FormationLine.Front, LinePosition.Right));
                    break;
                case 3:
                    slots.Add(new FormationSlot(FormationLine.Front, LinePosition.Left));
                    slots.Add(new FormationSlot(FormationLine.Front, LinePosition.Center));
                    slots.Add(new FormationSlot(FormationLine.Front, LinePosition.Right));
                    break;
                case 4:
                    // 2-2-0
                    slots.Add(new FormationSlot(FormationLine.Front, LinePosition.Left));
                    slots.Add(new FormationSlot(FormationLine.Front, LinePosition.Right));
                    slots.Add(new FormationSlot(FormationLine.Mid, LinePosition.Left));
                    slots.Add(new FormationSlot(FormationLine.Mid, LinePosition.Right));
                    break;
                case 5:
                    // 3-2-0
                    slots.Add(new FormationSlot(FormationLine.Front, LinePosition.Left));
                    slots.Add(new FormationSlot(FormationLine.Front, LinePosition.Center));
                    slots.Add(new FormationSlot(FormationLine.Front, LinePosition.Right));
                    slots.Add(new FormationSlot(FormationLine.Mid, LinePosition.Left));
                    slots.Add(new FormationSlot(FormationLine.Mid, LinePosition.Right));
                    break;
            }
            return slots;
        }
    }
}
