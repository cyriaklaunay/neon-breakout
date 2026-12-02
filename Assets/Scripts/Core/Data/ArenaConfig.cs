using System;

namespace MagicLegends.Core.Data
{
    [Serializable]
    public class ArenaConfig
    {
        public string arenaId;
        public string prefabPath;
        public float ambientIntensity;
        public string mainLightColorHex;
        public float fogDensity;
        public int stageMin;
        public int stageMax;
    }
}
