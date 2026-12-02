using UnityEngine;
using UnityEditor;
using System.IO;

namespace MagicLegends.Editor
{
    public static class UITextureGenerator
    {
        const string OutputRoot = "Assets/Art/UI/Generated";

        [MenuItem("Magic Legends/Generate UI Textures")]
        public static void GenerateAll()
        {
            EnsureDirectory(OutputRoot);
            EnsureDirectory(OutputRoot + "/Icons/Class");
            EnsureDirectory(OutputRoot + "/Icons/Nature");
            EnsureDirectory(OutputRoot + "/Icons/Currency");
            EnsureDirectory(OutputRoot + "/Icons/Star");
            EnsureDirectory(OutputRoot + "/Frames");
            EnsureDirectory(OutputRoot + "/Backgrounds");
            EnsureDirectory(OutputRoot + "/Portraits");
            EnsureDirectory(OutputRoot + "/Bars");

            GenerateLogo();
            GenerateClassIcons();
            GenerateNatureIcons();
            GenerateRarityFrames();
            GenerateStarIcons();
            GenerateUIBackgrounds();
            GenerateCurrencyIcons();
            GenerateHPBar();
            GenerateHeroPortraits();

            AssetDatabase.Refresh();
            Debug.Log("[MagicLegends] All UI textures generated in " + OutputRoot);
        }

        // ── Drawing Primitives ──────────────────────────────────────────

        static Color32[] CreateBuffer(int w, int h, Color32 fill)
        {
            var buf = new Color32[w * h];
            for (int i = 0; i < buf.Length; i++) buf[i] = fill;
            return buf;
        }

        static void SetPixelSafe(Color32[] buf, int w, int h, int x, int y, Color32 c)
        {
            if (x >= 0 && x < w && y >= 0 && y < h)
                buf[y * w + x] = c;
        }

        static void SetPixelBlend(Color32[] buf, int w, int h, int x, int y, Color32 c)
        {
            if (x < 0 || x >= w || y < 0 || y >= h) return;
            int idx = y * w + x;
            float a = c.a / 255f;
            if (a <= 0f) return;
            if (a >= 1f) { buf[idx] = c; return; }
            Color32 dst = buf[idx];
            buf[idx] = new Color32(
                (byte)(dst.r + (c.r - dst.r) * a),
                (byte)(dst.g + (c.g - dst.g) * a),
                (byte)(dst.b + (c.b - dst.b) * a),
                (byte)Mathf.Min(255, dst.a + c.a)
            );
        }

        static void FillCircle(Color32[] buf, int w, int h, float cx, float cy, float r, Color32 c)
        {
            int x0 = Mathf.Max(0, (int)(cx - r - 1));
            int x1 = Mathf.Min(w - 1, (int)(cx + r + 1));
            int y0 = Mathf.Max(0, (int)(cy - r - 1));
            int y1 = Mathf.Min(h - 1, (int)(cy + r + 1));
            float r2 = r * r;
            for (int py = y0; py <= y1; py++)
                for (int px = x0; px <= x1; px++)
                {
                    float dx = px - cx, dy = py - cy;
                    if (dx * dx + dy * dy <= r2)
                        SetPixelSafe(buf, w, h, px, py, c);
                }
        }

        static void FillCircleBlend(Color32[] buf, int w, int h, float cx, float cy, float r, Color32 c)
        {
            int x0 = Mathf.Max(0, (int)(cx - r - 1));
            int x1 = Mathf.Min(w - 1, (int)(cx + r + 1));
            int y0 = Mathf.Max(0, (int)(cy - r - 1));
            int y1 = Mathf.Min(h - 1, (int)(cy + r + 1));
            float r2 = r * r;
            for (int py = y0; py <= y1; py++)
                for (int px = x0; px <= x1; px++)
                {
                    float dx = px - cx, dy = py - cy;
                    if (dx * dx + dy * dy <= r2)
                        SetPixelBlend(buf, w, h, px, py, c);
                }
        }

        static void FillRing(Color32[] buf, int w, int h, float cx, float cy, float rOuter, float rInner, Color32 c)
        {
            int x0 = Mathf.Max(0, (int)(cx - rOuter - 1));
            int x1 = Mathf.Min(w - 1, (int)(cx + rOuter + 1));
            int y0 = Mathf.Max(0, (int)(cy - rOuter - 1));
            int y1 = Mathf.Min(h - 1, (int)(cy + rOuter + 1));
            float ro2 = rOuter * rOuter, ri2 = rInner * rInner;
            for (int py = y0; py <= y1; py++)
                for (int px = x0; px <= x1; px++)
                {
                    float dx = px - cx, dy = py - cy;
                    float d2 = dx * dx + dy * dy;
                    if (d2 <= ro2 && d2 >= ri2)
                        SetPixelSafe(buf, w, h, px, py, c);
                }
        }

        static void FillRect(Color32[] buf, int w, int h, int rx, int ry, int rw, int rh, Color32 c)
        {
            for (int py = ry; py < ry + rh; py++)
                for (int px = rx; px < rx + rw; px++)
                    SetPixelSafe(buf, w, h, px, py, c);
        }

        static void FillRoundedRect(Color32[] buf, int w, int h, int rx, int ry, int rw, int rh, int rad, Color32 c)
        {
            for (int py = ry; py < ry + rh; py++)
                for (int px = rx; px < rx + rw; px++)
                {
                    int lx = px - rx, ly = py - ry;
                    bool inside = true;
                    if (lx < rad && ly < rad)
                        inside = (lx - rad) * (lx - rad) + (ly - rad) * (ly - rad) <= rad * rad;
                    else if (lx >= rw - rad && ly < rad)
                        inside = (lx - (rw - rad - 1)) * (lx - (rw - rad - 1)) + (ly - rad) * (ly - rad) <= rad * rad;
                    else if (lx < rad && ly >= rh - rad)
                        inside = (lx - rad) * (lx - rad) + (ly - (rh - rad - 1)) * (ly - (rh - rad - 1)) <= rad * rad;
                    else if (lx >= rw - rad && ly >= rh - rad)
                        inside = (lx - (rw - rad - 1)) * (lx - (rw - rad - 1)) + (ly - (rh - rad - 1)) * (ly - (rh - rad - 1)) <= rad * rad;
                    if (inside)
                        SetPixelSafe(buf, w, h, px, py, c);
                }
        }

        static void FillRoundedRectBorder(Color32[] buf, int w, int h, int rx, int ry, int rw, int rh, int rad, int thickness, Color32 c)
        {
            FillRoundedRect(buf, w, h, rx, ry, rw, rh, rad, c);
            Color32 clear = new Color32(0, 0, 0, 0);
            FillRoundedRect(buf, w, h, rx + thickness, ry + thickness, rw - thickness * 2, rh - thickness * 2, Mathf.Max(0, rad - thickness), clear);
        }

        static void FillDiamond(Color32[] buf, int w, int h, float cx, float cy, float hw, float hh, Color32 c)
        {
            int x0 = Mathf.Max(0, (int)(cx - hw));
            int x1 = Mathf.Min(w - 1, (int)(cx + hw));
            int y0 = Mathf.Max(0, (int)(cy - hh));
            int y1 = Mathf.Min(h - 1, (int)(cy + hh));
            for (int py = y0; py <= y1; py++)
                for (int px = x0; px <= x1; px++)
                {
                    float nx = Mathf.Abs(px - cx) / hw;
                    float ny = Mathf.Abs(py - cy) / hh;
                    if (nx + ny <= 1f)
                        SetPixelSafe(buf, w, h, px, py, c);
                }
        }

        static void FillStar(Color32[] buf, int w, int h, float cx, float cy, float rOuter, float rInner, int points, Color32 c)
        {
            int x0 = Mathf.Max(0, (int)(cx - rOuter - 1));
            int x1 = Mathf.Min(w - 1, (int)(cx + rOuter + 1));
            int y0 = Mathf.Max(0, (int)(cy - rOuter - 1));
            int y1 = Mathf.Min(h - 1, (int)(cy + rOuter + 1));

            float[] sx = new float[points * 2];
            float[] sy = new float[points * 2];
            for (int i = 0; i < points * 2; i++)
            {
                float angle = -Mathf.PI / 2f + i * Mathf.PI / points;
                float r = (i % 2 == 0) ? rOuter : rInner;
                sx[i] = cx + Mathf.Cos(angle) * r;
                sy[i] = cy + Mathf.Sin(angle) * r;
            }

            for (int py = y0; py <= y1; py++)
                for (int px = x0; px <= x1; px++)
                    if (PointInPolygon(px, py, sx, sy))
                        SetPixelSafe(buf, w, h, px, py, c);
        }

        static bool PointInPolygon(float px, float py, float[] polyX, float[] polyY)
        {
            int n = polyX.Length;
            bool inside = false;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                if ((polyY[i] > py) != (polyY[j] > py) &&
                    px < (polyX[j] - polyX[i]) * (py - polyY[i]) / (polyY[j] - polyY[i]) + polyX[i])
                    inside = !inside;
            }
            return inside;
        }

        static void FillTeardrop(Color32[] buf, int w, int h, float cx, float cy, float radius, bool pointUp, Color32 c)
        {
            float tipY = pointUp ? cy - radius * 1.6f : cy + radius * 1.6f;
            int x0 = Mathf.Max(0, (int)(cx - radius - 1));
            int x1 = Mathf.Min(w - 1, (int)(cx + radius + 1));
            int yMin = Mathf.Max(0, (int)(Mathf.Min(cy - radius, tipY) - 1));
            int yMax = Mathf.Min(h - 1, (int)(Mathf.Max(cy + radius, tipY) + 1));

            for (int py = yMin; py <= yMax; py++)
                for (int px = x0; px <= x1; px++)
                {
                    float dx = px - cx, dy = py - cy;
                    float d2 = dx * dx + dy * dy;
                    bool inCircle = d2 <= radius * radius;

                    float t;
                    if (pointUp)
                        t = (cy - py) / (cy - tipY);
                    else
                        t = (py - cy) / (tipY - cy);

                    bool inTriangle = false;
                    if (t > 0 && t <= 1f)
                    {
                        float halfW = radius * (1f - t);
                        inTriangle = Mathf.Abs(dx) <= halfW;
                    }

                    if (inCircle || inTriangle)
                        SetPixelSafe(buf, w, h, px, py, c);
                }
        }

        static void DrawLine(Color32[] buf, int w, int h, int x0, int y0, int x1, int y1, int thickness, Color32 c)
        {
            float dx = x1 - x0, dy = y1 - y0;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < 0.5f) { SetPixelSafe(buf, w, h, x0, y0, c); return; }
            float nx = -dy / len, ny = dx / len;
            int steps = (int)(len + 1);
            float halfT = thickness / 2f;
            for (int s = 0; s <= steps; s++)
            {
                float t = s / len;
                float px = x0 + dx * t;
                float py = y0 + dy * t;
                for (int ti = -(int)halfT - 1; ti <= (int)halfT + 1; ti++)
                {
                    int fx = (int)(px + nx * ti);
                    int fy = (int)(py + ny * ti);
                    if (Mathf.Abs(ti) <= halfT)
                        SetPixelSafe(buf, w, h, fx, fy, c);
                }
            }
        }

        static void FillHexagon(Color32[] buf, int w, int h, float cx, float cy, float r, Color32 c)
        {
            float[] hx = new float[6], hy = new float[6];
            for (int i = 0; i < 6; i++)
            {
                float angle = Mathf.PI / 6f + i * Mathf.PI / 3f;
                hx[i] = cx + Mathf.Cos(angle) * r;
                hy[i] = cy + Mathf.Sin(angle) * r;
            }
            int x0 = Mathf.Max(0, (int)(cx - r - 1));
            int x1 = Mathf.Min(w - 1, (int)(cx + r + 1));
            int y0 = Mathf.Max(0, (int)(cy - r - 1));
            int y1 = Mathf.Min(h - 1, (int)(cy + r + 1));
            for (int py = y0; py <= y1; py++)
                for (int px = x0; px <= x1; px++)
                    if (PointInPolygon(px, py, hx, hy))
                        SetPixelSafe(buf, w, h, px, py, c);
        }

        static void AddRadialGlow(Color32[] buf, int w, int h, float cx, float cy, float rStart, float rEnd, Color32 c)
        {
            int x0 = Mathf.Max(0, (int)(cx - rEnd - 1));
            int x1 = Mathf.Min(w - 1, (int)(cx + rEnd + 1));
            int y0 = Mathf.Max(0, (int)(cy - rEnd - 1));
            int y1 = Mathf.Min(h - 1, (int)(cy + rEnd + 1));
            for (int py = y0; py <= y1; py++)
                for (int px = x0; px <= x1; px++)
                {
                    float dx = px - cx, dy = py - cy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d >= rStart && d <= rEnd)
                    {
                        float t = 1f - (d - rStart) / (rEnd - rStart);
                        byte a = (byte)(c.a * t * t);
                        SetPixelBlend(buf, w, h, px, py, new Color32(c.r, c.g, c.b, a));
                    }
                }
        }

        static void AddNoise(Color32[] buf, int w, int h, int amount)
        {
            System.Random rng = new System.Random(42);
            for (int i = 0; i < buf.Length; i++)
            {
                int noise = rng.Next(-amount, amount + 1);
                buf[i] = new Color32(
                    (byte)Mathf.Clamp(buf[i].r + noise, 0, 255),
                    (byte)Mathf.Clamp(buf[i].g + noise, 0, 255),
                    (byte)Mathf.Clamp(buf[i].b + noise, 0, 255),
                    buf[i].a
                );
            }
        }

        // ── Silhouette drawing helpers ──────────────────────────────────

        static void DrawKnightSilhouette(Color32[] buf, int w, int h, Color32 c)
        {
            float cx = w / 2f, baseY = h * 0.85f;
            FillCircle(buf, w, h, cx, h * 0.22f, w * 0.12f, c);
            FillRect(buf, w, h, (int)(cx - w * 0.06f), (int)(h * 0.15f), (int)(w * 0.12f), (int)(h * 0.08f), c);
            FillRect(buf, w, h, (int)(cx - w * 0.1f), (int)(h * 0.33f), (int)(w * 0.2f), (int)(h * 0.3f), c);
            FillRect(buf, w, h, (int)(cx - w * 0.2f), (int)(h * 0.35f), (int)(w * 0.4f), (int)(h * 0.08f), c);
            FillRect(buf, w, h, (int)(cx - w * 0.08f), (int)(h * 0.63f), (int)(w * 0.06f), (int)(h * 0.22f), c);
            FillRect(buf, w, h, (int)(cx + w * 0.02f), (int)(h * 0.63f), (int)(w * 0.06f), (int)(h * 0.22f), c);
        }

        static void DrawHealerSilhouette(Color32[] buf, int w, int h, Color32 c)
        {
            float cx = w / 2f;
            FillCircle(buf, w, h, cx, h * 0.22f, w * 0.11f, c);
            FillDiamond(buf, w, h, cx, h * 0.5f, w * 0.18f, h * 0.22f, c);
            FillRect(buf, w, h, (int)(cx - w * 0.03f), (int)(h * 0.4f), (int)(w * 0.06f), (int)(h * 0.12f), c);
            FillRect(buf, w, h, (int)(cx - w * 0.06f), (int)(h * 0.44f), (int)(w * 0.12f), (int)(h * 0.04f), c);
            FillRect(buf, w, h, (int)(cx - w * 0.12f), (int)(h * 0.72f), (int)(w * 0.24f), (int)(h * 0.06f), c);
        }

        static void DrawMageSilhouette(Color32[] buf, int w, int h, Color32 c)
        {
            float cx = w / 2f;
            FillCircle(buf, w, h, cx, h * 0.25f, w * 0.1f, c);
            int hatX0 = (int)(cx - w * 0.15f), hatX1 = (int)(cx + w * 0.15f);
            for (int y = (int)(h * 0.05f); y < (int)(h * 0.2f); y++)
            {
                float t = (y - h * 0.05f) / (h * 0.15f);
                int halfW = (int)(w * 0.02f + t * w * 0.13f);
                FillRect(buf, w, h, (int)(cx - halfW), y, halfW * 2, 1, c);
            }
            FillRect(buf, w, h, (int)(cx - w * 0.12f), (int)(h * 0.35f), (int)(w * 0.24f), (int)(h * 0.3f), c);
            FillRect(buf, w, h, (int)(cx - w * 0.07f), (int)(h * 0.65f), (int)(w * 0.05f), (int)(h * 0.2f), c);
            FillRect(buf, w, h, (int)(cx + w * 0.02f), (int)(h * 0.65f), (int)(w * 0.05f), (int)(h * 0.2f), c);
        }

        static void DrawAssassinSilhouette(Color32[] buf, int w, int h, Color32 c)
        {
            float cx = w / 2f;
            FillCircle(buf, w, h, cx, h * 0.22f, w * 0.09f, c);
            FillRect(buf, w, h, (int)(cx - w * 0.08f), (int)(h * 0.3f), (int)(w * 0.16f), (int)(h * 0.25f), c);
            DrawLine(buf, w, h, (int)(cx + w * 0.08f), (int)(h * 0.35f), (int)(cx + w * 0.22f), (int)(h * 0.25f), 3, c);
            FillRect(buf, w, h, (int)(cx - w * 0.06f), (int)(h * 0.55f), (int)(w * 0.04f), (int)(h * 0.25f), c);
            FillRect(buf, w, h, (int)(cx + w * 0.02f), (int)(h * 0.55f), (int)(w * 0.04f), (int)(h * 0.25f), c);
        }

        static void DrawFighterSilhouette(Color32[] buf, int w, int h, Color32 c)
        {
            float cx = w / 2f;
            FillCircle(buf, w, h, cx, h * 0.22f, w * 0.1f, c);
            FillRect(buf, w, h, (int)(cx - w * 0.14f), (int)(h * 0.32f), (int)(w * 0.28f), (int)(h * 0.28f), c);
            FillRect(buf, w, h, (int)(cx - w * 0.24f), (int)(h * 0.34f), (int)(w * 0.48f), (int)(h * 0.06f), c);
            FillCircle(buf, w, h, cx - w * 0.24f, h * 0.37f, w * 0.05f, c);
            FillCircle(buf, w, h, cx + w * 0.24f, h * 0.37f, w * 0.05f, c);
            FillRect(buf, w, h, (int)(cx - w * 0.08f), (int)(h * 0.6f), (int)(w * 0.06f), (int)(h * 0.22f), c);
            FillRect(buf, w, h, (int)(cx + w * 0.02f), (int)(h * 0.6f), (int)(w * 0.06f), (int)(h * 0.22f), c);
        }

        // ── Texture save/import ─────────────────────────────────────────

        static void SaveTexture(Color32[] buf, int w, int h, string assetPath)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.SetPixels32(buf);
            tex.Apply();
            string fullPath = Path.Combine(Application.dataPath, "..", assetPath);
            File.WriteAllBytes(fullPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            SetSpriteImportSettings(assetPath);
        }

        static void SetSpriteImportSettings(string assetPath)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }

        static void EnsureDirectory(string assetPath)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", assetPath);
            if (!Directory.Exists(fullPath))
                Directory.CreateDirectory(fullPath);
        }

        // ── Generators ──────────────────────────────────────────────────

        static readonly Color32 Emerald = new Color32(0x16, 0x3B, 0x2D, 255);
        static readonly Color32 DarkBG = new Color32(0x10, 0x1B, 0x18, 255);
        static readonly Color32 Gold = new Color32(0xE7, 0xC3, 0x6A, 255);
        static readonly Color32 Accent = new Color32(0x39, 0xD9, 0x8A, 255);
        static readonly Color32 Transparent = new Color32(0, 0, 0, 0);

        static void GenerateLogo()
        {
            int s = 512;
            var buf = CreateBuffer(s, s, DarkBG);

            float cx = s / 2f, cy = s / 2f;
            float leafHW = s * 0.1f, leafHH = s * 0.22f;
            float offset = s * 0.1f;

            FillDiamond(buf, s, s, cx, cy - offset, leafHW, leafHH, Emerald);
            FillDiamond(buf, s, s, cx - offset * 0.87f, cy + offset * 0.5f, leafHW, leafHH, Emerald);
            FillDiamond(buf, s, s, cx + offset * 0.87f, cy + offset * 0.5f, leafHW, leafHH, Emerald);

            var brightEmerald = new Color32(0x20, 0x55, 0x40, 255);
            FillDiamond(buf, s, s, cx, cy - offset, leafHW * 0.5f, leafHH * 0.5f, brightEmerald);
            FillDiamond(buf, s, s, cx - offset * 0.87f, cy + offset * 0.5f, leafHW * 0.5f, leafHH * 0.5f, brightEmerald);
            FillDiamond(buf, s, s, cx + offset * 0.87f, cy + offset * 0.5f, leafHW * 0.5f, leafHH * 0.5f, brightEmerald);

            AddRadialGlow(buf, s, s, cx, cy, s * 0.15f, s * 0.35f, new Color32(Gold.r, Gold.g, Gold.b, 80));
            FillRing(buf, s, s, cx, cy, s * 0.3f, s * 0.27f, Gold);

            SaveTexture(buf, s, s, OutputRoot + "/logo_placeholder.png");
        }

        static void GenerateClassIcons()
        {
            int s = 128;

            // Tank - Shield
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0x4A, 0x90, 0xD9, 255);
                FillRoundedRect(buf, s, s, 24, 30, 80, 80, 12, c);
                // pointed top
                for (int y = 10; y < 30; y++)
                {
                    float t = (30 - y) / 20f;
                    int hw = (int)(40 * (1f - t));
                    FillRect(buf, s, s, 64 - hw, y, hw * 2, 1, c);
                }
                var highlight = new Color32(0x6A, 0xB0, 0xF9, 255);
                FillRect(buf, s, s, 54, 40, 20, 50, highlight);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Class/icon_class_tank.png");
            }

            // Support - Cross
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0x4C, 0xAF, 0x50, 255);
                FillRect(buf, s, s, 44, 20, 40, 88, c);
                FillRect(buf, s, s, 20, 44, 88, 40, c);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Class/icon_class_support.png");
            }

            // Mage - Orb
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0x9C, 0x27, 0xB0, 255);
                FillCircle(buf, s, s, 64, 64, 46, c);
                var inner = new Color32(0xCE, 0x93, 0xD8, 255);
                FillCircle(buf, s, s, 64, 64, 22, inner);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Class/icon_class_mage.png");
            }

            // Assassin - Dagger diamond
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0xE5, 0x39, 0x35, 255);
                FillDiamond(buf, s, s, 64, 64, 18, 52, c);
                var bright = new Color32(0xFF, 0x6B, 0x6B, 255);
                FillDiamond(buf, s, s, 64, 64, 6, 40, bright);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Class/icon_class_assassin.png");
            }

            // Fighter - Fist
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0xFF, 0x98, 0x00, 255);
                FillRoundedRect(buf, s, s, 28, 36, 72, 68, 10, c);
                var bump = new Color32(0xFF, 0xB7, 0x40, 255);
                FillCircle(buf, s, s, 40, 34, 10, bump);
                FillCircle(buf, s, s, 56, 30, 10, bump);
                FillCircle(buf, s, s, 72, 30, 10, bump);
                FillCircle(buf, s, s, 86, 34, 10, bump);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Class/icon_class_fighter.png");
            }
        }

        static void GenerateNatureIcons()
        {
            int s = 96;

            // Fire - flame teardrop up
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0xFF, 0x57, 0x22, 255);
                FillTeardrop(buf, s, s, 48, 52, 24, true, c);
                var inner = new Color32(0xFF, 0xC1, 0x07, 200);
                FillTeardrop(buf, s, s, 48, 56, 12, true, inner);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Nature/icon_nature_fire.png");
            }

            // Water - droplet down
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0x21, 0x96, 0xF3, 255);
                FillTeardrop(buf, s, s, 48, 44, 24, false, c);
                var highlight = new Color32(0x90, 0xCA, 0xF9, 180);
                FillCircle(buf, s, s, 42, 54, 8, highlight);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Nature/icon_nature_water.png");
            }

            // Wind - 3 curved lines (approximated as arcs)
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0x00, 0xBC, 0xD4, 255);
                for (int line = 0; line < 3; line++)
                {
                    float cy = 28 + line * 18;
                    float startX = 16 + line * 4;
                    float endX = 80 - line * 4;
                    for (float x = startX; x <= endX; x += 0.5f)
                    {
                        float t = (x - startX) / (endX - startX);
                        float y = cy + Mathf.Sin(t * Mathf.PI) * (8 - line * 2);
                        FillCircle(buf, s, s, x, y, 2.5f, c);
                    }
                }
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Nature/icon_nature_wind.png");
            }

            // Earth - crystal diamond
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0x79, 0x55, 0x48, 255);
                FillDiamond(buf, s, s, 48, 48, 30, 36, c);
                var highlight = new Color32(0xA1, 0x88, 0x7F, 255);
                FillDiamond(buf, s, s, 48, 42, 12, 18, highlight);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Nature/icon_nature_earth.png");
            }

            // Light - 8-pointed starburst
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0xFF, 0xC1, 0x07, 255);
                FillStar(buf, s, s, 48, 48, 36, 14, 8, c);
                var inner = new Color32(0xFF, 0xF8, 0xE1, 255);
                FillCircle(buf, s, s, 48, 48, 12, inner);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Nature/icon_nature_light.png");
            }

            // Dark - crescent moon
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0x4A, 0x14, 0x8C, 255);
                FillCircle(buf, s, s, 48, 48, 32, c);
                FillCircle(buf, s, s, 60, 42, 28, Transparent);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Nature/icon_nature_dark.png");
            }
        }

        static void GenerateRarityFrames()
        {
            int w = 256, h = 320;
            var rarities = new (string name, Color32 color)[]
            {
                ("N", new Color32(0x9E, 0x9E, 0x9E, 255)),
                ("UC", new Color32(0x4C, 0xAF, 0x50, 255)),
                ("R", new Color32(0x21, 0x96, 0xF3, 255)),
                ("SR", new Color32(0x9C, 0x27, 0xB0, 255)),
                ("SSR", new Color32(0xFF, 0xD7, 0x00, 255)),
                ("SSRPlus", new Color32(0xFF, 0x98, 0x00, 255)),
                ("UR", new Color32(0xF4, 0x43, 0x36, 255)),
                ("LR", new Color32(0xFF, 0x69, 0xB4, 255)),
            };

            foreach (var (name, color) in rarities)
            {
                var buf = CreateBuffer(w, h, Transparent);
                FillRoundedRectBorder(buf, w, h, 0, 0, w, h, 16, 12, color);

                // inner glow
                var glow = new Color32(color.r, color.g, color.b, 40);
                FillRoundedRectBorder(buf, w, h, 12, 12, w - 24, h - 24, 8, 8, glow);

                // LR shimmer dots
                if (name == "LR")
                {
                    System.Random rng = new System.Random(123);
                    for (int i = 0; i < 30; i++)
                    {
                        int px = rng.Next(20, w - 20);
                        int py = rng.Next(20, h - 20);
                        byte shimR = (byte)rng.Next(200, 255);
                        byte shimG = (byte)rng.Next(180, 255);
                        byte shimB = (byte)rng.Next(200, 255);
                        FillCircleBlend(buf, w, h, px, py, 3, new Color32(shimR, shimG, shimB, 180));
                    }
                }

                SaveTexture(buf, w, h, OutputRoot + "/Frames/frame_rarity_" + name.ToLower() + ".png");
            }
        }

        static void GenerateStarIcons()
        {
            int s = 64;

            // Yellow star
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0xFF, 0xD7, 0x00, 255);
                FillStar(buf, s, s, 32, 32, 28, 11, 5, c);
                var highlight = new Color32(0xFF, 0xF1, 0x76, 255);
                FillStar(buf, s, s, 32, 30, 14, 6, 5, highlight);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Star/icon_star_yellow.png");
            }

            // Red star
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 c = new Color32(0xF4, 0x43, 0x36, 255);
                FillStar(buf, s, s, 32, 32, 28, 11, 5, c);
                var highlight = new Color32(0xFF, 0x8A, 0x80, 255);
                FillStar(buf, s, s, 32, 30, 14, 6, 5, highlight);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Star/icon_star_red.png");
            }

            // White iridescent star
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 white = new Color32(255, 255, 255, 255);
                FillStar(buf, s, s, 32, 32, 28, 11, 5, white);
                // rainbow edge tint
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        int idx = y * s + x;
                        if (buf[idx].a > 0)
                        {
                            float dx = x - 32f, dy = y - 32f;
                            float d = Mathf.Sqrt(dx * dx + dy * dy);
                            if (d > 16)
                            {
                                float angle = Mathf.Atan2(dy, dx);
                                float t = (angle + Mathf.PI) / (2 * Mathf.PI);
                                Color rainbow = Color.HSVToRGB(t, 0.4f, 1f);
                                float blend = Mathf.Clamp01((d - 16) / 12f) * 0.5f;
                                buf[idx] = new Color32(
                                    (byte)Mathf.Lerp(255, rainbow.r * 255, blend),
                                    (byte)Mathf.Lerp(255, rainbow.g * 255, blend),
                                    (byte)Mathf.Lerp(255, rainbow.b * 255, blend),
                                    255
                                );
                            }
                        }
                    }
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Star/icon_star_iridescent.png");
            }
        }

        static void GenerateUIBackgrounds()
        {
            // Dark panel (repeatable but we save as small texture)
            int s = 32;
            {
                var buf = CreateBuffer(s, s, DarkBG);
                AddNoise(buf, s, s, 3);
                SaveTexture(buf, s, s, OutputRoot + "/Backgrounds/bg_dark_panel.png");
            }

            // Button normal
            {
                var buf = CreateBuffer(s, s, new Color32(0x16, 0x3B, 0x2D, 255));
                AddNoise(buf, s, s, 2);
                SaveTexture(buf, s, s, OutputRoot + "/Backgrounds/bg_button_normal.png");
            }

            // Button hover
            {
                var buf = CreateBuffer(s, s, new Color32(0x1E, 0x4D, 0x3A, 255));
                AddNoise(buf, s, s, 2);
                SaveTexture(buf, s, s, OutputRoot + "/Backgrounds/bg_button_hover.png");
            }

            // Button pressed
            {
                var buf = CreateBuffer(s, s, new Color32(0x0E, 0x2A, 0x1E, 255));
                AddNoise(buf, s, s, 2);
                SaveTexture(buf, s, s, OutputRoot + "/Backgrounds/bg_button_pressed.png");
            }
        }

        static void GenerateCurrencyIcons()
        {
            int s = 96;

            // Gold coin
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 gold = new Color32(0xFF, 0xD7, 0x00, 255);
                Color32 darkGold = new Color32(0xCC, 0xA0, 0x00, 255);
                FillCircle(buf, s, s, 48, 48, 38, gold);
                FillRing(buf, s, s, 48, 48, 38, 34, darkGold);
                FillCircle(buf, s, s, 48, 48, 28, darkGold);
                FillCircle(buf, s, s, 48, 48, 24, gold);
                // "G" approximation: a C-shape + horizontal bar
                Color32 letter = new Color32(0x8B, 0x6E, 0x00, 255);
                FillRing(buf, s, s, 48, 48, 16, 11, letter);
                FillRect(buf, s, s, 48, 44, 14, 4, Transparent); // cut top-right for C
                FillRect(buf, s, s, 48, 46, 10, 4, letter); // horizontal bar
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Currency/icon_currency_gold.png");
            }

            // Mana stone - blue diamond
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 blue = new Color32(0x42, 0xA5, 0xF5, 255);
                Color32 darkBlue = new Color32(0x1E, 0x88, 0xE5, 255);
                FillDiamond(buf, s, s, 48, 48, 30, 38, darkBlue);
                FillDiamond(buf, s, s, 48, 44, 18, 24, blue);
                var shine = new Color32(0xBB, 0xDE, 0xFB, 200);
                FillDiamond(buf, s, s, 42, 36, 6, 10, shine);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Currency/icon_currency_mana.png");
            }

            // Gem - green hexagon
            {
                var buf = CreateBuffer(s, s, Transparent);
                Color32 green = new Color32(0x39, 0xD9, 0x8A, 255);
                Color32 darkGreen = new Color32(0x2E, 0x7D, 0x32, 255);
                FillHexagon(buf, s, s, 48, 48, 36, darkGreen);
                FillHexagon(buf, s, s, 48, 48, 28, green);
                var shine = new Color32(0xA5, 0xD6, 0xA7, 200);
                FillHexagon(buf, s, s, 42, 42, 10, shine);
                SaveTexture(buf, s, s, OutputRoot + "/Icons/Currency/icon_currency_gem.png");
            }
        }

        static void GenerateHPBar()
        {
            int w = 256, h = 32;
            var buf = CreateBuffer(w, h, new Color32(0x33, 0x33, 0x33, 255));

            // gradient fill (green -> yellow -> red)
            for (int x = 2; x < w - 2; x++)
            {
                float t = (float)(x - 2) / (w - 4);
                Color32 c;
                if (t < 0.5f)
                {
                    float lt = t / 0.5f;
                    c = new Color32(
                        (byte)Mathf.Lerp(0x4C, 0xFF, lt),
                        (byte)Mathf.Lerp(0xAF, 0xEB, lt),
                        (byte)Mathf.Lerp(0x50, 0x3B, lt),
                        255
                    );
                }
                else
                {
                    float lt = (t - 0.5f) / 0.5f;
                    c = new Color32(
                        (byte)Mathf.Lerp(0xFF, 0xF4, lt),
                        (byte)Mathf.Lerp(0xEB, 0x43, lt),
                        (byte)Mathf.Lerp(0x3B, 0x36, lt),
                        255
                    );
                }
                for (int y = 2; y < h - 2; y++)
                    SetPixelSafe(buf, w, h, x, y, c);
            }

            // white border
            Color32 border = new Color32(255, 255, 255, 255);
            for (int x = 0; x < w; x++)
            {
                SetPixelSafe(buf, w, h, x, 0, border);
                SetPixelSafe(buf, w, h, x, h - 1, border);
            }
            for (int y = 0; y < h; y++)
            {
                SetPixelSafe(buf, w, h, 0, y, border);
                SetPixelSafe(buf, w, h, w - 1, y, border);
            }

            SaveTexture(buf, w, h, OutputRoot + "/Bars/hp_bar_gradient.png");
        }

        static void GenerateHeroPortraits()
        {
            int s = 256;
            var heroes = new (string name, Color32 bg, Color32 silhouette, System.Action<Color32[], int, int, Color32> drawSilhouette)[]
            {
                ("aldric",
                    new Color32(0x79, 0x55, 0x48, 255),
                    new Color32(0x9E, 0x9E, 0x9E, 255),
                    DrawKnightSilhouette),
                ("lyria",
                    new Color32(0x21, 0x96, 0xF3, 255),
                    new Color32(0xE0, 0xE0, 0xE0, 255),
                    DrawHealerSilhouette),
                ("zephyr",
                    new Color32(0x00, 0xBC, 0xD4, 255),
                    new Color32(0x9C, 0x27, 0xB0, 255),
                    DrawMageSilhouette),
                ("kael",
                    new Color32(0x4A, 0x14, 0x8C, 255),
                    new Color32(0xE5, 0x39, 0x35, 255),
                    DrawAssassinSilhouette),
                ("ember",
                    new Color32(0xFF, 0x98, 0x00, 255),
                    new Color32(0xFF, 0xEB, 0x3B, 255),
                    DrawFighterSilhouette),
            };

            foreach (var (name, bg, silhouette, draw) in heroes)
            {
                var buf = CreateBuffer(s, s, bg);

                // vignette effect
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        float dx = (x - s / 2f) / (s / 2f);
                        float dy = (y - s / 2f) / (s / 2f);
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        if (d > 0.6f)
                        {
                            float darken = Mathf.Clamp01((d - 0.6f) / 0.6f) * 0.5f;
                            int idx = y * s + x;
                            buf[idx] = new Color32(
                                (byte)(buf[idx].r * (1f - darken)),
                                (byte)(buf[idx].g * (1f - darken)),
                                (byte)(buf[idx].b * (1f - darken)),
                                255
                            );
                        }
                    }

                draw(buf, s, s, silhouette);

                // border
                Color32 borderC = new Color32(0x10, 0x1B, 0x18, 255);
                for (int x = 0; x < s; x++)
                {
                    for (int b = 0; b < 3; b++)
                    {
                        SetPixelSafe(buf, s, s, x, b, borderC);
                        SetPixelSafe(buf, s, s, x, s - 1 - b, borderC);
                    }
                }
                for (int y = 0; y < s; y++)
                {
                    for (int b = 0; b < 3; b++)
                    {
                        SetPixelSafe(buf, s, s, b, y, borderC);
                        SetPixelSafe(buf, s, s, s - 1 - b, y, borderC);
                    }
                }

                SaveTexture(buf, s, s, OutputRoot + "/Portraits/portrait_" + name + ".png");
            }
        }
    }
}
