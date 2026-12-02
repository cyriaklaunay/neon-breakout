using System.Collections.Generic;
using UnityEngine;

namespace MagicLegends.Combat3D
{
    public class BattleUnitView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private Transform modelRoot;
        [SerializeField] private Transform hpBarAnchor;
        [SerializeField] private SpriteRenderer hpBarFill;
        [SerializeField] private SpriteRenderer hpBarBackground;
        [SerializeField] private Transform buffIconContainer;
        [SerializeField] private Transform floatingTextSpawn;

        [Header("Death")]
        [SerializeField] private float deathFadeDuration = 0.6f;

        private int combatId;
        private bool isAlly;
        private long maxHp;
        private long currentHp;
        private bool isDead;
        private float deathTimer;
        private Renderer[] renderers;
        private readonly List<GameObject> activeBuffIcons = new();

        private static readonly int AnimIdle = Animator.StringToHash("Idle");
        private static readonly int AnimAttack = Animator.StringToHash("Attack");
        private static readonly int AnimSkill = Animator.StringToHash("Skill");
        private static readonly int AnimHit = Animator.StringToHash("Hit");
        private static readonly int AnimDeath = Animator.StringToHash("Death");
        private static readonly int AnimT2 = Animator.StringToHash("T2");
        private static readonly int AnimSpeed = Animator.StringToHash("Speed");

        public int CombatId => combatId;
        public bool IsAlly => isAlly;
        public bool IsDead => isDead;
        public Transform ModelRoot => modelRoot != null ? modelRoot : transform;

        public void Init(int combatId, bool isAlly, long maxHp, bool faceRight)
        {
            this.combatId = combatId;
            this.isAlly = isAlly;
            this.maxHp = maxHp;
            this.currentHp = maxHp;
            this.isDead = false;
            this.deathTimer = 0f;

            renderers = GetComponentsInChildren<Renderer>();

            if (!faceRight)
            {
                var s = transform.localScale;
                s.x = Mathf.Abs(s.x) * -1f;
                transform.localScale = s;
            }

            UpdateHpBar();
            PlayIdle();
        }

        public void SetAnimSpeed(float multiplier)
        {
            if (animator != null)
                animator.SetFloat(AnimSpeed, multiplier);
        }

        public void PlayIdle()
        {
            if (isDead) return;
            SetTriggerSafe(AnimIdle);
        }

        public void PlayAttack()
        {
            if (isDead) return;
            SetTriggerSafe(AnimAttack);
        }

        public void PlaySkill()
        {
            if (isDead) return;
            SetTriggerSafe(AnimSkill);
        }

        public void PlayT2()
        {
            if (isDead) return;
            SetTriggerSafe(AnimT2);
        }

        public void PlayHit()
        {
            if (isDead) return;
            SetTriggerSafe(AnimHit);
        }

        public void PlayDeath()
        {
            isDead = true;
            deathTimer = deathFadeDuration;
            SetTriggerSafe(AnimDeath);
        }

        public void UpdateHp(long newHp)
        {
            currentHp = System.Math.Clamp(newHp, 0, maxHp);
            UpdateHpBar();
        }

        public void SetBuffIcons(IReadOnlyList<Sprite> icons)
        {
            foreach (var go in activeBuffIcons)
                Object.Destroy(go);
            activeBuffIcons.Clear();

            if (buffIconContainer == null || icons == null) return;

            for (int i = 0; i < icons.Count; i++)
            {
                var go = new GameObject($"Buff_{i}");
                go.transform.SetParent(buffIconContainer, false);
                go.transform.localPosition = new Vector3(i * 0.3f, 0f, 0f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = icons[i];
                sr.sortingOrder = 10;
                activeBuffIcons.Add(go);
            }
        }

        public Vector3 GetFloatingTextSpawnPos()
        {
            return floatingTextSpawn != null ? floatingTextSpawn.position : transform.position + Vector3.up * 2.5f;
        }

        private void UpdateHpBar()
        {
            if (hpBarFill == null) return;
            float ratio = maxHp > 0 ? (float)currentHp / maxHp : 0f;
            hpBarFill.transform.localScale = new Vector3(ratio, 1f, 1f);

            if (ratio > 0.5f)
                hpBarFill.color = Color.Lerp(new Color(1f, 0.85f, 0f), new Color(0.22f, 0.85f, 0.54f), (ratio - 0.5f) * 2f);
            else
                hpBarFill.color = Color.Lerp(Color.red, new Color(1f, 0.85f, 0f), ratio * 2f);
        }

        private void Update()
        {
            if (!isDead || deathTimer <= 0f) return;

            deathTimer -= Time.deltaTime;
            float alpha = Mathf.Clamp01(deathTimer / deathFadeDuration);

            foreach (var r in renderers)
            {
                if (r == null) continue;
                foreach (var mat in r.materials)
                {
                    var c = mat.color;
                    c.a = alpha;
                    mat.color = c;
                }
            }

            if (deathTimer <= 0f)
                gameObject.SetActive(false);
        }

        private void SetTriggerSafe(int hash)
        {
            if (animator != null)
                animator.SetTrigger(hash);
        }
    }
}
