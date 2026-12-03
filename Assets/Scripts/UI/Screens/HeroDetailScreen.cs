using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MagicLegends.Core.Data;

namespace MagicLegends.UI.Screens
{
    public class HeroDetailScreen : UIScreen
    {
        [Header("Portrait")]
        [SerializeField] private Image _heroPortrait;
        [SerializeField] private Image _rarityFrame;
        [SerializeField] private Image _natureBadge;
        [SerializeField] private Image _classBadge;

        [Header("Infos")]
        [SerializeField] private TMP_Text _heroNameLabel;
        [SerializeField] private TMP_Text _heroClassLabel;
        [SerializeField] private TMP_Text _heroNatureLabel;
        [SerializeField] private TMP_Text _heroRarityLabel;

        [Header("Étoiles")]
        [SerializeField] private Image[] _yellowStars = new Image[5];
        [SerializeField] private Image[] _redStars = new Image[5];

        [Header("Niveau")]
        [SerializeField] private TMP_Text _levelLabel;
        [SerializeField] private Slider _xpBar;
        [SerializeField] private TMP_Text _xpLabel;

        [Header("Statistiques")]
        [SerializeField] private TMP_Text _hpLabel;
        [SerializeField] private TMP_Text _atkLabel;
        [SerializeField] private TMP_Text _defLabel;
        [SerializeField] private TMP_Text _vitLabel;
        [SerializeField] private TMP_Text _critRateLabel;
        [SerializeField] private TMP_Text _critDmgLabel;

        [Header("Compétences")]
        [SerializeField] private SkillSlotUI _skillT1;
        [SerializeField] private SkillSlotUI _skillT2;
        [SerializeField] private SkillSlotUI _skillT3;

        [Header("Actions")]
        [SerializeField] private Button _upgradeButton;
        [SerializeField] private TMP_Text _upgradeCostLabel;
        [SerializeField] private Button _awakenButton;
        [SerializeField] private Button _equipButton;
        [SerializeField] private Button _relicButton;
        [SerializeField] private Button _grimoireButton;
        [SerializeField] private Button _backButton;

        [Header("Éveil")]
        [SerializeField] private TMP_Text _awakeningLevelLabel;
        [SerializeField] private Slider _awakeningBar;

        private string _heroId;

        public override void OnShow()
        {
            _upgradeButton.onClick.AddListener(OnUpgradeClicked);
            _awakenButton.onClick.AddListener(OnAwakenClicked);
            _equipButton.onClick.AddListener(OnEquipClicked);
            _relicButton.onClick.AddListener(OnRelicClicked);
            _grimoireButton.onClick.AddListener(OnGrimoireClicked);
            _backButton.onClick.AddListener(OnBackClicked);
        }

        public override void OnHide()
        {
            _upgradeButton.onClick.RemoveAllListeners();
            _awakenButton.onClick.RemoveAllListeners();
            _equipButton.onClick.RemoveAllListeners();
            _relicButton.onClick.RemoveAllListeners();
            _grimoireButton.onClick.RemoveAllListeners();
            _backButton.onClick.RemoveAllListeners();
        }

        public void SetHero(string heroId)
        {
            _heroId = heroId;
            RefreshDisplay();
        }

        private void RefreshDisplay()
        {
            if (_heroId == null) return;

            var catalog = GameCatalog.Instance;
            var hero = catalog.GetHero(_heroId);
            if (hero == null) return;

            if (_heroNameLabel != null) _heroNameLabel.text = hero.nameKey;
            if (_heroClassLabel != null) _heroClassLabel.text = GetClassName(hero.heroClass);
            if (_heroNatureLabel != null) _heroNatureLabel.text = GetNatureName(hero.nature);

            if (_hpLabel != null) _hpLabel.text = $"PV: {hero.baseHP:N0}";
            if (_atkLabel != null) _atkLabel.text = $"ATQ: {hero.baseATK:N0}";
            if (_defLabel != null) _defLabel.text = $"DEF: {hero.baseDEF:N0}";
            if (_vitLabel != null) _vitLabel.text = $"VIT: {hero.baseVIT}";
            if (_critRateLabel != null) _critRateLabel.text = $"Crit%: {hero.baseCritRate / 10f:F1}%";
            if (_critDmgLabel != null) _critDmgLabel.text = $"CritDMG: {hero.baseCritDmg / 10f:F1}%";
        }

        private string GetClassName(HeroClass c)
        {
            switch (c)
            {
                case HeroClass.Tank: return "Tank";
                case HeroClass.Support: return "Soutien";
                case HeroClass.Mage: return "Mage";
                case HeroClass.Assassin: return "Assassin";
                case HeroClass.Fighter: return "Combattant";
                default: return c.ToString();
            }
        }

        private string GetNatureName(Nature n)
        {
            switch (n)
            {
                case Nature.Fire: return "Feu";
                case Nature.Water: return "Eau";
                case Nature.Wind: return "Vent";
                case Nature.Earth: return "Terre";
                case Nature.Light: return "Lumière";
                case Nature.Dark: return "Ténèbres";
                default: return n.ToString();
            }
        }

        private void OnUpgradeClicked() { }
        private void OnAwakenClicked() { }
        private void OnEquipClicked() { UIManager.Instance.ShowScreen<EquipmentScreen>(); }
        private void OnRelicClicked() { UIManager.Instance.ShowScreen<RelicScreen>(); }
        private void OnGrimoireClicked() { UIManager.Instance.ShowScreen<GrimoireScreen>(); }
        private void OnBackClicked() { UIManager.Instance.GoBack(); }
    }

    [System.Serializable]
    public class SkillSlotUI
    {
        public Image icon;
        public TMP_Text nameLabel;
        public TMP_Text descriptionLabel;
        public TMP_Text cooldownLabel;
    }
}
