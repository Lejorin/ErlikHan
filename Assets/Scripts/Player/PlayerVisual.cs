using UnityEngine;

namespace Kibir
{
    /// <summary>Sprite'ı bakılan yöne çevirir ve dokunulmazken yanıp söndürür.</summary>
    public class PlayerVisual : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerHealth health;

        [Tooltip("Saniyedeki yanıp sönme sayısı.")]
        [SerializeField] private float blinksPerSecond = 8f;

        private void LateUpdate()
        {
            // Sprite'lar sağa bakacak şekilde çizilir.
            body.flipX = movement.Facing < 0;

            bool blinkedOff = health.IsInvulnerable && !health.IsDead
                && Mathf.Repeat(Time.time * blinksPerSecond, 1f) > 0.5f;
            body.enabled = !blinkedOff;
        }
    }
}
