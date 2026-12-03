using UnityEditor;
using UnityEngine;

namespace MagicLegends.Editor
{
    public static class ProceduralEnemyGenerator
    {
        static Shader _celShader;
        static Shader CelShader
        {
            get
            {
                if (_celShader == null)
                    _celShader = Shader.Find("MagicLegends/CelShading");
                if (_celShader == null)
                    _celShader = Shader.Find("Universal Render Pipeline/Lit");
                return _celShader;
            }
        }

        [MenuItem("Magic Legends/Generate Enemy Models")]
        public static void GenerateAllEnemies()
        {
            EnsureDirs();

            GenerateGoblinFire();
            GenerateSlimeWater();
            GenerateOrcEarth();
            GenerateBatDark();
            GenerateWolfWind();
            GenerateSpriteLight();
            GenerateGolemEarth();
            GenerateSerpentWater();
            GenerateBossTreantEarth();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MagicLegends] 9 enemy models generated in Assets/Resources/Prefabs/Enemies/");
        }

        // ----- Goblin Fire -----
        static void GenerateGoblinFire()
        {
            var root = new GameObject("Enemy_Goblin_Fire");
            root.transform.localScale = Vector3.one * 0.8f;

            var body = CreatePrimitive(root, "Body", PrimitiveType.Capsule,
                new Vector3(0, 0.7f, 0), new Vector3(0.5f, 0.6f, 0.4f));
            ApplyMat(body, new Color32(80, 140, 60, 255), "Goblin_Skin");

            var head = CreatePrimitive(root, "Head", PrimitiveType.Sphere,
                new Vector3(0, 1.5f, 0.05f), Vector3.one * 0.45f);
            ApplyMat(head, new Color32(90, 155, 65, 255), "Goblin_Head");

            CreatePrimitive(root, "EarL", PrimitiveType.Sphere,
                new Vector3(-0.25f, 1.65f, 0), new Vector3(0.15f, 0.3f, 0.08f));
            ApplyMat(root.transform.Find("EarL").gameObject, new Color32(90, 155, 65, 255), "Goblin_Head");

            CreatePrimitive(root, "EarR", PrimitiveType.Sphere,
                new Vector3(0.25f, 1.65f, 0), new Vector3(0.15f, 0.3f, 0.08f));
            ApplyMat(root.transform.Find("EarR").gameObject, new Color32(90, 155, 65, 255), "Goblin_Head");

            var eyeL = CreatePrimitive(root, "EyeL", PrimitiveType.Sphere,
                new Vector3(-0.1f, 1.55f, 0.2f), Vector3.one * 0.08f);
            ApplyMat(eyeL, new Color32(255, 200, 0, 255), "Goblin_Eye");

            var eyeR = CreatePrimitive(root, "EyeR", PrimitiveType.Sphere,
                new Vector3(0.1f, 1.55f, 0.2f), Vector3.one * 0.08f);
            ApplyMat(eyeR, new Color32(255, 200, 0, 255), "Goblin_Eye");

            var sword = CreatePrimitive(root, "Sword", PrimitiveType.Cube,
                new Vector3(0.4f, 0.9f, 0.15f), new Vector3(0.06f, 0.5f, 0.04f));
            sword.transform.localEulerAngles = new Vector3(0, 0, -20);
            ApplyMat(sword, new Color32(180, 180, 180, 255), "Goblin_Blade");

            var hilt = CreatePrimitive(root, "SwordHilt", PrimitiveType.Cube,
                new Vector3(0.37f, 0.6f, 0.15f), new Vector3(0.12f, 0.04f, 0.06f));
            ApplyMat(hilt, new Color32(100, 60, 30, 255), "Goblin_Hilt");

            var flame = CreatePrimitive(root, "FlameAura", PrimitiveType.Sphere,
                new Vector3(0, 0.9f, 0), Vector3.one * 1.2f);
            ApplyMatTransparent(flame, new Color(1f, 0.3f, 0.05f, 0.15f), "Goblin_FlameAura");

            AddColliderAndSave(root, "Enemy_Goblin_Fire");
        }

        // ----- Slime Water -----
        static void GenerateSlimeWater()
        {
            var root = new GameObject("Enemy_Slime_Water");

            var body = CreatePrimitive(root, "Body", PrimitiveType.Sphere,
                new Vector3(0, 0.4f, 0), new Vector3(0.8f, 0.55f, 0.8f));
            ApplyMatTransparent(body, new Color(0.2f, 0.5f, 0.9f, 0.6f), "Slime_Body");

            var eyeL = CreatePrimitive(root, "EyeL", PrimitiveType.Sphere,
                new Vector3(-0.15f, 0.55f, 0.3f), Vector3.one * 0.12f);
            ApplyMat(eyeL, Color.white, "Slime_EyeWhite");

            var pupilL = CreatePrimitive(root, "PupilL", PrimitiveType.Sphere,
                new Vector3(-0.15f, 0.55f, 0.36f), Vector3.one * 0.06f);
            ApplyMat(pupilL, Color.black, "Slime_Pupil");

            var eyeR = CreatePrimitive(root, "EyeR", PrimitiveType.Sphere,
                new Vector3(0.15f, 0.55f, 0.3f), Vector3.one * 0.12f);
            ApplyMat(eyeR, Color.white, "Slime_EyeWhite");

            var pupilR = CreatePrimitive(root, "PupilR", PrimitiveType.Sphere,
                new Vector3(0.15f, 0.55f, 0.36f), Vector3.one * 0.06f);
            ApplyMat(pupilR, Color.black, "Slime_Pupil");

            var mouth = CreatePrimitive(root, "Mouth", PrimitiveType.Cube,
                new Vector3(0, 0.38f, 0.35f), new Vector3(0.15f, 0.03f, 0.02f));
            ApplyMat(mouth, new Color32(20, 20, 60, 255), "Slime_Mouth");

            AddColliderAndSave(root, "Enemy_Slime_Water");
        }

        // ----- Orc Earth -----
        static void GenerateOrcEarth()
        {
            var root = new GameObject("Enemy_Orc_Earth");
            root.transform.localScale = Vector3.one * 1.4f;

            var torso = CreatePrimitive(root, "Torso", PrimitiveType.Capsule,
                new Vector3(0, 1f, 0), new Vector3(0.7f, 0.8f, 0.5f));
            ApplyMat(torso, new Color32(120, 85, 50, 255), "Orc_Skin");

            var head = CreatePrimitive(root, "Head", PrimitiveType.Sphere,
                new Vector3(0, 2f, 0.05f), Vector3.one * 0.5f);
            ApplyMat(head, new Color32(130, 95, 55, 255), "Orc_Head");

            CreatePrimitive(root, "TuskL", PrimitiveType.Sphere,
                new Vector3(-0.12f, 1.85f, 0.22f), new Vector3(0.05f, 0.12f, 0.05f));
            ApplyMat(root.transform.Find("TuskL").gameObject, new Color32(240, 230, 200, 255), "Orc_Tusk");

            CreatePrimitive(root, "TuskR", PrimitiveType.Sphere,
                new Vector3(0.12f, 1.85f, 0.22f), new Vector3(0.05f, 0.12f, 0.05f));
            ApplyMat(root.transform.Find("TuskR").gameObject, new Color32(240, 230, 200, 255), "Orc_Tusk");

            var armL = CreatePrimitive(root, "ArmL", PrimitiveType.Cylinder,
                new Vector3(-0.55f, 1.1f, 0), new Vector3(0.22f, 0.45f, 0.22f));
            armL.transform.localEulerAngles = new Vector3(0, 0, 15);
            ApplyMat(armL, new Color32(120, 85, 50, 255), "Orc_Skin");

            var armR = CreatePrimitive(root, "ArmR", PrimitiveType.Cylinder,
                new Vector3(0.55f, 1.1f, 0), new Vector3(0.22f, 0.45f, 0.22f));
            armR.transform.localEulerAngles = new Vector3(0, 0, -15);
            ApplyMat(armR, new Color32(120, 85, 50, 255), "Orc_Skin");

            var chestPlate = CreatePrimitive(root, "ChestPlate", PrimitiveType.Cube,
                new Vector3(0, 1.15f, 0.2f), new Vector3(0.55f, 0.4f, 0.08f));
            ApplyMat(chestPlate, new Color32(80, 80, 80, 255), "Orc_Armor");

            var shoulderL = CreatePrimitive(root, "ShoulderL", PrimitiveType.Cube,
                new Vector3(-0.45f, 1.55f, 0), new Vector3(0.2f, 0.12f, 0.2f));
            ApplyMat(shoulderL, new Color32(80, 80, 80, 255), "Orc_Armor");

            var shoulderR = CreatePrimitive(root, "ShoulderR", PrimitiveType.Cube,
                new Vector3(0.45f, 1.55f, 0), new Vector3(0.2f, 0.12f, 0.2f));
            ApplyMat(shoulderR, new Color32(80, 80, 80, 255), "Orc_Armor");

            var clubHandle = CreatePrimitive(root, "ClubHandle", PrimitiveType.Cylinder,
                new Vector3(0.7f, 1.3f, 0.15f), new Vector3(0.06f, 0.5f, 0.06f));
            clubHandle.transform.localEulerAngles = new Vector3(0, 0, -30);
            ApplyMat(clubHandle, new Color32(100, 70, 40, 255), "Orc_Wood");

            var clubHead = CreatePrimitive(root, "ClubHead", PrimitiveType.Cube,
                new Vector3(0.9f, 1.75f, 0.15f), new Vector3(0.18f, 0.25f, 0.18f));
            ApplyMat(clubHead, new Color32(100, 90, 80, 255), "Orc_Stone");

            var legL = CreatePrimitive(root, "LegL", PrimitiveType.Cylinder,
                new Vector3(-0.2f, 0.2f, 0), new Vector3(0.18f, 0.35f, 0.18f));
            ApplyMat(legL, new Color32(120, 85, 50, 255), "Orc_Skin");

            var legR = CreatePrimitive(root, "LegR", PrimitiveType.Cylinder,
                new Vector3(0.2f, 0.2f, 0), new Vector3(0.18f, 0.35f, 0.18f));
            ApplyMat(legR, new Color32(120, 85, 50, 255), "Orc_Skin");

            AddColliderAndSave(root, "Enemy_Orc_Earth");
        }

        // ----- Bat Dark -----
        static void GenerateBatDark()
        {
            var root = new GameObject("Enemy_Bat_Dark");

            var body = CreatePrimitive(root, "Body", PrimitiveType.Sphere,
                new Vector3(0, 1f, 0), new Vector3(0.4f, 0.35f, 0.5f));
            ApplyMat(body, new Color32(60, 30, 80, 255), "Bat_Body");

            var head = CreatePrimitive(root, "Head", PrimitiveType.Sphere,
                new Vector3(0, 1.25f, 0.15f), Vector3.one * 0.25f);
            ApplyMat(head, new Color32(70, 35, 90, 255), "Bat_Head");

            var earL = CreatePrimitive(root, "EarL", PrimitiveType.Sphere,
                new Vector3(-0.08f, 1.42f, 0.15f), new Vector3(0.06f, 0.14f, 0.04f));
            ApplyMat(earL, new Color32(70, 35, 90, 255), "Bat_Head");

            var earR = CreatePrimitive(root, "EarR", PrimitiveType.Sphere,
                new Vector3(0.08f, 1.42f, 0.15f), new Vector3(0.06f, 0.14f, 0.04f));
            ApplyMat(earR, new Color32(70, 35, 90, 255), "Bat_Head");

            var eyeL = CreatePrimitive(root, "EyeL", PrimitiveType.Sphere,
                new Vector3(-0.06f, 1.28f, 0.27f), Vector3.one * 0.05f);
            ApplyMatEmissive(eyeL, new Color32(255, 30, 30, 255), "Bat_Eye", 2f);

            var eyeR = CreatePrimitive(root, "EyeR", PrimitiveType.Sphere,
                new Vector3(0.06f, 1.28f, 0.27f), Vector3.one * 0.05f);
            ApplyMatEmissive(eyeR, new Color32(255, 30, 30, 255), "Bat_Eye", 2f);

            var fangL = CreatePrimitive(root, "FangL", PrimitiveType.Sphere,
                new Vector3(-0.03f, 1.17f, 0.26f), new Vector3(0.02f, 0.06f, 0.02f));
            ApplyMat(fangL, Color.white, "Bat_Fang");

            var fangR = CreatePrimitive(root, "FangR", PrimitiveType.Sphere,
                new Vector3(0.03f, 1.17f, 0.26f), new Vector3(0.02f, 0.06f, 0.02f));
            ApplyMat(fangR, Color.white, "Bat_Fang");

            var wingL = CreatePrimitive(root, "WingL", PrimitiveType.Cube,
                new Vector3(-0.5f, 1.05f, 0), new Vector3(0.6f, 0.02f, 0.4f));
            wingL.transform.localEulerAngles = new Vector3(0, 0, 20);
            ApplyMat(wingL, new Color32(50, 25, 70, 255), "Bat_Wing");

            var wingR = CreatePrimitive(root, "WingR", PrimitiveType.Cube,
                new Vector3(0.5f, 1.05f, 0), new Vector3(0.6f, 0.02f, 0.4f));
            wingR.transform.localEulerAngles = new Vector3(0, 0, -20);
            ApplyMat(wingR, new Color32(50, 25, 70, 255), "Bat_Wing");

            AddColliderAndSave(root, "Enemy_Bat_Dark");
        }

        // ----- Wolf Wind -----
        static void GenerateWolfWind()
        {
            var root = new GameObject("Enemy_Wolf_Wind");

            var body = CreatePrimitive(root, "Body", PrimitiveType.Capsule,
                new Vector3(0, 0.6f, 0), new Vector3(0.4f, 0.35f, 0.7f));
            body.transform.localEulerAngles = new Vector3(90, 0, 0);
            body.transform.localPosition = new Vector3(0, 0.6f, 0.1f);
            ApplyMat(body, new Color32(140, 210, 220, 255), "Wolf_Fur");

            var head = CreatePrimitive(root, "Head", PrimitiveType.Sphere,
                new Vector3(0, 0.7f, 0.6f), new Vector3(0.3f, 0.28f, 0.35f));
            ApplyMat(head, new Color32(150, 220, 230, 255), "Wolf_Head");

            var snout = CreatePrimitive(root, "Snout", PrimitiveType.Sphere,
                new Vector3(0, 0.65f, 0.82f), new Vector3(0.14f, 0.1f, 0.18f));
            ApplyMat(snout, new Color32(160, 225, 235, 255), "Wolf_Snout");

            var nose = CreatePrimitive(root, "Nose", PrimitiveType.Sphere,
                new Vector3(0, 0.67f, 0.92f), Vector3.one * 0.05f);
            ApplyMat(nose, Color.black, "Wolf_Nose");

            var earL = CreatePrimitive(root, "EarL", PrimitiveType.Sphere,
                new Vector3(-0.1f, 0.9f, 0.55f), new Vector3(0.06f, 0.12f, 0.04f));
            ApplyMat(earL, new Color32(150, 220, 230, 255), "Wolf_Head");

            var earR = CreatePrimitive(root, "EarR", PrimitiveType.Sphere,
                new Vector3(0.1f, 0.9f, 0.55f), new Vector3(0.06f, 0.12f, 0.04f));
            ApplyMat(earR, new Color32(150, 220, 230, 255), "Wolf_Head");

            float legY = 0.2f;
            float legScale = 0.08f;
            var fl = CreatePrimitive(root, "LegFL", PrimitiveType.Cylinder,
                new Vector3(-0.12f, legY, 0.35f), new Vector3(legScale, 0.2f, legScale));
            ApplyMat(fl, new Color32(140, 210, 220, 255), "Wolf_Fur");

            var fr = CreatePrimitive(root, "LegFR", PrimitiveType.Cylinder,
                new Vector3(0.12f, legY, 0.35f), new Vector3(legScale, 0.2f, legScale));
            ApplyMat(fr, new Color32(140, 210, 220, 255), "Wolf_Fur");

            var bl = CreatePrimitive(root, "LegBL", PrimitiveType.Cylinder,
                new Vector3(-0.12f, legY, -0.2f), new Vector3(legScale, 0.2f, legScale));
            ApplyMat(bl, new Color32(140, 210, 220, 255), "Wolf_Fur");

            var br = CreatePrimitive(root, "LegBR", PrimitiveType.Cylinder,
                new Vector3(0.12f, legY, -0.2f), new Vector3(legScale, 0.2f, legScale));
            ApplyMat(br, new Color32(140, 210, 220, 255), "Wolf_Fur");

            var tail = CreatePrimitive(root, "Tail", PrimitiveType.Cylinder,
                new Vector3(0, 0.75f, -0.45f), new Vector3(0.05f, 0.25f, 0.05f));
            tail.transform.localEulerAngles = new Vector3(-40, 0, 0);
            ApplyMat(tail, new Color32(140, 210, 220, 255), "Wolf_Fur");

            AddColliderAndSave(root, "Enemy_Wolf_Wind");
        }

        // ----- Sprite Light -----
        static void GenerateSpriteLight()
        {
            var root = new GameObject("Enemy_Sprite_Light");
            root.transform.localScale = Vector3.one * 0.5f;

            var core = CreatePrimitive(root, "Core", PrimitiveType.Sphere,
                new Vector3(0, 1.2f, 0), Vector3.one * 0.35f);
            ApplyMatEmissive(core, new Color32(255, 215, 60, 255), "Sprite_Core", 3f);

            var glow = CreatePrimitive(root, "OuterGlow", PrimitiveType.Sphere,
                new Vector3(0, 1.2f, 0), Vector3.one * 0.7f);
            ApplyMatTransparent(glow, new Color(1f, 0.85f, 0.3f, 0.12f), "Sprite_Glow");

            float orbDist = 0.5f;
            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f * Mathf.Deg2Rad;
                var pos = new Vector3(Mathf.Cos(angle) * orbDist, 1.2f + Mathf.Sin(angle) * 0.15f,
                    Mathf.Sin(angle) * orbDist);
                var orb = CreatePrimitive(root, $"WingOrb_{i}", PrimitiveType.Sphere,
                    pos, Vector3.one * 0.1f);
                ApplyMatEmissive(orb, new Color32(255, 240, 150, 255), "Sprite_Orb", 2f);
            }

            var eyeL = CreatePrimitive(root, "EyeL", PrimitiveType.Sphere,
                new Vector3(-0.07f, 1.25f, 0.16f), Vector3.one * 0.04f);
            ApplyMat(eyeL, Color.white, "Sprite_Eye");

            var eyeR = CreatePrimitive(root, "EyeR", PrimitiveType.Sphere,
                new Vector3(0.07f, 1.25f, 0.16f), Vector3.one * 0.04f);
            ApplyMat(eyeR, Color.white, "Sprite_Eye");

            AddColliderAndSave(root, "Enemy_Sprite_Light");
        }

        // ----- Golem Earth -----
        static void GenerateGolemEarth()
        {
            var root = new GameObject("Enemy_Golem_Earth");
            root.transform.localScale = Vector3.one * 1.8f;

            var torso = CreatePrimitive(root, "Torso", PrimitiveType.Cube,
                new Vector3(0, 1.1f, 0), new Vector3(0.7f, 0.8f, 0.5f));
            ApplyMat(torso, new Color32(110, 95, 75, 255), "Golem_Rock");

            var head = CreatePrimitive(root, "Head", PrimitiveType.Sphere,
                new Vector3(0, 1.8f, 0), Vector3.one * 0.4f);
            ApplyMat(head, new Color32(120, 100, 80, 255), "Golem_Boulder");

            var eyeL = CreatePrimitive(root, "EyeL", PrimitiveType.Sphere,
                new Vector3(-0.1f, 1.85f, 0.18f), Vector3.one * 0.06f);
            ApplyMatEmissive(eyeL, new Color32(200, 160, 50, 255), "Golem_RuneEye", 1.5f);

            var eyeR = CreatePrimitive(root, "EyeR", PrimitiveType.Sphere,
                new Vector3(0.1f, 1.85f, 0.18f), Vector3.one * 0.06f);
            ApplyMatEmissive(eyeR, new Color32(200, 160, 50, 255), "Golem_RuneEye", 1.5f);

            var armL = CreatePrimitive(root, "ArmL", PrimitiveType.Cube,
                new Vector3(-0.55f, 1.0f, 0), new Vector3(0.22f, 0.7f, 0.22f));
            armL.transform.localEulerAngles = new Vector3(0, 0, 10);
            ApplyMat(armL, new Color32(100, 85, 65, 255), "Golem_Limb");

            var fistL = CreatePrimitive(root, "FistL", PrimitiveType.Sphere,
                new Vector3(-0.6f, 0.55f, 0), Vector3.one * 0.2f);
            ApplyMat(fistL, new Color32(100, 85, 65, 255), "Golem_Limb");

            var armR = CreatePrimitive(root, "ArmR", PrimitiveType.Cube,
                new Vector3(0.55f, 1.0f, 0), new Vector3(0.22f, 0.7f, 0.22f));
            armR.transform.localEulerAngles = new Vector3(0, 0, -10);
            ApplyMat(armR, new Color32(100, 85, 65, 255), "Golem_Limb");

            var fistR = CreatePrimitive(root, "FistR", PrimitiveType.Sphere,
                new Vector3(0.6f, 0.55f, 0), Vector3.one * 0.2f);
            ApplyMat(fistR, new Color32(100, 85, 65, 255), "Golem_Limb");

            var legL = CreatePrimitive(root, "LegL", PrimitiveType.Cube,
                new Vector3(-0.2f, 0.25f, 0), new Vector3(0.22f, 0.5f, 0.22f));
            ApplyMat(legL, new Color32(100, 85, 65, 255), "Golem_Limb");

            var legR = CreatePrimitive(root, "LegR", PrimitiveType.Cube,
                new Vector3(0.2f, 0.25f, 0), new Vector3(0.22f, 0.5f, 0.22f));
            ApplyMat(legR, new Color32(100, 85, 65, 255), "Golem_Limb");

            var runeChest = CreatePrimitive(root, "RuneChest", PrimitiveType.Cube,
                new Vector3(0, 1.2f, 0.26f), new Vector3(0.3f, 0.06f, 0.02f));
            ApplyMatEmissive(runeChest, new Color32(200, 160, 50, 255), "Golem_Rune", 2f);

            var runeV = CreatePrimitive(root, "RuneVert", PrimitiveType.Cube,
                new Vector3(0, 1.1f, 0.26f), new Vector3(0.06f, 0.35f, 0.02f));
            ApplyMatEmissive(runeV, new Color32(200, 160, 50, 255), "Golem_Rune", 2f);

            AddColliderAndSave(root, "Enemy_Golem_Earth");
        }

        // ----- Serpent Water -----
        static void GenerateSerpentWater()
        {
            var root = new GameObject("Enemy_Serpent_Water");

            var segColor = new Color32(40, 140, 130, 255);
            float[] segY = { 0.3f, 0.45f, 0.55f, 0.5f, 0.4f, 0.28f };
            float[] segZ = { -0.5f, -0.25f, 0f, 0.25f, 0.5f, 0.75f };
            float[] segScale = { 0.2f, 0.24f, 0.28f, 0.26f, 0.22f, 0.18f };

            for (int i = 0; i < 6; i++)
            {
                var seg = CreatePrimitive(root, $"Segment_{i}", PrimitiveType.Sphere,
                    new Vector3(0, segY[i], segZ[i]), Vector3.one * segScale[i]);
                ApplyMat(seg, segColor, "Serpent_Scale");
            }

            var headSeg = CreatePrimitive(root, "Head", PrimitiveType.Sphere,
                new Vector3(0, 0.6f, 0.95f), new Vector3(0.22f, 0.2f, 0.28f));
            ApplyMat(headSeg, new Color32(50, 160, 145, 255), "Serpent_Head");

            var eyeL = CreatePrimitive(root, "EyeL", PrimitiveType.Sphere,
                new Vector3(-0.08f, 0.65f, 1.05f), Vector3.one * 0.04f);
            ApplyMat(eyeL, new Color32(255, 255, 100, 255), "Serpent_Eye");

            var eyeR = CreatePrimitive(root, "EyeR", PrimitiveType.Sphere,
                new Vector3(0.08f, 0.65f, 1.05f), Vector3.one * 0.04f);
            ApplyMat(eyeR, new Color32(255, 255, 100, 255), "Serpent_Eye");

            var fin = CreatePrimitive(root, "HeadFin", PrimitiveType.Cube,
                new Vector3(0, 0.78f, 0.9f), new Vector3(0.02f, 0.15f, 0.2f));
            ApplyMat(fin, new Color32(30, 120, 115, 255), "Serpent_Fin");

            var tongueL = CreatePrimitive(root, "TongueL", PrimitiveType.Cube,
                new Vector3(-0.02f, 0.55f, 1.15f), new Vector3(0.015f, 0.015f, 0.08f));
            tongueL.transform.localEulerAngles = new Vector3(0, -10, 0);
            ApplyMat(tongueL, new Color32(220, 50, 50, 255), "Serpent_Tongue");

            var tongueR = CreatePrimitive(root, "TongueR", PrimitiveType.Cube,
                new Vector3(0.02f, 0.55f, 1.15f), new Vector3(0.015f, 0.015f, 0.08f));
            tongueR.transform.localEulerAngles = new Vector3(0, 10, 0);
            ApplyMat(tongueR, new Color32(220, 50, 50, 255), "Serpent_Tongue");

            AddColliderAndSave(root, "Enemy_Serpent_Water");
        }

        // ----- Boss Treant Earth -----
        static void GenerateBossTreantEarth()
        {
            var root = new GameObject("Enemy_Boss_Treant_Earth");
            root.transform.localScale = Vector3.one * 2.5f;

            var trunk = CreatePrimitive(root, "Trunk", PrimitiveType.Cylinder,
                new Vector3(0, 0.9f, 0), new Vector3(0.45f, 0.8f, 0.45f));
            ApplyMat(trunk, new Color32(90, 65, 40, 255), "Treant_Bark");

            var head = CreatePrimitive(root, "Head", PrimitiveType.Sphere,
                new Vector3(0, 1.9f, 0), Vector3.one * 0.45f);
            ApplyMat(head, new Color32(85, 60, 35, 255), "Treant_BarkDark");

            var eyeL = CreatePrimitive(root, "EyeL", PrimitiveType.Sphere,
                new Vector3(-0.12f, 1.95f, 0.2f), Vector3.one * 0.07f);
            ApplyMatEmissive(eyeL, new Color32(255, 180, 40, 255), "Treant_AmberEye", 2.5f);

            var eyeR = CreatePrimitive(root, "EyeR", PrimitiveType.Sphere,
                new Vector3(0.12f, 1.95f, 0.2f), Vector3.one * 0.07f);
            ApplyMatEmissive(eyeR, new Color32(255, 180, 40, 255), "Treant_AmberEye", 2.5f);

            // Branch arms - left main + sub-branches
            var armL = CreatePrimitive(root, "ArmL_Main", PrimitiveType.Cylinder,
                new Vector3(-0.55f, 1.5f, 0), new Vector3(0.1f, 0.45f, 0.1f));
            armL.transform.localEulerAngles = new Vector3(0, 0, 45);
            ApplyMat(armL, new Color32(90, 65, 40, 255), "Treant_Bark");

            var branchL1 = CreatePrimitive(root, "ArmL_Branch1", PrimitiveType.Cylinder,
                new Vector3(-0.85f, 1.85f, 0.1f), new Vector3(0.05f, 0.2f, 0.05f));
            branchL1.transform.localEulerAngles = new Vector3(-15, 0, 30);
            ApplyMat(branchL1, new Color32(80, 58, 35, 255), "Treant_Twig");

            var branchL2 = CreatePrimitive(root, "ArmL_Branch2", PrimitiveType.Cylinder,
                new Vector3(-0.8f, 1.9f, -0.1f), new Vector3(0.05f, 0.18f, 0.05f));
            branchL2.transform.localEulerAngles = new Vector3(10, 0, 50);
            ApplyMat(branchL2, new Color32(80, 58, 35, 255), "Treant_Twig");

            // Branch arms - right main + sub-branches
            var armR = CreatePrimitive(root, "ArmR_Main", PrimitiveType.Cylinder,
                new Vector3(0.55f, 1.5f, 0), new Vector3(0.1f, 0.45f, 0.1f));
            armR.transform.localEulerAngles = new Vector3(0, 0, -45);
            ApplyMat(armR, new Color32(90, 65, 40, 255), "Treant_Bark");

            var branchR1 = CreatePrimitive(root, "ArmR_Branch1", PrimitiveType.Cylinder,
                new Vector3(0.85f, 1.85f, 0.1f), new Vector3(0.05f, 0.2f, 0.05f));
            branchR1.transform.localEulerAngles = new Vector3(-15, 0, -30);
            ApplyMat(branchR1, new Color32(80, 58, 35, 255), "Treant_Twig");

            var branchR2 = CreatePrimitive(root, "ArmR_Branch2", PrimitiveType.Cylinder,
                new Vector3(0.8f, 1.9f, -0.1f), new Vector3(0.05f, 0.18f, 0.05f));
            branchR2.transform.localEulerAngles = new Vector3(10, 0, -50);
            ApplyMat(branchR2, new Color32(80, 58, 35, 255), "Treant_Twig");

            // Leaf crown
            float crownY = 2.2f;
            Vector3[] leafPositions = {
                new Vector3(0, crownY + 0.15f, 0),
                new Vector3(-0.2f, crownY, 0.15f),
                new Vector3(0.2f, crownY, 0.15f),
                new Vector3(0, crownY, -0.18f),
                new Vector3(-0.15f, crownY + 0.1f, -0.1f),
                new Vector3(0.15f, crownY + 0.1f, -0.1f),
                new Vector3(0, crownY + 0.22f, 0.08f),
            };
            for (int i = 0; i < leafPositions.Length; i++)
            {
                var leaf = CreatePrimitive(root, $"Leaf_{i}", PrimitiveType.Sphere,
                    leafPositions[i], new Vector3(0.18f, 0.08f, 0.18f));
                ApplyMat(leaf, new Color32(50, 140, 50, 255), "Treant_Leaf");
            }

            // Moss patches on trunk
            var moss1 = CreatePrimitive(root, "Moss1", PrimitiveType.Cube,
                new Vector3(0.2f, 0.8f, 0.22f), new Vector3(0.12f, 0.08f, 0.02f));
            ApplyMat(moss1, new Color32(60, 120, 55, 255), "Treant_Moss");

            var moss2 = CreatePrimitive(root, "Moss2", PrimitiveType.Cube,
                new Vector3(-0.18f, 1.2f, 0.2f), new Vector3(0.1f, 0.06f, 0.02f));
            ApplyMat(moss2, new Color32(60, 120, 55, 255), "Treant_Moss");

            // Root feet
            float rootSpread = 0.35f;
            for (int i = 0; i < 5; i++)
            {
                float angle = (i * 72f) * Mathf.Deg2Rad;
                var pos = new Vector3(Mathf.Cos(angle) * rootSpread, 0.08f,
                    Mathf.Sin(angle) * rootSpread);
                var rootFoot = CreatePrimitive(root, $"Root_{i}", PrimitiveType.Cylinder,
                    pos, new Vector3(0.08f, 0.12f, 0.08f));
                rootFoot.transform.localEulerAngles = new Vector3(
                    Mathf.Sin(angle) * 25f, 0, -Mathf.Cos(angle) * 25f);
                ApplyMat(rootFoot, new Color32(80, 55, 30, 255), "Treant_Root");
            }

            AddColliderAndSave(root, "Enemy_Boss_Treant_Earth");
        }

        // ----- Utility methods -----

        static GameObject CreatePrimitive(GameObject parent, string name, PrimitiveType type,
            Vector3 localPos, Vector3 localScale)
        {
            var obj = GameObject.CreatePrimitive(type);
            obj.name = name;
            obj.transform.SetParent(parent.transform);
            obj.transform.localPosition = localPos;
            obj.transform.localScale = localScale;
            Object.DestroyImmediate(obj.GetComponent<Collider>());
            return obj;
        }

        static Material GetOrCreateMat(string matName, Color color)
        {
            string path = $"Assets/Resources/Materials/Enemies/{matName}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                existing.color = color;
                return existing;
            }
            var mat = new Material(CelShader);
            mat.color = color;
            if (CelShader.name.Contains("CelShading"))
            {
                mat.SetColor("_BaseColor", color);
                mat.SetColor("_ShadowColor", color * 0.5f);
            }
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        static void ApplyMat(GameObject obj, Color32 color, string matName)
        {
            var renderer = obj.GetComponent<MeshRenderer>();
            if (renderer != null)
                renderer.sharedMaterial = GetOrCreateMat(matName, color);
        }

        static void ApplyMatTransparent(GameObject obj, Color color, string matName)
        {
            string path = $"Assets/Resources/Materials/Enemies/{matName}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            Material mat;
            if (existing != null)
            {
                mat = existing;
            }
            else
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = color;
            mat.SetFloat("_Surface", 1); // Transparent
            mat.SetFloat("_Blend", 0);   // Alpha
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0);
            mat.renderQueue = 3000;
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            var renderer = obj.GetComponent<MeshRenderer>();
            if (renderer != null) renderer.sharedMaterial = mat;
        }

        static void ApplyMatEmissive(GameObject obj, Color32 color, string matName, float intensity)
        {
            string path = $"Assets/Resources/Materials/Enemies/{matName}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            Material mat;
            if (existing != null)
            {
                mat = existing;
            }
            else
            {
                mat = new Material(CelShader);
                AssetDatabase.CreateAsset(mat, path);
            }
            Color c = (Color)color;
            mat.color = c;
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", c);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", c * intensity);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            var renderer = obj.GetComponent<MeshRenderer>();
            if (renderer != null) renderer.sharedMaterial = mat;
        }

        static void AddColliderAndSave(GameObject root, string prefabName)
        {
            var col = root.AddComponent<BoxCollider>();
            var bounds = new Bounds(root.transform.position, Vector3.zero);
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>())
                bounds.Encapsulate(r.bounds);
            col.center = root.transform.InverseTransformPoint(bounds.center);
            col.size = bounds.size / root.transform.localScale.x;

            string path = $"Assets/Resources/Prefabs/Enemies/{prefabName}.prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            Debug.Log($"[MagicLegends] Enemy prefab created: {prefabName}");
        }

        static void EnsureDirs()
        {
            string[] dirs = {
                "Assets/Resources",
                "Assets/Resources/Prefabs",
                "Assets/Resources/Prefabs/Enemies",
                "Assets/Resources/Materials",
                "Assets/Resources/Materials/Enemies"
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
