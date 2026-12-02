namespace MagicLegends.Core.Data
{
    [System.Serializable]
    public class RelicData
    {
        public string id;
        public string nameKey;
        public Rarity rarity;
        public int maxLevel = 100;

        public string passiveEffectId;
        public string descriptionKey;

        public StatBlock bonusPerLevel;
    }
}
