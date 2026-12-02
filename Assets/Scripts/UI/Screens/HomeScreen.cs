using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MagicLegends.UI.Components;

namespace MagicLegends.UI.Screens
{
    public class HomeScreen : UIScreen
    {
        [Header("Barre supérieure")]
        [SerializeField] private TMP_Text _playerNameLabel;
        [SerializeField] private TMP_Text _accountLevelLabel;
        [SerializeField] private CurrencyDisplay _goldDisplay;
        [SerializeField] private CurrencyDisplay _manaDisplay;
        [SerializeField] private CurrencyDisplay _gemsDisplay;

        [Header("Boutons menu")]
        [SerializeField] private Button _aventureButton;
        [SerializeField] private Button _herosButton;
        [SerializeField] private Button _formationButton;
        [SerializeField] private Button _inventaireButton;
        [SerializeField] private Button _supportButton;
        [SerializeField] private Button _donjonsButton;
        [SerializeField] private Button _tourButton;
        [SerializeField] private Button _areneButton;
        [SerializeField] private Button _compagnieButton;
        [SerializeField] private Button _quetesButton;
        [SerializeField] private Button _evenementsButton;
        [SerializeField] private Button _profilButton;

        [Header("Combat actif")]
        [SerializeField] private GameObject _battleActiveIndicator;

        private struct MenuEntry
        {
            public Button Button;
            public int RequiredChapter;
        }

        private MenuEntry[] _menuEntries;

        private void Awake()
        {
            _menuEntries = new MenuEntry[]
            {
                new MenuEntry { Button = _aventureButton,   RequiredChapter = 0 },
                new MenuEntry { Button = _herosButton,      RequiredChapter = 0 },
                new MenuEntry { Button = _formationButton,  RequiredChapter = 0 },
                new MenuEntry { Button = _inventaireButton, RequiredChapter = 2 },
                new MenuEntry { Button = _supportButton,    RequiredChapter = 3 },
                new MenuEntry { Button = _donjonsButton,    RequiredChapter = 5 },
                new MenuEntry { Button = _tourButton,       RequiredChapter = 10 },
                new MenuEntry { Button = _areneButton,      RequiredChapter = 8 },
                new MenuEntry { Button = _compagnieButton,  RequiredChapter = 15 },
                new MenuEntry { Button = _quetesButton,     RequiredChapter = 1 },
                new MenuEntry { Button = _evenementsButton, RequiredChapter = 5 },
                new MenuEntry { Button = _profilButton,     RequiredChapter = 0 },
            };
        }

        private void Start()
        {
            _aventureButton?.onClick.AddListener(OnAventureClicked);
            _herosButton?.onClick.AddListener(OnHerosClicked);
            _formationButton?.onClick.AddListener(OnFormationClicked);
            _inventaireButton?.onClick.AddListener(OnInventaireClicked);
            _supportButton?.onClick.AddListener(OnSupportClicked);
            _areneButton?.onClick.AddListener(OnAreneClicked);
            _profilButton?.onClick.AddListener(OnProfilClicked);
        }

        public override void OnShow()
        {
            base.OnShow();
            RefreshTopBar();
            RefreshMenuUnlocks();
            RefreshBattleIndicator();
        }

        private void Update()
        {
            RefreshBattleIndicator();
        }

        private void RefreshTopBar()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            if (_playerNameLabel != null) _playerNameLabel.text = gm.PlayerName;
            if (_accountLevelLabel != null) _accountLevelLabel.text = "Niv. " + gm.AccountLevel.ToString();
            _goldDisplay?.SetValue(gm.Gold);
            _manaDisplay?.SetValue(gm.ManaStones);
            _gemsDisplay?.SetValue(gm.Gems);
        }

        private void RefreshMenuUnlocks()
        {
            if (_menuEntries == null) return;

            var gm = GameManager.Instance;
            int currentChapter = gm != null ? gm.HighestChapterCleared : 0;

            for (int i = 0; i < _menuEntries.Length; i++)
            {
                var entry = _menuEntries[i];
                if (entry.Button == null) continue;

                bool unlocked = currentChapter >= entry.RequiredChapter;
                entry.Button.interactable = unlocked;

                var group = entry.Button.GetComponent<CanvasGroup>();
                if (group != null)
                    group.alpha = unlocked ? 1f : 0.4f;
            }
        }

        private void RefreshBattleIndicator()
        {
            if (_battleActiveIndicator == null) return;

            var gm = GameManager.Instance;
            bool hasBattle = gm != null && gm.HasActiveBattle;
            _battleActiveIndicator.SetActive(hasBattle);
        }

        private void OnAventureClicked()
        {
            // Push adventure/campaign screen
            Debug.Log("[HomeScreen] Aventure");
        }

        private void OnHerosClicked()
        {
            UIManager.Instance?.PushScreen<HeroGalleryScreen>();
        }

        private void OnFormationClicked()
        {
            UIManager.Instance?.PushScreen<FormationScreen>();
        }

        private void OnInventaireClicked()
        {
            Debug.Log("[HomeScreen] Inventaire");
        }

        private void OnSupportClicked()
        {
            Debug.Log("[HomeScreen] Support");
        }

        private void OnAreneClicked()
        {
            Debug.Log("[HomeScreen] Arène");
        }

        private void OnProfilClicked()
        {
            Debug.Log("[HomeScreen] Profil");
        }
    }
}
