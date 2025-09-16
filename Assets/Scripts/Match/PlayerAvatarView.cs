using System;
using UnityEngine;
using XFootyTactics.Core;
using XFootyTactics.Teams;

namespace XFootyTactics.Match
{
    /// <summary>
    /// Minimal runtime avatar used to visualise a player on the pitch. Handles selection feedback.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class PlayerAvatarView : MonoBehaviour
    {
        public event Action<PlayerRuntimeState> Clicked;

        public PlayerRuntimeState Player { get; private set; }

        private Renderer cachedRenderer;
        private Color baseColor;
        private Color highlightColor;

        public void Initialise(PlayerRuntimeState player, Color primary, Color secondary)
        {
            Player = player;
            cachedRenderer = GetComponent<Renderer>();
            if (cachedRenderer == null && TryGetComponent(out MeshRenderer meshRenderer))
            {
                cachedRenderer = meshRenderer;
            }

            if (cachedRenderer != null)
            {
                baseColor = primary;
                highlightColor = Color.Lerp(primary, secondary, 0.5f);
                cachedRenderer.material.color = baseColor;
            }

            transform.position = Player.Position.ToWorld(1.1f, 0.05f);
            transform.localScale = new Vector3(0.6f, 1.2f, 0.6f);
        }

        private void OnMouseDown()
        {
            if (Player != null)
            {
                Clicked?.Invoke(Player);
            }
        }

        public void SetSelected(bool selected)
        {
            if (cachedRenderer != null)
            {
                cachedRenderer.material.color = selected ? highlightColor : baseColor;
            }
        }
    }
}
