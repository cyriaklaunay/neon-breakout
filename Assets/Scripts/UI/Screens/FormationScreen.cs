using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MagicLegends.Core.Data;
using MagicLegends.Core.Save;
using MagicLegends.UI.Components;

namespace MagicLegends.UI.Screens
{
    public class FormationScreen : UIScreen
    {
        [Header("Lignes de formation")]
        [SerializeField] private Transform[] _frontSlots = new Transform[3];
        [SerializeField] private Transform[] _midSlots = new Transform[3];
        [SerializeField] private Transform[] _backSlots = new Transform[3];

        [Header("Roster")]
        [SerializeField] private Transform _rosterContainer;
        [SerializeField] private GameObject _heroCardPrefab;
        [SerializeField] private ScrollRect _rosterScroll;

        [Header("Support")]
        [SerializeField] private Image _supportIcon;
        [SerializeField] private TMP_Text _supportNameLabel;
        [SerializeField] private Button _changeSupportButton;

        [Header("Infos")]
        [SerializeField] private TMP_Text _powerLabel;
        [SerializeField] private TMP_Dropdown _formationSlotDropdown;
        [SerializeField] private Button _validateButton;
        [SerializeField] private Button _backButton;

        private FormationSaveData _current;
        private int _currentSlotIndex;
        private int _selectedSlot = -1; // index into _current.slots

        private const int MaxFormations = 10;
        private const int MaxHeroes = 5;

        private void Start()
        {
            _backButton?.onClick.AddListener(() => UIManager.Instance?.PopScreen());
            _validateButton?.onClick.AddListener(OnValidate);
            _changeSupportButton?.onClick.AddListener(OnChangeSupport);

            if (_formationSlotDropdown != null)
            {
                var options = new List<string>();
                for (int i = 1; i <= MaxFormations; i++)
                    options.Add($"Formation {i}");
                _formationSlotDropdown.ClearOptions();
                _formationSlotDropdown.AddOptions(options);
                _formationSlotDropdown.onValueChanged.AddListener(OnFormationSlotChanged);
            }

            SetupSlotButtons();
        }

        public override void OnShow()
        {
            base.OnShow();
            _currentSlotIndex = 0;
            LoadFormation(_currentSlotIndex);
            RefreshRoster();
            RefreshPower();
        }

        private void SetupSlotButtons()
        {
            SetupLineSlots(_frontSlots, 0);
            SetupLineSlots(_midSlots, 1);
            SetupLineSlots(_backSlots, 2);
        }

        private void SetupLineSlots(Transform[] slots, int line)
        {
            for (int pos = 0; pos < slots.Length; pos++)
            {
                if (slots[pos] == null) continue;
                var btn = slots[pos].GetComponent<Button>();
                if (btn == null) continue;

                int capturedLine = line;
                int capturedPos = pos;
                btn.onClick.AddListener(() => OnSlotClicked(capturedLine, capturedPos));
            }
        }

        private void OnSlotClicked(int line, int position)
        {
            int idx = FindSlotIndex(line, position);
            if (idx >= 0)
            {
                _selectedSlot = idx;
            }
            else
            {
                _selectedSlot = FindEmptySlotIndex();
                if (_selectedSlot >= 0 && _current.slots[_selectedSlot] == null)
                    _current.slots[_selectedSlot] = new FormationSlot();
                if (_selectedSlot >= 0)
                {
                    _current.slots[_selectedSlot].line = line;
                    _current.slots[_selectedSlot].position = position;
                }
            }
        }

        private int FindSlotIndex(int line, int position)
        {
            if (_current?.slots == null) return -1;
            for (int i = 0; i < _current.slots.Length; i++)
            {
                var s = _current.slots[i];
                if (s != null && !string.IsNullOrEmpty(s.heroId) && s.line == line && s.position == position)
                    return i;
            }
            return -1;
        }

        private int FindEmptySlotIndex()
        {
            if (_current?.slots == null) return -1;
            for (int i = 0; i < _current.slots.Length; i++)
            {
                if (_current.slots[i] == null || string.IsNullOrEmpty(_current.slots[i].heroId))
                    return i;
            }
            return -1;
        }

        public void AssignHeroToSelectedSlot(string heroId)
        {
            if (_selectedSlot < 0 || _current == null) return;

            for (int i = 0; i < _current.slots.Length; i++)
            {
                if (_current.slots[i] != null && _current.slots[i].heroId == heroId)
                {
                    UIManager.Instance?.ShowModal("Erreur", "Ce héros est déjà dans la formation.", "OK");
                    return;
                }
            }

            int count = CountHeroes();
            bool replacing = _current.slots[_selectedSlot] != null
                && !string.IsNullOrEmpty(_current.slots[_selectedSlot].heroId);
            if (count >= MaxHeroes && !replacing)
            {
                UIManager.Instance?.ShowModal("Erreur", "Maximum 5 héros par formation.", "OK");
                return;
            }

            if (_current.slots[_selectedSlot] == null)
                _current.slots[_selectedSlot] = new FormationSlot();
            _current.slots[_selectedSlot].heroId = heroId;

            if (!ValidateSymmetry(_current))
            {
                _current.slots[_selectedSlot].heroId = null;
                UIManager.Instance?.ShowModal("Erreur",
                    "Placement non symétrique.\nRemplissez le centre avant les côtés.", "OK");
                return;
            }

            _selectedSlot = -1;
            RefreshSlotVisuals();
            RefreshPower();
        }

        private int CountHeroes()
        {
            int c = 0;
            if (_current?.slots == null) return c;
            for (int i = 0; i < _current.slots.Length; i++)
                if (_current.slots[i] != null && !string.IsNullOrEmpty(_current.slots[i].heroId)) c++;
            return c;
        }

        private bool ValidateSymmetry(FormationSaveData formation)
        {
            for (int line = 0; line < 3; line++)
            {
                bool hasLeft = false, hasCenter = false, hasRight = false;
                foreach (var s in formation.slots)
                {
                    if (s == null || string.IsNullOrEmpty(s.heroId) || s.line != line) continue;
                    if (s.position == 0) hasLeft = true;
                    if (s.position == 1) hasCenter = true;
                    if (s.position == 2) hasRight = true;
                }
                if ((hasLeft || hasRight) && !hasCenter) return false;
                if (hasLeft != hasRight) return false;
            }
            return true;
        }

        private void RefreshSlotVisuals()
        {
        }

        private void RefreshRoster()
        {
            if (_rosterContainer == null || _heroCardPrefab == null) return;

            for (int i = _rosterContainer.childCount - 1; i >= 0; i--)
                Destroy(_rosterContainer.GetChild(i).gameObject);

            var gm = GameManager.Instance;
            if (gm == null) return;

            var heroes = gm.GetOwnedHeroDisplayData();
            for (int i = 0; i < heroes.Count; i++)
            {
                var data = heroes[i];
                var go = Instantiate(_heroCardPrefab, _rosterContainer);
                var card = go.GetComponent<HeroCard>();
                if (card != null)
                {
                    card.Setup(data);
                    string id = data.HeroId;
                    card.Button?.onClick.AddListener(() => AssignHeroToSelectedSlot(id));
                }
            }
        }

        private void RefreshPower()
        {
            if (_powerLabel == null) return;
            _powerLabel.text = "Puissance : " + NumberFormatter.FormatCurrency(0);
        }

        private void LoadFormation(int index)
        {
            var gm = GameManager.Instance;
            _current = gm?.GetFormation(index) ?? new FormationSaveData();
            RefreshSlotVisuals();
        }

        private void OnFormationSlotChanged(int index)
        {
            SaveCurrentFormation();
            _currentSlotIndex = index;
            LoadFormation(index);
            RefreshPower();
        }

        private void OnValidate()
        {
            SaveCurrentFormation();
            UIManager.Instance?.PopScreen();
        }

        private void SaveCurrentFormation()
        {
            var gm = GameManager.Instance;
            if (gm != null && _current != null)
                gm.SaveFormation(_currentSlotIndex, _current);
        }

        private void OnChangeSupport()
        {
            Debug.Log("[Formation] Changement de support");
        }

        public override void OnClose()
        {
            SaveCurrentFormation();
        }
    }
}
