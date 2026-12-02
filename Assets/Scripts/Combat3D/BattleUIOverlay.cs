using UnityEngine;
using UnityEngine.UI;

namespace MagicLegends.Combat3D
{
    public class BattleUIOverlay : MonoBehaviour
    {
        [Header("Turn Order (Top)")]
        [SerializeField] private RectTransform turnOrderContainer;
        [SerializeField] private GameObject turnOrderSlotPrefab;

        [Header("Action Info (Bottom)")]
        [SerializeField] private TMPro.TextMeshProUGUI actionTotalLabel;

        [Header("Combo (Top Right)")]
        [SerializeField] private TMPro.TextMeshProUGUI comboLabel;
        [SerializeField] private Animator comboAnimator;

        [Header("Turn Counter")]
        [SerializeField] private TMPro.TextMeshProUGUI turnCounterLabel;

        [Header("Controls")]
        [SerializeField] private Button speedButton;
        [SerializeField] private TMPro.TextMeshProUGUI speedLabel;
        [SerializeField] private Button skipButton;
        [SerializeField] private Button pauseButton;
        [SerializeField] private TMPro.TextMeshProUGUI pauseLabel;
        [SerializeField] private Button supportAutoButton;
        [SerializeField] private TMPro.TextMeshProUGUI supportAutoLabel;
        [SerializeField] private Button homeButton;

        private readonly int[] speedSteps = { 1, 2, 3, 4 };
        private int currentSpeedIndex;
        private bool isPaused;
        private bool isSupportAuto = true;
        private int comboCount;

        public event System.Action<int> OnSpeedChanged;
        public event System.Action OnSkipRequested;
        public event System.Action<bool> OnPauseToggled;
        public event System.Action<bool> OnSupportAutoToggled;
        public event System.Action OnHomeRequested;

        private void Awake()
        {
            if (speedButton != null) speedButton.onClick.AddListener(CycleSpeed);
            if (skipButton != null) skipButton.onClick.AddListener(RequestSkip);
            if (pauseButton != null) pauseButton.onClick.AddListener(TogglePause);
            if (supportAutoButton != null) supportAutoButton.onClick.AddListener(ToggleSupportAuto);
            if (homeButton != null) homeButton.onClick.AddListener(RequestHome);

            UpdateSpeedLabel();
            UpdatePauseLabel();
            UpdateSupportAutoLabel();
            SetCombo(0);
            SetTurnCounter(1, 20);
            SetActionTotal(0);
        }

        public void SetTurnOrder(TurnOrderEntry[] entries)
        {
            if (turnOrderContainer == null || turnOrderSlotPrefab == null) return;

            for (int i = turnOrderContainer.childCount - 1; i >= 0; i--)
                Destroy(turnOrderContainer.GetChild(i).gameObject);

            foreach (var entry in entries)
            {
                var slot = Instantiate(turnOrderSlotPrefab, turnOrderContainer);
                var img = slot.GetComponentInChildren<Image>();
                if (img != null && entry.portrait != null)
                    img.sprite = entry.portrait;

                var outline = slot.GetComponent<Outline>();
                if (outline != null)
                    outline.effectColor = entry.isAlly
                        ? new Color(0.22f, 0.85f, 0.54f)
                        : new Color(0.9f, 0.2f, 0.2f);
            }
        }

        public void SetTurnCounter(int current, int max)
        {
            if (turnCounterLabel != null)
                turnCounterLabel.text = $"Tour {current}/{max}";
        }

        public void SetActionTotal(long total)
        {
            if (actionTotalLabel != null)
                actionTotalLabel.text = FormatLargeNumber(total);
        }

        public void SetCombo(int count)
        {
            comboCount = count;
            if (comboLabel == null) return;

            if (count <= 1)
            {
                comboLabel.gameObject.SetActive(false);
                return;
            }

            comboLabel.gameObject.SetActive(true);
            comboLabel.text = $"Combo x{count}";
            if (comboAnimator != null)
                comboAnimator.SetTrigger("Pop");
        }

        public void SetControlsVisible(bool visible)
        {
            if (speedButton != null) speedButton.gameObject.SetActive(visible);
            if (skipButton != null) skipButton.gameObject.SetActive(visible);
            if (pauseButton != null) pauseButton.gameObject.SetActive(visible);
            if (supportAutoButton != null) supportAutoButton.gameObject.SetActive(visible);
            if (homeButton != null) homeButton.gameObject.SetActive(visible);
        }

        private void CycleSpeed()
        {
            currentSpeedIndex = (currentSpeedIndex + 1) % speedSteps.Length;
            UpdateSpeedLabel();
            OnSpeedChanged?.Invoke(speedSteps[currentSpeedIndex]);
        }

        private void RequestSkip()
        {
            OnSkipRequested?.Invoke();
        }

        private void TogglePause()
        {
            isPaused = !isPaused;
            UpdatePauseLabel();
            OnPauseToggled?.Invoke(isPaused);
        }

        private void ToggleSupportAuto()
        {
            isSupportAuto = !isSupportAuto;
            UpdateSupportAutoLabel();
            OnSupportAutoToggled?.Invoke(isSupportAuto);
        }

        private void RequestHome()
        {
            OnHomeRequested?.Invoke();
        }

        private void UpdateSpeedLabel()
        {
            if (speedLabel != null)
                speedLabel.text = $"x{speedSteps[currentSpeedIndex]}";
        }

        private void UpdatePauseLabel()
        {
            if (pauseLabel != null)
                pauseLabel.text = isPaused ? "▶" : "⏸";
        }

        private void UpdateSupportAutoLabel()
        {
            if (supportAutoLabel != null)
                supportAutoLabel.text = isSupportAuto ? "Support : Auto" : "Support : Manuel";
        }

        private static string FormatLargeNumber(long value)
        {
            long abs = System.Math.Abs(value);
            string formatted;
            if (abs >= 1_000_000_000_000L) formatted = $"{abs / 1_000_000_000_000.0:0,0}T";
            else if (abs >= 1_000_000_000L) formatted = $"{abs / 1_000_000_000.0:0,0}B";
            else if (abs >= 1_000_000L) formatted = $"{abs / 1_000_000.0:0,0}M";
            else if (abs >= 10_000L) formatted = $"{abs / 1_000.0:0,0}K";
            else formatted = abs.ToString("N0");
            return formatted.Replace('.', ',');
        }
    }

    [System.Serializable]
    public struct TurnOrderEntry
    {
        public int combatId;
        public Sprite portrait;
        public bool isAlly;
    }
}
