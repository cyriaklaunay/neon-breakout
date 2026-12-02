using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MagicLegends.Core.Battle;

namespace MagicLegends.Combat3D
{
    public class BattleFlowController : MonoBehaviour
    {
        [SerializeField] private BattleSceneManager sceneManager;
        [SerializeField] private BattleUIOverlay uiOverlay;
        [SerializeField] private BattleCamera battleCamera;
        [SerializeField] private GameObject floatingTextPrefab;

        [Header("Timing")]
        [SerializeField] private float baseActionDelay = 0.6f;
        [SerializeField] private float baseDamageDelay = 0.3f;
        [SerializeField] private float baseT2CinematicDelay = 1.2f;
        [SerializeField] private float baseDeathDelay = 0.8f;

        private BattleReport report;
        private bool isPlaying;
        private bool skipRequested;
        private float speedMultiplier = 1f;
        private bool isPaused;

        private readonly Queue<FloatingText> floatingTextPool = new();
        private const int POOL_SIZE = 20;

        private static BattleFlowController activeInstance;

        public bool IsActive => isPlaying;
        public BattleReport Report => report;

        public event System.Action<BattleReport> OnBattleFinished;

        private void Awake()
        {
            InitPool();
        }

        private void OnEnable()
        {
            if (uiOverlay != null)
            {
                uiOverlay.OnSpeedChanged += HandleSpeedChanged;
                uiOverlay.OnSkipRequested += HandleSkipRequested;
                uiOverlay.OnPauseToggled += HandlePauseToggled;
                uiOverlay.OnHomeRequested += HandleHomeRequested;
            }
        }

        private void OnDisable()
        {
            if (uiOverlay != null)
            {
                uiOverlay.OnSpeedChanged -= HandleSpeedChanged;
                uiOverlay.OnSkipRequested -= HandleSkipRequested;
                uiOverlay.OnPauseToggled -= HandlePauseToggled;
                uiOverlay.OnHomeRequested -= HandleHomeRequested;
            }
        }

        public bool StartBattle(BattleConfig config)
        {
            if (activeInstance != null && activeInstance.isPlaying && activeInstance != this)
            {
                Debug.LogWarning("[BattleFlow] Un combat est déjà actif pour ce profil.");
                return false;
            }

            activeInstance = this;

            var engine = new BattleEngine(config);
            report = engine.Run();

            isPlaying = true;
            skipRequested = false;
            speedMultiplier = 1f;
            isPaused = false;

            if (sceneManager != null)
                sceneManager.SetupField(config);

            StartCoroutine(PlaybackRoutine());
            return true;
        }

        private IEnumerator PlaybackRoutine()
        {
            foreach (var turnLog in report.TurnLogs)
            {
                if (uiOverlay != null)
                    uiOverlay.SetTurnCounter(turnLog.TurnNumber, 20);

                foreach (var evt in turnLog.Events)
                {
                    while (isPaused && !skipRequested)
                        yield return null;

                    if (skipRequested)
                    {
                        ApplyFinalState();
                        goto BattleEnd;
                    }

                    yield return StartCoroutine(PlayEvent(evt));
                }
            }

            BattleEnd:
            isPlaying = false;
            activeInstance = null;
            OnBattleFinished?.Invoke(report);
        }

        private IEnumerator PlayEvent(BattleEvent evt)
        {
            float delay;

            switch (evt.Type)
            {
                case BattleEventType.SkillUse:
                    var actorView = sceneManager?.GetUnitView(evt.SourceCombatId);
                    if (actorView != null && battleCamera != null)
                        battleCamera.TrackUnit(actorView.ModelRoot);

                    if (evt.Phase == SkillPhase.T2)
                    {
                        actorView?.PlayT2();
                        if (battleCamera != null && actorView != null)
                            battleCamera.PlayCinematic(actorView.ModelRoot);
                        delay = baseT2CinematicDelay / speedMultiplier;
                    }
                    else
                    {
                        actorView?.PlayAttack();
                        delay = baseActionDelay / speedMultiplier;
                    }
                    yield return new WaitForSeconds(delay);
                    battleCamera?.ReturnToDefault();
                    break;

                case BattleEventType.Damage:
                case BattleEventType.CriticalDamage:
                    var target = sceneManager?.GetUnitView(evt.TargetCombatId);
                    if (target != null)
                    {
                        target.PlayHit();
                        var kind = evt.Type == BattleEventType.CriticalDamage
                            ? FloatingTextKind.CritDamage
                            : FloatingTextKind.Damage;
                        SpawnFloatingText(evt.TargetCombatId, evt.Value, kind);
                    }
                    delay = baseDamageDelay / speedMultiplier;
                    yield return new WaitForSeconds(delay);
                    break;

                case BattleEventType.Heal:
                    SpawnFloatingText(evt.TargetCombatId, evt.Value, FloatingTextKind.Heal);
                    delay = baseDamageDelay / speedMultiplier;
                    yield return new WaitForSeconds(delay);
                    break;

                case BattleEventType.ShieldAbsorb:
                    SpawnFloatingText(evt.TargetCombatId, evt.Value, FloatingTextKind.Shield);
                    delay = baseDamageDelay / speedMultiplier;
                    yield return new WaitForSeconds(delay);
                    break;

                case BattleEventType.Death:
                    var dead = sceneManager?.GetUnitView(evt.TargetCombatId);
                    dead?.PlayDeath();
                    delay = baseDeathDelay / speedMultiplier;
                    yield return new WaitForSeconds(delay);
                    break;

                case BattleEventType.SupportTrigger:
                    delay = baseActionDelay / speedMultiplier;
                    yield return new WaitForSeconds(delay);
                    break;

                case BattleEventType.TurnStart:
                case BattleEventType.TurnEnd:
                case BattleEventType.BattleStart:
                case BattleEventType.BattleEnd:
                case BattleEventType.BuffApply:
                case BattleEventType.BuffExpire:
                case BattleEventType.DebuffApply:
                case BattleEventType.DebuffExpire:
                case BattleEventType.ShieldApply:
                    break;
            }
        }

        private void ApplyFinalState()
        {
            if (sceneManager == null) return;

            foreach (var turnLog in report.TurnLogs)
            {
                foreach (var evt in turnLog.Events)
                {
                    if (evt.Type == BattleEventType.Death)
                    {
                        var dead = sceneManager.GetUnitView(evt.TargetCombatId);
                        if (dead != null)
                            dead.gameObject.SetActive(false);
                    }
                }
            }
        }

        private void SpawnFloatingText(int combatId, long value, FloatingTextKind kind)
        {
            var view = sceneManager?.GetUnitView(combatId);
            if (view == null) return;

            FloatingText ft;
            if (floatingTextPool.Count > 0)
            {
                ft = floatingTextPool.Dequeue();
            }
            else
            {
                if (floatingTextPrefab == null) return;
                var go = Instantiate(floatingTextPrefab);
                ft = go.GetComponent<FloatingText>();
                if (ft == null) { Destroy(go); return; }
            }

            ft.transform.position = view.GetFloatingTextSpawnPos();
            ft.Show(value, kind, ReturnToPool);
        }

        private void ReturnToPool(FloatingText ft)
        {
            floatingTextPool.Enqueue(ft);
        }

        private void InitPool()
        {
            if (floatingTextPrefab == null) return;
            for (int i = 0; i < POOL_SIZE; i++)
            {
                var go = Instantiate(floatingTextPrefab);
                go.SetActive(false);
                var ft = go.GetComponent<FloatingText>();
                if (ft != null) floatingTextPool.Enqueue(ft);
                else Destroy(go);
            }
        }

        private void HandleSpeedChanged(int speed)
        {
            speedMultiplier = speed;
            battleCamera?.SetSpeedMultiplier(speed);
            var views = sceneManager?.GetAllUnitViews();
            if (views != null)
                foreach (var v in views)
                    v.SetAnimSpeed(speed);
        }

        private void HandleSkipRequested() => skipRequested = true;
        private void HandlePauseToggled(bool paused) => isPaused = paused;

        private void HandleHomeRequested()
        {
            if (sceneManager != null)
                sceneManager.ReturnToHome();
        }
    }
}
