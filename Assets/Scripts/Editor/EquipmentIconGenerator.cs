#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MagicLegends.Editor
{
    public static class EquipmentIconGenerator
    {
        private const int Size = 128;
        private const int BorderWidth = 6;

        private static readonly Color Gold = new Color(0.906f, 0.765f, 0.416f);
        private static readonly Color Silver = new Color(0.690f, 0.745f, 0.773f);
        private static readonly Color Brown = new Color(0.553f, 0.431f, 0.388f);
        private static readonly Color Purple = new Color(0.612f, 0.153f, 0.690f);
        private static readonly Color RedFist = new Color(0.898f, 0.224f, 0.208f);
        private static readonly Color BlueShield = new Color(0.129f, 0.588f, 0.953f);
        private static readonly Color GreenHeart = new Color(0.298f, 0.686f, 0.314f);

        private static readonly string[] SlotNames = { "Arme", "Armure", "Casque", "Bottes", "Accessoire", "Amulette" };
        private static readonly string[] RarityNames = { "N", "UC", "R", "SR", "SSR", "SSRPlus", "UR", "LR" };
        private static readonly Color[] RarityColors =
        {
            new Color(0.620f, 0.620f, 0.620f), // N gray
            new Color(0.298f, 0.686f, 0.314f), // UC green
            new Color(0.129f, 0.588f, 0.953f), // R blue
            new Color(0.612f, 0.153f, 0.690f), // SR purple
            new Color(1f, 0.843f, 0f),          // SSR gold
            new Color(1f, 0.596f, 0f),          // SSR+ orange
            new Color(0.957f, 0.263f, 0.212f),  // UR red
            Color.white                          // LR rainbow (special)
        };

        [MenuItem("Magic Legends/Generate Equipment Icons")]
        public static void GenerateAll()
        {
            string basePath = "Assets/Art/UI/Generated/Equipment";
            Directory.CreateDirectory(basePath);

            for (int slot = 0; slot < SlotNames.Length; slot++)
            {
                var baseTex = CreateSlotIcon(slot);

                for (int r = 0; r < RarityNames.Length; r++)
                {
                    var tex = DuplicateTexture(baseTex);
                    ApplyRarityBorder(tex, r);
                    SaveTexture(tex, $"{basePath}/{SlotNames[slot]}_{RarityNames[r]}.png");
                    Object.DestroyImmediate(tex);
                }
                Object.DestroyImmediate(baseTex);
            }

            GenerateRelicIcon("Relic_Attack", RedFist, DrawFist, basePath);
            GenerateRelicIcon("Relic_Defense", BlueShield, DrawShieldEmblem, basePath);
            GenerateRelicIcon("Relic_Support", GreenHeart, DrawHeart, basePath);

            AssetDatabase.Refresh();
            Debug.Log($"[EquipmentIconGenerator] Généré {SlotNames.Length * RarityNames.Length + 3} icônes dans {basePath}");
        }

        private static Texture2D CreateSlotIcon(int slot)
        {
            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            ClearTexture(tex, new Color(0.063f, 0.106f, 0.094f, 0.8f));

            switch (slot)
            {
                case 0: DrawSword(tex, Gold); break;
                case 1: DrawChestplate(tex, Silver); break;
                case 2: DrawHelmet(tex, Silver); break;
                case 3: DrawBoot(tex, Brown); break;
                case 4: DrawRing(tex, Purple); break;
                case 5: DrawAmulet(tex, Gold); break;
            }

            tex.Apply();
            return tex;
        }

        private static void DrawSword(Texture2D tex, Color col)
        {
            int cx = Size / 2;
            // Blade
            for (int y = 25; y < 100; y++)
            {
                int halfW = Mathf.Max(1, (int)(4f * (1f - (y - 25) / 75f) + 2));
                for (int x = cx - halfW; x <= cx + halfW; x++)
                    if (x >= 0 && x < Size) tex.SetPixel(x, y, col);
            }
            // Guard
            for (int x = cx - 14; x <= cx + 14; x++)
                for (int y = 22; y < 28; y++)
                    if (x >= 0 && x < Size) tex.SetPixel(x, y, col * 0.8f);
            // Handle
            for (int y = 10; y < 23; y++)
                for (int x = cx - 3; x <= cx + 3; x++)
                    tex.SetPixel(x, y, col * 0.6f);
            // Pommel
            FillCircle(tex, cx, 8, 5, col * 0.9f);
        }

        private static void DrawChestplate(Texture2D tex, Color col)
        {
            int cx = Size / 2;
            // Shoulders
            for (int y = 70; y < 95; y++)
            {
                float t = (y - 70f) / 25f;
                int halfW = (int)(30 * (1f - t * 0.3f));
                for (int x = cx - halfW; x <= cx + halfW; x++)
                    if (x >= 0 && x < Size) tex.SetPixel(x, y, col);
            }
            // Body
            for (int y = 30; y <= 70; y++)
            {
                float t = (y - 30f) / 40f;
                int halfW = (int)(18 + 10 * t);
                for (int x = cx - halfW; x <= cx + halfW; x++)
                    if (x >= 0 && x < Size) tex.SetPixel(x, y, col * (0.85f + 0.15f * t));
            }
            // Neckline
            FillCircle(tex, cx, 90, 8, new Color(0.063f, 0.106f, 0.094f));
        }

        private static void DrawHelmet(Texture2D tex, Color col)
        {
            int cx = Size / 2;
            // Dome
            for (int y = 45; y < 105; y++)
            {
                float t = (y - 45f) / 60f;
                int r = (int)(28 * Mathf.Sin(t * Mathf.PI * 0.5f + 0.3f));
                for (int x = cx - r; x <= cx + r; x++)
                    if (x >= 0 && x < Size) tex.SetPixel(x, y, col);
            }
            // Visor slit
            for (int x = cx - 18; x <= cx + 18; x++)
                for (int y = 55; y < 60; y++)
                    tex.SetPixel(x, y, new Color(0.1f, 0.1f, 0.1f));
            // Brim
            for (int x = cx - 30; x <= cx + 30; x++)
                for (int y = 42; y < 48; y++)
                    if (x >= 0 && x < Size) tex.SetPixel(x, y, col * 0.8f);
        }

        private static void DrawBoot(Texture2D tex, Color col)
        {
            int cx = Size / 2 - 5;
            // Shaft
            for (int y = 45; y < 90; y++)
            {
                int halfW = 12;
                for (int x = cx - halfW; x <= cx + halfW; x++)
                    if (x >= 0 && x < Size) tex.SetPixel(x, y, col);
            }
            // Toe
            for (int y = 25; y < 48; y++)
            {
                int left = cx - 12;
                int right = cx + 20;
                for (int x = left; x <= right; x++)
                    if (x >= 0 && x < Size) tex.SetPixel(x, y, col * 0.9f);
            }
            // Sole
            for (int x = cx - 14; x <= cx + 22; x++)
                for (int y = 22; y < 27; y++)
                    if (x >= 0 && x < Size) tex.SetPixel(x, y, col * 0.5f);
        }

        private static void DrawRing(Texture2D tex, Color col)
        {
            int cx = Size / 2, cy = Size / 2 - 5;
            // Ring band
            for (int a = 0; a < 360; a++)
            {
                float rad = a * Mathf.Deg2Rad;
                for (float r = 18; r < 25; r += 0.5f)
                {
                    int px = cx + (int)(r * Mathf.Cos(rad));
                    int py = cy + (int)(r * Mathf.Sin(rad));
                    if (px >= 0 && px < Size && py >= 0 && py < Size)
                        tex.SetPixel(px, py, Gold * 0.8f);
                }
            }
            // Gem on top
            FillCircle(tex, cx, cy + 28, 10, col);
            FillCircle(tex, cx + 2, cy + 30, 4, Color.white * 0.7f);
        }

        private static void DrawAmulet(Texture2D tex, Color col)
        {
            int cx = Size / 2;
            // Chain
            for (int y = 75; y < 105; y++)
            {
                float t = (y - 75f) / 30f;
                int xOff = (int)(20 * (1f - t));
                tex.SetPixel(cx - xOff, y, col * 0.6f);
                tex.SetPixel(cx + xOff, y, col * 0.6f);
                tex.SetPixel(cx - xOff + 1, y, col * 0.6f);
                tex.SetPixel(cx + xOff - 1, y, col * 0.6f);
            }
            // Teardrop pendant
            for (int y = 30; y < 78; y++)
            {
                float t = (y - 30f) / 48f;
                int r = (int)(16 * Mathf.Sin(t * Mathf.PI));
                for (int x = cx - r; x <= cx + r; x++)
                    if (x >= 0 && x < Size) tex.SetPixel(x, y, col);
            }
            FillCircle(tex, cx, 42, 5, Color.white * 0.5f);
        }

        private static void DrawFist(Texture2D tex, Color col)
        {
            int cx = Size / 2, cy = Size / 2;
            // Palm
            for (int y = cy - 18; y < cy + 10; y++)
                for (int x = cx - 15; x <= cx + 12; x++)
                    if (x >= 0 && x < Size && y >= 0 && y < Size) tex.SetPixel(x, y, col);
            // Fingers (4 bumps)
            for (int f = 0; f < 4; f++)
                FillCircle(tex, cx - 12 + f * 8, cy + 16, 5, col);
            // Thumb
            FillCircle(tex, cx + 16, cy - 4, 6, col * 0.9f);
        }

        private static void DrawShieldEmblem(Texture2D tex, Color col)
        {
            int cx = Size / 2, cy = Size / 2;
            // Shield shape: wide top, pointed bottom
            for (int y = cy - 25; y < cy + 30; y++)
            {
                float t = (y - (cy - 25f)) / 55f;
                int halfW = (int)(25 * (1f - t * t));
                for (int x = cx - halfW; x <= cx + halfW; x++)
                    if (x >= 0 && x < Size && y >= 0 && y < Size) tex.SetPixel(x, y, col);
            }
            // Cross on shield
            Color dark = col * 0.6f;
            for (int x = cx - 2; x <= cx + 2; x++)
                for (int y = cy - 15; y < cy + 15; y++)
                    if (y >= 0 && y < Size) tex.SetPixel(x, y, dark);
            for (int x = cx - 12; x <= cx + 12; x++)
                for (int y = cy - 2; y <= cy + 2; y++)
                    tex.SetPixel(x, y, dark);
        }

        private static void DrawHeart(Texture2D tex, Color col)
        {
            int cx = Size / 2, cy = Size / 2;
            FillCircle(tex, cx - 10, cy + 8, 14, col);
            FillCircle(tex, cx + 10, cy + 8, 14, col);
            // Bottom triangle
            for (int y = cy - 20; y < cy + 6; y++)
            {
                float t = (cy + 6f - y) / 26f;
                int halfW = (int)(24 * (1f - t));
                for (int x = cx - halfW; x <= cx + halfW; x++)
                    if (x >= 0 && x < Size && y >= 0 && y < Size) tex.SetPixel(x, y, col);
            }
        }

        private static void GenerateRelicIcon(string name, Color bgTint, System.Action<Texture2D, Color> drawFunc, string basePath)
        {
            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            ClearTexture(tex, new Color(0.063f, 0.106f, 0.094f, 0.8f));
            drawFunc(tex, bgTint);
            ApplyRarityBorder(tex, 4); // SSR gold border by default for relics
            tex.Apply();
            SaveTexture(tex, $"{basePath}/{name}.png");
            Object.DestroyImmediate(tex);
        }

        private static void ApplyRarityBorder(Texture2D tex, int rarityIndex)
        {
            bool isLR = rarityIndex == 7;
            Color borderCol = RarityColors[rarityIndex];

            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    bool isBorder = x < BorderWidth || x >= Size - BorderWidth ||
                                    y < BorderWidth || y >= Size - BorderWidth;
                    if (!isBorder) continue;

                    if (isLR)
                    {
                        float hue = ((x + y) / (float)(Size * 2)) % 1f;
                        borderCol = Color.HSVToRGB(hue, 0.8f, 1f);
                    }
                    tex.SetPixel(x, y, borderCol);
                }
            }
        }

        private static void ClearTexture(Texture2D tex, Color col)
        {
            var pixels = new Color32[tex.width * tex.height];
            Color32 c32 = col;
            for (int i = 0; i < pixels.Length; i++) pixels[i] = c32;
            tex.SetPixels32(pixels);
        }

        private static Texture2D DuplicateTexture(Texture2D source)
        {
            var tex = new Texture2D(source.width, source.height, source.format, false);
            tex.SetPixels32(source.GetPixels32());
            tex.Apply();
            return tex;
        }

        private static void FillCircle(Texture2D tex, int cx, int cy, int radius, Color col)
        {
            int r2 = radius * radius;
            for (int y = cy - radius; y <= cy + radius; y++)
                for (int x = cx - radius; x <= cx + radius; x++)
                    if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r2 &&
                        x >= 0 && x < tex.width && y >= 0 && y < tex.height)
                        tex.SetPixel(x, y, col);
        }

        private static void SaveTexture(Texture2D tex, string path)
        {
            var pngData = tex.EncodeToPNG();
            File.WriteAllBytes(path, pngData);
            AssetDatabase.ImportAsset(path);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 100;
                importer.filterMode = FilterMode.Bilinear;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
        }
    }
}
#endif
