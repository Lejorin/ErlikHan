using System.Collections;
using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// Sadece test odası için: vurulunca kızarır, yeterince vurulunca kaybolup bir süre sonra geri gelir.
    /// Gerçek düşmanlar 3. adımda eklenecek.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class TrainingDummy : MonoBehaviour, IDamageable
    {
        [SerializeField] private int maxHealth = 2;
        [SerializeField] private float respawnTime = 1.5f;
        [SerializeField] private float flashTime = 0.1f;
        [SerializeField] private Color flashColor = Color.red;
        [SerializeField] private SpriteRenderer body;

        private Collider2D hitCollider;
        private int health;

        private void Awake()
        {
            hitCollider = GetComponent<Collider2D>();
            health = maxHealth;
        }

        public void TakeDamage(int amount, Vector2 sourcePosition)
        {
            if (health <= 0) return;

            health -= amount;
            StartCoroutine(health > 0 ? Flash() : BreakAndReturn());
        }

        private IEnumerator Flash()
        {
            body.color = flashColor;
            yield return new WaitForSeconds(flashTime);
            body.color = Color.white;
        }

        private IEnumerator BreakAndReturn()
        {
            body.enabled = false;
            hitCollider.enabled = false;
            yield return new WaitForSeconds(respawnTime);
            health = maxHealth;
            body.color = Color.white;
            body.enabled = true;
            hitCollider.enabled = true;
        }
    }
}
