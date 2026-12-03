using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MagicLegends.Core.Data;

namespace MagicLegends.UI.Screens
{
    public class EquipmentScreen : UIScreen
    {
        [Header("Héros")]
        [SerializeField] private TMP_Text _heroNameLabel;
        [SerializeField] private Image _heroPortrait;

        [Header("Emplacements (6 slots)")]
        [SerializeField] private EquipmentSlotUI[] _slots = new EquipmentSlotUI[6];

        [Header("Liste d'équipement")]
        [SerializeField] private GameObject _selectionPanel;
        [SerializeField] private ScrollRect _equipScrollRect;
        [SerializeField] private Transform _equipListContainer;
        [SerializeField] private GameObject _equipItemPrefab;

        [Header("Détails")]
        [SerializeField] private GameObject _detailPanel;
        [SerializeField] private TMP_Text _itemNameLabel;
        [SerializeField] private Image _itemIcon;
        [SerializeField] private TMP_Text _itemRarityLabel;
        [SerializeField] private TMP_Text _mainStatLabel;
        [SerializeField] private TMP_Text _subStatsLabel;

        [Header("Comparaison")]
        [SerializeField] private TMP_Text _compareAtkLabel;
        [SerializeField] private TMP_Text _compareDefLabel;
        [SerializeField] private TMP_Text _compareHpLabel;

        [Header("Actions")]
        [SerializeField] private Button _equipButton;
        [SerializeField] private TMP_Text _equipButtonLabel;
        [SerializeField] private Button _unequipButton;
        [SerializeField] private Button _forgeButton;
        [SerializeField] private TMP_Text _forgeCostLabel;
        [SerializeField] private Button _backButton;

        [Header("Forge")]
        [SerializeField] private GameObject _forgePanel;
        [SerializeField] private TMP_Text _forgeLevelLabel;
        [SerializeField] private Slider _forgeProgressSlider;
        [SerializeField] private Button _forgeLevelUpButton;
        [SerializeField] private TMP_Text _forgeLevelUpCostLabel;
        [SerializeField] private Button _forgeCloseButton;

        private string _currentHeroId;
        private EquipmentSlot _selectedSlot;
        private string _selectedEquipId;
        private readonly List<GameObject> _listItems = new List<GameObject>();

        private static readonly Color PositiveColor = new Color(0.224f, 0.851f, 0.541f); // #39D98A
        private static readonly Color NegativeColor = new Color(0.957f, 0.263f, 0.212f);
        private static readonly Color GoldColor = new Color(0.906f, 0.765f, 0.416f);

        private static readonly string[] SlotLabels =
            { "Arme", "Armure", "Bouclier", "Bottes", "Anneau", "Collier" };

        private void Start()
        {
            _backButton?.onClick.AddListener(() => UIManager.Instance?.PopScreen());
            _equipButton?.onClick.AddListener(OnEquipPressed);
            _unequipButton?.onClick.AddListener(OnUnequipPressed);
            _forgeButton?.onClick.AddListener(ShowForgePanel);
            _forgeLevelUpButton?.onClick.AddListener(OnForgeLevelUp);
            _forgeCloseButton?.onClick.AddListener(() => _forgePanel?.SetActive(false));

            for (int i = 0; i < _slots.Length; i++)
            {
                int slotIndex = i;
                if (_slots[i].button != null)
                    _slots[i].button.onClick.AddListener(() => OnSlotTapped(slotIndex));
            }

            HideAllPanels();
        }

        public void SetHero(string heroId)
        {
            _currentHeroId = heroId;
            RefreshSlots();
        }

        public override void OnShow()
        {
            base.OnShow();
            HideAllPanels();
            RefreshSlots();
        }

        private void RefreshSlots()
        {
            if (string.IsNullOrEmpty(_currentHeroId)) return;

            var gm = GameManager.Instance;
            if (gm == null) return;

            if (_heroNameLabel != null)
                _heroNameLabel.text = _currentHeroId;

            for (int i = 0; i < _slots.Length; i++)
            {
                var slot = _slots[i];
                if (slot.nameLabel != null) slot.nameLabel.text = SlotLabels[i];

                string equippedId = gm.GetEquippedItem(_currentHeroId, (EquipmentSlot)i);
                bool hasItem = !string.IsNullOrEmpty(equippedId);

                if (slot.itemNameLabel != null)
                    slot.itemNameLabel.text = hasItem ? equippedId : "Vide";
                if (slot.emptyIndicator != null)
                    slot.emptyIndicator.SetActive(!hasItem);
            }
        }

        private void OnSlotTapped(int slotIndex)
        {
            _selectedSlot = (EquipmentSlot)slotIndex;
            ShowEquipmentList(_selectedSlot);
        }

        private void ShowEquipmentList(EquipmentSlot slot)
        {
            ClearList();
            _selectionPanel?.SetActive(true);
            _detailPanel?.SetActive(false);

            var gm = GameManager.Instance;
            if (gm == null) return;

            var items = gm.GetOwnedEquipmentForSlot(slot);
            if (items == null) return;

            for (int i = 0; i < items.Count; i++)
            {
                if (_equipItemPrefab == null || _equipListContainer == null) continue;

                var go = Object.Instantiate(_equipItemPrefab, _equipListContainer);
                var nameLabel = go.GetComponentInChildren<TMP_Text>();
                if (nameLabel != null) nameLabel.text = items[i].nameKey;

                string capturedId = items[i].id;
                var btn = go.GetComponent<Button>();
                if (btn != null)
                    btn.onClick.AddListener(() => OnEquipItemSelected(capturedId));

                _listItems.Add(go);
            }
        }

        private void OnEquipItemSelected(string equipId)
        {
            _selectedEquipId = equipId;
            _selectionPanel?.SetActive(false);
            _detailPanel?.SetActive(true);

            var catalog = GameCatalog.Instance;
            if (catalog == null) return;

            var equip = catalog.GetEquipment(equipId);
            if (equip == null) return;

            if (_itemNameLabel != null) _itemNameLabel.text = equip.nameKey;
            if (_itemRarityLabel != null)
            {
                _itemRarityLabel.text = GetRarityLabel(equip.rarity);
                _itemRarityLabel.color = GetRarityColor(equip.rarity);
            }
            if (_mainStatLabel != null)
                _mainStatLabel.text = FormatStats(equip.baseStats);

            UpdateComparison(equip);

            bool isEquipped = IsCurrentlyEquipped(equipId);
            if (_equipButton != null) _equipButton.gameObject.SetActive(!isEquipped);
            if (_unequipButton != null) _unequipButton.gameObject.SetActive(isEquipped);
            if (_equipButtonLabel != null)
                _equipButtonLabel.text = "Équiper";
        }

        private void UpdateComparison(EquipmentData newEquip)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            string currentId = gm.GetEquippedItem(_currentHeroId, _selectedSlot);
            if (string.IsNullOrEmpty(currentId))
            {
                SetCompareLabel(_compareAtkLabel, newEquip.baseStats.atk, 0);
                SetCompareLabel(_compareDefLabel, newEquip.baseStats.def, 0);
                SetCompareLabel(_compareHpLabel, newEquip.baseStats.hp, 0);
                return;
            }

            var catalog = GameCatalog.Instance;
            var current = catalog?.GetEquipment(currentId);
            if (current == null) return;

            SetCompareLabel(_compareAtkLabel, newEquip.baseStats.atk, current.baseStats.atk);
            SetCompareLabel(_compareDefLabel, newEquip.baseStats.def, current.baseStats.def);
            SetCompareLabel(_compareHpLabel, newEquip.baseStats.hp, current.baseStats.hp);
        }

        private void SetCompareLabel(TMP_Text label, long newVal, long oldVal)
        {
            if (label == null) return;
            long diff = newVal - oldVal;
            if (diff > 0)
            {
                label.text = $"+{diff}";
                label.color = PositiveColor;
            }
            else if (diff < 0)
            {
                label.text = diff.ToString();
                label.color = NegativeColor;
            }
            else
            {
                label.text = "=";
                label.color = Color.gray;
            }
        }

        private void OnEquipPressed()
        {
            if (string.IsNullOrEmpty(_selectedEquipId) || string.IsNullOrEmpty(_currentHeroId))
                return;

            var gm = GameManager.Instance;
            gm?.EquipItem(_currentHeroId, _selectedSlot, _selectedEquipId);
            HideAllPanels();
            RefreshSlots();
        }

        private void OnUnequipPressed()
        {
            if (string.IsNullOrEmpty(_currentHeroId)) return;

            var gm = GameManager.Instance;
            gm?.UnequipItem(_currentHeroId, _selectedSlot);
            HideAllPanels();
            RefreshSlots();
        }

        private void ShowForgePanel()
        {
            if (string.IsNullOrEmpty(_selectedEquipId)) return;
            _forgePanel?.SetActive(true);

            var gm = GameManager.Instance;
            if (gm == null) return;

            int level = gm.GetEquipmentForgeLevel(_selectedEquipId);
            int maxLevel = 100;
            long cost = CalculateForgeCost(level);

            if (_forgeLevelLabel != null)
                _forgeLevelLabel.text = $"Niveau {level} / {maxLevel}";
            if (_forgeProgressSlider != null)
                _forgeProgressSlider.value = level / (float)maxLevel;
            if (_forgeLevelUpCostLabel != null)
                _forgeLevelUpCostLabel.text = $"{cost} Or";
        }

        private void OnForgeLevelUp()
        {
            if (string.IsNullOrEmpty(_selectedEquipId)) return;

            var gm = GameManager.Instance;
            if (gm == null) return;

            int level = gm.GetEquipmentForgeLevel(_selectedEquipId);
            long cost = CalculateForgeCost(level);

            if (gm.TrySpendGold(cost))
            {
                gm.ForgeEquipment(_selectedEquipId);
                ShowForgePanel();
            }
        }

        private long CalculateForgeCost(int currentLevel)
        {
            return 100L + currentLevel * 50L;
        }

        private bool IsCurrentlyEquipped(string equipId)
        {
            var gm = GameManager.Instance;
            if (gm == null) return false;
            string current = gm.GetEquippedItem(_currentHeroId, _selectedSlot);
            return current == equipId;
        }

        private void HideAllPanels()
        {
            _selectionPanel?.SetActive(false);
            _detailPanel?.SetActive(false);
            _forgePanel?.SetActive(false);
        }

        private void ClearList()
        {
            for (int i = 0; i < _listItems.Count; i++)
                Destroy(_listItems[i]);
            _listItems.Clear();
        }

        private static string FormatStats(StatBlock stats)
        {
            var parts = new List<string>();
            if (stats.hp > 0) parts.Add($"PV +{stats.hp}");
            if (stats.atk > 0) parts.Add($"ATQ +{stats.atk}");
            if (stats.def > 0) parts.Add($"DÉF +{stats.def}");
            if (stats.vit > 0) parts.Add($"VIT +{stats.vit}");
            if (stats.critRate > 0) parts.Add($"Crit% +{stats.critRate / 10f:F1}%");
            if (stats.critDmg > 0) parts.Add($"CritDmg +{stats.critDmg / 10f:F1}%");
            return string.Join("\n", parts);
        }

        private static string GetRarityLabel(Rarity r)
        {
            switch (r)
            {
                case Rarity.N: return "Normal";
                case Rarity.UC: return "Peu commun";
                case Rarity.R: return "Rare";
                case Rarity.SR: return "Super Rare";
                case Rarity.SSR: return "SSR";
                case Rarity.SSRPlus: return "SSR+";
                case Rarity.UR: return "Ultra Rare";
                case Rarity.LR: return "Légendaire";
                default: return r.ToString();
            }
        }

        private static Color GetRarityColor(Rarity r)
        {
            switch (r)
            {
                case Rarity.N: return Color.gray;
                case Rarity.UC: return new Color(0.298f, 0.686f, 0.314f);
                case Rarity.R: return new Color(0.129f, 0.588f, 0.953f);
                case Rarity.SR: return new Color(0.612f, 0.153f, 0.690f);
                case Rarity.SSR: return new Color(1f, 0.843f, 0f);
                case Rarity.SSRPlus: return new Color(1f, 0.596f, 0f);
                case Rarity.UR: return new Color(0.957f, 0.263f, 0.212f);
                case Rarity.LR: return new Color(1f, 0.412f, 0.706f);
                default: return Color.white;
            }
        }

        public override void OnClose()
        {
            ClearList();
            HideAllPanels();
        }
    }

    [System.Serializable]
    public class EquipmentSlotUI
    {
        public Button button;
        public Image icon;
        public TMP_Text nameLabel;
        public TMP_Text itemNameLabel;
        public Image rarityFrame;
        public GameObject emptyIndicator;
    }
}
