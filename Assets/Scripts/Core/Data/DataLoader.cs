using UnityEngine;

namespace MagicLegends.Core.Data
{
    public static class DataLoader
    {
        [System.Serializable]
        private class ArrayWrapper<T>
        {
            public T[] items;
        }

        public static T[] LoadArray<T>(string resourcePath)
        {
            var textAsset = Resources.Load<TextAsset>(resourcePath);
            if (textAsset == null)
            {
                Debug.LogError($"[DataLoader] Resource not found: {resourcePath}");
                return new T[0];
            }

            string json = textAsset.text;

            if (json.TrimStart().StartsWith("["))
            {
                json = "{\"items\":" + json + "}";
            }

            var wrapper = JsonUtility.FromJson<ArrayWrapper<T>>(json);
            if (wrapper == null || wrapper.items == null)
            {
                Debug.LogError($"[DataLoader] Failed to deserialize: {resourcePath}");
                return new T[0];
            }

            Debug.Log($"[DataLoader] Loaded {wrapper.items.Length} entries from {resourcePath}");
            return wrapper.items;
        }

        public static T LoadSingle<T>(string resourcePath)
        {
            var textAsset = Resources.Load<TextAsset>(resourcePath);
            if (textAsset == null)
            {
                Debug.LogError($"[DataLoader] Resource not found: {resourcePath}");
                return default;
            }

            var result = JsonUtility.FromJson<T>(textAsset.text);
            if (result == null)
            {
                Debug.LogError($"[DataLoader] Failed to deserialize: {resourcePath}");
                return default;
            }

            return result;
        }
    }
}
