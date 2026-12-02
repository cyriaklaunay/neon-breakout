using UnityEngine;
using TMPro;

namespace MagicLegends.UI.Components
{
    public class CurrencyDisplay : MonoBehaviour
    {
        [SerializeField] private TMP_Text _label;
        [SerializeField] private UnityEngine.UI.Image _icon;
        [SerializeField] private float _animDuration = 0.4f;

        private long _currentDisplay;
        private long _targetValue;
        private float _animTimer;
        private long _animStartValue;
        private bool _animating;

        public void SetValue(long value, bool animate = true)
        {
            _targetValue = value;
            if (!animate || _label == null)
            {
                _currentDisplay = value;
                _animating = false;
                RefreshText();
                return;
            }
            _animStartValue = _currentDisplay;
            _animTimer = 0f;
            _animating = true;
        }

        public void SetIcon(Sprite sprite)
        {
            if (_icon != null)
                _icon.sprite = sprite;
        }

        private void Update()
        {
            if (!_animating)
                return;

            _animTimer += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(_animTimer / _animDuration);
            t = t * t * (3f - 2f * t); // smoothstep

            _currentDisplay = _animStartValue + (long)((double)(_targetValue - _animStartValue) * t);
            RefreshText();

            if (t >= 1f)
            {
                _currentDisplay = _targetValue;
                _animating = false;
                RefreshText();
            }
        }

        private void RefreshText()
        {
            if (_label != null)
                _label.text = NumberFormatter.FormatCurrency(_currentDisplay);
        }
    }
}
