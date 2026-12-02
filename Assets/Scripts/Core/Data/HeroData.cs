namespace MagicLegends.Core.Data
{
    [System.Serializable]
    public class HeroData
    {
        public string id;
        public string nameKey;
        public HeroClass heroClass;
        public Nature nature;
        public Rarity rarity;

        public long baseHP;
        public long baseATK;
        public long baseDEF;
        public int baseVIT;
        public int baseCritRate;
        public int baseCritDmg;

        public string[] skillIds;
        public string passiveId;
        public string auraId;

        public string signatureWeaponId;
        public string grimoireId;

        public int DiscoveryGems
        {
            get
            {
                switch (rarity)
                {
                    case Rarity.N: return 10;
                    case Rarity.UC: return 20;
                    case Rarity.R: return 30;
                    case Rarity.SR: return 40;
                    case Rarity.SSR: return 50;
                    case Rarity.SSRPlus: return 75;
                    case Rarity.UR: return 100;
                    case Rarity.LR: return 150;
                    default: return 0;
                }
            }
        }

        public StatBlock BaseStats
        {
            get
            {
                return new StatBlock
                {
                    hp = baseHP,
                    atk = baseATK,
                    def = baseDEF,
                    vit = baseVIT,
                    critRate = baseCritRate,
                    critDmg = baseCritDmg
                };
            }
        }
    }
}
