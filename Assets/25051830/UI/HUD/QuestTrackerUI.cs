using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Questline.HUD
{
    /// <summary>
    /// HUD quest tracker. Shows the active quest title plus its current
    /// objective text. Quest data arrives through <see cref="IQuestTrackerSource"/>
    /// so any quest system can feed the HUD without the UI knowing its types.
    /// </summary>
    public class QuestTrackerUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject root;
        [SerializeField] private Text titleText;
        [SerializeField] private Text objectiveText;
        [SerializeField] private Text progressText;

        [Header("Settings")]
        [SerializeField] private string noQuestText = "No active quest";
        [SerializeField] private string objectiveFormat = "• {0}";

        private IQuestTrackerSource source;
        private readonly List<string> boundSources = new List<string>();

        private void Awake()
        {
            source = GetComponent<IQuestTrackerSource>();
            if (root == null) root = gameObject;
        }

        private void Update()
        {
            Refresh();
        }

        public void Refresh()
        {
            if (source == null) source = QuestTrackerLocator.Current;

            if (source == null || !source.HasActiveQuest)
            {
                SetVisible(false);
                return;
            }

            SetVisible(true);
            if (titleText != null) titleText.text = source.ActiveQuestTitle;
            if (objectiveText != null)
                objectiveText.text = string.Format(objectiveFormat, source.CurrentObjectiveText);
            if (progressText != null)
                progressText.text = $"{source.CompletedObjectives}/{source.TotalObjectives}";
        }

        private void SetVisible(bool visible)
        {
            if (root != null && root.activeSelf != visible)
                root.SetActive(visible);
        }
    }

    /// <summary>Contract a quest system implements to feed the tracker.</summary>
    public interface IQuestTrackerSource
    {
        bool HasActiveQuest { get; }
        string ActiveQuestTitle { get; }
        string CurrentObjectiveText { get; }
        int CompletedObjectives { get; }
        int TotalObjectives { get; }
    }

    /// <summary>Static locator mirroring <see cref="HealthSourceLocator"/>.</summary>
    public static class QuestTrackerLocator
    {
        public static IQuestTrackerSource Current { get; set; }
    }
}
