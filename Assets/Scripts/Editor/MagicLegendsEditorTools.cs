using UnityEditor;
using UnityEngine;

namespace MagicLegends.Editor
{
    public static class MagicLegendsEditorTools
    {
        [MenuItem("Magic Legends/Full Setup (All Steps)", false, 0)]
        public static void FullSetup()
        {
            Debug.Log("[MagicLegends] Starting full project setup...");

            SetupProject();
            CelShadingSetup.CreateAllMaterials();
            ProceduralHeroGenerator.GenerateAllHeroes();
            PrefabBuilder.CreateAllPrefabs();
            AnimatorSetup.CreateAllControllers();

            Debug.Log("[MagicLegends] Full setup complete!");
            EditorUtility.DisplayDialog("Magic Legends",
                "Setup terminé !\n\n" +
                "- 3 scènes créées (Title, Home, Battle)\n" +
                "- Matériaux cel-shading créés\n" +
                "- 5 héros placeholder générés\n" +
                "- Prefabs UI et Combat créés\n\n" +
                "Les scènes sont dans Assets/Scenes/\n" +
                "Ouvrez TitleScene pour commencer.",
                "OK");
        }

        [MenuItem("Magic Legends/1 - Setup Project (Scenes)", false, 10)]
        public static void SetupProject()
        {
            Debug.Log("[MagicLegends] Creating scenes...");
            EnsureDirectories();

            SceneBuilder.CreateTitleScene();
            SceneBuilder.CreateHomeScene();
            SceneBuilder.CreateBattleScene();
            AddScenesToBuildSettings();

            Debug.Log("[MagicLegends] Scenes created and added to Build Settings.");
        }

        [MenuItem("Magic Legends/2 - Setup URP Cel-Shading", false, 11)]
        public static void SetupCelShading()
        {
            EnsureDirectories();
            CelShadingSetup.CreateAllMaterials();
            Debug.Log("[MagicLegends] Cel-shading materials created.");
        }

        [MenuItem("Magic Legends/3 - Generate Hero Models", false, 12)]
        public static void GenerateHeroes()
        {
            EnsureDirectories();
            ProceduralHeroGenerator.GenerateAllHeroes();
            Debug.Log("[MagicLegends] 5 placeholder hero models generated.");
        }

        [MenuItem("Magic Legends/4 - Create All Prefabs", false, 13)]
        public static void CreatePrefabs()
        {
            EnsureDirectories();
            PrefabBuilder.CreateAllPrefabs();
            Debug.Log("[MagicLegends] All prefabs created.");
        }

        [MenuItem("Magic Legends/5 - Create Animator Controllers", false, 14)]
        public static void CreateAnimators()
        {
            EnsureDirectories();
            AnimatorSetup.CreateAllControllers();
            Debug.Log("[MagicLegends] Animator controllers created.");
        }

        [MenuItem("Magic Legends/6 - Configure Android Build", false, 20)]
        public static void ConfigureAndroid()
        {
            AndroidBuildConfig.Configure();
            Debug.Log("[MagicLegends] Android build configured.");
        }

        static void EnsureDirectories()
        {
            string[] dirs = new[]
            {
                "Assets/Scenes",
                "Assets/Resources/Materials",
                "Assets/Resources/Materials/Rarity",
                "Assets/Resources/Materials/Heroes",
                "Assets/Resources/Materials/Environment",
                "Assets/Resources/Prefabs",
                "Assets/Resources/Prefabs/UI",
                "Assets/Resources/Prefabs/Battle",
                "Assets/Resources/Prefabs/Heroes",
                "Assets/Settings"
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

        static void AddScenesToBuildSettings()
        {
            var scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/TitleScene.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/HomeScene.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/BattleScene.unity", true)
            };
            EditorBuildSettings.scenes = scenes;
        }
    }

    public static class AndroidBuildConfig
    {
        public static void Configure()
        {
            PlayerSettings.companyName = "MagicLegends";
            PlayerSettings.productName = "Magic Legends";
            PlayerSettings.SetApplicationIdentifier(
                BuildTargetGroup.Android, "com.magiclegends.game");

            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)34;
            PlayerSettings.SetScriptingBackend(
                BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures =
                AndroidArchitecture.ARM64;

            PlayerSettings.defaultInterfaceOrientation =
                UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.bundleVersion = "0.1.0";

            Debug.Log("[MagicLegends] Android build settings configured: " +
                      "API 24+, IL2CPP, ARM64, Landscape, com.magiclegends.game");
        }
    }
}
