using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MagicLegends.Core.Battle;
using MagicLegends.UI.Components;

namespace MagicLegends.UI.Screens
{
    public class BattleResultScreen : UIScreen
    {
        [Header("Panneau central")]
        [SerializeField] private GameObject _resultPanel;
        [SerializeField] private TMP_Text _resultTitle;
        [SerializeField] private TMP_Text _stageLabel;

        [Header("Récompenses")]
        [SerializeField] private Transform _rewardsContainer;
        [SerializeField] private GameObject _rewardItemPrefab;
        [SerializeField] private TMP_Text _firstClearBonusLabel;

        [Header("Boutons")]
        [SerializeField] private Button _nextButton;
        [SerializeField] private TMP_Text _nextLabel;
        [SerializeField] private Button _quitButton;
        [SerializeField] private TMP_Text _quitLabel;

        [Header("Couleurs")]
        [SerializeField] private Color _victoryColor = new Color(0.22f, 0.85f, 0.54f);
        [SerializeField] private Color _defeatColor = new Color(0.85f, 0.15f, 0.15f);
        [SerializeField] private Color _drawColor = new Color(0.9f, 0.76f, 0.42f);

        public event Action OnNextRequested;
        public event Action OnQuitRequested;

        private void Start()
        {
            if (_nextLabel != null) _nextLabel.text = "Suivant";
            if (_quitLabel != null) _quitLabel.text = "Quitter";

            _nextButton?.onClick.AddListener(() => OnNextRequested?.Invoke());
            _quitButton?.onClick.AddListener(() => OnQuitRequested?.Invoke());

            Hide();
        }

        public void Show(BattleResultData data)
        {
            if (_resultPanel != null) _resultPanel.SetActive(true);
            gameObject.SetActive(true);

            switch (data.Result)
            {
                case BattleResult.Victory:
                    if (_resultTitle != null) { _resultTitle.text = "VICTOIRE"; _resultTitle.color = _victoryColor; }
                    if (_nextButton != null) _nextButton.gameObject.SetActive(true);
                    break;
                case BattleResult.Defeat:
                    if (_resultTitle != null) { _resultTitle.text = "DÉFAITE"; _resultTitle.color = _defeatColor; }
                    if (_nextButton != null) _nextButton.gameObject.SetActive(false);
                    break;
                case BattleResult.Draw:
                    if (_resultTitle != null) { _resultTitle.text = "ÉGALITÉ"; _resultTitle.color = _drawColor; }
                    if (_nextButton != null) _nextButton.gameObject.SetActive(false);
                    break;
            }

            if (_stageLabel != null)
                _stageLabel.text = $"Chapitre {data.ChapterNumber} - Stage {data.StageNumber}";

            PopulateRewards(data.Rewards, data.IsFirstClear);
        }

        public void Hide()
        {
            if (_resultPanel != null) _resultPanel.SetActive(false);
        }

        private void PopulateRewards(List<RewardDisplayItem> rewards, bool isFirstClear)
        {
            if (_rewardsContainer == null) return;

            for (int i = _rewardsContainer.childCount - 1; i >= 0; i--)
                Destroy(_rewardsContainer.GetChild(i).gameObject);

            if (_firstClearBonusLabel != null)
            {
                _firstClearBonusLabel.gameObject.SetActive(isFirstClear);
                if (isFirstClear) _firstClearBonusLabel.text = "Bonus première victoire !";
            }

            if (rewards == null || _rewardItemPrefab == null) return;

            for (int i = 0; i < rewards.Count; i++)
            {
                var go = Instantiate(_rewardItemPrefab, _rewardsContainer);
                var label = go.GetComponentInChildren<TMP_Text>();
                if (label != null)
                    label.text = $"{rewards[i].Name} x{NumberFormatter.FormatCurrency(rewards[i].Amount)}";
            }
        }
    }

    public struct BattleResultData
    {
        public BattleResult Result;
        public int ChapterNumber;
        public int StageNumber;
        public bool IsFirstClear;
        public List<RewardDisplayItem> Rewards;
    }

    public struct RewardDisplayItem
    {
        public string Name;
        public long Amount;
        public Sprite Icon;
    }
}
