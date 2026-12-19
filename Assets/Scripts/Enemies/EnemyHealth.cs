using System;
using System.Collections;
using UnityEngine;

namespace Kibir
{
    /// <summary>Düşmanın canı. Ölünce kaybolur; oyuncu ölüp yeniden doğunca düşman da yerine döner.</summary>
    public class EnemyHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private int maxHealth = 2;
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private Color flashColor = Color.red;
        [SerializeField] private float flashTime = 0.1f;

        private int health;
        private Vector3 home;

        /// <summary>Ölünce tetiklenir (ses ve efekt için).</summary>
        public event Action Died;

        private void Awake()
        {
            home = transform.position;
            health = maxHealth;
            PlayerRespawn.Respawned += ReturnHome;
        }

        private void OnDestroy()
        {
            PlayerRespawn.Respawned -= ReturnHome;
        }

        public void TakeDamage(int amount, Vector2 sourcePosition)
        {
            if (health <= 0) return;

            health -= amount;
            if (health > 0)
            {
                StartCoroutine(Flash());
                return;
            }
            Died?.Invoke();
            gameObject.SetActive(false);
        }

        private void ReturnHome()
        {
            transform.position = home;
            health = maxHealth;
            body.color = Color.white;
            gameObject.SetActive(true);
        }

        private IEnumerator Flash()
        {
            body.color = flashColor;
            yield return new WaitForSeconds(flashTime);
            body.color = Color.white;
        }
    }
}
