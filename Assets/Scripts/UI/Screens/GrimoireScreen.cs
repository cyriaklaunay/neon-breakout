using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MagicLegends.UI.Screens
{
    public class GrimoireScreen : UIScreen
    {
        [Header("Héros")]
        [SerializeField] private TMP_Text _heroNameLabel;
        [SerializeField] private Image _heroPortrait;

        [Header("Grimoire")]
        [SerializeField] private TMP_Text _grimoireLevelLabel;
        [SerializeField] private TMP_Text _grimoireBonusLabel;
        [SerializeField] private Slider _grimoireExpBar;
        [SerializeField] private TMP_Text _grimoireExpLabel;
        [SerializeField] private Image _grimoireBookIcon;

        [Header("Amélioration")]
        [SerializeField] private Button _levelUpButton;
        [SerializeField] private TMP_Text _levelUpCostLabel;
        [SerializeField] private Button _levelUp10Button;
        [SerializeField] private TMP_Text _levelUp10CostLabel;

        [Header("Aperçu bonus")]
        [SerializeField] private TMP_Text _currentBonusLabel;
        [SerializeField] private TMP_Text _nextBonusLabel;
        [SerializeField] private TMP_Text _maxBonusLabel;

        [Header("Historique")]
        [SerializeField] private ScrollRect _historyScroll;
        [SerializeField] private Transform _historyContent;

        private string _heroId;
        private int _currentLevel;

        public override void OnShow()
        {
            _levelUpButton.onClick.AddListener(OnLevelUp);
            _levelUp10Button.onClick.AddListener(OnLevelUp10);
            RefreshDisplay();
        }

        public override void OnHide()
        {
            _levelUpButton.onClick.RemoveAllListeners();
            _levelUp10Button.onClick.RemoveAllListeners();
        }

        public void SetHero(string heroId)
        {
            _heroId = heroId;
            RefreshDisplay();
        }

        private void RefreshDisplay()
        {
            float bonusPercent = _currentLevel * 0.1f;
            if (_grimoireLevelLabel != null)
                _grimoireLevelLabel.text = $"Niveau {_currentLevel}";
            if (_grimoireBonusLabel != null)
                _grimoireBonusLabel.text = $"+{bonusPercent:F1}% toutes les stats";
            if (_currentBonusLabel != null)
                _currentBonusLabel.text = $"Actuel : +{bonusPercent:F1}%";
            if (_nextBonusLabel != null)
                _nextBonusLabel.text = _currentLevel < 99
                    ? $"Suivant : +{(_currentLevel + 1) * 0.1f:F1}%"
                    : "MAX";
            if (_maxBonusLabel != null)
                _maxBonusLabel.text = "Maximum : +9,9%";
        }

        private void OnLevelUp() { }
        private void OnLevelUp10() { }
    }
}
