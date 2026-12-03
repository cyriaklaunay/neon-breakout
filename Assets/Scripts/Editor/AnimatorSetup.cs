using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

namespace MagicLegends.Editor
{
    public static class AnimatorSetup
    {
        [MenuItem("Magic Legends/Create Animator Controllers")]
        public static void CreateAllControllers()
        {
            CreateHeroBattleAnimator();
            Debug.Log("[AnimatorSetup] Animator controllers créés avec succès.");
        }

        static void CreateHeroBattleAnimator()
        {
            string dir = "Assets/Art/Animations";
            if (!AssetDatabase.IsValidFolder(dir))
            {
                if (!AssetDatabase.IsValidFolder("Assets/Art"))
                    AssetDatabase.CreateFolder("Assets", "Art");
                AssetDatabase.CreateFolder("Assets/Art", "Animations");
            }

            string path = dir + "/HeroBattleAnimator.controller";

            var controller = AnimatorController.CreateAnimatorControllerAtPath(path);

            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Skill", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("T2", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Death", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Victory", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

            var layer = controller.layers[0];
            var sm = layer.stateMachine;

            var idle = sm.defaultState;
            idle.name = "Idle";
            idle.speed = 1f;
            idle.speedParameterActive = true;
            idle.speedParameter = "Speed";
            idle.motion = LoadClip("Hero_Idle");

            var attack = sm.AddState("Attack", new Vector3(300, 0, 0));
            attack.speedParameterActive = true;
            attack.speedParameter = "Speed";
            attack.motion = LoadClip("Hero_Attack_T1");

            var skill = sm.AddState("Skill", new Vector3(300, 60, 0));
            skill.speedParameterActive = true;
            skill.speedParameter = "Speed";
            skill.motion = LoadClip("Hero_Skill_T2");

            var t2Cinematic = sm.AddState("T2Cinematic", new Vector3(300, 120, 0));
            t2Cinematic.speedParameterActive = true;
            t2Cinematic.speedParameter = "Speed";
            t2Cinematic.motion = LoadClip("Hero_Ultimate_T3");

            var hit = sm.AddState("Hit", new Vector3(300, 180, 0));
            hit.speedParameterActive = true;
            hit.speedParameter = "Speed";
            hit.motion = LoadClip("Hero_Hit");

            var death = sm.AddState("Death", new Vector3(300, 240, 0));
            death.speedParameterActive = true;
            death.speedParameter = "Speed";
            death.motion = LoadClip("Hero_Death");

            var victory = sm.AddState("Victory", new Vector3(300, 300, 0));
            victory.speedParameterActive = true;
            victory.speedParameter = "Speed";
            victory.motion = LoadClip("Hero_Victory");

            // Idle → Attack (trigger)
            var t = idle.AddTransition(attack);
            t.AddCondition(AnimatorConditionMode.If, 0, "Attack");
            t.hasExitTime = false;
            t.duration = 0.1f;

            // Idle → Skill (trigger)
            t = idle.AddTransition(skill);
            t.AddCondition(AnimatorConditionMode.If, 0, "Skill");
            t.hasExitTime = false;
            t.duration = 0.1f;

            // Idle → T2Cinematic (trigger)
            t = idle.AddTransition(t2Cinematic);
            t.AddCondition(AnimatorConditionMode.If, 0, "T2");
            t.hasExitTime = false;
            t.duration = 0.1f;

            // Attack → Idle (exit time)
            t = attack.AddTransition(idle);
            t.hasExitTime = true;
            t.exitTime = 0.9f;
            t.duration = 0.1f;

            // Skill → Idle (exit time)
            t = skill.AddTransition(idle);
            t.hasExitTime = true;
            t.exitTime = 0.9f;
            t.duration = 0.1f;

            // T2Cinematic → Idle (exit time)
            t = t2Cinematic.AddTransition(idle);
            t.hasExitTime = true;
            t.exitTime = 0.9f;
            t.duration = 0.1f;

            // Hit → Idle (exit time)
            t = hit.AddTransition(idle);
            t.hasExitTime = true;
            t.exitTime = 0.9f;
            t.duration = 0.1f;

            // AnyState → Hit (trigger, can interrupt)
            t = sm.AddAnyStateTransition(hit);
            t.AddCondition(AnimatorConditionMode.If, 0, "Hit");
            t.hasExitTime = false;
            t.duration = 0.05f;
            t.canTransitionToSelf = false;

            // AnyState → Death (trigger, no exit)
            t = sm.AddAnyStateTransition(death);
            t.AddCondition(AnimatorConditionMode.If, 0, "Death");
            t.hasExitTime = false;
            t.duration = 0.1f;
            t.canTransitionToSelf = false;

            // Idle → Victory (trigger)
            t = idle.AddTransition(victory);
            t.AddCondition(AnimatorConditionMode.If, 0, "Victory");
            t.hasExitTime = false;
            t.duration = 0.15f;

            // Victory → Idle (exit time)
            t = victory.AddTransition(idle);
            t.hasExitTime = true;
            t.exitTime = 0.95f;
            t.duration = 0.1f;

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            Debug.Log($"[AnimatorSetup] HeroBattleAnimator créé : {path}");
        }

        static AnimationClip LoadClip(string name)
        {
            string path = "Assets/Art/Animations/Clips/" + name + ".anim";
            return AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        }
    }
}
