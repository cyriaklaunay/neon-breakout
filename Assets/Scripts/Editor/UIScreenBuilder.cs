#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

namespace MagicLegends.Editor
{
    public static class UIScreenBuilder
    {
        static readonly Color Black     = new Color32(16, 27, 24, 255);
        static readonly Color Emerald   = new Color32(22, 59, 45, 255);
        static readonly Color EmeraldDk = new Color32(14, 42, 30, 255);
        static readonly Color Gold      = new Color32(231, 195, 106, 255);
        static readonly Color GoldLight = new Color32(240, 215, 150, 255);
        static readonly Color Accent    = new Color32(57, 217, 138, 255);
        static readonly Color White     = Color.white;
        static readonly Color Gray      = new Color32(160, 160, 160, 255);
        static readonly Color Red       = new Color32(220, 60, 60, 255);
        static readonly Color Purple    = new Color32(156, 39, 176, 255);
        static readonly Color Blue      = new Color32(33, 150, 243, 255);
        static readonly Color SemiTrans = new Color(0, 0, 0, 0.7f);

        const string PrefabRoot = "Assets/Resources/Prefabs/UI/Screens";

        [MenuItem("Magic Legends/Generate UI Screens")]
        public static void GenerateAll()
        {
            EnsureDir(PrefabRoot);
            BuildTitleScreen();
            BuildHomeScreen();
            BuildHeroDetailScreen();
            BuildBattleHUD();
            BuildBattleResultScreen();
            BuildFormationScreen();
            BuildGachaScreen();
            BuildSettingsScreen();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MagicLegends] 8 UI screen prefabs generated in " + PrefabRoot);
        }

        // ── TitleScreen ───────────────────────────────────────────
        static void BuildTitleScreen()
        {
            var root = CreateCanvasRoot("TitleScreen_Full");

            var bg = AddPanel(root, "Background", Stretch(), Black);

            // Logo
            var logoArea = AddRect(root, "LogoArea", AnchorTop(0f, 0.4f));
            var logo = AddImage(logoArea, "Logo", Centered(400, 400), new Color32(50, 80, 60, 255));

            // Title
            var title = AddTMP(root, "Title", Anchored(0.5f, 0.35f, 800, 90),
                "MAGIC LEGENDS", 72, Gold, TextAlignmentOptions.Center);

            var subtitle = AddTMP(root, "Subtitle", Anchored(0.5f, 0.30f, 600, 40),
                "Légendes Magiques", 28, GoldLight, TextAlignmentOptions.Center);

            // Buttons
            var btnArea = AddRect(root, "ButtonArea", AnchorBot(0.2f, 0.55f));
            var layout = btnArea.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 20;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            CreateStyledButton(btnArea, "BtnJouer", "JOUER", 400, 80, 36);
            CreateStyledButton(btnArea, "BtnParametres", "PARAMÈTRES", 300, 60, 28);
            CreateStyledButton(btnArea, "BtnCredits", "CRÉDITS", 300, 60, 28);

            // Tap to start
            var tap = AddTMP(root, "TapToStart", Anchored(0.5f, 0.15f, 600, 40),
                "Appuyez pour commencer", 24, Gray, TextAlignmentOptions.Center);

            // Loading bar
            var loadBg = AddImage(root, "LoadBarBg", AnchoredBot(0.5f, 0.03f, 800, 8),
                new Color32(40, 40, 40, 255));
            var loadFill = AddImage(loadBg, "LoadBarFill", StretchH(0, 0), Accent);
            loadBg.SetActive(false);

            // Version
            AddTMP(root, "Version", AnchoredCorner(1f, 0f, 200, 30, 10, 5),
                "v0.1.0 Alpha", 16, Gray, TextAlignmentOptions.BottomRight);

            SavePrefab(root, "TitleScreen_Full");
        }

        // ── HomeScreen ────────────────────────────────────────────
        static void BuildHomeScreen()
        {
            var root = CreateCanvasRoot("HomeScreen_Full");
            AddPanel(root, "Background", Stretch(), Black);

            // Top bar
            var topBar = AddPanel(root, "TopBar", AnchorTopBar(120), Emerald);

            // Player info left
            var playerInfo = AddRect(topBar, "PlayerInfo", AnchorLeft(0, 0.1f, 300));
            var avatar = AddImage(playerInfo, "AvatarFrame", AnchoredLeft(50, 0.5f, 80, 80),
                new Color32(80, 80, 80, 255));
            AddTMP(playerInfo, "PlayerName", AnchoredLeft(130, 0.6f, 150, 30),
                "Joueur", 22, White, TextAlignmentOptions.Left);
            AddTMP(playerInfo, "PlayerLevel", AnchoredLeft(130, 0.35f, 150, 24),
                "Niv. 1", 18, GoldLight, TextAlignmentOptions.Left);

            // Currency center
            var currencies = AddRect(topBar, "Currencies", AnchorCenter(400, 60));
            var cLayout = currencies.AddComponent<HorizontalLayoutGroup>();
            cLayout.spacing = 30;
            cLayout.childAlignment = TextAnchor.MiddleCenter;
            cLayout.childForceExpandWidth = false;
            cLayout.childForceExpandHeight = false;
            CreateCurrencySlot(currencies, "Gold", new Color32(255, 215, 0, 255), "0");
            CreateCurrencySlot(currencies, "Mana", new Color32(50, 130, 255, 255), "0");
            CreateCurrencySlot(currencies, "Gem", new Color32(80, 220, 120, 255), "0");

            // Settings right
            var settingsBtn = AddImage(topBar, "SettingsBtn", AnchoredRight(40, 0.5f, 60, 60),
                new Color32(60, 60, 60, 200));
            settingsBtn.AddComponent<Button>();
            AddTMP(settingsBtn, "Icon", Stretch(), "⚙", 32, White, TextAlignmentOptions.Center);

            // Menu grid 3x3
            var gridArea = AddRect(root, "MenuGrid", AnchorMiddle(0.08f, 0.92f, 0.12f, 0.85f));
            var grid = gridArea.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(200, 200);
            grid.spacing = new Vector2(30, 25);
            grid.childAlignment = TextAnchor.MiddleCenter;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;

            string[] labels = { "Aventure", "Héros", "Formation",
                                "Invocation", "Équipement", "Grimoire",
                                "Arène PvP", "Guilde", "Boutique" };
            int[] unlockLevels = { 1, 1, 1, 5, 8, 10, 15, 20, 1 };

            for (int i = 0; i < labels.Length; i++)
            {
                var cell = CreateMenuButton(gridArea, labels[i], unlockLevels[i]);
            }

            // Bottom nav
            var navBar = AddPanel(root, "NavBar", AnchorBotBar(80), EmeraldDk);
            var navLayout = navBar.AddComponent<HorizontalLayoutGroup>();
            navLayout.spacing = 0;
            navLayout.childAlignment = TextAnchor.MiddleCenter;
            navLayout.childForceExpandWidth = true;
            navLayout.childForceExpandHeight = true;

            string[] tabs = { "Accueil", "Héros", "Combat", "Social", "Plus" };
            for (int i = 0; i < tabs.Length; i++)
            {
                var tab = CreateObj(navBar, "Tab_" + tabs[i]);
                var le = tab.AddComponent<LayoutElement>();
                le.flexibleWidth = 1;
                var tabImg = tab.AddComponent<Image>();
                tabImg.color = i == 0 ? Accent : Color.clear;
                AddTMP(tab, "Label", Stretch(),
                    tabs[i], 18, i == 0 ? Black : White, TextAlignmentOptions.Center);
                tab.AddComponent<Button>();
            }

            SavePrefab(root, "HomeScreen_Full");
        }

        // ── HeroDetailScreen ──────────────────────────────────────
        static void BuildHeroDetailScreen()
        {
            var root = CreateCanvasRoot("HeroDetailScreen");
            AddPanel(root, "Background", Stretch(), Black);

            // Back button
            var backBtn = CreateStyledButton(root, "BtnBack", "← Retour", 160, 50, 20);
            SetAnchored(backBtn, 0f, 1f, 90, -35, 160, 50);

            // Left panel: portrait
            var left = AddPanel(root, "LeftPanel", AnchorMiddle(0f, 0.4f, 0f, 1f),
                new Color32(20, 35, 30, 255));
            AddImage(left, "Portrait", Stretch(), new Color32(60, 80, 70, 180));
            AddImage(left, "NatureBadge", AnchoredCornerTL(10, 10, 60, 60),
                new Color32(100, 100, 100, 200));
            AddPanel(left, "RarityFrame", Stretch(), Color.clear)
                .AddComponent<Outline>().effectColor = Gold;

            // Right panel
            var right = AddRect(root, "RightPanel", AnchorMiddle(0.42f, 1f, 0.02f, 0.98f));

            float y = 0.95f;
            // Name row
            AddTMP(right, "HeroName", AnchoredInPanel(0.3f, y, 400, 50),
                "Aldric", 42, Gold, TextAlignmentOptions.Left);
            y -= 0.07f;
            AddTMP(right, "ClassBadge", AnchoredInPanel(0.3f, y, 300, 30),
                "Tank · Terre", 22, GoldLight, TextAlignmentOptions.Left);

            // Stars
            y -= 0.07f;
            var stars = AddRect(right, "Stars", AnchoredInPanel(0.3f, y, 400, 40));
            var sLayout = stars.AddComponent<HorizontalLayoutGroup>();
            sLayout.spacing = 8;
            sLayout.childForceExpandWidth = false;
            sLayout.childForceExpandHeight = false;
            for (int i = 0; i < 10; i++)
            {
                var star = AddImage(stars, "Star" + i, Vector4.zero,
                    i < 5 ? new Color32(255, 215, 0, 255) : new Color32(80, 80, 80, 100));
                var sle = star.AddComponent<LayoutElement>();
                sle.preferredWidth = 30;
                sle.preferredHeight = 30;
            }

            // Level bar
            y -= 0.08f;
            AddTMP(right, "LevelText", AnchoredInPanel(0.3f, y, 300, 30),
                "Niv. 1 / 30", 20, White, TextAlignmentOptions.Left);
            y -= 0.04f;
            var xpBg = AddImage(right, "XPBarBg", AnchoredInPanel(0.5f, y, 500, 16),
                new Color32(40, 40, 40, 255));
            AddImage(xpBg, "XPBarFill", StretchH(0, 0), Accent);

            // Stats
            y -= 0.07f;
            AddTMP(right, "StatsHeader", AnchoredInPanel(0.3f, y, 300, 30),
                "Statistiques", 24, Gold, TextAlignmentOptions.Left);
            y -= 0.05f;
            string[] statLabels = { "PV: 15 000", "ATQ: 800", "DÉF: 1 200", "VIT: 85", "Crit%: 10,0%", "CritDMG: 150,0%" };
            for (int i = 0; i < statLabels.Length; i++)
            {
                float col = (i % 2 == 0) ? 0.25f : 0.65f;
                float row = y - (i / 2) * 0.045f;
                AddTMP(right, "Stat" + i, AnchoredInPanel(col, row, 200, 26),
                    statLabels[i], 18, White, TextAlignmentOptions.Left);
            }

            // Skills
            y -= 0.19f;
            AddTMP(right, "SkillsHeader", AnchoredInPanel(0.3f, y, 300, 30),
                "Compétences", 24, Gold, TextAlignmentOptions.Left);
            y -= 0.06f;
            string[] skillNames = { "T1 · Frappe", "T2 · Bastion", "T3 · Séisme" };
            for (int i = 0; i < 3; i++)
            {
                var slot = AddRect(right, "Skill" + i, AnchoredInPanel(0.5f, y, 500, 55));
                AddImage(slot, "Icon", AnchoredLeft(30, 0.5f, 45, 45),
                    new Color32(70, 70, 70, 200));
                AddTMP(slot, "Name", AnchoredLeft(80, 0.65f, 300, 24),
                    skillNames[i], 18, GoldLight, TextAlignmentOptions.Left);
                AddTMP(slot, "Desc", AnchoredLeft(80, 0.3f, 400, 20),
                    "Description de la compétence...", 14, Gray, TextAlignmentOptions.Left);
                y -= 0.065f;
            }

            // Bottom buttons
            var btnRow = AddRect(root, "ActionButtons", AnchorBotBar(70));
            var bLayout = btnRow.AddComponent<HorizontalLayoutGroup>();
            bLayout.spacing = 20;
            bLayout.childAlignment = TextAnchor.MiddleCenter;
            bLayout.childForceExpandWidth = false;
            bLayout.childForceExpandHeight = false;
            bLayout.padding = new RectOffset(40, 40, 5, 5);

            CreateColorButton(btnRow, "BtnAmeliorer", "Améliorer", 200, 55, 22, Accent, Black);
            CreateColorButton(btnRow, "BtnEveiller", "Éveiller", 200, 55, 22, Purple, White);
            CreateColorButton(btnRow, "BtnEquiper", "Équiper", 200, 55, 22, Blue, White);

            SavePrefab(root, "HeroDetailScreen");
        }

        // ── BattleHUD ─────────────────────────────────────────────
        static void BuildBattleHUD()
        {
            var root = CreateCanvasRoot("BattleHUD_Full");

            // Top bar
            var topBar = AddPanel(root, "TopBar", AnchorTopBar(60), new Color(0, 0, 0, 0.6f));
            AddTMP(topBar, "TurnCounter", AnchoredLeft(100, 0.5f, 200, 40),
                "Tour 1/20", 24, White, TextAlignmentOptions.Left);
            AddTMP(topBar, "PhaseIndicator", Anchored(0.5f, 0.5f, 300, 40),
                "T1 Attaque", 28, Gold, TextAlignmentOptions.Center);
            AddTMP(topBar, "Timer", AnchoredRight(80, 0.5f, 120, 40),
                "00:00", 22, White, TextAlignmentOptions.Right);

            // Ally HP bars (left)
            var allyBars = AddRect(root, "AllyHPBars", AnchorMiddle(0.01f, 0.18f, 0.15f, 0.88f));
            var aLayout = allyBars.AddComponent<VerticalLayoutGroup>();
            aLayout.spacing = 8;
            aLayout.childAlignment = TextAnchor.UpperLeft;
            aLayout.childForceExpandHeight = false;
            aLayout.childForceExpandWidth = true;
            for (int i = 0; i < 5; i++)
                CreateHPBarUnit(allyBars, "Ally" + i, "Allié " + (i + 1));

            // Enemy HP bars (right)
            var enemyBars = AddRect(root, "EnemyHPBars", AnchorMiddle(0.82f, 0.99f, 0.15f, 0.88f));
            var eLayout = enemyBars.AddComponent<VerticalLayoutGroup>();
            eLayout.spacing = 8;
            eLayout.childAlignment = TextAnchor.UpperRight;
            eLayout.childForceExpandHeight = false;
            eLayout.childForceExpandWidth = true;
            for (int i = 0; i < 5; i++)
                CreateHPBarUnit(enemyBars, "Enemy" + i, "Ennemi " + (i + 1));

            // Bottom left: speed buttons
            var speedArea = AddRect(root, "SpeedButtons", AnchorMiddle(0.02f, 0.2f, 0.02f, 0.1f));
            var spLayout = speedArea.AddComponent<HorizontalLayoutGroup>();
            spLayout.spacing = 10;
            spLayout.childForceExpandWidth = false;
            spLayout.childForceExpandHeight = false;
            CreateColorButton(speedArea, "Speedx1", "x1", 60, 40, 18, Emerald, White);
            CreateColorButton(speedArea, "Speedx2", "x2", 60, 40, 18, Emerald, White);
            CreateColorButton(speedArea, "Speedx3", "x3", 60, 40, 18, Emerald, White);

            // Bottom center: action log
            var logArea = AddPanel(root, "ActionLog", AnchorMiddle(0.25f, 0.75f, 0.02f, 0.12f),
                new Color(0, 0, 0, 0.5f));
            AddTMP(logArea, "LogText", Stretch(),
                "Combat en cours...", 16, Gray, TextAlignmentOptions.BottomLeft);

            // Bottom right: skip / pause
            var ctrlArea = AddRect(root, "Controls", AnchorMiddle(0.8f, 0.98f, 0.02f, 0.1f));
            var cLayout2 = ctrlArea.AddComponent<HorizontalLayoutGroup>();
            cLayout2.spacing = 10;
            cLayout2.childAlignment = TextAnchor.MiddleRight;
            cLayout2.childForceExpandWidth = false;
            cLayout2.childForceExpandHeight = false;
            CreateColorButton(ctrlArea, "BtnSkip", "Passer", 110, 45, 18, Gold, Black);
            CreateColorButton(ctrlArea, "BtnPause", "Pause", 100, 45, 18, Emerald, White);

            SavePrefab(root, "BattleHUD_Full");
        }

        // ── BattleResultScreen ────────────────────────────────────
        static void BuildBattleResultScreen()
        {
            var root = CreateCanvasRoot("BattleResultScreen_Full");
            AddPanel(root, "Overlay", Stretch(), SemiTrans);

            // Center panel
            var panel = AddPanel(root, "Panel", Centered(800, 600), Emerald);
            panel.AddComponent<Outline>().effectColor = Gold;

            // Result text
            AddTMP(panel, "ResultText", Anchored(0.5f, 0.88f, 600, 70),
                "VICTOIRE !", 56, Gold, TextAlignmentOptions.Center);

            // Stars
            var starsRow = AddRect(panel, "Stars", Anchored(0.5f, 0.75f, 250, 60));
            var stLayout = starsRow.AddComponent<HorizontalLayoutGroup>();
            stLayout.spacing = 20;
            stLayout.childAlignment = TextAnchor.MiddleCenter;
            stLayout.childForceExpandWidth = false;
            stLayout.childForceExpandHeight = false;
            for (int i = 0; i < 3; i++)
            {
                var s = AddImage(starsRow, "Star" + i, Vector4.zero,
                    i < 2 ? new Color32(255, 215, 0, 255) : new Color32(80, 80, 80, 100));
                var le = s.AddComponent<LayoutElement>();
                le.preferredWidth = 50;
                le.preferredHeight = 50;
            }

            // Rewards
            AddTMP(panel, "RewardsHeader", Anchored(0.5f, 0.62f, 400, 35),
                "Récompenses", 26, GoldLight, TextAlignmentOptions.Center);

            var rewardsGrid = AddRect(panel, "RewardsGrid", Anchored(0.5f, 0.48f, 600, 100));
            var rGrid = rewardsGrid.AddComponent<HorizontalLayoutGroup>();
            rGrid.spacing = 20;
            rGrid.childAlignment = TextAnchor.MiddleCenter;
            rGrid.childForceExpandWidth = false;
            rGrid.childForceExpandHeight = false;
            for (int i = 0; i < 4; i++)
            {
                var reward = CreateObj(rewardsGrid, "Reward" + i);
                var rle = reward.AddComponent<LayoutElement>();
                rle.preferredWidth = 80;
                rle.preferredHeight = 90;
                AddImage(reward, "Icon", Centered(60, 60), new Color32(80, 80, 80, 200));
                AddTMP(reward, "Qty", Anchored(0.5f, 0.05f, 80, 24),
                    "x100", 16, White, TextAlignmentOptions.Center);
            }

            // MVP
            AddTMP(panel, "MVPLabel", Anchored(0.5f, 0.3f, 400, 30),
                "MVP : Aldric", 22, Gold, TextAlignmentOptions.Center);
            AddImage(panel, "MVPPortrait", Anchored(0.5f, 0.2f, 70, 70),
                new Color32(80, 80, 80, 200));

            // Buttons
            var btns = AddRect(panel, "Buttons", Anchored(0.5f, 0.07f, 500, 60));
            var blay = btns.AddComponent<HorizontalLayoutGroup>();
            blay.spacing = 40;
            blay.childAlignment = TextAnchor.MiddleCenter;
            blay.childForceExpandWidth = false;
            blay.childForceExpandHeight = false;
            CreateColorButton(btns, "BtnContinuer", "Continuer", 200, 55, 24, Accent, Black);
            CreateColorButton(btns, "BtnQuitter", "Quitter", 200, 55, 24, Red, White);

            SavePrefab(root, "BattleResultScreen_Full");
        }

        // ── FormationScreen ───────────────────────────────────────
        static void BuildFormationScreen()
        {
            var root = CreateCanvasRoot("FormationScreen_Full");
            AddPanel(root, "Background", Stretch(), Black);

            // Header
            AddTMP(root, "Header", AnchoredTop(0.5f, 50),
                "Formation", 36, Gold, TextAlignmentOptions.Center);

            // Left panel: formation grid
            var left = AddPanel(root, "FormationPanel", AnchorMiddle(0.02f, 0.55f, 0.08f, 0.9f),
                new Color32(20, 35, 30, 200));

            string[] rowLabels = { "Arrière", "Milieu", "Avant" };
            for (int row = 0; row < 3; row++)
            {
                float yNorm = 0.85f - row * 0.25f;
                AddTMP(left, "RowLabel" + row, AnchoredInPanel(0.12f, yNorm + 0.05f, 100, 24),
                    rowLabels[row], 16, GoldLight, TextAlignmentOptions.Center);
                for (int col = 0; col < 3; col++)
                {
                    float xNorm = 0.3f + col * 0.25f;
                    var slot = AddImage(left, $"Slot_{row}_{col}",
                        AnchoredInPanel(xNorm, yNorm, 100, 100), new Color32(40, 60, 50, 200));
                    AddTMP(slot, "Plus", Stretch(), "+", 36, Gray, TextAlignmentOptions.Center);
                    slot.AddComponent<Button>();
                }
            }

            // Support slot
            AddTMP(left, "SupportLabel", AnchoredInPanel(0.5f, 0.12f, 150, 24),
                "Support", 18, GoldLight, TextAlignmentOptions.Center);
            var support = AddImage(left, "SupportSlot", AnchoredInPanel(0.5f, 0.05f, 120, 70),
                new Color32(50, 40, 60, 200));
            support.AddComponent<Button>();
            AddTMP(support, "Plus", Stretch(), "+", 28, Gray, TextAlignmentOptions.Center);

            // Right panel: hero roster
            var right = AddPanel(root, "RosterPanel", AnchorMiddle(0.57f, 0.98f, 0.08f, 0.9f),
                new Color32(20, 35, 30, 200));

            // Search
            var searchBg = AddImage(right, "SearchBar", AnchoredInPanel(0.5f, 0.95f, 380, 36),
                new Color32(30, 50, 40, 255));
            AddTMP(searchBg, "Placeholder", Stretch(),
                "  Rechercher...", 16, Gray, TextAlignmentOptions.Left);

            // Filter tabs
            var filters = AddRect(right, "Filters", AnchoredInPanel(0.5f, 0.88f, 400, 32));
            var fLayout = filters.AddComponent<HorizontalLayoutGroup>();
            fLayout.spacing = 4;
            fLayout.childForceExpandWidth = true;
            fLayout.childForceExpandHeight = true;
            string[] filterNames = { "Tous", "Tank", "Soutien", "Mage", "Assassin", "Combattant" };
            for (int i = 0; i < filterNames.Length; i++)
            {
                var fb = CreateObj(filters, "Filter" + i);
                fb.AddComponent<LayoutElement>();
                var fImg = fb.AddComponent<Image>();
                fImg.color = i == 0 ? Accent : Emerald;
                AddTMP(fb, "Label", Stretch(), filterNames[i], 11,
                    i == 0 ? Black : White, TextAlignmentOptions.Center);
                fb.AddComponent<Button>();
            }

            // Roster scroll area
            var scrollBg = AddRect(right, "RosterScroll", AnchoredInPanel(0.5f, 0.42f, 400, 350));
            var scrollImg = scrollBg.AddComponent<Image>();
            scrollImg.color = new Color32(15, 25, 20, 200);
            var scroll = scrollBg.AddComponent<ScrollRect>();

            var content = AddRect(scrollBg, "Content", Stretch());
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0, 1);
            crt.anchorMax = new Vector2(1, 1);
            crt.pivot = new Vector2(0.5f, 1);
            crt.sizeDelta = new Vector2(0, 800);
            var gLayout = content.AddComponent<GridLayoutGroup>();
            gLayout.cellSize = new Vector2(120, 160);
            gLayout.spacing = new Vector2(8, 8);
            gLayout.childAlignment = TextAnchor.UpperLeft;
            gLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gLayout.constraintCount = 3;
            scroll.content = crt;

            for (int i = 0; i < 6; i++)
            {
                var card = CreateObj(content, "HeroCard" + i);
                card.AddComponent<LayoutElement>();
                var ci = card.AddComponent<Image>();
                ci.color = Emerald;
                AddImage(card, "Portrait", Centered(90, 90), new Color32(80, 80, 80, 180));
                AddTMP(card, "Name", Anchored(0.5f, 0.08f, 110, 22),
                    "Héros", 14, White, TextAlignmentOptions.Center);
                card.AddComponent<Button>();
            }

            // Bottom: confirm + power
            AddTMP(root, "TeamPower", Anchored(0.3f, 0.03f, 300, 30),
                "Puissance : 45 230", 20, GoldLight, TextAlignmentOptions.Center);
            CreateColorButton(root, "BtnConfirm", "Confirmer", 250, 60, 26, Accent, Black);
            SetAnchored(root.transform.Find("BtnConfirm").gameObject, 0.75f, 0.03f, 0, 0, 250, 60);

            SavePrefab(root, "FormationScreen_Full");
        }

        // ── GachaScreen ───────────────────────────────────────────
        static void BuildGachaScreen()
        {
            var root = CreateCanvasRoot("GachaScreen");
            AddPanel(root, "Background", Stretch(), new Color32(10, 15, 25, 255));

            // Particle hint area
            AddTMP(root, "ParticleHint", Anchored(0.5f, 0.92f, 400, 30),
                "✦ Invocation ✦", 28, GoldLight, TextAlignmentOptions.Center);

            // Crystal orb
            var orb = AddImage(root, "CrystalOrb", Anchored(0.5f, 0.6f, 250, 250),
                new Color32(60, 200, 130, 100));
            AddImage(orb, "InnerGlow", Centered(150, 150), new Color32(80, 255, 170, 60));

            // Banner info
            var banner = AddPanel(root, "BannerInfo", Anchored(0.5f, 0.35f, 500, 80),
                new Color32(20, 35, 30, 220));
            AddImage(banner, "FeaturedPortrait", AnchoredLeft(50, 0.5f, 60, 60),
                new Color32(80, 80, 80, 200));
            AddTMP(banner, "FeaturedName", AnchoredLeft(120, 0.65f, 300, 28),
                "Lyria ★ Taux augmenté !", 20, Gold, TextAlignmentOptions.Left);
            AddTMP(banner, "PityCounter", AnchoredLeft(120, 0.3f, 350, 22),
                "Garantie SSR dans 50 invocations", 16, Gray, TextAlignmentOptions.Left);

            // Buttons
            var btns = AddRect(root, "InvokeButtons", Anchored(0.5f, 0.17f, 550, 70));
            var bLay = btns.AddComponent<HorizontalLayoutGroup>();
            bLay.spacing = 30;
            bLay.childAlignment = TextAnchor.MiddleCenter;
            bLay.childForceExpandWidth = false;
            bLay.childForceExpandHeight = false;

            var btn1 = CreateColorButton(btns, "Invoke1", "Invocation x1\n300 Gemmes", 240, 65, 18, Emerald, White);
            var btn10 = CreateColorButton(btns, "Invoke10", "Invocation x10\n2 700 Gemmes", 240, 65, 18, Gold, Black);

            // Free note
            AddTMP(root, "FreeNote", Anchored(0.5f, 0.06f, 500, 24),
                "Toutes les gemmes sont gratuites", 16, Accent, TextAlignmentOptions.Center);

            // History button
            CreateColorButton(root, "BtnHistory", "Historique", 140, 40, 16, Emerald, White);
            SetAnchored(root.transform.Find("BtnHistory").gameObject, 0.9f, 0.95f, 0, 0, 140, 40);

            SavePrefab(root, "GachaScreen");
        }

        // ── SettingsScreen ────────────────────────────────────────
        static void BuildSettingsScreen()
        {
            var root = CreateCanvasRoot("SettingsScreen_Full");
            AddPanel(root, "Overlay", Stretch(), SemiTrans);

            var panel = AddPanel(root, "Panel", Centered(700, 500), Emerald);
            panel.AddComponent<Outline>().effectColor = Gold;

            // Close button
            var close = CreateColorButton(panel, "BtnClose", "✕", 40, 40, 24, Red, White);
            SetAnchored(close, 1f, 1f, -30, -30, 40, 40);

            // Title
            AddTMP(panel, "Title", Anchored(0.5f, 0.93f, 400, 40),
                "Paramètres", 32, Gold, TextAlignmentOptions.Center);

            // Tabs
            var tabs = AddRect(panel, "Tabs", Anchored(0.5f, 0.83f, 600, 40));
            var tLay = tabs.AddComponent<HorizontalLayoutGroup>();
            tLay.spacing = 5;
            tLay.childForceExpandWidth = true;
            tLay.childForceExpandHeight = true;
            string[] tabNames = { "Général", "Audio", "Graphiques", "Compte" };
            for (int i = 0; i < tabNames.Length; i++)
            {
                var t = CreateObj(tabs, "Tab" + i);
                t.AddComponent<LayoutElement>();
                var tImg = t.AddComponent<Image>();
                tImg.color = i == 0 ? Accent : EmeraldDk;
                AddTMP(t, "Label", Stretch(), tabNames[i], 16,
                    i == 0 ? Black : White, TextAlignmentOptions.Center);
                t.AddComponent<Button>();
            }

            // Content area
            var content = AddRect(panel, "Content", AnchorMiddle(0.05f, 0.95f, 0.1f, 0.75f));

            // Audio settings (shown by default)
            float y = 0.9f;
            CreateSliderRow(content, "Musique", y); y -= 0.22f;
            CreateSliderRow(content, "Effets sonores", y); y -= 0.22f;
            CreateSliderRow(content, "Voix", y); y -= 0.22f;

            // Quality row
            AddTMP(content, "QualityLabel", AnchoredInPanel(0.15f, y, 200, 28),
                "Qualité", 18, White, TextAlignmentOptions.Left);
            var qualBg = AddImage(content, "QualityDropdown", AnchoredInPanel(0.65f, y, 200, 32),
                EmeraldDk);
            AddTMP(qualBg, "Value", Stretch(),
                "  Moyen ▾", 16, White, TextAlignmentOptions.Left);

            SavePrefab(root, "SettingsScreen_Full");
        }

        // ══════════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════════

        static void EnsureDir(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                var parts = path.Split('/');
                string current = parts[0];
                for (int i = 1; i < parts.Length; i++)
                {
                    string next = current + "/" + parts[i];
                    if (!AssetDatabase.IsValidFolder(next))
                        AssetDatabase.CreateFolder(current, parts[i]);
                    current = next;
                }
            }
        }

        static GameObject CreateCanvasRoot(string name)
        {
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return go;
        }

        static GameObject CreateObj(GameObject parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.AddComponent<RectTransform>();
            return go;
        }

        static GameObject AddRect(GameObject parent, string name, Vector4 anchors)
        {
            var go = CreateObj(parent, name);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(anchors.x, anchors.y);
            rt.anchorMax = new Vector2(anchors.z, anchors.w);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return go;
        }

        static GameObject AddPanel(GameObject parent, string name, Vector4 anchors, Color color)
        {
            var go = AddRect(parent, name, anchors);
            var img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        static GameObject AddImage(GameObject parent, string name, Vector4 pos, Color color)
        {
            var go = CreateObj(parent, name);
            var img = go.AddComponent<Image>();
            img.color = color;
            if (pos != Vector4.zero)
            {
                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(pos.x, pos.y);
                rt.anchorMax = new Vector2(pos.x, pos.y);
                rt.sizeDelta = new Vector2(pos.z, pos.w);
            }
            return go;
        }

        static GameObject AddTMP(GameObject parent, string name, Vector4 pos,
            string text, float size, Color color, TextAlignmentOptions align)
        {
            var go = CreateObj(parent, name);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.enableAutoSizing = false;
            tmp.overflowMode = TextOverflowModes.Ellipsis;

            var rt = go.GetComponent<RectTransform>();
            if (pos.z > 1 || pos.w > 1) // sized anchor
            {
                rt.anchorMin = new Vector2(pos.x, pos.y);
                rt.anchorMax = new Vector2(pos.x, pos.y);
                rt.sizeDelta = new Vector2(pos.z, pos.w);
            }
            else // stretch
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }
            return go;
        }

        static GameObject CreateStyledButton(GameObject parent, string name,
            string label, float w, float h, float fontSize)
        {
            var go = CreateObj(parent, name);
            var le = go.AddComponent<LayoutElement>();
            le.preferredWidth = w;
            le.preferredHeight = h;
            var img = go.AddComponent<Image>();
            img.color = Emerald;
            var outline = go.AddComponent<Outline>();
            outline.effectColor = Gold;
            outline.effectDistance = new Vector2(2, -2);

            var btn = go.AddComponent<Button>();
            var cb = btn.colors;
            cb.normalColor = Emerald;
            cb.highlightedColor = new Color32(30, 80, 60, 255);
            cb.pressedColor = EmeraldDk;
            btn.colors = cb;

            AddTMP(go, "Label", Stretch(), label, fontSize, Gold, TextAlignmentOptions.Center);
            return go;
        }

        static GameObject CreateColorButton(GameObject parent, string name,
            string label, float w, float h, float fontSize, Color bgColor, Color textColor)
        {
            var go = CreateObj(parent, name);
            var le = go.AddComponent<LayoutElement>();
            le.preferredWidth = w;
            le.preferredHeight = h;
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            go.AddComponent<Button>();
            AddTMP(go, "Label", Stretch(), label, fontSize, textColor, TextAlignmentOptions.Center);
            return go;
        }

        static void CreateCurrencySlot(GameObject parent, string name, Color iconColor, string val)
        {
            var slot = CreateObj(parent, name);
            var sle = slot.AddComponent<LayoutElement>();
            sle.preferredWidth = 110;
            sle.preferredHeight = 40;
            var lay = slot.AddComponent<HorizontalLayoutGroup>();
            lay.spacing = 6;
            lay.childAlignment = TextAnchor.MiddleLeft;
            lay.childForceExpandWidth = false;
            lay.childForceExpandHeight = false;

            var icon = CreateObj(slot, "Icon");
            var ile = icon.AddComponent<LayoutElement>();
            ile.preferredWidth = 30;
            ile.preferredHeight = 30;
            icon.AddComponent<Image>().color = iconColor;

            var txt = CreateObj(slot, "Value");
            var tle = txt.AddComponent<LayoutElement>();
            tle.preferredWidth = 70;
            tle.preferredHeight = 30;
            var tmp = txt.AddComponent<TextMeshProUGUI>();
            tmp.text = val;
            tmp.fontSize = 20;
            tmp.color = White;
            tmp.alignment = TextAlignmentOptions.Left;
        }

        static GameObject CreateMenuButton(GameObject parent, string label, int unlockLevel)
        {
            var go = CreateObj(parent, label.Replace(" ", ""));
            go.AddComponent<LayoutElement>();
            var img = go.AddComponent<Image>();
            img.color = Emerald;
            var outline = go.AddComponent<Outline>();
            outline.effectColor = Gold;
            outline.effectDistance = new Vector2(1, -1);

            AddImage(go, "IconArea", Anchored(0.5f, 0.6f, 80, 80),
                new Color32(60, 100, 80, 150));

            AddTMP(go, "Label", Anchored(0.5f, 0.12f, 180, 30),
                label, 18, White, TextAlignmentOptions.Center);

            if (unlockLevel > 1)
            {
                var lockOverlay = AddPanel(go, "LockOverlay", Stretch(),
                    new Color(0, 0, 0, 0.6f));
                AddTMP(lockOverlay, "LockText", Stretch(),
                    "🔒\nNiv. " + unlockLevel, 16, Gray, TextAlignmentOptions.Center);
            }

            go.AddComponent<Button>();
            return go;
        }

        static void CreateHPBarUnit(GameObject parent, string name, string label)
        {
            var unit = CreateObj(parent, name);
            var le = unit.AddComponent<LayoutElement>();
            le.preferredHeight = 45;
            le.flexibleWidth = 1;

            var bg = unit.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.4f);

            AddImage(unit, "Portrait", AnchoredLeft(22, 0.5f, 35, 35),
                new Color32(80, 80, 80, 180));
            AddTMP(unit, "Name", AnchoredLeft(55, 0.7f, 120, 18),
                label, 13, White, TextAlignmentOptions.Left);

            var hpBg = AddImage(unit, "HPBarBg", AnchoredLeft(55, 0.3f, 110, 10),
                new Color32(50, 50, 50, 255));
            AddImage(hpBg, "HPFill", StretchH(0, 0), Accent);
        }

        static void CreateSliderRow(GameObject parent, string label, float y)
        {
            AddTMP(parent, label + "Label", AnchoredInPanel(0.15f, y, 200, 28),
                label, 18, White, TextAlignmentOptions.Left);

            var sliderBg = AddImage(parent, label + "SliderBg",
                AnchoredInPanel(0.6f, y, 300, 20), new Color32(40, 40, 40, 255));
            var fill = AddImage(sliderBg, "Fill", StretchH(0, 0), Accent);
            var fillRt = fill.GetComponent<RectTransform>();
            fillRt.anchorMax = new Vector2(0.7f, 1f);

            AddTMP(parent, label + "Value", AnchoredInPanel(0.9f, y, 50, 28),
                "70", 16, White, TextAlignmentOptions.Center);
        }

        // ── Anchor helpers ────────────────────────────────────────

        static Vector4 Stretch() => new Vector4(0, 0, 1, 1);
        static Vector4 AnchorTop(float yMin, float yMax)
            => new Vector4(0, 1f - yMax, 1, 1f - yMin);
        static Vector4 AnchorBot(float yMin, float yMax)
            => new Vector4(0, yMin, 1, yMax);
        static Vector4 AnchorTopBar(float h)
            => new Vector4(0, 1, 1, 1); // will be offset
        static Vector4 AnchorBotBar(float h)
            => new Vector4(0, 0, 1, 0); // will be offset
        static Vector4 AnchorMiddle(float xMin, float xMax, float yMin, float yMax)
            => new Vector4(xMin, yMin, xMax, yMax);
        static Vector4 AnchorLeft(float xMin, float xMax, float w)
            => new Vector4(0, 0, 0, 1);
        static Vector4 AnchorCenter(float w, float h)
            => new Vector4(0.5f, 0.5f, w, h); // used as size

        static Vector4 Centered(float w, float h)
            => new Vector4(0.5f, 0.5f, w, h);
        static Vector4 Anchored(float ax, float ay, float w, float h)
            => new Vector4(ax, ay, w, h);
        static Vector4 AnchoredBot(float ax, float ay, float w, float h)
            => new Vector4(ax, ay, w, h);
        static Vector4 AnchoredLeft(float x, float ay, float w, float h)
            => new Vector4(0f, ay, w, h);
        static Vector4 AnchoredRight(float xOff, float ay, float w, float h)
            => new Vector4(1f, ay, w, h);
        static Vector4 AnchoredTop(float ax, float h)
            => new Vector4(ax, 1f, 500, h);
        static Vector4 AnchoredInPanel(float ax, float ay, float w, float h)
            => new Vector4(ax, ay, w, h);
        static Vector4 AnchoredCorner(float ax, float ay, float w, float h, float ox, float oy)
            => new Vector4(ax, ay, w, h);
        static Vector4 AnchoredCornerTL(float ox, float oy, float w, float h)
            => new Vector4(0f, 1f, w, h);
        static Vector4 StretchH(float padL, float padR)
            => new Vector4(0, 0, 1, 1);

        static void SetAnchored(GameObject go, float ax, float ay, float px, float py, float w, float h)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(ax, ay);
            rt.anchorMax = new Vector2(ax, ay);
            rt.anchoredPosition = new Vector2(px, py);
            rt.sizeDelta = new Vector2(w, h);
        }

        static void SavePrefab(GameObject go, string name)
        {
            string path = PrefabRoot + "/" + name + ".prefab";
            EnsureDir(PrefabRoot);
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
        }
    }
}
#endif
