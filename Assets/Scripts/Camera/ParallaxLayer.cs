using Unity.Cinemachine;
using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// Arka plan katmanı. Follow 1 ise kameraya yapışık durur, 0 ise dünyada sabit kalır,
    /// aradaki değerler parallax verir (uzak katman 1'e yakın, yakın katman 0'a yakın).
    /// Kamera katmanın sahnedeki yerine geldiğinde katman tam ortalanır.
    /// </summary>
    public class ParallaxLayer : MonoBehaviour
    {
        [Tooltip("Kamerayı takip oranı (0-1), yatay ve dikey.")]
        [SerializeField] private Vector2 follow = Vector2.one;

        private Vector3 home;

        private void Awake()
        {
            home = transform.position;
        }

        private void OnEnable()
        {
            CinemachineCore.CameraUpdatedEvent.AddListener(Follow);
        }

        private void OnDisable()
        {
            CinemachineCore.CameraUpdatedEvent.RemoveListener(Follow);
        }

        // Kamera o kare için son yerini aldıktan sonra çağrılır, böylece katman bir kare geriden gelmez.
        private void Follow(CinemachineBrain brain)
        {
            Vector3 cameraPosition = brain.transform.position;
            transform.position = new Vector3(
                Mathf.LerpUnclamped(home.x, cameraPosition.x, follow.x),
                Mathf.LerpUnclamped(home.y, cameraPosition.y, follow.y),
                home.z);
        }
    }
}
