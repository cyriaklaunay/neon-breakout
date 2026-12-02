using System;
using System.IO;
using UnityEngine;

namespace MagicLegends.Core.Save
{
    public class SaveManager
    {
        private static SaveManager _instance;
        public static SaveManager Instance => _instance ??= new SaveManager();

        private SaveData _current;
        public SaveData Current => _current;

        private string SaveDirectory => Path.Combine(Application.persistentDataPath, "saves");

        private string GetSlotPath(int slot) => Path.Combine(SaveDirectory, $"save_{slot}.json");
        private string GetBackupPath(int slot) => Path.Combine(SaveDirectory, $"save_{slot}.bak.json");
        private string GetTempPath(int slot) => Path.Combine(SaveDirectory, $"save_{slot}.tmp");

        public SaveManager()
        {
            _current = new SaveData();
        }

        public void Save(int slot = 0)
        {
            try
            {
                if (!Directory.Exists(SaveDirectory))
                    Directory.CreateDirectory(SaveDirectory);

                string slotPath = GetSlotPath(slot);
                string backupPath = GetBackupPath(slot);
                string tempPath = GetTempPath(slot);

                string json = JsonUtility.ToJson(_current, true);

                File.WriteAllText(tempPath, json);

                if (File.Exists(slotPath))
                {
                    if (File.Exists(backupPath))
                        File.Delete(backupPath);
                    File.Move(slotPath, backupPath);
                }

                File.Move(tempPath, slotPath);
                Debug.Log($"Save written to slot {slot}.");
            }
            catch (Exception e)
            {
                Debug.LogError($"Save failed for slot {slot}: {e.Message}");
            }
        }

        public bool Load(int slot = 0)
        {
            string slotPath = GetSlotPath(slot);
            if (!File.Exists(slotPath))
            {
                string backupPath = GetBackupPath(slot);
                if (File.Exists(backupPath))
                {
                    Debug.LogWarning("Main save missing, loading backup.");
                    slotPath = backupPath;
                }
                else
                {
                    Debug.Log($"No save found for slot {slot}.");
                    return false;
                }
            }

            try
            {
                string json = File.ReadAllText(slotPath);
                _current = JsonUtility.FromJson<SaveData>(json);
                _current = SaveMigrationRegistry.ApplyMigrations(_current);
                Debug.Log($"Save loaded from slot {slot}, version {_current.saveVersion}.");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Load failed for slot {slot}: {e.Message}");
                return false;
            }
        }

        public bool HasSave(int slot = 0)
        {
            return File.Exists(GetSlotPath(slot)) || File.Exists(GetBackupPath(slot));
        }

        public void DeleteSave(int slot = 0)
        {
            string slotPath = GetSlotPath(slot);
            string backupPath = GetBackupPath(slot);
            string tempPath = GetTempPath(slot);

            if (File.Exists(slotPath)) File.Delete(slotPath);
            if (File.Exists(backupPath)) File.Delete(backupPath);
            if (File.Exists(tempPath)) File.Delete(tempPath);
        }

        public string ExportSave(int slot = 0)
        {
            if (_current == null) return null;
            return JsonUtility.ToJson(_current, true);
        }

        public bool ImportSave(string json, int slot = 0)
        {
            try
            {
                var data = JsonUtility.FromJson<SaveData>(json);
                data = SaveMigrationRegistry.ApplyMigrations(data);
                _current = data;
                Save(slot);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Import failed: {e.Message}");
                return false;
            }
        }

        public void NewGame(string playerName)
        {
            _current = new SaveData
            {
                playerId = Guid.NewGuid().ToString(),
                playerName = playerName,
                accountLevel = 1,
                lastLoginTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
        }
    }
}
