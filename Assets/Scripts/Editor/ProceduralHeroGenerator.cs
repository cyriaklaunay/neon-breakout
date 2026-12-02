using UnityEditor;
using UnityEngine;

namespace MagicLegends.Editor
{
    public static class ProceduralHeroGenerator
    {
        public static void GenerateAllHeroes()
        {
            EnsurePrefabDir();

            GenerateAldric();
            GenerateLyria();
            GenerateZephyr();
            GenerateKael();
            GenerateEmber();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MagicLegends] 5 hero placeholder models generated.");
        }

        static void GenerateAldric()
        {
            var root = new GameObject("Hero_Aldric");

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(root.transform);
            body.transform.localPosition = new Vector3(0, 1, 0);
            body.transform.localScale = new Vector3(0.8f, 0.9f, 0.8f);
            ApplyMaterial(body, new Color32(100, 80, 50, 255), "Aldric_Body");

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(root.transform);
            head.transform.localPosition = new Vector3(0, 2.1f, 0);
            head.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            ApplyMaterial(head, new Color32(220, 190, 160, 255), "Aldric_Skin");

            var shield = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shield.name = "Shield";
            shield.transform.SetParent(root.transform);
            shield.transform.localPosition = new Vector3(-0.65f, 1.1f, 0);
            shield.transform.localScale = new Vector3(0.1f, 0.7f, 0.5f);
            ApplyMaterial(shield, new Color32(70, 60, 40, 255), "Aldric_Shield");

            var pauldronL = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pauldronL.name = "PauldronL";
            pauldronL.transform.SetParent(root.transform);
            pauldronL.transform.localPosition = new Vector3(-0.5f, 1.7f, 0);
            pauldronL.transform.localScale = new Vector3(0.3f, 0.25f, 0.3f);
            ApplyMaterial(pauldronL, new Color32(90, 75, 45, 255), "Aldric_Armor");

            var pauldronR = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pauldronR.name = "PauldronR";
            pauldronR.transform.SetParent(root.transform);
            pauldronR.transform.localPosition = new Vector3(0.5f, 1.7f, 0);
            pauldronR.transform.localScale = new Vector3(0.3f, 0.25f, 0.3f);
            ApplyMaterial(pauldronR, new Color32(90, 75, 45, 255), null);

            root.AddComponent<Animator>();
            root.AddComponent<Combat3D.BattleUnitView>();

            SaveHeroPrefab(root, "Hero_Aldric");
        }

        static void GenerateLyria()
        {
            var root = new GameObject("Hero_Lyria");

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(root.transform);
            body.transform.localPosition = new Vector3(0, 1, 0);
            body.transform.localScale = new Vector3(0.5f, 0.9f, 0.5f);
            ApplyMaterial(body, new Color32(60, 120, 180, 255), "Lyria_Robe");

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(root.transform);
            head.transform.localPosition = new Vector3(0, 2.1f, 0);
            head.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
            ApplyMaterial(head, new Color32(230, 200, 170, 255), "Lyria_Skin");

            var orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            orb.name = "HealingOrb";
            orb.transform.SetParent(root.transform);
            orb.transform.localPosition = new Vector3(0.6f, 1.5f, 0);
            orb.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
            var orbMat = ApplyMaterial(orb, new Color32(100, 200, 255, 200), "Lyria_Orb");
            orbMat.SetFloat("_Surface", 1); // Transparent
            orbMat.SetFloat("_Blend", 0);

            var skirt = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            skirt.name = "Skirt";
            skirt.transform.SetParent(root.transform);
            skirt.transform.localPosition = new Vector3(0, 0.3f, 0);
            skirt.transform.localScale = new Vector3(0.6f, 0.3f, 0.6f);
            ApplyMaterial(skirt, new Color32(50, 100, 160, 255), "Lyria_Skirt");

            root.AddComponent<Animator>();
            root.AddComponent<Combat3D.BattleUnitView>();

            SaveHeroPrefab(root, "Hero_Lyria");
        }

        static void GenerateZephyr()
        {
            var root = new GameObject("Hero_Zephyr");

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(root.transform);
            body.transform.localPosition = new Vector3(0, 1, 0);
            body.transform.localScale = new Vector3(0.55f, 0.85f, 0.55f);
            ApplyMaterial(body, new Color32(80, 50, 130, 255), "Zephyr_Robe");

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(root.transform);
            head.transform.localPosition = new Vector3(0, 2.0f, 0);
            head.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
            ApplyMaterial(head, new Color32(220, 195, 165, 255), "Zephyr_Skin");

            var hat = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hat.name = "WizardHat";
            hat.transform.SetParent(root.transform);
            hat.transform.localPosition = new Vector3(0, 2.6f, 0);
            hat.transform.localScale = new Vector3(0.35f, 0.4f, 0.35f);
            hat.transform.localRotation = Quaternion.Euler(0, 0, 8);
            ApplyMaterial(hat, new Color32(60, 35, 100, 255), "Zephyr_Hat");

            var hatBrim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hatBrim.name = "HatBrim";
            hatBrim.transform.SetParent(root.transform);
            hatBrim.transform.localPosition = new Vector3(0, 2.25f, 0);
            hatBrim.transform.localScale = new Vector3(0.5f, 0.03f, 0.5f);
            ApplyMaterial(hatBrim, new Color32(60, 35, 100, 255), null);

            var spell = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            spell.name = "SpellOrb";
            spell.transform.SetParent(root.transform);
            spell.transform.localPosition = new Vector3(0.5f, 1.8f, 0.3f);
            spell.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
            var spellMat = ApplyMaterial(spell, new Color32(150, 100, 255, 200), "Zephyr_Spell");
            spellMat.SetFloat("_Surface", 1);

            root.AddComponent<Animator>();
            root.AddComponent<Combat3D.BattleUnitView>();

            SaveHeroPrefab(root, "Hero_Zephyr");
        }

        static void GenerateKael()
        {
            var root = new GameObject("Hero_Kael");

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(root.transform);
            body.transform.localPosition = new Vector3(0, 1, 0);
            body.transform.localScale = new Vector3(0.45f, 0.9f, 0.45f);
            ApplyMaterial(body, new Color32(30, 25, 35, 255), "Kael_Cloak");

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(root.transform);
            head.transform.localPosition = new Vector3(0, 2.1f, 0);
            head.transform.localScale = new Vector3(0.42f, 0.42f, 0.42f);
            ApplyMaterial(head, new Color32(200, 180, 155, 255), "Kael_Skin");

            var hood = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hood.name = "Hood";
            hood.transform.SetParent(root.transform);
            hood.transform.localPosition = new Vector3(0, 2.2f, -0.05f);
            hood.transform.localScale = new Vector3(0.52f, 0.5f, 0.5f);
            ApplyMaterial(hood, new Color32(25, 20, 30, 255), "Kael_Hood");

            var daggerL = GameObject.CreatePrimitive(PrimitiveType.Cube);
            daggerL.name = "DaggerLeft";
            daggerL.transform.SetParent(root.transform);
            daggerL.transform.localPosition = new Vector3(-0.5f, 0.9f, 0);
            daggerL.transform.localScale = new Vector3(0.06f, 0.5f, 0.06f);
            daggerL.transform.localRotation = Quaternion.Euler(0, 0, -20);
            ApplyMaterial(daggerL, new Color32(180, 30, 30, 255), "Kael_Dagger");

            var daggerR = GameObject.CreatePrimitive(PrimitiveType.Cube);
            daggerR.name = "DaggerRight";
            daggerR.transform.SetParent(root.transform);
            daggerR.transform.localPosition = new Vector3(0.5f, 0.9f, 0);
            daggerR.transform.localScale = new Vector3(0.06f, 0.5f, 0.06f);
            daggerR.transform.localRotation = Quaternion.Euler(0, 0, 20);
            ApplyMaterial(daggerR, new Color32(180, 30, 30, 255), null);

            var scarf = GameObject.CreatePrimitive(PrimitiveType.Cube);
            scarf.name = "Scarf";
            scarf.transform.SetParent(root.transform);
            scarf.transform.localPosition = new Vector3(0, 1.75f, 0.2f);
            scarf.transform.localScale = new Vector3(0.4f, 0.08f, 0.15f);
            ApplyMaterial(scarf, new Color32(150, 20, 20, 255), "Kael_Scarf");

            root.AddComponent<Animator>();
            root.AddComponent<Combat3D.BattleUnitView>();

            SaveHeroPrefab(root, "Hero_Kael");
        }

        static void GenerateEmber()
        {
            var root = new GameObject("Hero_Ember");

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(root.transform);
            body.transform.localPosition = new Vector3(0, 1, 0);
            body.transform.localScale = new Vector3(0.65f, 0.85f, 0.65f);
            ApplyMaterial(body, new Color32(180, 80, 30, 255), "Ember_Armor");

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(root.transform);
            head.transform.localPosition = new Vector3(0, 2.0f, 0);
            head.transform.localScale = new Vector3(0.48f, 0.48f, 0.48f);
            ApplyMaterial(head, new Color32(210, 185, 155, 255), "Ember_Skin");

            var gauntletL = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gauntletL.name = "GauntletLeft";
            gauntletL.transform.SetParent(root.transform);
            gauntletL.transform.localPosition = new Vector3(-0.55f, 1.0f, 0);
            gauntletL.transform.localScale = new Vector3(0.2f, 0.25f, 0.2f);
            ApplyMaterial(gauntletL, new Color32(200, 60, 20, 255), "Ember_Gauntlet");

            var gauntletR = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gauntletR.name = "GauntletRight";
            gauntletR.transform.SetParent(root.transform);
            gauntletR.transform.localPosition = new Vector3(0.55f, 1.0f, 0);
            gauntletR.transform.localScale = new Vector3(0.2f, 0.25f, 0.2f);
            ApplyMaterial(gauntletR, new Color32(200, 60, 20, 255), null);

            var belt = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            belt.name = "Belt";
            belt.transform.SetParent(root.transform);
            belt.transform.localPosition = new Vector3(0, 0.6f, 0);
            belt.transform.localScale = new Vector3(0.5f, 0.05f, 0.5f);
            ApplyMaterial(belt, new Color32(120, 50, 20, 255), "Ember_Belt");

            var flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flame.name = "FlameAura";
            flame.transform.SetParent(root.transform);
            flame.transform.localPosition = new Vector3(0, 1.0f, 0);
            flame.transform.localScale = new Vector3(0.9f, 1.2f, 0.9f);
            var flameMat = ApplyMaterial(flame, new Color32(255, 120, 30, 60), "Ember_Flame");
            flameMat.SetFloat("_Surface", 1);
            flameMat.SetFloat("_Blend", 0);

            root.AddComponent<Animator>();
            root.AddComponent<Combat3D.BattleUnitView>();

            SaveHeroPrefab(root, "Hero_Ember");
        }

        static Material ApplyMaterial(GameObject obj, Color32 color, string saveName)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");

            var mat = new Material(shader);
            mat.color = color;
            mat.SetFloat("_Smoothness", 0.1f);
            mat.SetFloat("_Metallic", 0);

            if (saveName != null)
            {
                AssetDatabase.CreateAsset(mat,
                    $"Assets/Resources/Materials/Heroes/Mat_{saveName}.mat");
            }

            obj.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return mat;
        }

        static void SaveHeroPrefab(GameObject obj, string name)
        {
            var path = $"Assets/Resources/Prefabs/Heroes/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(obj, path);
            Object.DestroyImmediate(obj);
            Debug.Log($"[MagicLegends] Hero prefab created: {name}");
        }

        static void EnsurePrefabDir()
        {
            string[] dirs = {
                "Assets/Resources",
                "Assets/Resources/Prefabs",
                "Assets/Resources/Prefabs/Heroes",
                "Assets/Resources/Materials",
                "Assets/Resources/Materials/Heroes"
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
