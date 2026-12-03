#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace MagicLegends.Editor
{
    public static class VFXGenerator
    {
        static readonly string VFX_PATH = "Assets/Resources/Prefabs/VFX";

        [MenuItem("Magic Legends/Generate VFX Prefabs")]
        public static void GenerateAll()
        {
            EnsureDirectory(VFX_PATH);

            CreateAttackFire();
            CreateAttackWater();
            CreateAttackWind();
            CreateAttackEarth();
            CreateAttackLight();
            CreateAttackDark();

            CreateT2Cinematic();
            CreateHeal();
            CreateShield();
            CreateBuff();
            CreateDebuff();

            CreateHitNormal();
            CreateHitCritical();
            CreateDeath();
            CreateSummon();

            CreateLevelUp();
            CreateRarityGlowSSR();
            CreateRarityGlowUR();
            CreateRarityGlowLR();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MagicLegends] Generated 19 VFX prefabs in " + VFX_PATH);
        }

        // ── Attack: Fire ──────────────────────────────────────────────
        static void CreateAttackFire()
        {
            var go = new GameObject("VFX_Attack_Fire");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.6f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.4f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#FF5722"), Hex("#FF9800"));
            main.gravityModifier = 0.3f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 30) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 25f;
            shape.radius = 0.2f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Hex("#FF5722"), 0f), new GradientColorKey(Hex("#FFC107"), 0.6f), new GradientColorKey(Hex("#FFC107"), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.5f), new GradientAlphaKey(0f, 1f) }
            );
            col.color = new ParticleSystem.MinMaxGradient(grad);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0.2f));

            var trails = ps.trails;
            trails.enabled = true;
            trails.ratio = 0.4f;
            trails.lifetime = 0.3f;
            trails.widthOverTrail = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0));

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Attack_Fire");
        }

        // ── Attack: Water ─────────────────────────────────────────────
        static void CreateAttackWater()
        {
            var go = new GameObject("VFX_Attack_Water");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.5f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.25f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#2196F3"), Hex("#03A9F4"));
            main.gravityModifier = 0.8f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 40) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.3f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(Hex("#2196F3"), Hex("#B3E5FC"), 1f, 0f);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 0.6f, 1, 1f));

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Attack_Water");
        }

        // ── Attack: Wind ──────────────────────────────────────────────
        static void CreateAttackWind()
        {
            var go = new GameObject("VFX_Attack_Wind");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.7f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.3f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#00BCD4"), Hex("#80DEEA"));
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 25) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.5f;
            shape.arc = 360f;

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.orbitalY = 4f;
            vel.radial = -1f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(Hex("#00BCD4"), Color.white, 1f, 0f);

            var rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new ParticleSystem.MinMaxCurve(2f, 6f);

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Attack_Wind");
        }

        // ── Attack: Earth ─────────────────────────────────────────────
        static void CreateAttackEarth()
        {
            var go = new GameObject("VFX_Attack_Earth");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.8f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.2f, 0.6f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#795548"), Hex("#A1887F"));
            main.gravityModifier = 1.5f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 20) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.4f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(Hex("#795548"), Hex("#D7CCC8"), 1f, 0f);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0.5f));

            // Dust sub-child
            var dustGo = new GameObject("Dust");
            dustGo.transform.SetParent(go.transform);
            dustGo.transform.localPosition = Vector3.zero;
            var dustPs = dustGo.AddComponent<ParticleSystem>();
            var dm = dustPs.main;
            dm.duration = 1f;
            dm.loop = false;
            dm.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.2f);
            dm.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
            dm.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.8f);
            dm.startColor = new Color(0.6f, 0.5f, 0.4f, 0.4f);
            dm.simulationSpace = ParticleSystemSimulationSpace.World;
            dm.playOnAwake = true;
            var de = dustPs.emission;
            de.enabled = true;
            de.rateOverTime = 0;
            de.SetBursts(new[] { new ParticleSystem.Burst(0.05f, 15) });
            var dshape = dustPs.shape;
            dshape.enabled = true;
            dshape.shapeType = ParticleSystemShapeType.Sphere;
            dshape.radius = 0.6f;
            var dcol = dustPs.colorOverLifetime;
            dcol.enabled = true;
            dcol.color = MakeGradient(new Color(0.6f, 0.5f, 0.4f), new Color(0.8f, 0.7f, 0.6f), 0.5f, 0f);
            SetRendererBillboard(dustPs);

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Attack_Earth");
        }

        // ── Attack: Light ─────────────────────────────────────────────
        static void CreateAttackLight()
        {
            var go = new GameObject("VFX_Attack_Light");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.5f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 7f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.2f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#FFC107"), Hex("#FFEB3B"));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 50) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.1f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(Hex("#FFC107"), Color.white, 1f, 0f);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0));

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Attack_Light");
        }

        // ── Attack: Dark ──────────────────────────────────────────────
        static void CreateAttackDark()
        {
            var go = new GameObject("VFX_Attack_Dark");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 1.2f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.5f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#4A148C"), Hex("#7B1FA2"));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 20) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.3f;

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.orbitalY = 1.5f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(Hex("#4A148C"), Hex("#CE93D8"), 0.9f, 0f);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0, 0.5f, 1, 1.2f));

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.5f;
            noise.frequency = 2f;

            SetRendererStretched(ps);
            SavePrefab(go, "VFX_Attack_Dark");
        }

        // ── T2 Cinematic ──────────────────────────────────────────────
        static void CreateT2Cinematic()
        {
            var go = new GameObject("VFX_T2_Cinematic");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 1.5f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(4f, 10f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.2f, 0.8f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#E7C36A"), Hex("#FFD700"));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] {
                new ParticleSystem.Burst(0f, 60),
                new ParticleSystem.Burst(0.2f, 30)
            });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.5f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Hex("#FFD700"), 0f), new GradientColorKey(Color.white, 0.3f), new GradientColorKey(Hex("#E7C36A"), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.4f), new GradientAlphaKey(0f, 1f) }
            );
            col.color = new ParticleSystem.MinMaxGradient(grad);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0, 1, 1, 0));

            // Shockwave ring child
            var ringGo = new GameObject("ShockwaveRing");
            ringGo.transform.SetParent(go.transform);
            ringGo.transform.localPosition = Vector3.zero;
            var ringPs = ringGo.AddComponent<ParticleSystem>();
            var rm = ringPs.main;
            rm.duration = 0.8f;
            rm.loop = false;
            rm.startLifetime = 0.8f;
            rm.startSpeed = 8f;
            rm.startSize = 0.1f;
            rm.startColor = new Color(1f, 0.84f, 0f, 0.7f);
            rm.simulationSpace = ParticleSystemSimulationSpace.World;
            rm.playOnAwake = true;
            rm.maxParticles = 60;
            var re = ringPs.emission;
            re.enabled = true;
            re.rateOverTime = 0;
            re.SetBursts(new[] { new ParticleSystem.Burst(0f, 60) });
            var rshape = ringPs.shape;
            rshape.enabled = true;
            rshape.shapeType = ParticleSystemShapeType.Circle;
            rshape.radius = 0.1f;
            rshape.arc = 360f;
            var rsol = ringPs.sizeOverLifetime;
            rsol.enabled = true;
            rsol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 0.5f, 1, 2f));
            var rcol = ringPs.colorOverLifetime;
            rcol.enabled = true;
            rcol.color = MakeGradient(Hex("#FFD700"), Color.white, 0.8f, 0f);
            SetRendererBillboard(ringPs);

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_T2_Cinematic");
        }

        // ── Heal ──────────────────────────────────────────────────────
        static void CreateHeal()
        {
            var go = new GameObject("VFX_Heal");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 1.2f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#4CAF50"), Hex("#81C784"));
            main.gravityModifier = -0.5f;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 30;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 15) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.6f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(Hex("#4CAF50"), Hex("#C8E6C9"), 1f, 0f);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0, 0.5f, 1, 1.2f));

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Heal");
        }

        // ── Shield ────────────────────────────────────────────────────
        static void CreateShield()
        {
            var go = new GameObject("VFX_Shield");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 2f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.15f);
            main.startColor = new Color(0.3f, 0.6f, 1f, 0.6f);
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.playOnAwake = true;
            main.maxParticles = 200;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 60;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 40) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 1f;
            shape.radiusThickness = 0f;

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.radial = 0.5f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(new Color(0.3f, 0.6f, 1f), new Color(0.6f, 0.85f, 1f), 0.6f, 0f);

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Shield");
        }

        // ── Buff ──────────────────────────────────────────────────────
        static void CreateBuff()
        {
            var go = new GameObject("VFX_Buff");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 1f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.25f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#FFC107"), Hex("#FFEB3B"));
            main.gravityModifier = -1f;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 25) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.5f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(Hex("#FFC107"), Color.white, 1f, 0f);

            var rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new ParticleSystem.MinMaxCurve(-1f, 1f);

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Buff");
        }

        // ── Debuff ────────────────────────────────────────────────────
        static void CreateDebuff()
        {
            var go = new GameObject("VFX_Debuff");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 1f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.3f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#D32F2F"), Hex("#B71C1C"));
            main.gravityModifier = 0.5f;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 20) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 15f;
            shape.radius = 0.3f;
            shape.rotation = new Vector3(180f, 0f, 0f);

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.orbitalY = 2f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(Hex("#D32F2F"), new Color(0.2f, 0f, 0f), 0.8f, 0f);

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.3f;
            noise.frequency = 3f;

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Debuff");
        }

        // ── Hit Normal ────────────────────────────────────────────────
        static void CreateHitNormal()
        {
            var go = new GameObject("VFX_Hit_Normal");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.3f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.1f, 0.25f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.15f);
            main.startColor = Color.white;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 12) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.1f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(Color.white, Color.white, 1f, 0f);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0));

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Hit_Normal");
        }

        // ── Hit Critical ──────────────────────────────────────────────
        static void CreateHitCritical()
        {
            var go = new GameObject("VFX_Hit_Critical");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.5f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(5f, 10f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.4f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#FF5722"), Hex("#FF9800"));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] {
                new ParticleSystem.Burst(0f, 30),
                new ParticleSystem.Burst(0.05f, 15)
            });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.2f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Hex("#FF5722"), 0.2f), new GradientColorKey(Hex("#FFC107"), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.3f), new GradientAlphaKey(0f, 1f) }
            );
            col.color = new ParticleSystem.MinMaxGradient(grad);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0, 1, 1, 0));

            // Slash lines child
            var slashGo = new GameObject("SlashLines");
            slashGo.transform.SetParent(go.transform);
            slashGo.transform.localPosition = Vector3.zero;
            var slashPs = slashGo.AddComponent<ParticleSystem>();
            var sm = slashPs.main;
            sm.duration = 0.3f;
            sm.loop = false;
            sm.startLifetime = 0.2f;
            sm.startSpeed = 8f;
            sm.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.05f);
            sm.startColor = Color.white;
            sm.simulationSpace = ParticleSystemSimulationSpace.World;
            sm.playOnAwake = true;
            var se = slashPs.emission;
            se.enabled = true;
            se.rateOverTime = 0;
            se.SetBursts(new[] { new ParticleSystem.Burst(0f, 6) });
            var sshape = slashPs.shape;
            sshape.enabled = true;
            sshape.shapeType = ParticleSystemShapeType.Sphere;
            sshape.radius = 0.05f;
            SetRendererStretched(slashPs);

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Hit_Critical");
        }

        // ── Death ─────────────────────────────────────────────────────
        static void CreateDeath()
        {
            var go = new GameObject("VFX_Death");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 1.5f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 3f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.1f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.3f, 0.3f, 0.3f), new Color(0.1f, 0.1f, 0.1f));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;
            main.maxParticles = 300;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] {
                new ParticleSystem.Burst(0f, 100),
                new ParticleSystem.Burst(0.3f, 80),
                new ParticleSystem.Burst(0.5f, 50)
            });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(0.8f, 1.6f, 0.5f);

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(new Color(0.3f, 0.3f, 0.3f), new Color(0.05f, 0.05f, 0.05f), 0.8f, 0f);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0.1f));

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.4f;
            noise.frequency = 2f;

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Death");
        }

        // ── Summon ────────────────────────────────────────────────────
        static void CreateSummon()
        {
            var go = new GameObject("VFX_Summon");

            // Magic circle ring
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 2f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 2f);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.12f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#39D98A"), Hex("#E7C36A"));
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.playOnAwake = true;
            main.maxParticles = 100;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 40;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 1f;
            shape.radiusThickness = 0f;
            shape.rotation = new Vector3(90f, 0f, 0f);

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(Hex("#39D98A"), Hex("#E7C36A"), 0.8f, 0f);

            // Pillar of light child
            var pillarGo = new GameObject("LightPillar");
            pillarGo.transform.SetParent(go.transform);
            pillarGo.transform.localPosition = Vector3.zero;
            var pillarPs = pillarGo.AddComponent<ParticleSystem>();
            var pm = pillarPs.main;
            pm.duration = 1.5f;
            pm.loop = false;
            pm.startDelay = 0.3f;
            pm.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1f);
            pm.startSpeed = new ParticleSystem.MinMaxCurve(3f, 6f);
            pm.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.15f);
            pm.startColor = new ParticleSystem.MinMaxGradient(Hex("#E7C36A"), Color.white);
            pm.gravityModifier = -0.5f;
            pm.simulationSpace = ParticleSystemSimulationSpace.Local;
            pm.playOnAwake = true;
            var pe = pillarPs.emission;
            pe.enabled = true;
            pe.rateOverTime = 0;
            pe.SetBursts(new[] { new ParticleSystem.Burst(0f, 40) });
            var pshape = pillarPs.shape;
            pshape.enabled = true;
            pshape.shapeType = ParticleSystemShapeType.Circle;
            pshape.radius = 0.3f;
            pshape.rotation = new Vector3(90f, 0f, 0f);
            var pcol = pillarPs.colorOverLifetime;
            pcol.enabled = true;
            pcol.color = MakeGradient(Color.white, Hex("#E7C36A"), 1f, 0f);
            SetRendererBillboard(pillarPs);

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_Summon");
        }

        // ── Level Up ──────────────────────────────────────────────────
        static void CreateLevelUp()
        {
            var go = new GameObject("VFX_LevelUp");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 2f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#E7C36A"), Hex("#FFD700"));
            main.gravityModifier = -1f;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.playOnAwake = true;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] {
                new ParticleSystem.Burst(0f, 40),
                new ParticleSystem.Burst(0.3f, 20),
                new ParticleSystem.Burst(0.6f, 10)
            });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.5f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Hex("#FFD700"), 0f), new GradientColorKey(Color.white, 0.5f), new GradientColorKey(Hex("#E7C36A"), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) }
            );
            col.color = new ParticleSystem.MinMaxGradient(grad);

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_LevelUp");
        }

        // ── Rarity Glow: SSR ──────────────────────────────────────────
        static void CreateRarityGlowSSR()
        {
            var go = new GameObject("VFX_RarityGlow_SSR");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 2f;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.08f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#E7C36A"), Hex("#FFD700"));
            main.gravityModifier = -0.3f;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.playOnAwake = false;
            main.maxParticles = 50;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 15;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.8f;
            shape.radiusThickness = 0.3f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = MakeGradient(Hex("#FFD700"), Hex("#E7C36A"), 0.6f, 0f);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0, 0.5f, 1, 1.2f));

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_RarityGlow_SSR");
        }

        // ── Rarity Glow: UR ───────────────────────────────────────────
        static void CreateRarityGlowUR()
        {
            var go = new GameObject("VFX_RarityGlow_UR");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 2f;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.3f, 0.7f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.1f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#F44336"), Hex("#FF5722"));
            main.gravityModifier = -0.4f;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.playOnAwake = false;
            main.maxParticles = 60;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 20;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 5, 5, 1, 1.5f) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.8f;
            shape.radiusThickness = 0.2f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Hex("#F44336"), 0f), new GradientColorKey(Hex("#FF9800"), 0.5f), new GradientColorKey(Hex("#F44336"), 1f) },
                new[] { new GradientAlphaKey(0.8f, 0f), new GradientAlphaKey(0.5f, 0.5f), new GradientAlphaKey(0f, 1f) }
            );
            col.color = new ParticleSystem.MinMaxGradient(grad);

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_RarityGlow_UR");
        }

        // ── Rarity Glow: LR (Rainbow) ────────────────────────────────
        static void CreateRarityGlowLR()
        {
            var go = new GameObject("VFX_RarityGlow_LR");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 3f;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.5f, 3f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.1f);
            main.startColor = new ParticleSystem.MinMaxGradient(Hex("#FF69B4"), Color.white);
            main.gravityModifier = -0.3f;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.playOnAwake = false;
            main.maxParticles = 80;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 25;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.9f;
            shape.radiusThickness = 0.2f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] {
                    new GradientColorKey(Hex("#FF0000"), 0f),
                    new GradientColorKey(Hex("#FF9800"), 0.15f),
                    new GradientColorKey(Hex("#FFEB3B"), 0.3f),
                    new GradientColorKey(Hex("#4CAF50"), 0.45f),
                    new GradientColorKey(Hex("#2196F3"), 0.6f),
                    new GradientColorKey(Hex("#9C27B0"), 0.75f),
                    new GradientColorKey(Hex("#FF69B4"), 1f)
                },
                new[] { new GradientAlphaKey(0.7f, 0f), new GradientAlphaKey(0.5f, 0.5f), new GradientAlphaKey(0f, 1f) }
            );
            col.color = new ParticleSystem.MinMaxGradient(grad);

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.orbitalY = 0.5f;

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0, 0.6f, 1, 1.3f));

            SetRendererBillboard(ps);
            SavePrefab(go, "VFX_RarityGlow_LR");
        }

        // ── Helpers ───────────────────────────────────────────────────

        static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }

        static ParticleSystem.MinMaxGradient MakeGradient(Color start, Color end, float alphaStart, float alphaEnd)
        {
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(start, 0f), new GradientColorKey(end, 1f) },
                new[] { new GradientAlphaKey(alphaStart, 0f), new GradientAlphaKey(alphaEnd, 1f) }
            );
            return new ParticleSystem.MinMaxGradient(grad);
        }

        static void SetRendererBillboard(ParticleSystem ps)
        {
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            if (renderer == null) return;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.material = GetDefaultParticleMat();
        }

        static void SetRendererStretched(ParticleSystem ps)
        {
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            if (renderer == null) return;
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 2f;
            renderer.velocityScale = 0.5f;
            renderer.material = GetDefaultParticleMat();
        }

        static Material _cachedMat;
        static Material GetDefaultParticleMat()
        {
            if (_cachedMat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                _cachedMat = new Material(shader);
                _cachedMat.SetFloat("_Surface", 1);
                _cachedMat.SetFloat("_Blend", 0);
                _cachedMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                _cachedMat.renderQueue = 3000;
            }
            return _cachedMat;
        }

        static void SavePrefab(GameObject go, string name)
        {
            string path = VFX_PATH + "/" + name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
        }

        static void EnsureDirectory(string path)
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
    }
}
#endif
