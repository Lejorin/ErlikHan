using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// Trigger alanının içindeki oyuncuya hasar verir.
    /// Hasarın sıklığını oyuncunun dokunulmazlık süresi belirler (1 sn = saniyede bir vuruş).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ContactDamage : MonoBehaviour
    {
        [Tooltip("Oyuncunun canı 100; 20 = beş vuruşta ölüm.")]
        [SerializeField] private int damage = 20;
        [Tooltip("Kapalıysa hasar oyuncuyu savurmaz (büyü alanları).")]
        [SerializeField] private bool knockback = true;

        private void OnTriggerStay2D(Collider2D other)
        {
            PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
            if (player == null) return;

            if (knockback) player.TakeDamage(damage, transform.position);
            else player.TakeDamageInPlace(damage);
        }
    }
}
