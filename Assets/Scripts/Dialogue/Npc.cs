using System;
using UnityEngine;

namespace Kibir
{
    /// <summary>Yanına gelince konuşulabilen karakter. Alanı bu objedeki trigger collider belirler.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Npc : MonoBehaviour
    {
        [SerializeField] private Dialogue dialogue;
        [Tooltip("İkinci konuşmadan sonra söylenecekler. Boşsa hep ilk konuşma tekrarlanır.")]
        [SerializeField] private Dialogue repeatDialogue;
        [Tooltip("Açıksa oyuncu ilk kez yaklaştığında tuş beklemeden konuşmaya başlar.")]
        [SerializeField] private bool talksFirst;
        [SerializeField] private GameObject prompt;
        [SerializeField] private SpriteRenderer body;

        private PlayerInputReader player;
        private PlayerMovement playerMovement;
        private bool hasTalked;

        /// <summary>İlk konuşma bitince bir kez tetiklenir.</summary>
        public event Action<PlayerInputReader> FirstTalkFinished;

        private void Awake()
        {
            prompt.SetActive(false);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerInputReader entered = other.GetComponentInParent<PlayerInputReader>();
            if (entered == null) return;

            player = entered;
            playerMovement = entered.GetComponent<PlayerMovement>();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerInputReader>() == player) player = null;
        }

        private void Update()
        {
            bool playerReady = player != null && player.InputEnabled && !DialogueBox.Current.IsOpen;
            bool startsItself = talksFirst && !hasTalked;
            bool canAsk = playerReady && !startsItself && playerMovement.IsGrounded;
            prompt.SetActive(canAsk);

            if (player != null) body.flipX = player.transform.position.x < transform.position.x;
            if ((playerReady && startsItself) || (canAsk && player.InteractPressed)) Talk();
        }

        private void Talk()
        {
            prompt.SetActive(false);
            PlayerInputReader listener = player;
            bool isFirst = !hasTalked;
            hasTalked = true;

            Dialogue next = isFirst || repeatDialogue == null ? dialogue : repeatDialogue;
            DialogueBox.Current.Open(next, listener, () =>
            {
                if (isFirst) FirstTalkFinished?.Invoke(listener);
            });
        }
    }
}
