using System;
using UnityEngine;

namespace Kibir
{
    /// <summary>Oyuncunun canı, hasar alma, geri savrulma ve dokunulmazlık süresi.</summary>
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private float invulnerableTime = 1f;

        [Header("Geri savrulma")]
        [Tooltip("X: hasarın geldiği yönün tersine, Y: yukarı.")]
        [SerializeField] private Vector2 knockbackVelocity = new Vector2(6f, 7f);
        [SerializeField] private float knockbackLockTime = 0.2f;

        private PlayerMovement movement;
        private float invulnerableUntil = float.NegativeInfinity;

        /// <summary>Can her değiştiğinde tetiklenir (HUD için).</summary>
        public event Action HealthChanged;
        /// <summary>Hasar alınıp hayatta kalınınca tetiklenir (hurt animasyonu ve ses için).</summary>
        public event Action Hurt;
        public event Action Died;

        public int CurrentHealth { get; private set; }
        /// <summary>Canın doluluk oranı (0-1).</summary>
        public float HealthRatio => (float)CurrentHealth / maxHealth;
        public bool IsDead => CurrentHealth <= 0;
        public bool IsInvulnerable => Time.time < invulnerableUntil;
        /// <summary>Açıkken hiç hasar alınmaz (konuşmalar, ara sahneler).</summary>
        public bool Invincible { get; set; }

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(int amount, Vector2 sourcePosition)
        {
            if (!CanTakeDamage(amount)) return;

            float direction = transform.position.x >= sourcePosition.x ? 1f : -1f;
            movement.Knockback(new Vector2(knockbackVelocity.x * direction, knockbackVelocity.y), knockbackLockTime);
            LoseHealth(amount);
        }

        /// <summary>Savurmadan hasar verir.</summary>
        public void TakeDamageInPlace(int amount)
        {
            if (CanTakeDamage(amount)) LoseHealth(amount);
        }

        private bool CanTakeDamage(int amount)
        {
            return amount > 0 && !IsDead && !IsInvulnerable && !Invincible;
        }

        private void LoseHealth(int amount)
        {
            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
            invulnerableUntil = Time.time + invulnerableTime;

            HealthChanged?.Invoke();
            if (IsDead) Died?.Invoke();
            else Hurt?.Invoke();
        }

        /// <summary>Canı doldurur ve kısa bir dokunulmazlık verir (yeniden doğma).</summary>
        public void Revive()
        {
            CurrentHealth = maxHealth;
            invulnerableUntil = Time.time + invulnerableTime;
            HealthChanged?.Invoke();
        }
    }
}
