namespace MagicLegends.Core.Data
{
    [System.Serializable]
    public class EnemyData
    {
        public string id;
        public string nameKey;
        public HeroClass enemyClass;
        public Nature nature;
        public int baseHP;
        public int baseATK;
        public int baseDEF;
        public int baseVIT;
        public int baseCritRate;
        public int baseCritDmg;
        public string skillT1Id;
        public string skillT2Id;
        public string skillT3Id;
    }
}
