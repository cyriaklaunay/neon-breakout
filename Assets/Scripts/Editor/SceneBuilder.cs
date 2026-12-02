using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace MagicLegends.Editor
{
    public static class SceneBuilder
    {
        static readonly Color ColorBlack = new Color32(16, 27, 24, 255);       // #101B18
        static readonly Color ColorEmerald = new Color32(22, 59, 45, 255);     // #163B2D
        static readonly Color ColorGold = new Color32(231, 195, 106, 255);     // #E7C36A
        static readonly Color ColorAccent = new Color32(57, 217, 138, 255);    // #39D98A

        public static void CreateTitleScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = CreateCamera("Main Camera", ColorBlack);

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            var canvas = CreateCanvas("TitleCanvas");
            var safeArea = canvas.AddComponent<UI.Components.SafeAreaHandler>();

            var bg = CreateUIPanel(canvas.transform, "Background", ColorBlack,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var logoHolder = CreateUIPanel(canvas.transform, "LogoHolder",
                new Color(0, 0, 0, 0),
                new Vector2(0.2f, 0.55f), new Vector2(0.8f, 0.85f),
                Vector2.zero, Vector2.zero);

            var titleText = CreateTMPText(logoHolder.transform, "TitleText",
                "MAGIC LEGENDS", 72, ColorGold, TextAlignmentOptions.Center);
            SetAnchors(titleText, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var subtitleText = CreateTMPText(canvas.transform, "SubtitleText",
                "Le grimoire des héros", 28, ColorAccent, TextAlignmentOptions.Center);
            SetAnchors(subtitleText, new Vector2(0.2f, 0.45f), new Vector2(0.8f, 0.55f),
                Vector2.zero, Vector2.zero);

            CreateStyledButton(canvas.transform, "BtnJouer", "Jouer",
                new Vector2(0.35f, 0.28f), new Vector2(0.65f, 0.38f));
            CreateStyledButton(canvas.transform, "BtnParametres", "Paramètres",
                new Vector2(0.35f, 0.16f), new Vector2(0.65f, 0.26f));
            CreateStyledButton(canvas.transform, "BtnCredits", "Crédits",
                new Vector2(0.35f, 0.04f), new Vector2(0.65f, 0.14f));

            var loadingBar = CreateUIPanel(canvas.transform, "LoadingBar", ColorEmerald,
                new Vector2(0.2f, 0.01f), new Vector2(0.8f, 0.03f),
                Vector2.zero, Vector2.zero);
            var loadingFill = CreateUIPanel(loadingBar.transform, "Fill", ColorAccent,
                Vector2.zero, new Vector2(0, 1),
                Vector2.zero, Vector2.zero);

            var titleScreen = canvas.gameObject.AddComponent<UI.Screens.TitleScreen>();

            var gmObj = new GameObject("GameManager");
            gmObj.AddComponent<GameManager>();

            var versionText = CreateTMPText(canvas.transform, "VersionText",
                "v0.1.0 - Prototype", 16, new Color(1, 1, 1, 0.3f),
                TextAlignmentOptions.BottomRight);
            SetAnchors(versionText, new Vector2(0.7f, 0.0f), new Vector2(0.98f, 0.05f),
                Vector2.zero, Vector2.zero);

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/TitleScene.unity");
            Debug.Log("[MagicLegends] TitleScene created.");
        }

        public static void CreateHomeScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = CreateCamera("Main Camera", ColorBlack);

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            var canvas = CreateCanvas("HomeCanvas");
            canvas.AddComponent<UI.Components.SafeAreaHandler>();

            var bg = CreateUIPanel(canvas.transform, "Background", ColorBlack,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var topBar = CreateUIPanel(canvas.transform, "TopBar", ColorEmerald,
                new Vector2(0, 0.9f), new Vector2(1, 1),
                Vector2.zero, Vector2.zero);

            var playerName = CreateTMPText(topBar.transform, "PlayerName",
                "Joueur", 24, Color.white, TextAlignmentOptions.MidlineLeft);
            SetAnchors(playerName, new Vector2(0.02f, 0.1f), new Vector2(0.2f, 0.9f),
                Vector2.zero, Vector2.zero);

            var playerLevel = CreateTMPText(topBar.transform, "PlayerLevel",
                "Niv. 1", 20, ColorGold, TextAlignmentOptions.MidlineLeft);
            SetAnchors(playerLevel, new Vector2(0.02f, 0.0f), new Vector2(0.15f, 0.45f),
                Vector2.zero, Vector2.zero);

            float currX = 0.4f;
            string[] currNames = { "Or", "Gemmes", "Énergie" };
            for (int i = 0; i < 3; i++)
            {
                var currObj = new GameObject($"Currency_{currNames[i]}");
                currObj.transform.SetParent(topBar.transform, false);
                var rt = currObj.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(currX, 0.1f);
                rt.anchorMax = new Vector2(currX + 0.18f, 0.9f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                currObj.AddComponent<UI.Components.CurrencyDisplay>();

                var label = CreateTMPText(currObj.transform, "Value",
                    "0", 20, Color.white, TextAlignmentOptions.MidlineRight);
                SetAnchors(label, new Vector2(0.3f, 0), Vector2.one,
                    Vector2.zero, Vector2.zero);

                currX += 0.2f;
            }

            var menuGrid = new GameObject("MenuGrid");
            menuGrid.transform.SetParent(canvas.transform, false);
            var gridRT = menuGrid.AddComponent<RectTransform>();
            gridRT.anchorMin = new Vector2(0.05f, 0.15f);
            gridRT.anchorMax = new Vector2(0.95f, 0.88f);
            gridRT.offsetMin = Vector2.zero;
            gridRT.offsetMax = Vector2.zero;
            var gridLayout = menuGrid.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(240, 180);
            gridLayout.spacing = new Vector2(30, 20);
            gridLayout.childAlignment = TextAnchor.MiddleCenter;
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 4;

            string[] menuItems = {
                "Aventure", "Héros", "Formation", "Invocation",
                "Équipement", "Boutique", "Guilde", "Événements"
            };
            foreach (var item in menuItems)
            {
                var btn = new GameObject($"Btn_{item}");
                btn.transform.SetParent(menuGrid.transform, false);
                btn.AddComponent<RectTransform>();
                var img = btn.AddComponent<Image>();
                img.color = ColorEmerald;
                btn.AddComponent<Button>();
                var label = CreateTMPText(btn.transform, "Label", item, 22, ColorGold,
                    TextAlignmentOptions.Center);
                SetAnchors(label, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            }

            var bottomNav = CreateUIPanel(canvas.transform, "BottomNav", ColorEmerald,
                new Vector2(0, 0), new Vector2(1, 0.12f),
                Vector2.zero, Vector2.zero);
            var navLayout = bottomNav.AddComponent<HorizontalLayoutGroup>();
            navLayout.childAlignment = TextAnchor.MiddleCenter;
            navLayout.spacing = 10;
            navLayout.padding = new RectOffset(20, 20, 5, 5);

            string[] navItems = { "Accueil", "Héros", "Combat", "Social", "Plus" };
            foreach (var item in navItems)
            {
                var navBtn = new GameObject($"Nav_{item}");
                navBtn.transform.SetParent(bottomNav.transform, false);
                var navBtnRT = navBtn.AddComponent<RectTransform>();
                navBtnRT.sizeDelta = new Vector2(150, 60);
                navBtn.AddComponent<Image>().color = new Color32(10, 20, 17, 200);
                navBtn.AddComponent<Button>();
                var navLabel = CreateTMPText(navBtn.transform, "Label", item, 16,
                    Color.white, TextAlignmentOptions.Center);
                SetAnchors(navLabel, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            }

            canvas.gameObject.AddComponent<UI.Screens.HomeScreen>();

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/HomeScene.unity");
            Debug.Log("[MagicLegends] HomeScene created.");
        }

        public static void CreateBattleScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camObj = new GameObject("BattleCamera");
            var cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = ColorBlack;
            cam.fieldOfView = 45f;
            camObj.transform.position = new Vector3(0, 5f, -10f);
            camObj.transform.rotation = Quaternion.Euler(25f, 0, 0);
            camObj.AddComponent<Combat3D.BattleCamera>();
            camObj.AddComponent<AudioListener>();

            var dirLight = new GameObject("Directional Light");
            var light = dirLight.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.9f);
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
            dirLight.transform.rotation = Quaternion.Euler(50, -30, 0);

            var fillLight = new GameObject("Fill Light");
            var fill = fillLight.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.4f, 0.5f, 0.7f);
            fill.intensity = 0.4f;
            fill.shadows = LightShadows.None;
            fillLight.transform.rotation = Quaternion.Euler(30, 150, 0);

            var arena = new GameObject("BattleArena");
            var sceneManager = arena.AddComponent<Combat3D.BattleSceneManager>();

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(arena.transform);
            ground.transform.localScale = new Vector3(3, 1, 2);
            ground.transform.position = Vector3.zero;
            var groundRenderer = ground.GetComponent<MeshRenderer>();
            groundRenderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            groundRenderer.sharedMaterial.color = new Color32(20, 35, 30, 255);

            CreateFormationAnchors(arena.transform, "AllyFormation", -5f);
            CreateFormationAnchors(arena.transform, "EnemyFormation", 5f);

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            var battleCanvas = CreateCanvas("BattleUIOverlay");

            var turnOrder = CreateUIPanel(battleCanvas.transform, "TurnOrderBar",
                new Color32(0, 0, 0, 180),
                new Vector2(0.1f, 0.9f), new Vector2(0.9f, 0.98f),
                Vector2.zero, Vector2.zero);
            var turnLayout = turnOrder.AddComponent<HorizontalLayoutGroup>();
            turnLayout.childAlignment = TextAnchor.MiddleCenter;
            turnLayout.spacing = 5;

            var turnLabel = CreateTMPText(turnOrder.transform, "TurnLabel",
                "Tour 1 / 20", 18, Color.white, TextAlignmentOptions.MidlineLeft);
            SetAnchors(turnLabel, new Vector2(0, 0), new Vector2(0.15f, 1),
                Vector2.zero, Vector2.zero);

            var speedPanel = CreateUIPanel(battleCanvas.transform, "SpeedControls",
                new Color32(0, 0, 0, 150),
                new Vector2(0.01f, 0.02f), new Vector2(0.2f, 0.1f),
                Vector2.zero, Vector2.zero);
            CreateStyledButton(speedPanel.transform, "BtnSpeed1", "x1",
                new Vector2(0, 0), new Vector2(0.33f, 1));
            CreateStyledButton(speedPanel.transform, "BtnSpeed2", "x2",
                new Vector2(0.33f, 0), new Vector2(0.66f, 1));
            CreateStyledButton(speedPanel.transform, "BtnSpeed3", "x3",
                new Vector2(0.66f, 0), new Vector2(1, 1));

            var skipPanel = CreateUIPanel(battleCanvas.transform, "SkipControls",
                new Color32(0, 0, 0, 150),
                new Vector2(0.8f, 0.02f), new Vector2(0.99f, 0.1f),
                Vector2.zero, Vector2.zero);
            CreateStyledButton(skipPanel.transform, "BtnSkip", "SKIP",
                Vector2.zero, Vector2.one);

            var comboText = CreateTMPText(battleCanvas.transform, "ComboCounter",
                "", 36, ColorGold, TextAlignmentOptions.TopRight);
            SetAnchors(comboText, new Vector2(0.8f, 0.85f), new Vector2(0.98f, 0.95f),
                Vector2.zero, Vector2.zero);

            var flowController = new GameObject("BattleFlowController");
            flowController.AddComponent<Combat3D.BattleFlowController>();

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/BattleScene.unity");
            Debug.Log("[MagicLegends] BattleScene created.");
        }

        static void CreateFormationAnchors(Transform parent, string name, float xOffset)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent);
            root.transform.localPosition = new Vector3(xOffset, 0, 0);

            string[] lines = { "Front", "Mid", "Back" };
            float[] zOffsets = { 0, -1.5f, -3f };

            for (int line = 0; line < 3; line++)
            {
                for (int slot = 0; slot < 3; slot++)
                {
                    var anchor = new GameObject($"Anchor_{lines[line]}_{slot}");
                    anchor.transform.SetParent(root.transform);
                    float ySlot = (slot - 1) * 2f;
                    anchor.transform.localPosition = new Vector3(zOffsets[line], 0, ySlot);
                }
            }
        }

        static Camera CreateCamera(string name, Color bgColor)
        {
            var camObj = new GameObject(name);
            var cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bgColor;
            cam.orthographic = false;
            cam.fieldOfView = 60;
            camObj.AddComponent<AudioListener>();
            return cam;
        }

        static GameObject CreateCanvas(string name)
        {
            var canvasObj = new GameObject(name);
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;

            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();
            return canvasObj;
        }

        static GameObject CreateUIPanel(Transform parent, string name, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            var img = obj.AddComponent<Image>();
            img.color = color;
            return obj;
        }

        static GameObject CreateTMPText(Transform parent, string name, string text,
            int fontSize, Color color, TextAlignmentOptions alignment)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.AddComponent<RectTransform>();
            var tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.enableAutoSizing = false;
            return obj;
        }

        static void SetAnchors(GameObject obj, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax)
        {
            var rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }

        static void CreateStyledButton(Transform parent, string name, string label,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            var btnObj = CreateUIPanel(parent, name, ColorEmerald,
                anchorMin, anchorMax, Vector2.zero, Vector2.zero);
            var btn = btnObj.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = ColorEmerald;
            colors.highlightedColor = ColorAccent;
            colors.pressedColor = new Color32(12, 40, 30, 255);
            btn.colors = colors;

            var border = CreateUIPanel(btnObj.transform, "Border", Color.clear,
                Vector2.zero, Vector2.one, new Vector2(-2, -2), new Vector2(2, 2));
            var outline = border.AddComponent<Outline>();
            outline.effectColor = ColorGold;
            outline.effectDistance = new Vector2(1, 1);

            var text = CreateTMPText(btnObj.transform, "Label", label, 24,
                ColorGold, TextAlignmentOptions.Center);
            SetAnchors(text, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }
    }
}
