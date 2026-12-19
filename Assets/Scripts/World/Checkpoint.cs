using UnityEngine;

namespace Kibir
{
    /// <summary>Oyuncu içinden geçince doğma noktası burası olur. Odaların girişine konur.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerRespawn player = other.GetComponentInParent<PlayerRespawn>();
            if (player != null) player.SetSpawnPoint(transform.position);
        }
    }
}
