using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MagicLegends.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Root")]
        [SerializeField] private Canvas _mainCanvas;
        [SerializeField] private CanvasScaler _canvasScaler;
        [SerializeField] private Transform _screenLayer;
        [SerializeField] private Transform _modalLayer;
        [SerializeField] private Transform _overlayLayer;

        [Header("Transition")]
        [SerializeField] private CanvasGroup _fadeOverlay;
        [SerializeField] private float _fadeDuration = 0.25f;

        [Header("Modal")]
        [SerializeField] private GameObject _modalPrefab;
        [SerializeField] private GameObject _modalBackdrop;

        private readonly Stack<UIScreen> _screenStack = new Stack<UIScreen>();
        private readonly Dictionary<Type, UIScreen> _screenCache = new Dictionary<Type, UIScreen>();
        private bool _transitioning;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (_canvasScaler != null)
            {
                _canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                _canvasScaler.referenceResolution = new Vector2(1920, 1080);
                _canvasScaler.matchWidthOrHeight = 0.5f;
            }
        }

        public void PushScreen<T>() where T : UIScreen
        {
            if (_transitioning) return;
            var screen = GetOrCreateScreen<T>();
            if (screen == null) return;

            if (_screenStack.Count > 0)
                _screenStack.Peek().OnHide();

            _screenStack.Push(screen);
            screen.transform.SetAsLastSibling();
            StartCoroutine(TransitionIn(screen));
        }

        public void PopScreen()
        {
            if (_transitioning || _screenStack.Count <= 1) return;

            var current = _screenStack.Pop();
            StartCoroutine(TransitionOut(current, () =>
            {
                current.OnClose();
                current.gameObject.SetActive(false);

                if (_screenStack.Count > 0)
                    _screenStack.Peek().OnShow();
            }));
        }

        public void ReplaceScreen<T>() where T : UIScreen
        {
            if (_transitioning) return;

            UIScreen old = _screenStack.Count > 0 ? _screenStack.Pop() : null;
            var screen = GetOrCreateScreen<T>();
            if (screen == null) return;

            _screenStack.Push(screen);
            screen.transform.SetAsLastSibling();

            if (old != null)
            {
                old.OnClose();
                old.gameObject.SetActive(false);
            }

            StartCoroutine(TransitionIn(screen));
        }

        public void ShowModal(string title, string message, string confirmText = "OK",
            Action onConfirm = null, string cancelText = null, Action onCancel = null)
        {
            if (_modalBackdrop != null)
                _modalBackdrop.SetActive(true);

            if (_modalPrefab == null) return;

            var modal = Instantiate(_modalPrefab, _modalLayer != null ? _modalLayer : transform);
            var controller = modal.GetComponent<ModalDialog>();
            if (controller != null)
                controller.Setup(title, message, confirmText, onConfirm, cancelText, onCancel, OnModalClosed);
        }

        private void OnModalClosed()
        {
            if (_modalBackdrop != null && _modalLayer != null && _modalLayer.childCount <= 0)
                _modalBackdrop.SetActive(false);
        }

        private T GetOrCreateScreen<T>() where T : UIScreen
        {
            var type = typeof(T);
            if (_screenCache.TryGetValue(type, out var cached))
            {
                cached.gameObject.SetActive(true);
                return (T)cached;
            }

            string prefabPath = "Prefabs/UI/" + type.Name;
            var prefab = Resources.Load<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogWarning($"[UIManager] Prefab introuvable : {prefabPath}");
                return null;
            }

            var parent = _screenLayer != null ? _screenLayer : transform;
            var instance = Instantiate(prefab, parent);
            var screen = instance.GetComponent<T>();
            if (screen == null)
            {
                Debug.LogError($"[UIManager] Composant {type.Name} absent du prefab");
                Destroy(instance);
                return null;
            }

            _screenCache[type] = screen;
            return screen;
        }

        private System.Collections.IEnumerator TransitionIn(UIScreen screen)
        {
            _transitioning = true;

            if (_fadeOverlay != null)
            {
                _fadeOverlay.gameObject.SetActive(true);
                _fadeOverlay.alpha = 1f;
                float t = 0f;
                while (t < _fadeDuration)
                {
                    t += Time.unscaledDeltaTime;
                    _fadeOverlay.alpha = 1f - Mathf.Clamp01(t / _fadeDuration);
                    yield return null;
                }
                _fadeOverlay.alpha = 0f;
                _fadeOverlay.gameObject.SetActive(false);
            }

            screen.OnShow();
            _transitioning = false;
        }

        private System.Collections.IEnumerator TransitionOut(UIScreen screen, Action onDone)
        {
            _transitioning = true;

            if (_fadeOverlay != null)
            {
                _fadeOverlay.gameObject.SetActive(true);
                _fadeOverlay.alpha = 0f;
                float t = 0f;
                while (t < _fadeDuration)
                {
                    t += Time.unscaledDeltaTime;
                    _fadeOverlay.alpha = Mathf.Clamp01(t / _fadeDuration);
                    yield return null;
                }
                _fadeOverlay.alpha = 1f;
            }

            onDone?.Invoke();
            _transitioning = false;

            if (_fadeOverlay != null)
            {
                float t = 0f;
                while (t < _fadeDuration)
                {
                    t += Time.unscaledDeltaTime;
                    _fadeOverlay.alpha = 1f - Mathf.Clamp01(t / _fadeDuration);
                    yield return null;
                }
                _fadeOverlay.alpha = 0f;
                _fadeOverlay.gameObject.SetActive(false);
            }
        }
    }

    public abstract class UIScreen : MonoBehaviour
    {
        public virtual void OnShow() { gameObject.SetActive(true); }
        public virtual void OnHide() { }
        public virtual void OnClose() { }
    }

    public class ModalDialog : MonoBehaviour
    {
        [SerializeField] private TMP_Text _titleLabel;
        [SerializeField] private TMP_Text _messageLabel;
        [SerializeField] private Button _confirmButton;
        [SerializeField] private TMP_Text _confirmLabel;
        [SerializeField] private Button _cancelButton;
        [SerializeField] private TMP_Text _cancelLabel;

        private Action _onClosed;

        public void Setup(string title, string message, string confirmText,
            Action onConfirm, string cancelText, Action onCancel, Action onClosed)
        {
            _onClosed = onClosed;

            if (_titleLabel != null) _titleLabel.text = title;
            if (_messageLabel != null) _messageLabel.text = message;
            if (_confirmLabel != null) _confirmLabel.text = confirmText;

            _confirmButton?.onClick.AddListener(() =>
            {
                onConfirm?.Invoke();
                Close();
            });

            if (!string.IsNullOrEmpty(cancelText))
            {
                if (_cancelLabel != null) _cancelLabel.text = cancelText;
                _cancelButton?.onClick.AddListener(() =>
                {
                    onCancel?.Invoke();
                    Close();
                });
            }
            else
            {
                if (_cancelButton != null) _cancelButton.gameObject.SetActive(false);
            }
        }

        private void Close()
        {
            _onClosed?.Invoke();
            Destroy(gameObject);
        }
    }
}
