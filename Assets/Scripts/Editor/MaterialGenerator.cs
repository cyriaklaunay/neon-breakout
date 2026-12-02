using UnityEngine;
using UnityEditor;

namespace MagicLegends.Editor
{
    public class MaterialGenerator : EditorWindow
    {
        [MenuItem("Magic Legends/Générer les matériaux")]
        public static void ShowWindow()
        {
            GetWindow<MaterialGenerator>("ML Matériaux");
        }

        private void OnGUI()
        {
            GUILayout.Label("Générateur de matériaux cel-shading", EditorStyles.boldLabel);
            GUILayout.Space(10);

            if (GUILayout.Button("Créer les matériaux des héros", GUILayout.Height(30)))
                CreateHeroMaterials();

            if (GUILayout.Button("Créer les matériaux de l'arène", GUILayout.Height(30)))
                CreateArenaMaterials();

            if (GUILayout.Button("Créer les matériaux par nature", GUILayout.Height(30)))
                CreateNatureMaterials();

            if (GUILayout.Button("Créer les matériaux par rareté", GUILayout.Height(30)))
                CreateRarityMaterials();

            GUILayout.Space(20);
            if (GUILayout.Button("TOUT CRÉER", GUILayout.Height(40)))
            {
                CreateHeroMaterials();
                CreateArenaMaterials();
                CreateNatureMaterials();
                CreateRarityMaterials();
                Debug.Log("[ML Materials] Tous les matériaux créés.");
            }
        }

        static Shader FindCelShader()
        {
            var shader = Shader.Find("MagicLegends/CelShading");
            if (shader == null)
            {
                Debug.LogWarning("[ML Materials] Shader CelShading introuvable, utilisation de URP/Lit.");
                shader = Shader.Find("Universal Render Pipeline/Lit");
            }
            return shader;
        }

        static Material CreateCelMaterial(string name, Color baseColor, Color shadowColor, float outlineWidth = 0.01f)
        {
            var shader = FindCelShader();
            var mat = new Material(shader);
            mat.SetColor("_BaseColor", baseColor);
            mat.SetColor("_ShadowColor", shadowColor);
            mat.SetFloat("_ShadowThreshold", 0.5f);
            mat.SetFloat("_ShadowSmoothness", 0.02f);
            mat.SetColor("_RimColor", new Color(0.8f, 0.9f, 1f, 1f));
            mat.SetFloat("_RimPower", 4f);
            mat.SetFloat("_RimThreshold", 0.5f);
            mat.SetFloat("_OutlineWidth", outlineWidth);
            mat.SetColor("_OutlineColor", HexColor("#101B18"));

            string path = $"Assets/Materials/{name}.mat";
            EnsureDirectory("Assets/Materials");
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        static void CreateHeroMaterials()
        {
            var heroes = new (string id, string name, string baseHex, string shadowHex)[]
            {
                ("Aldric", "Hero_Aldric", "#8B5E3C", "#5A3A22"),
                ("Lyria", "Hero_Lyria", "#3A7FD5", "#1E4A80"),
                ("Zephyr", "Hero_Zephyr", "#4CC864", "#2A7A3A"),
                ("Kael", "Hero_Kael", "#7B3FA0", "#4A2060"),
                ("Ember", "Hero_Ember", "#E06A26", "#8C3E14"),
            };

            foreach (var (_, matName, baseHex, shadowHex) in heroes)
                CreateCelMaterial(matName, HexColor(baseHex), HexColor(shadowHex));

            AssetDatabase.Refresh();
            Debug.Log("[ML Materials] 5 matériaux héros créés.");
        }

        static void CreateArenaMaterials()
        {
            CreateCelMaterial("Arena_Floor", HexColor("#163B2D"), HexColor("#0A1F17"), 0f);
            CreateCelMaterial("Arena_Wall", HexColor("#1E4F3D"), HexColor("#0E2A1F"), 0f);
            CreateCelMaterial("Arena_Accent", HexColor("#E7C36A"), HexColor("#A08030"), 0f);

            AssetDatabase.Refresh();
            Debug.Log("[ML Materials] Matériaux d'arène créés.");
        }

        static void CreateNatureMaterials()
        {
            var natures = new (string name, string baseHex, string shadowHex)[]
            {
                ("Nature_Fire", "#E04030", "#8C2018"),
                ("Nature_Water", "#3080E0", "#184A8C"),
                ("Nature_Wind", "#50C870", "#2A7A3E"),
                ("Nature_Earth", "#B08040", "#6A4C24"),
                ("Nature_Light", "#F0D860", "#A09030"),
                ("Nature_Dark", "#6030A0", "#381860"),
            };

            foreach (var (name, baseHex, shadowHex) in natures)
                CreateCelMaterial(name, HexColor(baseHex), HexColor(shadowHex));

            AssetDatabase.Refresh();
            Debug.Log("[ML Materials] 6 matériaux de nature créés.");
        }

        static void CreateRarityMaterials()
        {
            var rarities = new (string name, string baseHex, string shadowHex)[]
            {
                ("Rarity_N", "#808080", "#505050"),
                ("Rarity_UC", "#40B040", "#207020"),
                ("Rarity_R", "#4080E0", "#204080"),
                ("Rarity_SR", "#A050D0", "#603080"),
                ("Rarity_SSR", "#E0C040", "#907020"),
                ("Rarity_SSRPlus", "#E08020", "#904C10"),
                ("Rarity_UR", "#E03030", "#8C1818"),
                ("Rarity_LR", "#E060A0", "#8C3060"),
            };

            foreach (var (name, baseHex, shadowHex) in rarities)
                CreateCelMaterial(name, HexColor(baseHex), HexColor(shadowHex), 0.015f);

            AssetDatabase.Refresh();
            Debug.Log("[ML Materials] 8 matériaux de rareté créés.");
        }

        static void EnsureDirectory(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
                string folder = System.IO.Path.GetFileName(path);
                AssetDatabase.CreateFolder(parent, folder);
            }
        }

        static Color HexColor(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }
    }
}
