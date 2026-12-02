using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MagicLegends.Core.Save
{
    public interface ISaveMigration
    {
        int FromVersion { get; }
        int ToVersion { get; }
        SaveData Migrate(SaveData data);
    }

    public static class SaveMigrationRegistry
    {
        private static readonly List<ISaveMigration> Migrations = new List<ISaveMigration>();

        static SaveMigrationRegistry()
        {
            // Register future migrations here:
            // Migrations.Add(new MigrationV1ToV2());
        }

        public static SaveData ApplyMigrations(SaveData data)
        {
            if (data == null) return null;

            int current = data.saveVersion;
            int target = SaveData.CurrentVersion;

            if (current == target) return data;
            if (current > target)
            {
                Debug.LogWarning($"Save version {current} is newer than supported {target}.");
                return data;
            }

            var sorted = Migrations.OrderBy(m => m.FromVersion).ToList();
            while (current < target)
            {
                var migration = sorted.FirstOrDefault(m => m.FromVersion == current);
                if (migration == null)
                {
                    Debug.LogError($"No migration found from version {current}.");
                    break;
                }
                data = migration.Migrate(data);
                current = migration.ToVersion;
                data.saveVersion = current;
                Debug.Log($"Migrated save from v{migration.FromVersion} to v{migration.ToVersion}.");
            }

            return data;
        }
    }
}
