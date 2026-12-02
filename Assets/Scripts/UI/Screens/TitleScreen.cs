using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MagicLegends.UI.Components;

namespace MagicLegends.UI.Screens
{
    public class TitleScreen : UIScreen
    {
        [Header("Logo")]
        [SerializeField] private Image _logoImage;

        [Header("Boutons")]
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _creditsButton;

        [Header("Chargement")]
        [SerializeField] private GameObject _loadingPanel;
        [SerializeField] private TMP_Text _loadingLabel;
        [SerializeField] private Slider _loadingBar;
        [SerializeField] private Button _retryButton;
        [SerializeField] private TMP_Text _errorLabel;

        private bool _loading;

        private void Start()
        {
            _playButton?.onClick.AddListener(OnPlayClicked);
            _settingsButton?.onClick.AddListener(OnSettingsClicked);
            _creditsButton?.onClick.AddListener(OnCreditsClicked);
            _retryButton?.onClick.AddListener(OnRetryClicked);

            SetButtonsInteractable(false);
            ShowLoading(true);
            StartCoroutine(LoadGameData());
        }

        private System.Collections.IEnumerator LoadGameData()
        {
            _loading = true;
            SetError(null);

            if (_loadingLabel != null) _loadingLabel.text = "Chargement des données...";
            if (_loadingBar != null) _loadingBar.value = 0f;

            bool success = true;

            if (_loadingLabel != null) _loadingLabel.text = "Catalogues...";
            if (_loadingBar != null) _loadingBar.value = 0.2f;
            yield return null;

            var gm = GameManager.Instance;
            if (gm == null)
            {
                SetError("Erreur : GameManager introuvable.");
                success = false;
            }

            if (success)
            {
                if (_loadingLabel != null) _loadingLabel.text = "Héros...";
                if (_loadingBar != null) _loadingBar.value = 0.4f;
                yield return null;
            }

            if (success)
            {
                if (_loadingLabel != null) _loadingLabel.text = "Sauvegarde...";
                if (_loadingBar != null) _loadingBar.value = 0.7f;
                yield return null;

                try
                {
                    gm.LoadSave();
                }
                catch (System.Exception e)
                {
                    Debug.LogError("[TitleScreen] Erreur de sauvegarde : " + e.Message);
                    SetError("Erreur de chargement de la sauvegarde.\nVeuillez réessayer.");
                    success = false;
                }
            }

            if (success)
            {
                if (_loadingLabel != null) _loadingLabel.text = "Prêt !";
                if (_loadingBar != null) _loadingBar.value = 1f;
                yield return new WaitForSecondsRealtime(0.3f);

                ShowLoading(false);
                SetButtonsInteractable(true);
            }

            _loading = false;
        }

        private void OnPlayClicked()
        {
            UIManager.Instance?.ReplaceScreen<HomeScreen>();
        }

        private void OnSettingsClicked()
        {
            UIManager.Instance?.PushScreen<SettingsScreen>();
        }

        private void OnCreditsClicked()
        {
            UIManager.Instance?.ShowModal(
                "Crédits",
                "Magic Legends\n\nUn RPG mobile de collection de héros\net combat stratégique.\n\nDéveloppé par l'équipe Magic Legends.",
                "Fermer"
            );
        }

        private void OnRetryClicked()
        {
            if (!_loading)
                StartCoroutine(LoadGameData());
        }

        private void ShowLoading(bool show)
        {
            if (_loadingPanel != null) _loadingPanel.SetActive(show);
            if (_retryButton != null) _retryButton.gameObject.SetActive(false);
        }

        private void SetError(string message)
        {
            bool hasError = !string.IsNullOrEmpty(message);
            if (_errorLabel != null)
            {
                _errorLabel.gameObject.SetActive(hasError);
                _errorLabel.text = message ?? "";
            }
            if (_retryButton != null)
                _retryButton.gameObject.SetActive(hasError);
        }

        private void SetButtonsInteractable(bool interactable)
        {
            if (_playButton != null) _playButton.interactable = interactable;
            if (_settingsButton != null) _settingsButton.interactable = interactable;
            if (_creditsButton != null) _creditsButton.interactable = interactable;
        }
    }
}
