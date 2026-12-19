using UnityEngine;
using UnityEngine.UI;

namespace Questline.HUD
{
    /// <summary>
    /// HUD health bar. Reads health through <see cref="IHealthSource"/> so the UI
    /// stays decoupled from whatever gameplay component owns the health value.
    /// Assign the source in the Inspector, or leave it empty to use the
    /// <see cref="HealthSource"/> static fallback.
    /// </summary>
    public class HealthBarUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image fillImage;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProHealthLabel healthLabel;

        [Header("Settings")]
        [SerializeField] private Color healthyColor = new Color(0.35f, 0.85f, 0.45f);
        [SerializeField] private Color warningColor = new Color(0.95f, 0.75f, 0.2f);
        [SerializeField] private Color criticalColor = new Color(0.9f, 0.25f, 0.25f);
        [SerializeField, Range(0f, 1f)] private float warningThreshold = 0.5f;
        [SerializeField, Range(0f, 1f)] private float criticalThreshold = 0.25f;

        private IHealthSource source;

        private void Awake()
        {
            if (fillImage == null)
                fillImage = GetComponentInChildren<Image>();
        }

        private void Update()
        {
            Refresh();
        }

        /// <summary>Re-reads the health source and repaints the bar. Public so it
        /// can also be called from events instead of every frame.</summary>
        public void Refresh()
        {
            if (source == null)
                source = GetComponent<IHealthSource>() ?? HealthSourceLocator.Current;

            float current = source != null ? source.CurrentHealth : 0f;
            float max = source != null && source.MaxHealth > 0f ? source.MaxHealth : 100f;
            float t = Mathf.Clamp01(current / max);

            if (fillImage != null)
            {
                fillImage.fillAmount = t;
                fillImage.color = t <= criticalThreshold ? criticalColor
                    : t <= warningThreshold ? warningColor
                    : healthyColor;
            }

            if (healthLabel != null)
                healthLabel.SetText($"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}");
        }
    }

    /// <summary>Minimal contract any health system can implement.</summary>
    public interface IHealthSource
    {
        float CurrentHealth { get; }
        float MaxHealth { get; }
    }

    /// <summary>
    /// Static locator so UI can find a health source without a serialized
    /// reference. A gameplay health component registers itself on enable.
    /// </summary>
    public static class HealthSourceLocator
    {
        public static IHealthSource Current { get; set; }
    }

    /// <summary>Tiny TextMeshPro-free label helper; swap for TMP_Text if your
    /// project uses TextMeshPro — assign any component exposing SetText.</summary>
    public class TextMeshProHealthLabel : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Text label;

        public void SetText(string value)
        {
            if (label != null) label.text = value;
        }
    }
}
