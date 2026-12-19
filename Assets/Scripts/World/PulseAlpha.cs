using UnityEngine;

namespace Kibir
{
    /// <summary>Sprite'ın saydamlığını yavaşça artırıp azaltır (kazıklardan sızan büyü için).</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class PulseAlpha : MonoBehaviour
    {
        [Range(0f, 1f)]
        [SerializeField] private float minAlpha = 0.35f;
        [Range(0f, 1f)]
        [SerializeField] private float maxAlpha = 0.8f;
        [Tooltip("Bir artıp azalmanın süresi (sn).")]
        [SerializeField] private float period = 1.6f;

        private SpriteRenderer body;

        private void Awake()
        {
            body = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            float wave = (Mathf.Sin(Time.time * 2f * Mathf.PI / period) + 1f) * 0.5f;
            Color color = body.color;
            color.a = Mathf.Lerp(minAlpha, maxAlpha, wave);
            body.color = color;
        }
    }
}
