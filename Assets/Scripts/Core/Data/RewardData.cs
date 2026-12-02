namespace MagicLegends.Core.Data
{
    [System.Serializable]
    public struct ItemReward
    {
        public string itemId;
        public int quantity;
    }

    [System.Serializable]
    public class RewardData
    {
        public long gold;
        public long manaStones;
        public int accountExp;
        public ItemReward[] items;
    }
}
