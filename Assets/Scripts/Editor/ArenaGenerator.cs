#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

namespace MagicLegends.Editor
{
    public static class ArenaGenerator
    {
        const string PrefabRoot = "Assets/Resources/Prefabs/Arenas";
        const string CelShaderName = "MagicLegends/CelShading";

        static readonly float[] AllyX = { -6f, -6f, -6f, -8f, -8f, -8f, -10f, -10f, -10f };
        static readonly float[] EnemyX = { 6f, 6f, 6f, 8f, 8f, 8f, 10f, 10f, 10f };
        static readonly float[] SlotZ = { -2f, 0f, 2f, -2f, 0f, 2f, -2f, 0f, 2f };
        static readonly string[] RowNames = { "Front", "Front", "Front", "Mid", "Mid", "Mid", "Back", "Back", "Back" };
        static readonly int[] RowIdx = { 0, 1, 2, 0, 1, 2, 0, 1, 2 };

        [MenuItem("Magic Legends/Generate Battle Arenas")]
        public static void GenerateAll()
        {
            Directory.CreateDirectory(PrefabRoot);

            GenerateForest();
            GenerateCave();
            GenerateRuins();
            GenerateBossTreant();

            AssetDatabase.Refresh();
            Debug.Log("[MagicLegends] 4 battle arenas generated in " + PrefabRoot);
        }

        // ── Forest ─────────────────────────────────────────────

        static void GenerateForest()
        {
            var root = new GameObject("Arena_Forest");

            var ground = CreateGround(root.transform, HexColor("#2D4A2D"), 30f, 20f);
            AddGrassTufts(ground.transform, 60, HexColor("#3B6B3B"), HexColor("#2E5A2E"));

            var bg = CreateChild(root, "Background");
            CreateTreeLayer(bg.transform, 20f, 7, HexColor("#1A3A1A"), 0.6f);
            CreateTreeLayer(bg.transform, 12f, 5, HexColor("#234A23"), 0.8f);
            CreateTreeLayer(bg.transform, 6f, 3, HexColor("#2D5A2D"), 1.0f);

            var props = CreateChild(root, "Props");
            CreateRock(props.transform, new Vector3(-3f, 0.3f, 3f), 0.6f, HexColor("#5A4A3A"));
            CreateRock(props.transform, new Vector3(4f, 0.25f, -3.5f), 0.5f, HexColor("#4A3A2A"));
            CreateRock(props.transform, new Vector3(1f, 0.2f, 4f), 0.4f, HexColor("#6A5A4A"));
            CreateTreeStump(props.transform, new Vector3(-2f, 0f, -4f), HexColor("#5A3A1A"));
            CreateTreeStump(props.transform, new Vector3(3f, 0f, 4.5f), HexColor("#4A2A0A"));
            CreateMushroom(props.transform, new Vector3(-1f, 0f, 2f), HexColor("#CC4444"), HexColor("#DDAA88"));
            CreateMushroom(props.transform, new Vector3(2f, 0f, -1.5f), HexColor("#DD6644"), HexColor("#CCBB99"));
            CreateMushroom(props.transform, new Vector3(0f, 0f, 3.5f), HexColor("#BB3333"), HexColor("#CC9977"));

            var lighting = CreateLighting(root.transform,
                mainColor: HexColor("#FFF4D6"), mainRot: new Vector3(45f, -30f, 0f), mainIntensity: 1.2f,
                fillColor: HexColor("#88BBAA"), fillRot: new Vector3(30f, 150f, 0f), fillIntensity: 0.4f);
            AddAccentLight(lighting.transform, new Vector3(0f, 4f, 0f), HexColor("#44DD66"), 0.5f, 15f);

            AddFormationAnchors(root.transform);
            CreateAtmosphere(root.transform, HexColor("#55CC6640"), 0.03f, 8f);

            SavePrefab(root, "Arena_Forest");
        }

        // ── Cave ───────────────────────────────────────────────

        static void GenerateCave()
        {
            var root = new GameObject("Arena_Cave");

            CreateGround(root.transform, HexColor("#3A3A3A"), 30f, 20f);

            var bg = CreateChild(root, "Background");
            CreateCaveWalls(bg.transform);
            CreateStalactites(bg.transform, 10);

            var props = CreateChild(root, "Props");
            CreateCrystal(props.transform, new Vector3(-4f, 0f, 2f), HexColor("#4466FF"), 1.2f);
            CreateCrystal(props.transform, new Vector3(5f, 0f, -2f), HexColor("#6644FF"), 0.8f);
            CreateCrystal(props.transform, new Vector3(0f, 0f, 4f), HexColor("#4488FF"), 1.0f);
            CreateRockFormation(props.transform, new Vector3(-2f, 0f, -3f), HexColor("#4A4A4A"));
            CreateRockFormation(props.transform, new Vector3(3f, 0f, 3.5f), HexColor("#555555"));

            var lighting = CreateLighting(root.transform,
                mainColor: HexColor("#8899CC"), mainRot: new Vector3(60f, 0f, 0f), mainIntensity: 0.4f,
                fillColor: HexColor("#334466"), fillRot: new Vector3(20f, 180f, 0f), fillIntensity: 0.2f);
            AddAccentLight(lighting.transform, new Vector3(-4f, 2f, 2f), HexColor("#4466FF"), 2f, 10f);
            AddAccentLight(lighting.transform, new Vector3(5f, 1.5f, -2f), HexColor("#6644FF"), 1.5f, 8f);
            AddAccentLight(lighting.transform, new Vector3(0f, 2f, 4f), HexColor("#4488FF"), 1.8f, 10f);

            AddFormationAnchors(root.transform);
            CreateAtmosphere(root.transform, HexColor("#22224440"), 0.05f, 4f);

            SavePrefab(root, "Arena_Cave");
        }

        // ── Ruins ──────────────────────────────────────────────

        static void GenerateRuins()
        {
            var root = new GameObject("Arena_Ruins");

            CreateGround(root.transform, HexColor("#888888"), 30f, 20f);

            var bg = CreateChild(root, "Background");
            CreateBrokenColumns(bg.transform);
            CreateCrumbledWalls(bg.transform);

            var props = CreateChild(root, "Props");
            CreateStatueBase(props.transform, new Vector3(0f, 0f, 0f), HexColor("#777777"));
            CreateDebris(props.transform, 15, HexColor("#666666"));
            CreateVines(props.transform, HexColor("#337733"));

            var lighting = CreateLighting(root.transform,
                mainColor: HexColor("#C8C8D0"), mainRot: new Vector3(50f, -20f, 0f), mainIntensity: 0.8f,
                fillColor: HexColor("#9999AA"), fillRot: new Vector3(25f, 160f, 0f), fillIntensity: 0.3f);

            AddFormationAnchors(root.transform);
            CreateAtmosphere(root.transform, HexColor("#AAAAAA30"), 0.02f, 6f);

            SavePrefab(root, "Arena_Ruins");
        }

        // ── Boss Treant ────────────────────────────────────────

        static void GenerateBossTreant()
        {
            var root = new GameObject("Arena_Boss_Treant");

            CreateGround(root.transform, HexColor("#2A1A2A"), 30f, 20f);

            var bg = CreateChild(root, "Background");
            CreateDeadTrees(bg.transform, 8, HexColor("#3A2A1A"));
            CreateThornyVines(bg.transform, HexColor("#4A2244"));

            var props = CreateChild(root, "Props");
            CreateCorruptionSpot(props.transform, new Vector3(-3f, 0.01f, 1f), HexColor("#9955CC"));
            CreateCorruptionSpot(props.transform, new Vector3(4f, 0.01f, -2f), HexColor("#AA44DD"));
            CreateCorruptionSpot(props.transform, new Vector3(1f, 0.01f, 3f), HexColor("#8844BB"));
            CreateRootTentacle(props.transform, new Vector3(-5f, 0f, -1f), HexColor("#3A2A1A"));
            CreateRootTentacle(props.transform, new Vector3(5f, 0f, 2f), HexColor("#2A1A0A"));
            CreateDarkMushroom(props.transform, new Vector3(-1f, 0f, -3f), HexColor("#442244"));
            CreateDarkMushroom(props.transform, new Vector3(2f, 0f, 4f), HexColor("#553355"));

            var lighting = CreateLighting(root.transform,
                mainColor: HexColor("#9955CC"), mainRot: new Vector3(40f, 10f, 0f), mainIntensity: 0.5f,
                fillColor: HexColor("#331144"), fillRot: new Vector3(20f, 190f, 0f), fillIntensity: 0.15f);
            AddAccentLight(lighting.transform, new Vector3(-3f, 1f, 1f), HexColor("#CC55FF"), 1.5f, 8f);
            AddAccentLight(lighting.transform, new Vector3(4f, 1f, -2f), HexColor("#AA33DD"), 1.2f, 8f);

            AddFormationAnchors(root.transform);
            CreateAtmosphere(root.transform, HexColor("#55226640"), 0.06f, 5f);

            SavePrefab(root, "Arena_Boss_Treant");
        }

        // ── Ground ─────────────────────────────────────────────

        static GameObject CreateGround(Transform parent, Color color, float width, float depth)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Ground";
            go.transform.SetParent(parent);
            go.transform.localPosition = new Vector3(0f, -0.05f, 0f);
            go.transform.localScale = new Vector3(width, 0.1f, depth);
            ApplyMaterial(go, color);
            return go;
        }

        static void AddGrassTufts(Transform ground, int count, Color c1, Color c2)
        {
            var rng = new System.Random(42);
            for (int i = 0; i < count; i++)
            {
                var tuft = GameObject.CreatePrimitive(PrimitiveType.Cube);
                tuft.name = "Grass_" + i;
                tuft.transform.SetParent(ground.parent);
                float x = (float)(rng.NextDouble() * 24 - 12);
                float z = (float)(rng.NextDouble() * 16 - 8);
                tuft.transform.localPosition = new Vector3(x, 0.05f, z);
                float h = 0.1f + (float)rng.NextDouble() * 0.15f;
                tuft.transform.localScale = new Vector3(0.05f, h, 0.05f);
                tuft.transform.localRotation = Quaternion.Euler(0f, (float)(rng.NextDouble() * 360), 0f);
                ApplyMaterial(tuft, Color.Lerp(c1, c2, (float)rng.NextDouble()));
            }
        }

        // ── Trees ──────────────────────────────────────────────

        static void CreateTreeLayer(Transform parent, float z, int count, Color color, float scale)
        {
            var layer = CreateChild(parent.gameObject, z > 15 ? "Layer_Far" : z > 10 ? "Layer_Mid" : "Layer_Near");
            var rng = new System.Random((int)(z * 100));
            for (int i = 0; i < count; i++)
            {
                float x = (float)(rng.NextDouble() * 28 - 14);
                var tree = CreateChild(layer, "Tree_" + i);
                tree.transform.localPosition = new Vector3(x, 0f, z);

                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Trunk";
                trunk.transform.SetParent(tree.transform);
                float h = (2f + (float)rng.NextDouble() * 3f) * scale;
                trunk.transform.localPosition = new Vector3(0f, h * 0.5f, 0f);
                trunk.transform.localScale = new Vector3(0.3f * scale, h * 0.5f, 0.3f * scale);
                ApplyMaterial(trunk, color * 0.6f);

                var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                canopy.name = "Canopy";
                canopy.transform.SetParent(tree.transform);
                float r = (1f + (float)rng.NextDouble() * 1.5f) * scale;
                canopy.transform.localPosition = new Vector3(0f, h + r * 0.3f, 0f);
                canopy.transform.localScale = Vector3.one * r * 2f;
                ApplyMaterial(canopy, color);
            }
        }

        // ── Cave elements ──────────────────────────────────────

        static void CreateCaveWalls(Transform parent)
        {
            var layer = CreateChild(parent.gameObject, "CaveWalls");
            float[] xs = { -12f, -8f, -4f, 4f, 8f, 12f };
            var rng = new System.Random(99);
            foreach (float x in xs)
            {
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = "CaveWall";
                wall.transform.SetParent(layer.transform);
                float h = 6f + (float)rng.NextDouble() * 4f;
                wall.transform.localPosition = new Vector3(x, h * 0.5f, 15f);
                wall.transform.localScale = new Vector3(5f, h, 3f);
                ApplyMaterial(wall, HexColor("#2A2A2A"));
            }
            var ceiling = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ceiling.name = "Ceiling";
            ceiling.transform.SetParent(layer.transform);
            ceiling.transform.localPosition = new Vector3(0f, 10f, 10f);
            ceiling.transform.localScale = new Vector3(30f, 2f, 25f);
            ApplyMaterial(ceiling, HexColor("#222222"));
        }

        static void CreateStalactites(Transform parent, int count)
        {
            var rng = new System.Random(77);
            for (int i = 0; i < count; i++)
            {
                var stal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                stal.name = "Stalactite_" + i;
                stal.transform.SetParent(parent);
                float x = (float)(rng.NextDouble() * 24 - 12);
                float z = (float)(rng.NextDouble() * 10 + 5);
                float h = 1f + (float)rng.NextDouble() * 2f;
                stal.transform.localPosition = new Vector3(x, 9f - h * 0.5f, z);
                stal.transform.localScale = new Vector3(0.2f, h, 0.2f);
                ApplyMaterial(stal, HexColor("#3A3A3A"));
            }
        }

        static void CreateCrystal(Transform parent, Vector3 pos, Color color, float size)
        {
            var crystal = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crystal.name = "Crystal";
            crystal.transform.SetParent(parent);
            crystal.transform.localPosition = pos;
            crystal.transform.localScale = new Vector3(0.3f * size, 1.0f * size, 0.3f * size);
            crystal.transform.localRotation = Quaternion.Euler(0f, 45f, 15f);
            ApplyMaterial(crystal, color, true);
        }

        static void CreateRockFormation(Transform parent, Vector3 pos, Color color)
        {
            var group = CreateChild(parent.gameObject, "RockFormation");
            group.transform.localPosition = pos;
            var rng = new System.Random(pos.GetHashCode());
            for (int i = 0; i < 4; i++)
            {
                var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                rock.name = "Rock_" + i;
                rock.transform.SetParent(group.transform);
                float r = 0.3f + (float)rng.NextDouble() * 0.5f;
                rock.transform.localPosition = new Vector3(
                    (float)(rng.NextDouble() * 0.6 - 0.3),
                    r * i * 0.6f,
                    (float)(rng.NextDouble() * 0.6 - 0.3));
                rock.transform.localScale = Vector3.one * r;
                ApplyMaterial(rock, color);
            }
        }

        // ── Ruins elements ─────────────────────────────────────

        static void CreateBrokenColumns(Transform parent)
        {
            var group = CreateChild(parent.gameObject, "Columns");
            float[] xs = { -10f, -6f, -2f, 2f, 7f, 11f };
            var rng = new System.Random(55);
            for (int i = 0; i < xs.Length; i++)
            {
                var col = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                col.name = "Column_" + i;
                col.transform.SetParent(group.transform);
                float h = 2f + (float)rng.NextDouble() * 4f;
                float z = 8f + (float)rng.NextDouble() * 6f;
                col.transform.localPosition = new Vector3(xs[i], h * 0.5f, z);
                col.transform.localScale = new Vector3(0.6f, h * 0.5f, 0.6f);
                if (rng.NextDouble() > 0.5)
                    col.transform.localRotation = Quaternion.Euler(0f, 0f, (float)(rng.NextDouble() * 15 - 7.5));
                ApplyMaterial(col, HexColor("#999999"));
            }
        }

        static void CreateCrumbledWalls(Transform parent)
        {
            var group = CreateChild(parent.gameObject, "Walls");
            var rng = new System.Random(33);
            for (int i = 0; i < 4; i++)
            {
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = "Wall_" + i;
                wall.transform.SetParent(group.transform);
                float x = -8f + i * 5f + (float)(rng.NextDouble() * 2 - 1);
                float h = 1f + (float)rng.NextDouble() * 2f;
                wall.transform.localPosition = new Vector3(x, h * 0.5f, 10f + (float)rng.NextDouble() * 4);
                wall.transform.localScale = new Vector3(3f, h, 0.5f);
                wall.transform.localRotation = Quaternion.Euler(0f, (float)(rng.NextDouble() * 30 - 15), 0f);
                ApplyMaterial(wall, HexColor("#888888"));
            }
        }

        static void CreateStatueBase(Transform parent, Vector3 pos, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "StatueBase";
            go.transform.SetParent(parent);
            go.transform.localPosition = pos + Vector3.up * 0.3f;
            go.transform.localScale = new Vector3(1.2f, 0.3f, 1.2f);
            ApplyMaterial(go, color);
        }

        static void CreateDebris(Transform parent, int count, Color color)
        {
            var rng = new System.Random(66);
            for (int i = 0; i < count; i++)
            {
                var deb = GameObject.CreatePrimitive(PrimitiveType.Cube);
                deb.name = "Debris_" + i;
                deb.transform.SetParent(parent);
                float x = (float)(rng.NextDouble() * 20 - 10);
                float z = (float)(rng.NextDouble() * 14 - 7);
                float s = 0.1f + (float)rng.NextDouble() * 0.3f;
                deb.transform.localPosition = new Vector3(x, s * 0.5f, z);
                deb.transform.localScale = new Vector3(s, s * 0.6f, s * 1.2f);
                deb.transform.localRotation = Quaternion.Euler(
                    (float)(rng.NextDouble() * 20),
                    (float)(rng.NextDouble() * 360),
                    (float)(rng.NextDouble() * 20));
                ApplyMaterial(deb, color);
            }
        }

        static void CreateVines(Transform parent, Color color)
        {
            var rng = new System.Random(44);
            for (int i = 0; i < 6; i++)
            {
                var vine = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                vine.name = "Vine_" + i;
                vine.transform.SetParent(parent);
                float x = -8f + i * 3f + (float)(rng.NextDouble() * 2);
                float h = 1f + (float)rng.NextDouble() * 2f;
                vine.transform.localPosition = new Vector3(x, h * 0.5f, 9f + (float)rng.NextDouble() * 3);
                vine.transform.localScale = new Vector3(0.08f, h * 0.5f, 0.08f);
                vine.transform.localRotation = Quaternion.Euler(
                    (float)(rng.NextDouble() * 30 - 15), 0f, (float)(rng.NextDouble() * 30 - 15));
                ApplyMaterial(vine, color);
            }
        }

        // ── Boss Treant elements ───────────────────────────────

        static void CreateDeadTrees(Transform parent, int count, Color color)
        {
            var group = CreateChild(parent.gameObject, "DeadTrees");
            var rng = new System.Random(88);
            for (int i = 0; i < count; i++)
            {
                var tree = CreateChild(group, "DeadTree_" + i);
                float x = (float)(rng.NextDouble() * 28 - 14);
                float z = 6f + (float)rng.NextDouble() * 14f;
                tree.transform.localPosition = new Vector3(x, 0f, z);

                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Trunk";
                trunk.transform.SetParent(tree.transform);
                float h = 3f + (float)rng.NextDouble() * 4f;
                trunk.transform.localPosition = new Vector3(0f, h * 0.5f, 0f);
                trunk.transform.localScale = new Vector3(0.25f, h * 0.5f, 0.25f);
                trunk.transform.localRotation = Quaternion.Euler(0f, 0f, (float)(rng.NextDouble() * 20 - 10));
                ApplyMaterial(trunk, color);

                for (int b = 0; b < 2; b++)
                {
                    var branch = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    branch.name = "Branch_" + b;
                    branch.transform.SetParent(tree.transform);
                    float bh = 0.5f + (float)rng.NextDouble() * 1.5f;
                    float by = h * 0.5f + (float)rng.NextDouble() * h * 0.4f;
                    branch.transform.localPosition = new Vector3(
                        (b == 0 ? -1 : 1) * 0.5f, by, 0f);
                    branch.transform.localScale = new Vector3(0.1f, bh * 0.5f, 0.1f);
                    branch.transform.localRotation = Quaternion.Euler(0f, 0f, (b == 0 ? 40 : -40));
                    ApplyMaterial(branch, color * 0.8f);
                }
            }
        }

        static void CreateThornyVines(Transform parent, Color color)
        {
            var group = CreateChild(parent.gameObject, "ThornyVines");
            var rng = new System.Random(22);
            for (int i = 0; i < 8; i++)
            {
                var vine = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                vine.name = "Vine_" + i;
                vine.transform.SetParent(group.transform);
                float x = (float)(rng.NextDouble() * 24 - 12);
                float z = 4f + (float)rng.NextDouble() * 10f;
                float h = 0.5f + (float)rng.NextDouble() * 2f;
                vine.transform.localPosition = new Vector3(x, h * 0.4f, z);
                vine.transform.localScale = new Vector3(0.06f, h * 0.5f, 0.06f);
                vine.transform.localRotation = Quaternion.Euler(
                    (float)(rng.NextDouble() * 60 - 30),
                    (float)(rng.NextDouble() * 360),
                    (float)(rng.NextDouble() * 60 - 30));
                ApplyMaterial(vine, color);
            }
        }

        static void CreateCorruptionSpot(Transform parent, Vector3 pos, Color color)
        {
            var spot = GameObject.CreatePrimitive(PrimitiveType.Quad);
            spot.name = "CorruptionSpot";
            spot.transform.SetParent(parent);
            spot.transform.localPosition = pos;
            spot.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            float s = 1.5f + Random.value * 1f;
            spot.transform.localScale = new Vector3(s, s, 1f);
            ApplyMaterial(spot, color, true);
        }

        static void CreateRootTentacle(Transform parent, Vector3 pos, Color color)
        {
            var root = CreateChild(parent.gameObject, "RootTentacle");
            root.transform.localPosition = pos;
            var rng = new System.Random(pos.GetHashCode());
            for (int i = 0; i < 5; i++)
            {
                var seg = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                seg.name = "Segment_" + i;
                seg.transform.SetParent(root.transform);
                float angle = -60f + i * 30f;
                float r = 0.15f - i * 0.02f;
                seg.transform.localPosition = new Vector3(
                    Mathf.Sin(angle * Mathf.Deg2Rad) * i * 0.4f,
                    0.15f + i * 0.08f,
                    Mathf.Cos(angle * Mathf.Deg2Rad) * i * 0.2f);
                seg.transform.localScale = new Vector3(r, 0.25f, r);
                seg.transform.localRotation = Quaternion.Euler(angle * 0.3f, 0f, angle);
                ApplyMaterial(seg, color);
            }
        }

        static void CreateDarkMushroom(Transform parent, Vector3 pos, Color color)
        {
            var mush = CreateChild(parent.gameObject, "DarkMushroom");
            mush.transform.localPosition = pos;

            var stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stem.name = "Stem";
            stem.transform.SetParent(mush.transform);
            stem.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            stem.transform.localScale = new Vector3(0.08f, 0.15f, 0.08f);
            ApplyMaterial(stem, color * 0.7f);

            var cap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            cap.name = "Cap";
            cap.transform.SetParent(mush.transform);
            cap.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            cap.transform.localScale = new Vector3(0.3f, 0.15f, 0.3f);
            ApplyMaterial(cap, color, true);
        }

        // ── Shared prop builders ───────────────────────────────

        static void CreateRock(Transform parent, Vector3 pos, float size, Color color)
        {
            var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Rock";
            rock.transform.SetParent(parent);
            rock.transform.localPosition = pos;
            rock.transform.localScale = new Vector3(size * 1.3f, size * 0.8f, size);
            ApplyMaterial(rock, color);
        }

        static void CreateTreeStump(Transform parent, Vector3 pos, Color color)
        {
            var stump = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stump.name = "TreeStump";
            stump.transform.SetParent(parent);
            stump.transform.localPosition = pos + Vector3.up * 0.2f;
            stump.transform.localScale = new Vector3(0.4f, 0.2f, 0.4f);
            ApplyMaterial(stump, color);
        }

        static void CreateMushroom(Transform parent, Vector3 pos, Color capColor, Color stemColor)
        {
            var mush = CreateChild(parent.gameObject, "Mushroom");
            mush.transform.localPosition = pos;

            var stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stem.name = "Stem";
            stem.transform.SetParent(mush.transform);
            stem.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            stem.transform.localScale = new Vector3(0.04f, 0.08f, 0.04f);
            ApplyMaterial(stem, stemColor);

            var cap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            cap.name = "Cap";
            cap.transform.SetParent(mush.transform);
            cap.transform.localPosition = new Vector3(0f, 0.18f, 0f);
            cap.transform.localScale = new Vector3(0.2f, 0.1f, 0.2f);
            ApplyMaterial(cap, capColor);
        }

        // ── Formation anchors ──────────────────────────────────

        static void AddFormationAnchors(Transform parent)
        {
            var allies = CreateChild(parent.gameObject, "FormationAnchors_Allies");
            var enemies = CreateChild(parent.gameObject, "FormationAnchors_Enemies");

            for (int i = 0; i < 9; i++)
            {
                var aSlot = new GameObject("Slot_" + RowNames[i] + "_" + RowIdx[i]);
                aSlot.transform.SetParent(allies.transform);
                aSlot.transform.localPosition = new Vector3(AllyX[i], 0f, SlotZ[i]);

                var eSlot = new GameObject("Slot_" + RowNames[i] + "_" + RowIdx[i]);
                eSlot.transform.SetParent(enemies.transform);
                eSlot.transform.localPosition = new Vector3(EnemyX[i], 0f, SlotZ[i]);
            }
        }

        // ── Lighting ───────────────────────────────────────────

        static GameObject CreateLighting(Transform parent,
            Color mainColor, Vector3 mainRot, float mainIntensity,
            Color fillColor, Vector3 fillRot, float fillIntensity)
        {
            var lighting = CreateChild(parent.gameObject, "Lighting");

            var mainGo = new GameObject("MainLight");
            mainGo.transform.SetParent(lighting.transform);
            mainGo.transform.localRotation = Quaternion.Euler(mainRot);
            var mainLight = mainGo.AddComponent<Light>();
            mainLight.type = LightType.Directional;
            mainLight.color = mainColor;
            mainLight.intensity = mainIntensity;
            mainLight.shadows = LightShadows.Soft;

            var fillGo = new GameObject("FillLight");
            fillGo.transform.SetParent(lighting.transform);
            fillGo.transform.localRotation = Quaternion.Euler(fillRot);
            var fillLight = fillGo.AddComponent<Light>();
            fillLight.type = LightType.Directional;
            fillLight.color = fillColor;
            fillLight.intensity = fillIntensity;
            fillLight.shadows = LightShadows.None;

            return lighting;
        }

        static void AddAccentLight(Transform parent, Vector3 pos, Color color, float intensity, float range)
        {
            var go = new GameObject("AccentLight");
            go.transform.SetParent(parent);
            go.transform.localPosition = pos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }

        // ── Atmosphere / particles ─────────────────────────────

        static void CreateAtmosphere(Transform parent, Color color, float rate, float area)
        {
            var go = new GameObject("Atmosphere");
            go.transform.SetParent(parent);
            go.transform.localPosition = new Vector3(0f, 2f, 5f);

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 6f;
            main.startSpeed = 0.2f;
            main.startSize = 0.08f;
            main.startColor = color;
            main.maxParticles = 200;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.loop = true;

            var emission = ps.emission;
            emission.rateOverTime = rate * 100f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(area * 3f, area * 0.5f, area * 2f);

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.6f, 0.3f), new GradientAlphaKey(0f, 1f) }
            );
            col.color = gradient;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));
            renderer.material.color = color;
        }

        // ── Utilities ──────────────────────────────────────────

        static GameObject CreateChild(GameObject parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform);
            go.transform.localPosition = Vector3.zero;
            return go;
        }

        static void ApplyMaterial(GameObject go, Color color, bool emissive = false)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null) return;

            Shader shader = Shader.Find(CelShaderName);
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");

            var mat = new Material(shader);
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", color);
            else if (mat.HasProperty("_Color"))
                mat.SetColor("_Color", color);

            if (emissive)
            {
                if (mat.HasProperty("_EmissionColor"))
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", color * 1.5f);
                }
            }

            renderer.sharedMaterial = mat;
        }

        static Color HexColor(string hex)
        {
            if (hex.Length == 9 && hex[0] == '#')
            {
                ColorUtility.TryParseHtmlString(hex.Substring(0, 7), out Color c);
                c.a = int.Parse(hex.Substring(7, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
                return c;
            }
            ColorUtility.TryParseHtmlString(hex, out Color col);
            return col;
        }

        static void SavePrefab(GameObject go, string name)
        {
            string path = PrefabRoot + "/" + name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            Debug.Log("[MagicLegends] Arena saved: " + path);
        }
    }
}
#endif
