using UnityEngine;
using UnityEngine.UI;

namespace Questline.HUD
{
    /// <summary>
    /// Minimap placeholder. Renders the player's position onto a circular
    /// RawImage using a RenderTexture driven by a top-down orthographic
    /// camera — the standard cheap approach. If the project has no minimap
    /// camera yet, this component degrades to a static "radar" frame with a
    /// player blip so the HUD slot is never empty.
    /// </summary>
    public class MinimapUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RawImage display;
        [SerializeField] private RectTransform playerBlip;
        [SerializeField] private Transform player;
        [SerializeField] private Camera minimapCamera;

        [Header("Settings")]
        [SerializeField] private float worldRadius = 50f;
        [SerializeField] private float rotationSpeed = 0f; // 0 = north-up, >0 = rotate with player

        private RenderTexture renderTexture;

        private void OnEnable()
        {
            if (minimapCamera != null && display != null)
            {
                renderTexture = new RenderTexture(256, 256, 16);
                minimapCamera.targetTexture = renderTexture;
                display.texture = renderTexture;
            }
        }

        private void OnDisable()
        {
            if (minimapCamera != null) minimapCamera.targetTexture = null;
            if (renderTexture != null) { renderTexture.Release(); Destroy(renderTexture); }
        }

        private void LateUpdate()
        {
            if (playerBlip == null || player == null) return;

            // Map world XZ position into the blip's local rect, clamped to edges.
            Vector3 local = player.position;
            float x = Mathf.Clamp(local.x / worldRadius, -1f, 1f);
            float y = Mathf.Clamp(local.z / worldRadius, -1f, 1f);
            playerBlip.anchoredPosition = new Vector2(x, y) * (playerBlip.parent as RectTransform).sizeDelta * 0.45f;

            if (rotationSpeed != 0f)
                playerBlip.localRotation = Quaternion.Euler(0f, 0f, -player.eulerAngles.y);
        }
    }
}
