using Unity.Cinemachine;
using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// Oyuncu hasar alınca ekranı hafifçe sarsar. Sarsıntının biçimi ve süresi aynı objedeki
    /// Cinemachine Impulse Source'tadır; boss ve kılıç uyanışı da kendi Impulse Source'unu kullanacak.
    /// </summary>
    [RequireComponent(typeof(PlayerHealth))]
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public class PlayerHurtShake : MonoBehaviour
    {
        [Tooltip("Sarsıntı gücü (birim; 0.12 yaklaşık 5 px).")]
        [SerializeField] private float force = 0.12f;

        private PlayerHealth health;
        private CinemachineImpulseSource impulse;

        private void Awake()
        {
            health = GetComponent<PlayerHealth>();
            impulse = GetComponent<CinemachineImpulseSource>();
        }

        private void OnEnable()
        {
            health.Hurt += Shake;
            health.Died += Shake;
        }

        private void OnDisable()
        {
            health.Hurt -= Shake;
            health.Died -= Shake;
        }

        private void Shake()
        {
            impulse.GenerateImpulseWithForce(force);
        }
    }
}
