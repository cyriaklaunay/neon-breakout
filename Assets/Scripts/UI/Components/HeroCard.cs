using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MagicLegends.UI.Components
{
    public class HeroCard : MonoBehaviour
    {
        [SerializeField] private Image _portrait;
        [SerializeField] private Image _frameBorder;
        [SerializeField] private Image _classIcon;
        [SerializeField] private Image _natureIcon;
        [SerializeField] private TMP_Text _nameLabel;
        [SerializeField] private TMP_Text _levelLabel;
        [SerializeField] private Transform _starContainer;
        [SerializeField] private GameObject _starYellowPrefab;
        [SerializeField] private GameObject _starRedPrefab;
        [SerializeField] private GameObject _starAwakeningPrefab;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Button _button;

        public Button Button => _button;

        public static readonly Color[] RarityColors = new Color[]
        {
            new Color(0.6f, 0.6f, 0.6f, 1f),    // N - gris
            new Color(0.3f, 0.7f, 0.3f, 1f),     // UC - vert
            new Color(0.3f, 0.5f, 0.9f, 1f),     // R - bleu
            new Color(0.6f, 0.3f, 0.8f, 1f),     // SR - violet
            new Color(0.9f, 0.76f, 0.42f, 1f),   // SSR - or
            new Color(0.9f, 0.5f, 0.2f, 1f),     // SSR+ - orange
            new Color(0.85f, 0.15f, 0.15f, 1f),  // UR - rouge
            new Color(1f, 0.6f, 0.8f, 1f),       // LR - rose irisé
        };

        public void Setup(HeroDisplayData data)
        {
            if (_nameLabel != null) _nameLabel.text = data.Name;
            if (_levelLabel != null) _levelLabel.text = "Niv. " + data.Level.ToString();

            int rarityIndex = Mathf.Clamp(data.RarityIndex, 0, RarityColors.Length - 1);
            if (_frameBorder != null) _frameBorder.color = RarityColors[rarityIndex];

            if (_portrait != null && data.Portrait != null)
                _portrait.sprite = data.Portrait;
            if (_classIcon != null && data.ClassIcon != null)
                _classIcon.sprite = data.ClassIcon;
            if (_natureIcon != null && data.NatureIcon != null)
                _natureIcon.sprite = data.NatureIcon;

            SetStars(data.YellowStars, data.RedStars, data.AwakeningStars);
            SetOwned(data.Owned);
        }

        private void SetStars(int yellow, int red, int awakening)
        {
            if (_starContainer == null) return;

            for (int i = _starContainer.childCount - 1; i >= 0; i--)
                Destroy(_starContainer.GetChild(i).gameObject);

            for (int i = 0; i < yellow; i++)
                InstantiateStar(_starYellowPrefab);
            for (int i = 0; i < red; i++)
                InstantiateStar(_starRedPrefab);
            for (int i = 0; i < awakening; i++)
                InstantiateStar(_starAwakeningPrefab);
        }

        private void InstantiateStar(GameObject prefab)
        {
            if (prefab == null || _starContainer == null) return;
            Instantiate(prefab, _starContainer);
        }

        public void SetOwned(bool owned)
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = owned ? 1f : 0.4f;
            }
            if (_portrait != null)
            {
                _portrait.color = owned ? Color.white : new Color(0.3f, 0.3f, 0.3f, 1f);
            }
        }
    }

    public struct HeroDisplayData
    {
        public string HeroId;
        public string Name;
        public int Level;
        public int RarityIndex; // 0=N,1=UC,2=R,3=SR,4=SSR,5=SSR+,6=UR,7=LR
        public int YellowStars;
        public int RedStars;
        public int AwakeningStars;
        public bool Owned;
        public Sprite Portrait;
        public Sprite ClassIcon;
        public Sprite NatureIcon;
    }
}
