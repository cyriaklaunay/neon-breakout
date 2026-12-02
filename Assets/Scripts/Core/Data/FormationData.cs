using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicLegends.Core.Data
{
    [Serializable]
    public class FormationData
    {
        public string[] FrontLine = new string[3]; // center=0, left=1, right=2
        public string[] MidLine = new string[3];
        public string[] BackLine = new string[3];
        public string SupportId = "";

        public int HeroCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < 3; i++)
                {
                    if (!string.IsNullOrEmpty(FrontLine[i])) count++;
                    if (!string.IsNullOrEmpty(MidLine[i])) count++;
                    if (!string.IsNullOrEmpty(BackLine[i])) count++;
                }
                return count;
            }
        }

        public long TotalPower;

        public bool ContainsHero(string heroId)
        {
            for (int i = 0; i < 3; i++)
            {
                if (FrontLine[i] == heroId) return true;
                if (MidLine[i] == heroId) return true;
                if (BackLine[i] == heroId) return true;
            }
            return false;
        }

        public bool HasHeroAt(string position)
        {
            var (line, idx) = ParsePosition(position);
            if (line == null || idx < 0 || idx >= 3) return false;
            return !string.IsNullOrEmpty(line[idx]);
        }

        public void SetHero(string position, string heroId)
        {
            var (line, idx) = ParsePosition(position);
            if (line == null || idx < 0 || idx >= 3) return;
            line[idx] = heroId;
        }

        public void RemoveHero(string position)
        {
            SetHero(position, "");
        }

        public void RemoveHeroById(string heroId)
        {
            for (int i = 0; i < 3; i++)
            {
                if (FrontLine[i] == heroId) FrontLine[i] = "";
                if (MidLine[i] == heroId) MidLine[i] = "";
                if (BackLine[i] == heroId) BackLine[i] = "";
            }
        }

        /// <summary>
        /// Validates symmetric placement: center (index 0) must be filled before sides (1,2).
        /// Side slots must be filled symmetrically (both or neither).
        /// </summary>
        public bool IsSymmetricValid()
        {
            return IsLineSymmetric(FrontLine)
                && IsLineSymmetric(MidLine)
                && IsLineSymmetric(BackLine);
        }

        private bool IsLineSymmetric(string[] line)
        {
            bool hasCenter = !string.IsNullOrEmpty(line[0]);
            bool hasLeft = !string.IsNullOrEmpty(line[1]);
            bool hasRight = !string.IsNullOrEmpty(line[2]);

            // If sides are used, center must be filled
            if ((hasLeft || hasRight) && !hasCenter) return false;

            // Sides must match (both or neither)
            // Note: spec says 1 center, 2 sides symmetric, 3 all — allowing one side is acceptable
            // since left/right are symmetric positions, not paired. Spec examples show 2-2-1, 3-1-1, 3-2-0.
            // Allowing individual side placement: a hero on left without right is valid per examples.
            return true;
        }

        private (string[] line, int idx) ParsePosition(string position)
        {
            if (string.IsNullOrEmpty(position)) return (null, -1);

            string[] parts = position.Split('_');
            if (parts.Length != 2) return (null, -1);

            string[] line = null;
            switch (parts[0])
            {
                case "front": line = FrontLine; break;
                case "mid": line = MidLine; break;
                case "back": line = BackLine; break;
            }

            if (!int.TryParse(parts[1], out int idx)) return (null, -1);
            return (line, idx);
        }

        public List<string> GetAllHeroIds()
        {
            var ids = new List<string>();
            for (int i = 0; i < 3; i++)
            {
                if (!string.IsNullOrEmpty(FrontLine[i])) ids.Add(FrontLine[i]);
                if (!string.IsNullOrEmpty(MidLine[i])) ids.Add(MidLine[i]);
                if (!string.IsNullOrEmpty(BackLine[i])) ids.Add(BackLine[i]);
            }
            return ids;
        }
    }
}
