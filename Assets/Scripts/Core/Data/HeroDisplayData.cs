using UnityEngine;

namespace MagicLegends.Core.Data
{
    public struct HeroDisplayData
    {
        public string HeroId;
        public string Name;
        public int Level;
        public int RarityIndex;
        public int YellowStars;
        public int RedStars;
        public int AwakeningStars;
        public bool Owned;
        public Sprite Portrait;
        public Sprite ClassIcon;
        public Sprite NatureIcon;
    }
}
