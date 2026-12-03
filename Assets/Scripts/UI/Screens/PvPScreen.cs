using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MagicLegends.UI.Screens
{
    public class PvPScreen : UIScreen
    {
        [Header("Rang")]
        [SerializeField] private TMP_Text _rankLabel;
        [SerializeField] private TMP_Text _rankPointsLabel;
        [SerializeField] private Image _rankIcon;
        [SerializeField] private Slider _rankProgressBar;

        [Header("Saison")]
        [SerializeField] private TMP_Text _seasonLabel;
        [SerializeField] private TMP_Text _seasonTimerLabel;

        [Header("Adversaires")]
        [SerializeField] private ScrollRect _opponentListScroll;
        [SerializeField] private Transform _opponentListContent;
        [SerializeField] private GameObject _opponentItemPrefab;

        [Header("Boutons")]
        [SerializeField] private Button _refreshButton;
        [SerializeField] private TMP_Text _refreshCostLabel;
        [SerializeField] private Button _leaderboardButton;
        [SerializeField] private Button _rewardsButton;

        [Header("Récompenses")]
        [SerializeField] private GameObject _rewardsPanel;
        [SerializeField] private TMP_Text _rewardsDescription;
        [SerializeField] private Button _rewardsCloseButton;

        [Header("Classement")]
        [SerializeField] private GameObject _leaderboardPanel;
        [SerializeField] private ScrollRect _leaderboardScroll;
        [SerializeField] private Transform _leaderboardContent;
        [SerializeField] private Button _leaderboardCloseButton;

        private int _currentRank;
        private int _rankPoints;

        public override void OnShow()
        {
            _refreshButton.onClick.AddListener(OnRefreshOpponents);
            _leaderboardButton.onClick.AddListener(OnLeaderboardClicked);
            _rewardsButton.onClick.AddListener(OnRewardsClicked);
            if (_rewardsCloseButton != null)
                _rewardsCloseButton.onClick.AddListener(() => _rewardsPanel.SetActive(false));
            if (_leaderboardCloseButton != null)
                _leaderboardCloseButton.onClick.AddListener(() => _leaderboardPanel.SetActive(false));
            RefreshDisplay();
        }

        public override void OnHide()
        {
            _refreshButton.onClick.RemoveAllListeners();
            _leaderboardButton.onClick.RemoveAllListeners();
            _rewardsButton.onClick.RemoveAllListeners();
            if (_rewardsCloseButton != null)
                _rewardsCloseButton.onClick.RemoveAllListeners();
            if (_leaderboardCloseButton != null)
                _leaderboardCloseButton.onClick.RemoveAllListeners();
        }

        private void RefreshDisplay()
        {
            if (_rankLabel != null)
                _rankLabel.text = GetRankName(_currentRank);
            if (_rankPointsLabel != null)
                _rankPointsLabel.text = $"{_rankPoints} pts";
            if (_rewardsPanel != null)
                _rewardsPanel.SetActive(false);
            if (_leaderboardPanel != null)
                _leaderboardPanel.SetActive(false);
        }

        private string GetRankName(int rank)
        {
            if (rank < 1000) return "Bronze";
            if (rank < 2000) return "Argent";
            if (rank < 3000) return "Or";
            if (rank < 4000) return "Diamant";
            return "Légende";
        }

        private void OnRefreshOpponents() { }
        private void OnLeaderboardClicked()
        {
            if (_leaderboardPanel != null)
                _leaderboardPanel.SetActive(true);
        }
        private void OnRewardsClicked()
        {
            if (_rewardsPanel != null)
                _rewardsPanel.SetActive(true);
        }
    }

    [System.Serializable]
    public class OpponentDisplayData
    {
        public string playerName;
        public int teamPower;
        public int rank;
        public string leaderHeroId;
    }
}
