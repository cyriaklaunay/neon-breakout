namespace MagicLegends.Core.Battle
{
    public static class BattleBridge
    {
        public static BattleConfig PendingConfig { get; set; }
        public static string PendingStageId { get; set; }

        public static System.Action<BattleResult, BattleReport> OnBattleFinished;

        public static void Clear()
        {
            PendingConfig = null;
            PendingStageId = null;
        }
    }
}
