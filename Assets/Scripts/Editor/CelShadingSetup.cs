using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MagicLegends.Editor
{
    public static class CelShadingSetup
    {
        static readonly Color ColorBackground = new Color32(16, 27, 24, 255);   // #101B18
        static readonly Color ColorEmerald = new Color32(22, 59, 45, 255);      // #163B2D
        static readonly Color ColorGoldUI = new Color32(231, 195, 106, 255);    // #E7C36A
        static readonly Color ColorMagicAccent = new Color32(57, 217, 138, 255); // #39D98A

        static readonly Color ColorRarityN = new Color32(150, 150, 150, 255);        // Gray (N)
        static readonly Color ColorRarityR = new Color32(76, 175, 80, 255);          // Green (R)
        static readonly Color ColorRaritySR = new Color32(33, 150, 243, 255);        // Blue (SR)
        static readonly Color ColorRaritySSR = new Color32(156, 39, 176, 255);       // Purple (SSR)
        static readonly Color ColorRarityUR = new Color32(255, 215, 0, 255);         // Gold (UR)
        static readonly Color ColorRarityLR = new Color32(255, 152, 0, 255);         // Orange (LR)
        static readonly Color ColorRarityML = new Color32(244, 67, 54, 255);         // Red (ML)
        static readonly Color ColorRarityEX = new Color32(255, 105, 180, 255);       // Pink (EX)

        public static void CreateAllMaterials()
        {
            EnsureMaterialDirs();

            var shader = GetURPLitShader();

            CreateCelMaterial(shader, "CelShading_Base", ColorEmerald, 0, 0);
            CreateCelMaterial(shader, "CelShading_Dark", ColorBackground, 0, 0);

            CreateUIBackground(shader);
            CreateGroundMaterial(shader);

            CreateRarityMaterials(shader);
            CreateUIAccentMaterials(shader);

            SetupURPAsset();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MagicLegends] Cel-shading materials and URP settings created.");
        }

        static Shader GetURPLitShader()
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
                Debug.LogWarning("[MagicLegends] URP Lit shader not found, falling back to Standard.");
            }
            return shader;
        }

        static Material CreateCelMaterial(Shader shader, string name, Color color,
            float smoothness, float metallic)
        {
            var mat = new Material(shader);
            mat.color = color;
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_SpecularHighlights", 0);
            mat.SetFloat("_GlossyReflections", 0);
            mat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            mat.EnableKeyword("_GLOSSYREFLECTIONS_OFF");

            var path = $"Assets/Resources/Materials/{name}.mat";
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        static void CreateUIBackground(Shader shader)
        {
            var mat = new Material(shader);
            mat.color = ColorBackground;
            mat.SetFloat("_Smoothness", 0);
            mat.SetFloat("_Metallic", 0);
            AssetDatabase.CreateAsset(mat, "Assets/Resources/Materials/UI_Background.mat");
        }

        static void CreateGroundMaterial(Shader shader)
        {
            var mat = new Material(shader);
            mat.color = new Color32(20, 35, 30, 255);
            mat.SetFloat("_Smoothness", 0.05f);
            mat.SetFloat("_Metallic", 0);
            AssetDatabase.CreateAsset(mat, "Assets/Resources/Materials/Environment/Ground_Dark.mat");
        }

        static void CreateRarityMaterials(Shader shader)
        {
            var rarities = new (string name, Color color)[]
            {
                ("Rarity_N_Gray", ColorRarityN),
                ("Rarity_R_Green", ColorRarityR),
                ("Rarity_SR_Blue", ColorRaritySR),
                ("Rarity_SSR_Purple", ColorRaritySSR),
                ("Rarity_UR_Gold", ColorRarityUR),
                ("Rarity_LR_Orange", ColorRarityLR),
                ("Rarity_ML_Red", ColorRarityML),
                ("Rarity_EX_Pink", ColorRarityEX)
            };

            foreach (var (name, color) in rarities)
            {
                var mat = new Material(shader);
                mat.color = color;
                mat.SetFloat("_Smoothness", 0.3f);
                mat.SetFloat("_Metallic", 0.1f);

                if (name.Contains("UR") || name.Contains("LR") || name.Contains("ML") || name.Contains("EX"))
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", color * 0.3f);
                    mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                }

                AssetDatabase.CreateAsset(mat, $"Assets/Resources/Materials/Rarity/{name}.mat");
            }
        }

        static void CreateUIAccentMaterials(Shader shader)
        {
            var accents = new (string name, Color color)[]
            {
                ("UI_Gold", ColorGoldUI),
                ("UI_Emerald", ColorEmerald),
                ("UI_Accent", ColorMagicAccent),
                ("UI_Dark", ColorBackground)
            };

            foreach (var (name, color) in accents)
            {
                var mat = new Material(shader);
                mat.color = color;
                mat.SetFloat("_Smoothness", 0);
                mat.SetFloat("_Metallic", 0);
                AssetDatabase.CreateAsset(mat, $"Assets/Resources/Materials/{name}.mat");
            }
        }

        static void SetupURPAsset()
        {
            var urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urpAsset == null)
            {
                Debug.LogWarning("[MagicLegends] No URP asset found in Graphics Settings. " +
                    "Assign a UniversalRenderPipelineAsset in Project Settings > Graphics.");
                return;
            }

            urpAsset.shadowDistance = 30f;
            urpAsset.supportsCameraDepthTexture = true;
            urpAsset.supportsCameraOpaqueTexture = true;

            EditorUtility.SetDirty(urpAsset);
            Debug.Log("[MagicLegends] URP asset configured for cel-shading.");
        }

        static void EnsureMaterialDirs()
        {
            string[] dirs = {
                "Assets/Resources",
                "Assets/Resources/Materials",
                "Assets/Resources/Materials/Rarity",
                "Assets/Resources/Materials/Heroes",
                "Assets/Resources/Materials/Environment"
            };
            foreach (var dir in dirs)
            {
                if (!AssetDatabase.IsValidFolder(dir))
                {
                    var parts = dir.Split('/');
                    var current = parts[0];
                    for (int i = 1; i < parts.Length; i++)
                    {
                        var next = current + "/" + parts[i];
                        if (!AssetDatabase.IsValidFolder(next))
                            AssetDatabase.CreateFolder(current, parts[i]);
                        current = next;
                    }
                }
            }
        }
    }
}
