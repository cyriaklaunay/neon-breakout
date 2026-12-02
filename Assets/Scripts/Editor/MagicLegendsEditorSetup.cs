using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;
using MagicLegends.Combat3D;
using MagicLegends.UI;

namespace MagicLegends.Editor
{
    public class MagicLegendsEditorSetup : EditorWindow
    {
        [MenuItem("Magic Legends/Setup complet du projet")]
        public static void ShowWindow()
        {
            GetWindow<MagicLegendsEditorSetup>("ML Setup");
        }

        private void OnGUI()
        {
            GUILayout.Label("Magic Legends — Configuration du projet", EditorStyles.boldLabel);
            GUILayout.Space(10);

            if (GUILayout.Button("1. Créer les dossiers", GUILayout.Height(30)))
                CreateDirectories();

            if (GUILayout.Button("2. Créer les prefabs", GUILayout.Height(30)))
                CreateAllPrefabs();

            if (GUILayout.Button("3. Créer les scènes", GUILayout.Height(30)))
                CreateAllScenes();

            if (GUILayout.Button("4. Créer les héros placeholder", GUILayout.Height(30)))
                CreateHeroPrefabs();

            GUILayout.Space(20);
            if (GUILayout.Button("TOUT CRÉER", GUILayout.Height(40)))
            {
                CreateDirectories();
                CreateAllPrefabs();
                CreateHeroPrefabs();
                CreateAllScenes();
                Debug.Log("[ML Setup] Configuration complète terminée.");
            }
        }

        static void CreateDirectories()
        {
            string[] dirs =
            {
                "Assets/Scenes",
                "Assets/Prefabs/UI",
                "Assets/Prefabs/Battle",
                "Assets/Prefabs/Battle/Heroes",
                "Assets/Materials",
                "Assets/Shaders",
                "Assets/Resources/Data/Heroes",
                "Assets/Resources/Data/Supports",
                "Assets/Resources/Data/Stages",
                "Assets/Resources/Data/Config",
                "Assets/Resources/Data/Relics",
                "Assets/Resources/Prefabs/UI",
                "Assets/Resources/Prefabs/Battle",
            };

            foreach (var dir in dirs)
            {
                if (!AssetDatabase.IsValidFolder(dir))
                {
                    string parent = System.IO.Path.GetDirectoryName(dir).Replace('\\', '/');
                    string folder = System.IO.Path.GetFileName(dir);
                    if (!AssetDatabase.IsValidFolder(parent))
                        System.IO.Directory.CreateDirectory(parent);
                    AssetDatabase.CreateFolder(parent, folder);
                }
            }
            AssetDatabase.Refresh();
            Debug.Log("[ML Setup] Dossiers créés.");
        }

        static void CreateAllPrefabs()
        {
            CreateGameManagerPrefab();
            CreateUIManagerPrefab();
            CreateBattleArenaPrefab();
            CreateFloatingTextPrefab();
            CreateDefaultUnitPrefab();
            AssetDatabase.Refresh();
            Debug.Log("[ML Setup] Prefabs créés.");
        }

        static void CreateGameManagerPrefab()
        {
            var go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
            SavePrefab(go, "Assets/Prefabs/GameManager.prefab");
            DestroyImmediate(go);
        }

        static void CreateUIManagerPrefab()
        {
            var root = new GameObject("UIManager");
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;

            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            root.AddComponent<GraphicRaycaster>();

            var screenLayer = CreateChild(root.transform, "ScreenLayer");
            AddRectTransformStretch(screenLayer);

            var modalBackdrop = CreateChild(root.transform, "ModalBackdrop");
            AddRectTransformStretch(modalBackdrop);
            var backdropImg = modalBackdrop.AddComponent<Image>();
            backdropImg.color = new Color(0, 0, 0, 0.6f);
            modalBackdrop.SetActive(false);

            var modalLayer = CreateChild(root.transform, "ModalLayer");
            AddRectTransformStretch(modalLayer);

            var overlayLayer = CreateChild(root.transform, "OverlayLayer");
            AddRectTransformStretch(overlayLayer);

            var fadeOverlay = CreateChild(root.transform, "FadeOverlay");
            AddRectTransformStretch(fadeOverlay);
            var fadeImg = fadeOverlay.AddComponent<Image>();
            fadeImg.color = Color.black;
            var fadeGroup = fadeOverlay.AddComponent<CanvasGroup>();
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
            fadeOverlay.SetActive(false);

            var uiMgr = root.AddComponent<UIManager>();
            var so = new SerializedObject(uiMgr);
            so.FindProperty("_mainCanvas").objectReferenceValue = canvas;
            so.FindProperty("_canvasScaler").objectReferenceValue = scaler;
            so.FindProperty("_screenLayer").objectReferenceValue = screenLayer.transform;
            so.FindProperty("_modalLayer").objectReferenceValue = modalLayer.transform;
            so.FindProperty("_overlayLayer").objectReferenceValue = overlayLayer.transform;
            so.FindProperty("_fadeOverlay").objectReferenceValue = fadeGroup;
            so.FindProperty("_modalBackdrop").objectReferenceValue = modalBackdrop;
            so.ApplyModifiedPropertiesWithoutUndo();

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            SavePrefab(root, "Assets/Prefabs/UI/UIManager.prefab");
            SavePrefab(eventSystem, "Assets/Prefabs/UI/EventSystem.prefab");
            DestroyImmediate(root);
            DestroyImmediate(eventSystem);
        }

        static void CreateBattleArenaPrefab()
        {
            var root = new GameObject("BattleArena");

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "ArenaFloor";
            floor.transform.SetParent(root.transform);
            floor.transform.localScale = new Vector3(3f, 1f, 2f);
            floor.transform.localPosition = Vector3.zero;

            var allyRoot = CreateChild(root.transform, "AllyAnchors");
            var enemyRoot = CreateChild(root.transform, "EnemyAnchors");

            string[] lineNames = { "Front", "Mid", "Back" };
            float[] lineZ = { 1f, 0f, -1f };
            float[] posX = { -1.5f, 0f, 1.5f };

            var allyAnchors = new Transform[3, 3];
            var enemyAnchors = new Transform[3, 3];

            for (int line = 0; line < 3; line++)
            {
                for (int pos = 0; pos < 3; pos++)
                {
                    var allyA = CreateChild(allyRoot.transform, $"Ally_{lineNames[line]}_{pos}");
                    allyA.transform.localPosition = new Vector3(-6f + posX[pos], 0f, lineZ[line]);
                    allyAnchors[line, pos] = allyA.transform;

                    var enemyA = CreateChild(enemyRoot.transform, $"Enemy_{lineNames[line]}_{pos}");
                    enemyA.transform.localPosition = new Vector3(6f - posX[pos], 0f, lineZ[line]);
                    enemyA.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                    enemyAnchors[line, pos] = enemyA.transform;
                }
            }

            var sceneMgr = root.AddComponent<BattleSceneManager>();
            var so = new SerializedObject(sceneMgr);
            so.FindProperty("arenaRoot").objectReferenceValue = root.transform;
            SetTransformArray(so, "allyFrontAnchors", allyAnchors, 0);
            SetTransformArray(so, "allyMiddleAnchors", allyAnchors, 1);
            SetTransformArray(so, "allyBackAnchors", allyAnchors, 2);
            SetTransformArray(so, "enemyFrontAnchors", enemyAnchors, 0);
            SetTransformArray(so, "enemyMiddleAnchors", enemyAnchors, 1);
            SetTransformArray(so, "enemyBackAnchors", enemyAnchors, 2);
            so.ApplyModifiedPropertiesWithoutUndo();

            SavePrefab(root, "Assets/Prefabs/Battle/BattleArena.prefab");
            DestroyImmediate(root);
        }

        static void SetTransformArray(SerializedObject so, string propName, Transform[,] anchors, int line)
        {
            var prop = so.FindProperty(propName);
            prop.arraySize = 3;
            for (int i = 0; i < 3; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = anchors[line, i];
        }

        static void CreateFloatingTextPrefab()
        {
            var go = new GameObject("FloatingText");
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.fontSize = 8;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.enableWordWrapping = false;

            go.AddComponent<FloatingText>();
            go.SetActive(false);

            SavePrefab(go, "Assets/Prefabs/Battle/FloatingText.prefab");
            DestroyImmediate(go);
        }

        static void CreateDefaultUnitPrefab()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "DefaultUnit";
            go.tag = "Hero";

            var hpBg = GameObject.CreatePrimitive(PrimitiveType.Quad);
            hpBg.name = "HpBarBg";
            hpBg.transform.SetParent(go.transform);
            hpBg.transform.localPosition = new Vector3(0f, 2.2f, 0f);
            hpBg.transform.localScale = new Vector3(1.2f, 0.15f, 1f);
            var bgRenderer = hpBg.GetComponent<MeshRenderer>();
            DestroyImmediate(hpBg.GetComponent<MeshCollider>());

            var hpFill = GameObject.CreatePrimitive(PrimitiveType.Quad);
            hpFill.name = "HpBarFill";
            hpFill.transform.SetParent(go.transform);
            hpFill.transform.localPosition = new Vector3(0f, 2.2f, -0.01f);
            hpFill.transform.localScale = new Vector3(1.1f, 0.12f, 1f);
            DestroyImmediate(hpFill.GetComponent<MeshCollider>());

            var ftSpawn = CreateChild(go.transform, "FloatingTextSpawn");
            ftSpawn.transform.localPosition = new Vector3(0f, 2.5f, 0f);

            var view = go.AddComponent<BattleUnitView>();
            var so = new SerializedObject(view);
            so.FindProperty("modelRoot").objectReferenceValue = go.transform;
            so.FindProperty("floatingTextSpawn").objectReferenceValue = ftSpawn.transform;
            so.ApplyModifiedPropertiesWithoutUndo();

            SavePrefab(go, "Assets/Prefabs/Battle/DefaultUnit.prefab");
            SavePrefab(go, "Assets/Resources/Prefabs/Battle/DefaultUnit.prefab");
            DestroyImmediate(go);
        }

        static void CreateHeroPrefabs()
        {
            var heroes = new (string id, string name, Color color)[]
            {
                ("hero_001_aldric", "Aldric", new Color(0.6f, 0.4f, 0.2f)),
                ("hero_002_lyria", "Lyria", new Color(0.2f, 0.5f, 0.9f)),
                ("hero_003_zephyr", "Zephyr", new Color(0.3f, 0.8f, 0.4f)),
                ("hero_004_kael", "Kael", new Color(0.5f, 0.2f, 0.7f)),
                ("hero_005_ember", "Ember", new Color(0.9f, 0.4f, 0.15f)),
            };

            foreach (var (id, heroName, color) in heroes)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                go.name = heroName;

                var renderer = go.GetComponent<MeshRenderer>();
                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                mat.color = color;
                renderer.sharedMaterial = mat;

                AssetDatabase.CreateAsset(mat, $"Assets/Materials/Mat_{heroName}.mat");

                var ftSpawn = CreateChild(go.transform, "FloatingTextSpawn");
                ftSpawn.transform.localPosition = new Vector3(0f, 2.5f, 0f);

                var view = go.AddComponent<BattleUnitView>();
                var so = new SerializedObject(view);
                so.FindProperty("modelRoot").objectReferenceValue = go.transform;
                so.FindProperty("floatingTextSpawn").objectReferenceValue = ftSpawn.transform;
                so.ApplyModifiedPropertiesWithoutUndo();

                SavePrefab(go, $"Assets/Prefabs/Battle/Heroes/Hero_{id}.prefab");
                SavePrefab(go, $"Assets/Resources/Prefabs/Battle/Hero_{id}.prefab");
                DestroyImmediate(go);
            }

            AssetDatabase.Refresh();
            Debug.Log("[ML Setup] 5 héros placeholder créés.");
        }

        static void CreateAllScenes()
        {
            CreateScene("TitleScene", true, false);
            CreateScene("HomeScene", true, false);
            CreateScene("BattleScene", false, true);
            Debug.Log("[ML Setup] Scènes créées.");
        }

        static void CreateScene(string sceneName, bool addUI, bool addBattle)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var cam = Object.FindObjectOfType<Camera>();
            if (cam != null)
            {
                cam.backgroundColor = HexColor("#101B18");
                cam.clearFlags = CameraClearFlags.SolidColor;
            }

            if (addUI)
            {
                var uiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/UIManager.prefab");
                if (uiPrefab != null) PrefabUtility.InstantiatePrefab(uiPrefab);

                var esPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/EventSystem.prefab");
                if (esPrefab != null) PrefabUtility.InstantiatePrefab(esPrefab);
            }

            if (addBattle)
            {
                if (cam != null)
                {
                    cam.transform.position = new Vector3(0f, 3.5f, -8f);
                    cam.transform.eulerAngles = new Vector3(15f, 0f, 0f);
                    cam.fieldOfView = 40f;
                    cam.gameObject.AddComponent<BattleCamera>();
                }

                var arenaPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Battle/BattleArena.prefab");
                if (arenaPrefab != null) PrefabUtility.InstantiatePrefab(arenaPrefab);

                var battleUI = new GameObject("BattleUI");
                var bc = battleUI.AddComponent<Canvas>();
                bc.renderMode = RenderMode.ScreenSpaceOverlay;
                bc.sortingOrder = 10;
                var bs = battleUI.AddComponent<CanvasScaler>();
                bs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                bs.referenceResolution = new Vector2(1920, 1080);
                bs.matchWidthOrHeight = 0.5f;
                battleUI.AddComponent<GraphicRaycaster>();
                battleUI.AddComponent<BattleUIOverlay>();
            }

            var gmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/GameManager.prefab");
            if (gmPrefab != null) PrefabUtility.InstantiatePrefab(gmPrefab);

            string path = $"Assets/Scenes/{sceneName}.unity";
            EditorSceneManager.SaveScene(scene, path);
            Debug.Log($"[ML Setup] Scène créée : {path}");
        }

        static GameObject CreateChild(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go;
        }

        static void AddRectTransformStretch(GameObject go)
        {
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        static void SavePrefab(GameObject go, string path)
        {
            string dir = System.IO.Path.GetDirectoryName(path);
            if (!System.IO.Directory.Exists(dir))
                System.IO.Directory.CreateDirectory(dir);
            PrefabUtility.SaveAsPrefabAsset(go, path);
        }

        static Color HexColor(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }
    }
}
