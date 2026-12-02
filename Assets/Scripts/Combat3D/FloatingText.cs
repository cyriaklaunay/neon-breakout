using UnityEngine;

namespace MagicLegends.Combat3D
{
    public class FloatingText : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshPro label;
        [SerializeField] private float riseSpeed = 1.5f;
        [SerializeField] private float duration = 0.9f;
        [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
        [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0.6f, 0.15f, 1f);

        private float elapsed;
        private Vector3 baseScale;
        private Color baseColor;
        private System.Action<FloatingText> returnToPool;

        public void Show(long value, FloatingTextKind kind, System.Action<FloatingText> onDone)
        {
            returnToPool = onDone;
            elapsed = 0f;
            gameObject.SetActive(true);

            label.text = FormatNumber(value);
            baseColor = KindColor(kind);
            label.color = baseColor;
            baseScale = Vector3.one * KindScale(kind);
            transform.localScale = baseScale * scaleCurve.Evaluate(0f);
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            transform.position += Vector3.up * (riseSpeed * Time.deltaTime);
            transform.localScale = baseScale * scaleCurve.Evaluate(t);

            var c = baseColor;
            c.a = fadeCurve.Evaluate(t);
            label.color = c;

            if (t >= 1f)
            {
                gameObject.SetActive(false);
                returnToPool?.Invoke(this);
            }
        }

        private static Color KindColor(FloatingTextKind kind)
        {
            return kind switch
            {
                FloatingTextKind.Damage => Color.white,
                FloatingTextKind.CritDamage => new Color(1f, 0.85f, 0.2f),
                FloatingTextKind.Heal => new Color(0.22f, 0.85f, 0.54f),
                FloatingTextKind.Shield => new Color(0.4f, 0.7f, 1f),
                _ => Color.white
            };
        }

        private static float KindScale(FloatingTextKind kind)
        {
            return kind switch
            {
                FloatingTextKind.CritDamage => 1.4f,
                _ => 1f
            };
        }

        private static string FormatNumber(long value)
        {
            long abs = System.Math.Abs(value);
            string sign = value < 0 ? "-" : (value > 0 ? "" : "");
            string formatted;

            if (abs >= 1_000_000_000_000L)
                formatted = $"{abs / 1_000_000_000_000.0:0.#}T";
            else if (abs >= 1_000_000_000L)
                formatted = $"{abs / 1_000_000_000.0:0.#}B";
            else if (abs >= 1_000_000L)
                formatted = $"{abs / 1_000_000.0:0.#}M";
            else if (abs >= 10_000L)
                formatted = $"{abs / 1_000.0:0.#}K";
            else
                formatted = abs.ToString("N0");

            return sign + formatted.Replace('.', ',');
        }
    }

    public enum FloatingTextKind
    {
        Damage,
        CritDamage,
        Heal,
        Shield
    }
}
