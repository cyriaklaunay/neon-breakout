namespace MagicLegends.Core.Data
{
    [System.Serializable]
    public class SupportData
    {
        public string id;
        public string nameKey;
        public Nature nature;
        public Rarity rarity;
        public int maxLevel = 200;

        public StatBlock baseStats;
        public StatBlock growthPerLevel;

        public string skillId;
        public string descriptionKey;

        public int autoTriggerInterval = 3;
    }
}
