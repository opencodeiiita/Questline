using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Questline.HUD
{
    /// <summary>
    /// Toggleable inventory placeholder panel. Slots are populated from an
    /// <see cref="IInventorySource"/>; with no source bound it shows empty
    /// placeholder slots so the layout can be reviewed in the Editor.
    /// Press the key configured in <see cref="toggleKey"/> (default Tab) to
    /// open/close.
    /// </summary>
    public class InventoryUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject panel;
        [SerializeField] private Transform slotsContainer;
        [SerializeField] private GameObject slotPrefab;
        [SerializeField] private Text titleText;

        [Header("Settings")]
        [SerializeField] private KeyCode toggleKey = KeyCode.Tab;
        [SerializeField] private int placeholderSlotCount = 20;
        [SerializeField] private string panelTitle = "Inventory";

        private IInventorySource source;
        private readonly List<GameObject> spawnedSlots = new List<GameObject>();

        private void Awake()
        {
            source = GetComponent<IInventorySource>();
            if (panel == null) panel = gameObject;
            if (titleText != null) titleText.text = panelTitle;
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey))
                SetOpen(!panel.activeSelf);
        }

        public void SetOpen(bool open)
        {
            panel.SetActive(open);
            if (open) Refresh();
        }

        /// <summary>Rebuilds slot visuals from the bound inventory source,
        /// or placeholder slots when none is bound.</summary>
        public void Refresh()
        {
            ClearSlots();

            int count = source != null ? source.SlotCount : placeholderSlotCount;
            for (int i = 0; i < count; i++)
            {
                var slot = slotPrefab != null
                    ? Instantiate(slotPrefab, slotsContainer)
                    : CreatePlaceholderSlot(i);
                spawnedSlots.Add(slot);

                var label = slot.GetComponentInChildren<Text>();
                if (label != null)
                    label.text = source != null && i < source.SlotCount
                        ? source.GetSlotLabel(i)
                        : $"{i + 1}";
            }
        }

        private GameObject CreatePlaceholderSlot(int index)
        {
            var go = new GameObject($"Slot_{index + 1}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(slotsContainer, false);
            var img = go.GetComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0.08f);

            var textGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(go.transform, false);
            var label = textGo.GetComponent<Text>();
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(1f, 1f, 1f, 0.5f);
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var rt = (RectTransform)textGo.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return go;
        }

        private void ClearSlots()
        {
            foreach (var s in spawnedSlots) if (s != null) Destroy(s);
            spawnedSlots.Clear();
        }
    }

    /// <summary>Contract an inventory system implements to feed the panel.</summary>
    public interface IInventorySource
    {
        int SlotCount { get; }
        string GetSlotLabel(int index);
    }
}
