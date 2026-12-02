using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MagicLegends.Editor
{
    public static class PrefabBuilder
    {
        static readonly Color ColorBlack = new Color32(16, 27, 24, 255);
        static readonly Color ColorEmerald = new Color32(22, 59, 45, 255);
        static readonly Color ColorGold = new Color32(231, 195, 106, 255);
        static readonly Color ColorAccent = new Color32(57, 217, 138, 255);

        public static void CreateAllPrefabs()
        {
            CreateHeroCardPrefab();
            CreateCurrencyBarPrefab();
            CreateFormationSlotPrefab();
            CreateBattleHUDPrefab();
            CreateFloatingTextPrefab();
            CreateBattleResultPanelPrefab();
            CreateUnitPlaceholderPrefab();
            CreateBattleArenaPrefab();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MagicLegends] All prefabs created.");
        }

        static void CreateHeroCardPrefab()
        {
            var root = new GameObject("HeroCard");
            var rt = root.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(200, 280);

            var bgImg = root.AddComponent<Image>();
            bgImg.color = ColorEmerald;

            var portrait = CreateChild(root.transform, "Portrait",
                new Vector2(0.05f, 0.3f), new Vector2(0.95f, 0.95f));
            portrait.AddComponent<Image>().color = new Color(0.3f, 0.3f, 0.3f, 1);

            var nameObj = CreateChild(root.transform, "HeroName",
                new Vector2(0.05f, 0.15f), new Vector2(0.95f, 0.3f));
            var nameTMP = nameObj.AddComponent<TextMeshProUGUI>();
            nameTMP.text = "Nom du héros";
            nameTMP.fontSize = 18;
            nameTMP.color = Color.white;
            nameTMP.alignment = TextAlignmentOptions.Center;

            var levelObj = CreateChild(root.transform, "Level",
                new Vector2(0.05f, 0.05f), new Vector2(0.4f, 0.15f));
            var levelTMP = levelObj.AddComponent<TextMeshProUGUI>();
            levelTMP.text = "Niv.1";
            levelTMP.fontSize = 14;
            levelTMP.color = ColorGold;
            levelTMP.alignment = TextAlignmentOptions.MidlineLeft;

            var starContainer = CreateChild(root.transform, "StarContainer",
                new Vector2(0.4f, 0.05f), new Vector2(0.95f, 0.15f));
            starContainer.AddComponent<HorizontalLayoutGroup>();

            var classIcon = CreateChild(root.transform, "ClassIcon",
                new Vector2(0.75f, 0.85f), new Vector2(0.95f, 0.95f));
            classIcon.AddComponent<Image>().color = ColorGold;

            var rarityBar = CreateChild(root.transform, "RarityBar",
                new Vector2(0, 0.95f), new Vector2(1, 1));
            rarityBar.AddComponent<Image>().color = ColorGold;

            root.AddComponent<UI.Components.HeroCard>();

            SavePrefab(root, "Assets/Resources/Prefabs/UI/HeroCard.prefab");
        }

        static void CreateCurrencyBarPrefab()
        {
            var root = new GameObject("CurrencyBar");
            var rt = root.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(200, 40);

            var layout = root.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.spacing = 8;
            layout.childForceExpandWidth = false;

            var iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(root.transform, false);
            var iconRT = iconObj.AddComponent<RectTransform>();
            iconRT.sizeDelta = new Vector2(32, 32);
            var iconLE = iconObj.AddComponent<LayoutElement>();
            iconLE.preferredWidth = 32;
            iconLE.preferredHeight = 32;
            iconObj.AddComponent<Image>().color = ColorGold;

            var valueObj = new GameObject("Value");
            valueObj.transform.SetParent(root.transform, false);
            valueObj.AddComponent<RectTransform>();
            var valueTMP = valueObj.AddComponent<TextMeshProUGUI>();
            valueTMP.text = "0";
            valueTMP.fontSize = 20;
            valueTMP.color = Color.white;
            valueTMP.alignment = TextAlignmentOptions.MidlineLeft;
            var valueLE = valueObj.AddComponent<LayoutElement>();
            valueLE.flexibleWidth = 1;

            root.AddComponent<UI.Components.CurrencyDisplay>();

            SavePrefab(root, "Assets/Resources/Prefabs/UI/CurrencyBar.prefab");
        }

        static void CreateFormationSlotPrefab()
        {
            var root = new GameObject("FormationSlot");
            var rt = root.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(100, 100);

            var bg = root.AddComponent<Image>();
            bg.color = new Color32(30, 50, 40, 200);

            var border = CreateChild(root.transform, "Border",
                Vector2.zero, Vector2.one);
            var borderImg = border.AddComponent<Image>();
            borderImg.color = Color.clear;
            var outline = border.AddComponent<Outline>();
            outline.effectColor = ColorGold;
            outline.effectDistance = new Vector2(2, 2);

            var portrait = CreateChild(root.transform, "HeroPortrait",
                new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.9f));
            var portraitImg = portrait.AddComponent<Image>();
            portraitImg.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);

            var classLabel = CreateChild(root.transform, "ClassLabel",
                new Vector2(0, 0), new Vector2(1, 0.25f));
            var classTMP = classLabel.AddComponent<TextMeshProUGUI>();
            classTMP.text = "";
            classTMP.fontSize = 12;
            classTMP.color = Color.white;
            classTMP.alignment = TextAlignmentOptions.Bottom;

            SavePrefab(root, "Assets/Resources/Prefabs/UI/FormationSlot.prefab");
        }

        static void CreateBattleHUDPrefab()
        {
            var root = new GameObject("BattleHUD");
            var rt = root.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var turnBar = CreateChild(root.transform, "TurnOrderBar",
                new Vector2(0.05f, 0.9f), new Vector2(0.95f, 0.98f));
            turnBar.AddComponent<Image>().color = new Color(0, 0, 0, 0.6f);
            var turnLayout = turnBar.AddComponent<HorizontalLayoutGroup>();
            turnLayout.spacing = 4;
            turnLayout.childAlignment = TextAnchor.MiddleCenter;
            turnLayout.padding = new RectOffset(10, 10, 2, 2);

            var turnLabel = CreateChild(turnBar.transform, "TurnLabel",
                Vector2.zero, new Vector2(0.15f, 1));
            var turnTMP = turnLabel.AddComponent<TextMeshProUGUI>();
            turnTMP.text = "Tour 1";
            turnTMP.fontSize = 16;
            turnTMP.color = ColorGold;

            var comboCounter = CreateChild(root.transform, "ComboCounter",
                new Vector2(0.85f, 0.82f), new Vector2(0.98f, 0.9f));
            var comboTMP = comboCounter.AddComponent<TextMeshProUGUI>();
            comboTMP.text = "";
            comboTMP.fontSize = 32;
            comboTMP.color = ColorGold;
            comboTMP.alignment = TextAlignmentOptions.TopRight;

            var speedPanel = CreateChild(root.transform, "SpeedButtons",
                new Vector2(0.01f, 0.02f), new Vector2(0.18f, 0.08f));
            speedPanel.AddComponent<Image>().color = new Color(0, 0, 0, 0.5f);
            var speedLayout = speedPanel.AddComponent<HorizontalLayoutGroup>();
            speedLayout.spacing = 4;
            speedLayout.childAlignment = TextAnchor.MiddleCenter;

            string[] speeds = { "x1", "x2", "x3" };
            foreach (var s in speeds)
            {
                var btn = new GameObject($"Btn{s}");
                btn.transform.SetParent(speedPanel.transform, false);
                btn.AddComponent<RectTransform>();
                btn.AddComponent<Image>().color = ColorEmerald;
                btn.AddComponent<Button>();
                var tmp = new GameObject("Label");
                tmp.transform.SetParent(btn.transform, false);
                var tmpRT = tmp.AddComponent<RectTransform>();
                tmpRT.anchorMin = Vector2.zero;
                tmpRT.anchorMax = Vector2.one;
                tmpRT.offsetMin = Vector2.zero;
                tmpRT.offsetMax = Vector2.zero;
                var tmpText = tmp.AddComponent<TextMeshProUGUI>();
                tmpText.text = s;
                tmpText.fontSize = 14;
                tmpText.color = Color.white;
                tmpText.alignment = TextAlignmentOptions.Center;
            }

            var skipBtn = CreateChild(root.transform, "SkipButton",
                new Vector2(0.82f, 0.02f), new Vector2(0.98f, 0.08f));
            skipBtn.AddComponent<Image>().color = ColorEmerald;
            skipBtn.AddComponent<Button>();
            var skipLabel = CreateChild(skipBtn.transform, "Label",
                Vector2.zero, Vector2.one);
            var skipTMP = skipLabel.AddComponent<TextMeshProUGUI>();
            skipTMP.text = "SKIP";
            skipTMP.fontSize = 18;
            skipTMP.color = ColorGold;
            skipTMP.alignment = TextAlignmentOptions.Center;

            var actionTotal = CreateChild(root.transform, "ActionTotal",
                new Vector2(0.3f, 0.02f), new Vector2(0.7f, 0.08f));
            var actionTMP = actionTotal.AddComponent<TextMeshProUGUI>();
            actionTMP.text = "";
            actionTMP.fontSize = 20;
            actionTMP.color = Color.white;
            actionTMP.alignment = TextAlignmentOptions.Center;

            SavePrefab(root, "Assets/Resources/Prefabs/UI/BattleHUD.prefab");
        }

        static void CreateFloatingTextPrefab()
        {
            var root = new GameObject("FloatingText");
            var rt = root.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(200, 50);

            var tmp = root.AddComponent<TextMeshProUGUI>();
            tmp.text = "";
            tmp.fontSize = 28;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontStyle = FontStyles.Bold;
            tmp.enableWordWrapping = false;
            tmp.outlineWidth = 0.2f;
            tmp.outlineColor = Color.black;

            root.AddComponent<Combat3D.FloatingText>();
            root.SetActive(false);

            SavePrefab(root, "Assets/Resources/Prefabs/UI/FloatingText.prefab");
        }

        static void CreateBattleResultPanelPrefab()
        {
            var root = new GameObject("BattleResultPanel");
            var rt = root.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var dimBg = root.AddComponent<Image>();
            dimBg.color = new Color(0, 0, 0, 0.7f);

            var panel = CreateChild(root.transform, "Panel",
                new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f));
            panel.AddComponent<Image>().color = ColorEmerald;
            var panelOutline = panel.AddComponent<Outline>();
            panelOutline.effectColor = ColorGold;
            panelOutline.effectDistance = new Vector2(2, 2);

            var resultText = CreateChild(panel.transform, "ResultText",
                new Vector2(0.1f, 0.75f), new Vector2(0.9f, 0.95f));
            var resultTMP = resultText.AddComponent<TextMeshProUGUI>();
            resultTMP.text = "VICTOIRE !";
            resultTMP.fontSize = 48;
            resultTMP.color = ColorGold;
            resultTMP.alignment = TextAlignmentOptions.Center;
            resultTMP.fontStyle = FontStyles.Bold;

            var rewardsLabel = CreateChild(panel.transform, "RewardsLabel",
                new Vector2(0.1f, 0.6f), new Vector2(0.9f, 0.72f));
            var rewardsLabelTMP = rewardsLabel.AddComponent<TextMeshProUGUI>();
            rewardsLabelTMP.text = "Récompenses";
            rewardsLabelTMP.fontSize = 24;
            rewardsLabelTMP.color = Color.white;
            rewardsLabelTMP.alignment = TextAlignmentOptions.Center;

            var rewardsList = CreateChild(panel.transform, "RewardsList",
                new Vector2(0.1f, 0.25f), new Vector2(0.9f, 0.6f));
            var rewardsLayout = rewardsList.AddComponent<VerticalLayoutGroup>();
            rewardsLayout.spacing = 8;
            rewardsLayout.childAlignment = TextAnchor.UpperCenter;

            var btnContinue = CreateChild(panel.transform, "BtnSuivant",
                new Vector2(0.1f, 0.05f), new Vector2(0.48f, 0.2f));
            btnContinue.AddComponent<Image>().color = ColorAccent;
            btnContinue.AddComponent<Button>();
            var continueTxt = CreateChild(btnContinue.transform, "Label",
                Vector2.zero, Vector2.one);
            var continueTMP = continueTxt.AddComponent<TextMeshProUGUI>();
            continueTMP.text = "Suivant";
            continueTMP.fontSize = 22;
            continueTMP.color = ColorBlack;
            continueTMP.alignment = TextAlignmentOptions.Center;

            var btnQuit = CreateChild(panel.transform, "BtnQuitter",
                new Vector2(0.52f, 0.05f), new Vector2(0.9f, 0.2f));
            btnQuit.AddComponent<Image>().color = new Color32(80, 30, 30, 255);
            btnQuit.AddComponent<Button>();
            var quitTxt = CreateChild(btnQuit.transform, "Label",
                Vector2.zero, Vector2.one);
            var quitTMP = quitTxt.AddComponent<TextMeshProUGUI>();
            quitTMP.text = "Quitter";
            quitTMP.fontSize = 22;
            quitTMP.color = Color.white;
            quitTMP.alignment = TextAlignmentOptions.Center;

            SavePrefab(root, "Assets/Resources/Prefabs/UI/BattleResultPanel.prefab");
        }

        static void CreateUnitPlaceholderPrefab()
        {
            var root = new GameObject("UnitPlaceholder");

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(root.transform);
            body.transform.localPosition = new Vector3(0, 1, 0);
            body.transform.localScale = new Vector3(0.6f, 0.8f, 0.6f);

            var hpCanvas = new GameObject("HPCanvas");
            hpCanvas.transform.SetParent(root.transform);
            hpCanvas.transform.localPosition = new Vector3(0, 2.2f, 0);
            var canvas = hpCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var canvasRT = hpCanvas.GetComponent<RectTransform>();
            canvasRT.sizeDelta = new Vector2(1.2f, 0.15f);
            canvasRT.localScale = Vector3.one;

            var hpBg = new GameObject("HPBackground");
            hpBg.transform.SetParent(hpCanvas.transform, false);
            var hpBgRT = hpBg.AddComponent<RectTransform>();
            hpBgRT.anchorMin = Vector2.zero;
            hpBgRT.anchorMax = Vector2.one;
            hpBgRT.offsetMin = Vector2.zero;
            hpBgRT.offsetMax = Vector2.zero;
            hpBg.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 0.8f);

            var hpFill = new GameObject("HPFill");
            hpFill.transform.SetParent(hpCanvas.transform, false);
            var hpFillRT = hpFill.AddComponent<RectTransform>();
            hpFillRT.anchorMin = Vector2.zero;
            hpFillRT.anchorMax = Vector2.one;
            hpFillRT.offsetMin = new Vector2(2, 2);
            hpFillRT.offsetMax = new Vector2(-2, -2);
            hpFill.AddComponent<Image>().color = ColorAccent;

            root.AddComponent<Combat3D.BattleUnitView>();

            SavePrefab(root, "Assets/Resources/Prefabs/Battle/UnitPlaceholder.prefab");
        }

        static void CreateBattleArenaPrefab()
        {
            var root = new GameObject("BattleArena");

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(root.transform);
            ground.transform.localScale = new Vector3(3, 1, 2);

            CreateFormationAnchors(root.transform, "AllyFormation", -5f);
            CreateFormationAnchors(root.transform, "EnemyFormation", 5f);

            root.AddComponent<Combat3D.BattleSceneManager>();

            SavePrefab(root, "Assets/Resources/Prefabs/Battle/BattleArena.prefab");
        }

        static void CreateFormationAnchors(Transform parent, string name, float xOffset)
        {
            var container = new GameObject(name);
            container.transform.SetParent(parent);
            container.transform.localPosition = new Vector3(xOffset, 0, 0);

            string[] lines = { "Front", "Mid", "Back" };
            float[] zOffsets = { 0, -1.5f, -3f };
            for (int line = 0; line < 3; line++)
            {
                for (int slot = 0; slot < 3; slot++)
                {
                    var anchor = new GameObject($"Anchor_{lines[line]}_{slot}");
                    anchor.transform.SetParent(container.transform);
                    anchor.transform.localPosition = new Vector3(zOffsets[line], 0, (slot - 1) * 2f);
                }
            }
        }

        static GameObject CreateChild(Transform parent, string name,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return obj;
        }

        static void SavePrefab(GameObject obj, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(obj, path);
            Object.DestroyImmediate(obj);
        }
    }
}
