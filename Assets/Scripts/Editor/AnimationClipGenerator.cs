using UnityEngine;
using UnityEditor;

namespace MagicLegends.Editor
{
    public static class AnimationClipGenerator
    {
        const string ClipDir = "Assets/Art/Animations/Clips";

        [MenuItem("Magic Legends/Generate Animation Clips")]
        public static void GenerateAll()
        {
            EnsureDirectory(ClipDir);

            CreateHeroClips();
            CreateEnemyClips();
            CreateBossClips();
            CreateUIClips();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[AnimationClipGenerator] 20 animation clips générés dans " + ClipDir);
        }

        // ── Hero Animations ─────────────────────────────────────────

        static void CreateHeroClips()
        {
            // 1. Hero_Idle (2s loop)
            var idle = NewClip("Hero_Idle", true);
            SetCurve(idle, "", "localPosition.y",
                K(0f, 0f).K(0.5f, 0.05f).K(1f, 0f).K(1.5f, 0.05f).K(2f, 0f).Build());
            SetCurve(idle, "", "localScale.x",
                K(0f, 1f).K(0.5f, 1.02f).K(1f, 1f).K(1.5f, 1.02f).K(2f, 1f).Build());
            SetCurve(idle, "", "localScale.y",
                K(0f, 1f).K(0.5f, 1.02f).K(1f, 1f).K(1.5f, 1.02f).K(2f, 1f).Build());
            SetCurve(idle, "", "localScale.z",
                K(0f, 1f).K(0.5f, 1.02f).K(1f, 1f).K(1.5f, 1.02f).K(2f, 1f).Build());
            SaveClip(idle, "Hero_Idle");

            // 2. Hero_Attack_T1 (0.5s)
            var atk = NewClip("Hero_Attack_T1", false);
            SetCurve(atk, "", "localPosition.z",
                K(0f, 0f).K(0.15f, 0.3f).K(0.3f, 0.5f).K(0.5f, 0f).Build());
            SetCurve(atk, "WeaponArm", "localEulerAnglesRaw.x",
                K(0f, 0f).K(0.15f, -45f).K(0.3f, 30f).K(0.5f, 0f).Build());
            AddEvent(atk, 0.3f, "OnImpact");
            SaveClip(atk, "Hero_Attack_T1");

            // 3. Hero_Skill_T2 (1.0s)
            var skill = NewClip("Hero_Skill_T2", false);
            SetCurve(skill, "", "localPosition.y",
                K(0f, 0f).K(0.3f, 0.3f).K(0.7f, 0.3f).K(1f, 0f).Build());
            SetCurve(skill, "", "localEulerAnglesRaw.y",
                K(0f, 0f).K(0.3f, 90f).K(0.6f, 270f).K(1f, 360f).Build());
            AddEvent(skill, 0.6f, "OnBurst");
            SaveClip(skill, "Hero_Skill_T2");

            // 4. Hero_Ultimate_T3 (1.5s)
            var ult = NewClip("Hero_Ultimate_T3", false);
            SetCurve(ult, "", "localPosition.y",
                K(0f, 0f).K(0.3f, 0.5f).K(0.8f, 0.5f).K(1.1f, -0.1f).K(1.5f, 0f).Build());
            SetCurve(ult, "", "localScale.x",
                K(0f, 1f).K(0.3f, 1.2f).K(0.8f, 1.2f).K(1.1f, 0.9f).K(1.5f, 1f).Build());
            SetCurve(ult, "", "localScale.y",
                K(0f, 1f).K(0.3f, 1.2f).K(0.8f, 1.2f).K(1.1f, 0.9f).K(1.5f, 1f).Build());
            SetCurve(ult, "", "localScale.z",
                K(0f, 1f).K(0.3f, 1.2f).K(0.8f, 1.2f).K(1.1f, 0.9f).K(1.5f, 1f).Build());
            AddEvent(ult, 1.1f, "OnShockwave");
            SaveClip(ult, "Hero_Ultimate_T3");

            // 5. Hero_Hit (0.3s)
            var hit = NewClip("Hero_Hit", false);
            SetCurve(hit, "", "localPosition.z",
                K(0f, 0f).K(0.1f, -0.3f).K(0.3f, 0f).Build());
            SetCurve(hit, "", "localScale.x",
                K(0f, 1f).K(0.08f, 0.9f).K(0.2f, 1.05f).K(0.3f, 1f).Build());
            SetCurve(hit, "", "localScale.y",
                K(0f, 1f).K(0.08f, 0.9f).K(0.2f, 1.05f).K(0.3f, 1f).Build());
            SetCurve(hit, "", "localScale.z",
                K(0f, 1f).K(0.08f, 0.9f).K(0.2f, 1.05f).K(0.3f, 1f).Build());
            AddEvent(hit, 0.08f, "OnHitFlash");
            SaveClip(hit, "Hero_Hit");

            // 6. Hero_Death (1.0s)
            var death = NewClip("Hero_Death", false);
            SetCurve(death, "", "localEulerAnglesRaw.z",
                K(0f, 0f).K(0.5f, 90f).K(1f, 90f).Build());
            SetCurve(death, "", "localPosition.y",
                K(0f, 0f).K(0.5f, -0.1f).K(1f, -0.5f).Build());
            SetCurve(death, "", "localScale.x",
                K(0f, 1f).K(0.6f, 1f).K(1f, 0f).Build());
            SetCurve(death, "", "localScale.y",
                K(0f, 1f).K(0.6f, 1f).K(1f, 0f).Build());
            SetCurve(death, "", "localScale.z",
                K(0f, 1f).K(0.6f, 1f).K(1f, 0f).Build());
            SaveClip(death, "Hero_Death");

            // 7. Hero_Victory (2s loop)
            var victory = NewClip("Hero_Victory", true);
            SetCurve(victory, "", "localPosition.y",
                K(0f, 0f).K(0.3f, 0.4f).K(0.6f, 0f).K(1.3f, 0.4f).K(1.6f, 0f).K(2f, 0f).Build());
            SetCurve(victory, "", "localEulerAnglesRaw.x",
                K(0f, 0f).K(0.3f, -10f).K(0.6f, 0f).K(1.3f, -10f).K(1.6f, 0f).K(2f, 0f).Build());
            SetCurve(victory, "", "localScale.x",
                K(0f, 1f).K(0.3f, 1.1f).K(0.6f, 1f).K(2f, 1f).Build());
            SetCurve(victory, "", "localScale.y",
                K(0f, 1f).K(0.3f, 1.1f).K(0.6f, 1f).K(2f, 1f).Build());
            SaveClip(victory, "Hero_Victory");

            // 8. Hero_Run (0.8s loop)
            var run = NewClip("Hero_Run", true);
            SetCurve(run, "", "localPosition.y",
                K(0f, 0f).K(0.1f, 0.08f).K(0.2f, 0f).K(0.3f, 0.08f).K(0.4f, 0f)
                .K(0.5f, 0.08f).K(0.6f, 0f).K(0.7f, 0.08f).K(0.8f, 0f).Build());
            SetCurve(run, "", "localEulerAnglesRaw.x",
                K(0f, -8f).K(0.4f, -8f).K(0.8f, -8f).Build());
            SetCurve(run, "", "localPosition.z",
                K(0f, 0f).K(0.2f, 0.03f).K(0.4f, 0f).K(0.6f, 0.03f).K(0.8f, 0f).Build());
            SaveClip(run, "Hero_Run");
        }

        // ── Enemy Animations ────────────────────────────────────────

        static void CreateEnemyClips()
        {
            // 9. Enemy_Idle (2s loop)
            var idle = NewClip("Enemy_Idle", true);
            SetCurve(idle, "", "localEulerAnglesRaw.y",
                K(0f, 0f).K(0.5f, 5f).K(1f, 0f).K(1.5f, -5f).K(2f, 0f).Build());
            SetCurve(idle, "", "localScale.x",
                K(0f, 1f).K(0.5f, 1.03f).K(1f, 1f).K(1.5f, 1.03f).K(2f, 1f).Build());
            SetCurve(idle, "", "localScale.y",
                K(0f, 1f).K(0.5f, 1.03f).K(1f, 1f).K(1.5f, 1.03f).K(2f, 1f).Build());
            SetCurve(idle, "", "localScale.z",
                K(0f, 1f).K(0.5f, 1.03f).K(1f, 1f).K(1.5f, 1.03f).K(2f, 1f).Build());
            SaveClip(idle, "Enemy_Idle");

            // 10. Enemy_Attack (0.6s)
            var atk = NewClip("Enemy_Attack", false);
            SetCurve(atk, "", "localPosition.z",
                K(0f, 0f).K(0.2f, 0.6f).K(0.35f, 0.6f).K(0.6f, 0f).Build());
            SetCurve(atk, "", "localEulerAnglesRaw.x",
                K(0f, 0f).K(0.15f, -15f).K(0.25f, 20f).K(0.6f, 0f).Build());
            AddEvent(atk, 0.25f, "OnImpact");
            SaveClip(atk, "Enemy_Attack");

            // 11. Enemy_Hit (0.3s)
            var hit = NewClip("Enemy_Hit", false);
            SetCurve(hit, "", "localPosition.z",
                K(0f, 0f).K(0.1f, -0.4f).K(0.3f, 0f).Build());
            SetCurve(hit, "", "localScale.y",
                K(0f, 1f).K(0.08f, 0.85f).K(0.2f, 1.05f).K(0.3f, 1f).Build());
            SetCurve(hit, "", "localScale.x",
                K(0f, 1f).K(0.08f, 1.1f).K(0.2f, 0.97f).K(0.3f, 1f).Build());
            AddEvent(hit, 0.08f, "OnHitFlash");
            SaveClip(hit, "Enemy_Hit");

            // 12. Enemy_Death (1.2s)
            var death = NewClip("Enemy_Death", false);
            SetCurve(death, "", "localScale.x",
                K(0f, 1f).K(0.3f, 1.3f).K(0.8f, 0.5f).K(1.2f, 0f).Build());
            SetCurve(death, "", "localScale.y",
                K(0f, 1f).K(0.3f, 1.3f).K(0.8f, 0.5f).K(1.2f, 0f).Build());
            SetCurve(death, "", "localScale.z",
                K(0f, 1f).K(0.3f, 1.3f).K(0.8f, 0.5f).K(1.2f, 0f).Build());
            SetCurve(death, "", "localPosition.y",
                K(0f, 0f).K(0.3f, 0.15f).K(0.8f, -0.1f).K(1.2f, -0.5f).Build());
            SetCurve(death, "", "localEulerAnglesRaw.z",
                K(0f, 0f).K(0.5f, 25f).K(1.2f, 90f).Build());
            SaveClip(death, "Enemy_Death");
        }

        // ── Boss Animations ─────────────────────────────────────────

        static void CreateBossClips()
        {
            // 13. Boss_Idle (3s loop)
            var idle = NewClip("Boss_Idle", true);
            SetCurve(idle, "", "localScale.x",
                K(0f, 1f).K(0.75f, 1.05f).K(1.5f, 1f).K(2.25f, 1.05f).K(3f, 1f).Build());
            SetCurve(idle, "", "localScale.y",
                K(0f, 1f).K(0.75f, 1.05f).K(1.5f, 1f).K(2.25f, 1.05f).K(3f, 1f).Build());
            SetCurve(idle, "", "localScale.z",
                K(0f, 1f).K(0.75f, 1.05f).K(1.5f, 1f).K(2.25f, 1.05f).K(3f, 1f).Build());
            SetCurve(idle, "", "localPosition.y",
                K(0f, 0f).K(0.75f, 0.03f).K(1.5f, 0f).K(2.25f, 0.03f).K(3f, 0f).Build());
            SetCurve(idle, "", "localEulerAnglesRaw.y",
                K(0f, 0f).K(1.5f, 3f).K(3f, 0f).Build());
            SaveClip(idle, "Boss_Idle");

            // 14. Boss_Attack (1.0s)
            var atk = NewClip("Boss_Attack", false);
            SetCurve(atk, "", "localPosition.z",
                K(0f, 0f).K(0.4f, -0.3f).K(0.65f, 0.8f).K(0.8f, 0.8f).K(1f, 0f).Build());
            SetCurve(atk, "", "localEulerAnglesRaw.x",
                K(0f, 0f).K(0.4f, 10f).K(0.6f, -25f).K(0.75f, -25f).K(1f, 0f).Build());
            SetCurve(atk, "", "localScale.x",
                K(0f, 1f).K(0.4f, 1.1f).K(0.65f, 0.9f).K(1f, 1f).Build());
            SetCurve(atk, "", "localScale.y",
                K(0f, 1f).K(0.4f, 0.95f).K(0.65f, 1.1f).K(1f, 1f).Build());
            AddEvent(atk, 0.65f, "OnImpact");
            SaveClip(atk, "Boss_Attack");

            // 15. Boss_Enrage (1.5s)
            var enrage = NewClip("Boss_Enrage", false);
            SetCurve(enrage, "", "localScale.x",
                K(0f, 1f).K(0.5f, 1.15f).K(1f, 1.15f).K(1.5f, 1.15f).Build());
            SetCurve(enrage, "", "localScale.y",
                K(0f, 1f).K(0.5f, 1.15f).K(1f, 1.15f).K(1.5f, 1.15f).Build());
            SetCurve(enrage, "", "localScale.z",
                K(0f, 1f).K(0.5f, 1.15f).K(1f, 1.15f).K(1.5f, 1.15f).Build());
            SetCurve(enrage, "", "localPosition.y",
                K(0f, 0f).K(0.5f, 0.3f).K(0.8f, 0.3f).K(1.1f, -0.1f).K(1.5f, 0f).Build());
            AddEvent(enrage, 0.5f, "OnEnrageStart");
            AddEvent(enrage, 1.1f, "OnGroundPound");
            SaveClip(enrage, "Boss_Enrage");
        }

        // ── UI / Support Animations ─────────────────────────────────

        static void CreateUIClips()
        {
            // 16. Support_Summon (1.0s)
            var summon = NewClip("Support_Summon", false);
            SetCurve(summon, "", "localScale.x",
                K(0f, 0f).K(0.4f, 1.2f).K(0.7f, 0.95f).K(1f, 1f).Build());
            SetCurve(summon, "", "localScale.y",
                K(0f, 0f).K(0.4f, 1.2f).K(0.7f, 0.95f).K(1f, 1f).Build());
            SetCurve(summon, "", "localScale.z",
                K(0f, 0f).K(0.4f, 1.2f).K(0.7f, 0.95f).K(1f, 1f).Build());
            SetCurve(summon, "", "localEulerAnglesRaw.y",
                K(0f, 0f).K(0.5f, 360f).K(1f, 720f).Build());
            SetCurve(summon, "", "localPosition.y",
                K(0f, -0.5f).K(0.3f, 0.1f).K(0.6f, 0f).K(1f, 0f).Build());
            AddEvent(summon, 0.4f, "OnSummonBurst");
            SaveClip(summon, "Support_Summon");

            // 17. Support_Ability (0.8s)
            var ability = NewClip("Support_Ability", false);
            SetCurve(ability, "", "localScale.x",
                K(0f, 1f).K(0.25f, 1.3f).K(0.5f, 1f).K(0.8f, 1f).Build());
            SetCurve(ability, "", "localScale.y",
                K(0f, 1f).K(0.25f, 1.3f).K(0.5f, 1f).K(0.8f, 1f).Build());
            SetCurve(ability, "", "localScale.z",
                K(0f, 1f).K(0.25f, 1.3f).K(0.5f, 1f).K(0.8f, 1f).Build());
            SetCurve(ability, "", "localPosition.z",
                K(0f, 0f).K(0.3f, 0.4f).K(0.6f, 0.4f).K(0.8f, 0f).Build());
            AddEvent(ability, 0.25f, "OnAbilityCast");
            SaveClip(ability, "Support_Ability");

            // 18. Card_Flip (0.4s)
            var flip = NewClip("Card_Flip", false);
            SetCurve(flip, "", "localScale.x",
                K(0f, 1f).K(0.2f, 0f).K(0.4f, 1f).Build());
            AddEvent(flip, 0.2f, "OnFlipMidpoint");
            SaveClip(flip, "Card_Flip");

            // 19. Card_Bounce (0.3s)
            var bounce = NewClip("Card_Bounce", false);
            SetCurve(bounce, "", "localScale.x",
                K(0f, 1f).K(0.1f, 1.15f).K(0.2f, 0.95f).K(0.3f, 1f).Build());
            SetCurve(bounce, "", "localScale.y",
                K(0f, 1f).K(0.1f, 1.15f).K(0.2f, 0.95f).K(0.3f, 1f).Build());
            SaveClip(bounce, "Card_Bounce");

            // 20. Star_Fill (0.5s)
            var star = NewClip("Star_Fill", false);
            SetCurve(star, "", "localScale.x",
                K(0f, 0f).K(0.15f, 1.3f).K(0.3f, 0.9f).K(0.4f, 1.05f).K(0.5f, 1f).Build());
            SetCurve(star, "", "localScale.y",
                K(0f, 0f).K(0.15f, 1.3f).K(0.3f, 0.9f).K(0.4f, 1.05f).K(0.5f, 1f).Build());
            SetCurve(star, "", "localEulerAnglesRaw.z",
                K(0f, 0f).K(0.3f, 270f).K(0.5f, 360f).Build());
            AddEvent(star, 0.15f, "OnStarBurst");
            SaveClip(star, "Star_Fill");
        }

        // ── Helpers ─────────────────────────────────────────────────

        static AnimationClip NewClip(string name, bool loop)
        {
            var clip = new AnimationClip { name = name };
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            return clip;
        }

        static void SetCurve(AnimationClip clip, string path, string property, AnimationCurve curve)
        {
            clip.SetCurve(path, typeof(Transform), property, curve);
        }

        static void AddEvent(AnimationClip clip, float time, string functionName)
        {
            var evt = new AnimationEvent
            {
                time = time,
                functionName = functionName
            };
            AnimationUtility.SetAnimationEvents(clip,
                AppendEvent(AnimationUtility.GetAnimationEvents(clip), evt));
        }

        static AnimationEvent[] AppendEvent(AnimationEvent[] existing, AnimationEvent add)
        {
            var result = new AnimationEvent[existing.Length + 1];
            existing.CopyTo(result, 0);
            result[existing.Length] = add;
            return result;
        }

        static void SaveClip(AnimationClip clip, string name)
        {
            string path = ClipDir + "/" + name + ".anim";
            AssetDatabase.CreateAsset(clip, path);
        }

        static void EnsureDirectory(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;

            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        // ── AnimCurveBuilder (fluent API) ───────────────────────────

        static AnimCurveBuilder K(float time, float value)
        {
            return AnimCurveBuilder.Create().K(time, value);
        }
    }

    public class AnimCurveBuilder
    {
        readonly System.Collections.Generic.List<Keyframe> _keys
            = new System.Collections.Generic.List<Keyframe>();

        AnimCurveBuilder() { }

        public static AnimCurveBuilder Create()
        {
            return new AnimCurveBuilder();
        }

        public AnimCurveBuilder K(float time, float value)
        {
            _keys.Add(new Keyframe(time, value));
            return this;
        }

        public AnimationCurve Build()
        {
            var curve = new AnimationCurve(_keys.ToArray());
            for (int i = 0; i < curve.keys.Length; i++)
                curve.SmoothTangents(i, 0f);
            return curve;
        }
    }
}
