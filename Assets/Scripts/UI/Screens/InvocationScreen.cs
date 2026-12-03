using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MagicLegends.UI.Screens
{
    public class InvocationScreen : UIScreen
    {
        [Header("Cristal d'invocation")]
        [SerializeField] private GameObject _crystalVisual;
        [SerializeField] private ParticleSystem _crystalParticles;

        [Header("Bannière")]
        [SerializeField] private Image _bannerHeroPortrait;
        [SerializeField] private TMP_Text _bannerHeroName;
        [SerializeField] private TMP_Text _bannerRateUpLabel;
        [SerializeField] private Image _bannerBackground;

        [Header("Boutons d'invocation")]
        [SerializeField] private Button _invoke1Button;
        [SerializeField] private TMP_Text _invoke1CostLabel;
        [SerializeField] private Button _invoke10Button;
        [SerializeField] private TMP_Text _invoke10CostLabel;

        [Header("Compteur de pitié")]
        [SerializeField] private TMP_Text _pityCounterLabel;
        [SerializeField] private Slider _pityBar;

        [Header("Info")]
        [SerializeField] private TMP_Text _freeNoticeLabel;
        [SerializeField] private Button _historyButton;
        [SerializeField] private Button _detailsButton;

        [Header("Résultat")]
        [SerializeField] private GameObject _resultPanel;
        [SerializeField] private Image _resultHeroPortrait;
        [SerializeField] private TMP_Text _resultHeroName;
        [SerializeField] private Image _resultRarityFrame;
        [SerializeField] private ParticleSystem _resultParticles;
        [SerializeField] private Button _resultConfirmButton;

        private int _pityCounter;
        private const int PITY_GUARANTEE = 90;
        private const int COST_SINGLE = 300;
        private const int COST_MULTI = 2700;

        public override void OnShow()
        {
            _invoke1Button.onClick.AddListener(OnInvoke1);
            _invoke10Button.onClick.AddListener(OnInvoke10);
            _historyButton.onClick.AddListener(OnHistoryClicked);
            if (_resultConfirmButton != null)
                _resultConfirmButton.onClick.AddListener(OnResultConfirm);
            if (_freeNoticeLabel != null)
                _freeNoticeLabel.text = "Toutes les gemmes sont obtenues gratuitement";
            RefreshDisplay();
        }

        public override void OnHide()
        {
            _invoke1Button.onClick.RemoveAllListeners();
            _invoke10Button.onClick.RemoveAllListeners();
            _historyButton.onClick.RemoveAllListeners();
            if (_resultConfirmButton != null)
                _resultConfirmButton.onClick.RemoveAllListeners();
        }

        private void RefreshDisplay()
        {
            if (_invoke1CostLabel != null)
                _invoke1CostLabel.text = $"{COST_SINGLE} Gemmes";
            if (_invoke10CostLabel != null)
                _invoke10CostLabel.text = $"{COST_MULTI} Gemmes";
            if (_pityCounterLabel != null)
                _pityCounterLabel.text = $"Garantie SSR dans {PITY_GUARANTEE - _pityCounter} invocations";
            if (_pityBar != null)
                _pityBar.value = (float)_pityCounter / PITY_GUARANTEE;
            if (_resultPanel != null)
                _resultPanel.SetActive(false);
        }

        private void OnInvoke1() { }
        private void OnInvoke10() { }
        private void OnHistoryClicked() { }
        private void OnResultConfirm()
        {
            if (_resultPanel != null)
                _resultPanel.SetActive(false);
        }
    }
}
