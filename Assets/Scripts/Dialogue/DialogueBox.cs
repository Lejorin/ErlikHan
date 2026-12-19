using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Kibir
{
    /// <summary>Konuşma kutusu: metni harf harf yazar, tuşla ilerler. Konuşma sırasında oyuncu durur ve hasar almaz.</summary>
    public class DialogueBox : MonoBehaviour
    {
        // Yazılmamış harfler saydam çizilir; yoksa kelimeler yazılırken alt satıra zıplar.
        private const string HiddenStart = "<color=#00000000>";
        private const string HiddenEnd = "</color>";

        [SerializeField] private GameObject panel;
        [SerializeField] private Text speaker;
        [SerializeField] private Text body;
        [Tooltip("Satır bitince görünen devam işareti.")]
        [SerializeField] private GameObject continueMark;
        [SerializeField] private float charactersPerSecond = 45f;

        private Coroutine routine;

        /// <summary>Sahnedeki konuşma kutusu.</summary>
        public static DialogueBox Current { get; private set; }

        public bool IsOpen => routine != null;

        private void Awake()
        {
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            Current = this;
        }

        private void OnDisable()
        {
            if (Current == this) Current = null;
        }

        public void Open(Dialogue dialogue, PlayerInputReader player, Action onFinished)
        {
            if (!IsOpen) routine = StartCoroutine(Run(dialogue, player, onFinished));
        }

        private IEnumerator Run(Dialogue dialogue, PlayerInputReader player, Action onFinished)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            player.InputEnabled = false;
            health.Invincible = true;
            panel.SetActive(true);

            foreach (Dialogue.Line line in dialogue.lines)
            {
                speaker.text = line.speaker;
                continueMark.SetActive(false);

                // Beklemeyle başlar: önceki satırı geçen tuş bu satırı da geçmesin.
                float shown = 0f;
                do
                {
                    ShowText(line.text, (int)shown);
                    yield return null;
                    shown = player.AdvancePressed ? line.text.Length : shown + charactersPerSecond * Time.unscaledDeltaTime;
                }
                while (shown < line.text.Length);

                ShowText(line.text, line.text.Length);
                continueMark.SetActive(true);
                do
                {
                    yield return null;
                }
                while (!player.AdvancePressed);
            }

            panel.SetActive(false);
            // Konuşmayı kapatan tuş aynı karede yeniden konuşma başlatmasın veya zıplatmasın.
            yield return null;
            health.Invincible = false;
            player.InputEnabled = true;
            routine = null;
            onFinished?.Invoke();
        }

        private void ShowText(string text, int count)
        {
            body.text = count >= text.Length ? text : text.Substring(0, count) + HiddenStart + text.Substring(count) + HiddenEnd;
        }
    }
}
