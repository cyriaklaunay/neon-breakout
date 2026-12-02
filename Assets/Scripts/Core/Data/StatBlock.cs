namespace MagicLegends.Core.Data
{
    [System.Serializable]
    public struct StatBlock
    {
        public long hp;
        public long atk;
        public long def;
        public int vit;
        public int critRate;
        public int critDmg;

        public static StatBlock operator +(StatBlock a, StatBlock b)
        {
            return new StatBlock
            {
                hp = checked(a.hp + b.hp),
                atk = checked(a.atk + b.atk),
                def = checked(a.def + b.def),
                vit = a.vit + b.vit,
                critRate = a.critRate + b.critRate,
                critDmg = a.critDmg + b.critDmg
            };
        }

        public static StatBlock Scale(StatBlock block, long multiplier)
        {
            return new StatBlock
            {
                hp = checked(block.hp * multiplier),
                atk = checked(block.atk * multiplier),
                def = checked(block.def * multiplier),
                vit = block.vit,
                critRate = block.critRate,
                critDmg = block.critDmg
            };
        }
    }
}
