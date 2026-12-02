namespace MagicLegends.Core.Data
{
    [System.Serializable]
    public class StageData
    {
        public string id;
        public int chapter;
        public int stageNumber;

        public string[] enemyIds;
        public int[] enemyLevels;

        public long recommendedPower;

        public RewardData firstClearRewards;
        public RewardData repeatRewards;

        public int requiredAccountLevel;

        public bool IsBoss => stageNumber == 20;
        public bool IsMiniBoss => stageNumber == 5 || stageNumber == 10 || stageNumber == 15;

        public string ChapterStageLabel => $"{chapter}-{stageNumber}";
    }
}
