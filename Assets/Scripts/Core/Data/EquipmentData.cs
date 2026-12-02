namespace MagicLegends.Core.Data
{
    [System.Serializable]
    public class EquipmentData
    {
        public string id;
        public string nameKey;
        public EquipmentSlot slot;
        public Rarity rarity;
        public int maxForgeLevel = 100;

        public StatBlock baseStats;
        public StatBlock forgeGrowthPerLevel;

        public bool isSignature;
        public string restrictedToHeroId;

        public static readonly int[] VisualEvolutionMilestones = { 25, 50, 75, 100 };

        public int GetVisualTier(int forgeLevel)
        {
            int tier = 0;
            for (int i = 0; i < VisualEvolutionMilestones.Length; i++)
            {
                if (forgeLevel >= VisualEvolutionMilestones[i])
                    tier = i + 1;
            }
            return tier;
        }
    }
}
