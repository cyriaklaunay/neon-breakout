using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MagicLegends.Core.Data;

namespace MagicLegends.UI.Screens
{
    public class RelicScreen : UIScreen
    {
        [Header("Héros")]
        [SerializeField] private TMP_Text _heroNameLabel;
        [SerializeField] private Image _heroPortrait;

        [Header("Emplacements Reliques (3 slots)")]
        [SerializeField] private RelicSlotUI[] _relicSlots = new RelicSlotUI[3];

        [Header("Bonus d'ensemble")]
        [SerializeField] private TMP_Text _setBonusLabel;
        [SerializeField] private TMP_Text _setBonusDescription;
        [SerializeField] private GameObject _setBonusPanel;

        [Header("Détails relique sélectionnée")]
        [SerializeField] private GameObject _detailPanel;
        [SerializeField] private TMP_Text _relicNameLabel;
        [SerializeField] private Image _relicIcon;
        [SerializeField] private TMP_Text _mainStatLabel;
        [SerializeField] private TMP_Text[] _subStatLabels = new TMP_Text[4];

        [Header("Actions")]
        [SerializeField] private Button _equipButton;
        [SerializeField] private Button _removeButton;
        [SerializeField] private Button _upgradeButton;
        [SerializeField] private TMP_Text _upgradeCostLabel;

        [Header("Liste de reliques")]
        [SerializeField] private ScrollRect _relicListScroll;
        [SerializeField] private Transform _relicListContent;
        [SerializeField] private GameObject _relicItemPrefab;

        [Header("Filtres")]
        [SerializeField] private Button _filterAttackButton;
        [SerializeField] private Button _filterDefenseButton;
        [SerializeField] private Button _filterSupportButton;
        [SerializeField] private Button _filterAllButton;

        private int _selectedSlotIndex = -1;
        private string _selectedRelicId;

        public override void OnShow()
        {
            _equipButton.onClick.AddListener(OnEquipClicked);
            _removeButton.onClick.AddListener(OnRemoveClicked);
            _upgradeButton.onClick.AddListener(OnUpgradeClicked);
            _filterAllButton.onClick.AddListener(() => FilterRelics(-1));
            _filterAttackButton.onClick.AddListener(() => FilterRelics(0));
            _filterDefenseButton.onClick.AddListener(() => FilterRelics(1));
            _filterSupportButton.onClick.AddListener(() => FilterRelics(2));
            RefreshDisplay();
        }

        public override void OnHide()
        {
            _equipButton.onClick.RemoveAllListeners();
            _removeButton.onClick.RemoveAllListeners();
            _upgradeButton.onClick.RemoveAllListeners();
            _filterAllButton.onClick.RemoveAllListeners();
            _filterAttackButton.onClick.RemoveAllListeners();
            _filterDefenseButton.onClick.RemoveAllListeners();
            _filterSupportButton.onClick.RemoveAllListeners();
        }

        private void RefreshDisplay()
        {
            if (_detailPanel != null)
                _detailPanel.SetActive(_selectedRelicId != null);
            UpdateSetBonus();
        }

        private void UpdateSetBonus()
        {
            if (_setBonusPanel != null)
                _setBonusPanel.SetActive(false);
        }

        public void SelectSlot(int index)
        {
            _selectedSlotIndex = index;
            RefreshDisplay();
        }

        private void FilterRelics(int type) { }
        private void OnEquipClicked() { }
        private void OnRemoveClicked() { }
        private void OnUpgradeClicked() { }
    }

    [System.Serializable]
    public class RelicSlotUI
    {
        public Image icon;
        public Image rarityFrame;
        public TMP_Text nameLabel;
        public Button slotButton;
        public GameObject emptyIndicator;
    }
}
