using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MagicLegends.Core.Data;
using MagicLegends.UI.Components;

namespace MagicLegends.UI.Screens
{
    public class HeroGalleryScreen : UIScreen
    {
        [Header("Grille")]
        [SerializeField] private Transform _gridContainer;
        [SerializeField] private GameObject _heroCardPrefab;
        [SerializeField] private ScrollRect _scrollRect;

        [Header("Filtres")]
        [SerializeField] private TMP_Dropdown _classFilter;
        [SerializeField] private TMP_Dropdown _natureFilter;
        [SerializeField] private TMP_Dropdown _rarityFilter;
        [SerializeField] private Toggle _ownedOnlyToggle;

        [Header("Navigation")]
        [SerializeField] private Button _backButton;
        [SerializeField] private TMP_Text _countLabel;

        private readonly List<GameObject> _cardInstances = new List<GameObject>();

        private static readonly string[] ClassNames = { "Toutes", "Tank", "Soutien", "Mage", "Assassin", "Combattant" };
        private static readonly string[] RarityNames = { "Toutes", "N", "UC", "R", "SR", "SSR", "SSR+", "UR", "LR" };

        private void Start()
        {
            _backButton?.onClick.AddListener(() => UIManager.Instance?.PopScreen());

            if (_classFilter != null)
            {
                _classFilter.ClearOptions();
                _classFilter.AddOptions(new List<string>(ClassNames));
                _classFilter.onValueChanged.AddListener(_ => RefreshGrid());
            }

            if (_rarityFilter != null)
            {
                _rarityFilter.ClearOptions();
                _rarityFilter.AddOptions(new List<string>(RarityNames));
                _rarityFilter.onValueChanged.AddListener(_ => RefreshGrid());
            }

            if (_ownedOnlyToggle != null)
                _ownedOnlyToggle.onValueChanged.AddListener(_ => RefreshGrid());
        }

        public override void OnShow()
        {
            base.OnShow();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            ClearGrid();

            var gm = GameManager.Instance;
            if (gm == null) return;

            int classFilter = _classFilter != null ? _classFilter.value : 0;
            int rarityFilter = _rarityFilter != null ? _rarityFilter.value : 0;
            bool ownedOnly = _ownedOnlyToggle != null && _ownedOnlyToggle.isOn;

            var heroes = gm.GetAllHeroDisplayData();
            int shown = 0;

            for (int i = 0; i < heroes.Count; i++)
            {
                var data = heroes[i];

                if (ownedOnly && !data.Owned) continue;
                if (classFilter > 0 && !MatchesClassFilter(data, classFilter)) continue;
                if (rarityFilter > 0 && !MatchesRarityFilter(data, rarityFilter)) continue;

                CreateCard(data);
                shown++;
            }

            if (_countLabel != null)
            {
                int owned = 0;
                for (int i = 0; i < heroes.Count; i++)
                    if (heroes[i].Owned) owned++;
                _countLabel.text = $"{owned} / {heroes.Count}";
            }
        }

        private bool MatchesClassFilter(HeroDisplayData data, int filter)
        {
            // filter 1=Tank,2=Soutien,3=Mage,4=Assassin,5=Combattant
            // HeroDisplayData would need a ClassIndex field — for now pass through
            return true; // placeholder until class data is wired
        }

        private bool MatchesRarityFilter(HeroDisplayData data, int filter)
        {
            // filter 1=N(0),2=UC(1),3=R(2),4=SR(3),5=SSR(4),6=SSR+(5),7=UR(6),8=LR(7)
            return data.RarityIndex == (filter - 1);
        }

        private void CreateCard(HeroDisplayData data)
        {
            if (_heroCardPrefab == null || _gridContainer == null) return;

            var go = Instantiate(_heroCardPrefab, _gridContainer);
            var card = go.GetComponent<HeroCard>();
            if (card != null)
            {
                card.Setup(data);
                card.Button?.onClick.AddListener(() => OnHeroSelected(data.HeroId));
            }
            _cardInstances.Add(go);
        }

        private void OnHeroSelected(string heroId)
        {
            Debug.Log($"[HeroGallery] Héros sélectionné : {heroId}");
            // Push hero detail screen with heroId
        }

        private void ClearGrid()
        {
            for (int i = 0; i < _cardInstances.Count; i++)
                Destroy(_cardInstances[i]);
            _cardInstances.Clear();
        }

        public override void OnClose()
        {
            ClearGrid();
        }
    }
}
