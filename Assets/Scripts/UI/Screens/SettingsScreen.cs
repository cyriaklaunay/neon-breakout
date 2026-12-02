using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MagicLegends.Core.Save;

namespace MagicLegends.UI.Screens
{
    public class SettingsScreen : UIScreen
    {
        [Header("Audio")]
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private TMP_Text _musicValueLabel;
        [SerializeField] private Slider _sfxSlider;
        [SerializeField] private TMP_Text _sfxValueLabel;

        [Header("Affichage")]
        [SerializeField] private Toggle _reducedAnimationsToggle;
        [SerializeField] private TMP_Dropdown _qualityDropdown;
        [SerializeField] private Toggle _batterySaverToggle;

        [Header("Langue")]
        [SerializeField] private TMP_Dropdown _languageDropdown;

        [Header("Navigation")]
        [SerializeField] private Button _backButton;
        [SerializeField] private Button _saveButton;

        private static readonly string[] QualityNames = { "Basse", "Moyenne", "Haute" };
        private static readonly string[] LanguageNames = { "Français", "English" };

        private void Start()
        {
            _backButton?.onClick.AddListener(() => UIManager.Instance?.PopScreen());
            _saveButton?.onClick.AddListener(SaveSettings);

            if (_qualityDropdown != null)
            {
                _qualityDropdown.ClearOptions();
                _qualityDropdown.AddOptions(new List<string>(QualityNames));
            }

            if (_languageDropdown != null)
            {
                _languageDropdown.ClearOptions();
                _languageDropdown.AddOptions(new List<string>(LanguageNames));
            }

            _musicSlider?.onValueChanged.AddListener(v =>
            {
                if (_musicValueLabel != null)
                    _musicValueLabel.text = Mathf.RoundToInt(v * 100) + " %";
            });

            _sfxSlider?.onValueChanged.AddListener(v =>
            {
                if (_sfxValueLabel != null)
                    _sfxValueLabel.text = Mathf.RoundToInt(v * 100) + " %";
            });
        }

        public override void OnShow()
        {
            base.OnShow();
            LoadSettings();
        }

        private void LoadSettings()
        {
            var save = SaveManager.Instance.Current;
            if (save == null) return;

            var s = save.settings;
            if (_musicSlider != null) _musicSlider.value = s.musicVolume;
            if (_sfxSlider != null) _sfxSlider.value = s.sfxVolume;
            if (_qualityDropdown != null) _qualityDropdown.value = Mathf.Clamp(s.qualityLevel, 0, 2);
            if (_reducedAnimationsToggle != null) _reducedAnimationsToggle.isOn = s.reducedAnimations;
            if (_batterySaverToggle != null) _batterySaverToggle.isOn = false;
        }

        private void SaveSettings()
        {
            var save = SaveManager.Instance.Current;
            if (save == null) return;

            var s = save.settings;
            if (_musicSlider != null) s.musicVolume = _musicSlider.value;
            if (_sfxSlider != null) s.sfxVolume = _sfxSlider.value;
            if (_qualityDropdown != null) s.qualityLevel = _qualityDropdown.value;
            if (_reducedAnimationsToggle != null) s.reducedAnimations = _reducedAnimationsToggle.isOn;

            SaveManager.Instance.Save();
            ApplySettings(s);

            UIManager.Instance?.ShowModal("Paramètres", "Paramètres sauvegardés.", "OK");
        }

        private void ApplySettings(SettingsSaveData s)
        {
            AudioListener.volume = Mathf.Max(s.musicVolume, s.sfxVolume);
            QualitySettings.SetQualityLevel(s.qualityLevel, true);

            bool batterySaver = _batterySaverToggle != null && _batterySaverToggle.isOn;
            Application.targetFrameRate = batterySaver ? 30 : 60;
        }
    }
}
