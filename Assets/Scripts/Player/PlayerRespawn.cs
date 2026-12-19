using System;
using System.Collections;
using UnityEngine;

namespace Kibir
{
    /// <summary>Oyuncu ölünce kısa bir beklemeden sonra onu son doğma noktasına döndürür.</summary>
    [RequireComponent(typeof(PlayerHealth))]
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerAttack))]
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerRespawn : MonoBehaviour
    {
        [SerializeField] private float respawnDelay = 1f;

        private PlayerHealth health;
        private PlayerMovement movement;
        private PlayerAttack attack;
        private PlayerInputReader input;
        private Vector2 spawnPoint;

        /// <summary>Oyuncu yeniden doğunca tetiklenir; düşmanlar bununla yerlerine döner.</summary>
        public static event Action Respawned;

        private void Awake()
        {
            health = GetComponent<PlayerHealth>();
            movement = GetComponent<PlayerMovement>();
            attack = GetComponent<PlayerAttack>();
            input = GetComponent<PlayerInputReader>();
            spawnPoint = transform.position;
        }

        private void OnEnable()
        {
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            health.Died -= OnDied;
        }

        /// <summary>Checkpoint'ler doğma noktasını buradan değiştirir.</summary>
        public void SetSpawnPoint(Vector2 position)
        {
            spawnPoint = position;
        }

        private void OnDied()
        {
            StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            input.InputEnabled = false;
            attack.Cancel();
            yield return new WaitForSeconds(respawnDelay);
            movement.Teleport(spawnPoint);
            health.Revive();
            input.InputEnabled = true;
            Respawned?.Invoke();
        }
    }
}
