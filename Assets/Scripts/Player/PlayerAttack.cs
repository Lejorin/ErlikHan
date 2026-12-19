using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// Tek vuruşluk kılıç saldırısı. Süreler 3 karelik attack animasyonuna denk gelir
    /// (12 fps'te kare başına 0.083 sn): hazırlık = 1. kare, vuruş = 2. kare, toparlanma = 3. kare.
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerAttack : MonoBehaviour
    {
        [Tooltip("Kılıç alınana kadar kapalı olacak (4. adım). Test odasında açık.")]
        [SerializeField] private bool attackUnlocked = true;
        [SerializeField] private int damage = 1;

        [Header("Süreler (sn)")]
        [SerializeField] private float windupTime = 0.083f;
        [SerializeField] private float activeTime = 0.083f;
        [SerializeField] private float recoveryTime = 0.083f;
        [SerializeField] private float cooldown = 0.15f;

        [Header("Vuruş alanı (sağa bakarken, ayaklara göre)")]
        [SerializeField] private Vector2 hitboxOffset = new Vector2(0.95f, 1f);
        [SerializeField] private Vector2 hitboxSize = new Vector2(1.1f, 1.5f);
        [SerializeField] private LayerMask targetMask;

        private readonly HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();
        private PlayerInputReader input;
        private PlayerMovement movement;
        private Coroutine routine;
        private float nextAttackTime;

        /// <summary>Saldırı başladığında tetiklenir (animasyon ve ses için).</summary>
        public event Action AttackStarted;

        public bool IsAttacking => routine != null;

        public bool AttackUnlocked
        {
            get => attackUnlocked;
            set => attackUnlocked = value;
        }

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            movement = GetComponent<PlayerMovement>();
        }

        private void Update()
        {
            if (!attackUnlocked || IsAttacking || Time.time < nextAttackTime) return;
            if (input.AttackPressed) routine = StartCoroutine(AttackRoutine());
        }

        private void OnDisable()
        {
            Cancel();
        }

        /// <summary>Sürmekte olan saldırıyı yarıda keser (ölüm gibi durumlarda).</summary>
        public void Cancel()
        {
            if (routine != null) StopCoroutine(routine);
            routine = null;
        }

        private IEnumerator AttackRoutine()
        {
            AttackStarted?.Invoke();
            yield return new WaitForSeconds(windupTime);

            alreadyHit.Clear();
            // Kare hızı düşse bile en az bir kez vuruş kontrolü yapılır.
            for (float remaining = activeTime; remaining > 0f; remaining -= Time.deltaTime)
            {
                HitTargets();
                yield return null;
            }

            yield return new WaitForSeconds(recoveryTime);
            nextAttackTime = Time.time + cooldown;
            routine = null;
        }

        private void HitTargets()
        {
            Collider2D[] hits = Physics2D.OverlapBoxAll(HitboxCenter(movement.Facing), hitboxSize, 0f, targetMask);
            foreach (Collider2D hit in hits)
            {
                IDamageable target = hit.GetComponentInParent<IDamageable>();
                // Aynı savuruş bir hedefe yalnızca bir kez vurur.
                if (target != null && alreadyHit.Add(target))
                {
                    target.TakeDamage(damage, transform.position);
                }
            }
        }

        private Vector2 HitboxCenter(int facing)
        {
            return (Vector2)transform.position + new Vector2(hitboxOffset.x * facing, hitboxOffset.y);
        }

        private void OnDrawGizmosSelected()
        {
            int facing = movement != null ? movement.Facing : 1;
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(HitboxCenter(facing), hitboxSize);
        }
    }
}
