using UnityEngine;
using UnityEngine.UI;

namespace Kibir
{
    /// <summary>Ekranın üstündeki 8 px'lik şeritte oyuncunun can barını gösterir.</summary>
    public class HealthBarHUD : MonoBehaviour
    {
        [SerializeField] private PlayerHealth player;
        [Tooltip("Image Type = Filled olmalı.")]
        [SerializeField] private Image fill;

        private void OnEnable()
        {
            player.HealthChanged += Refresh;
        }

        private void OnDisable()
        {
            player.HealthChanged -= Refresh;
        }

        private void Start()
        {
            Refresh();
        }

        private void Refresh()
        {
            fill.fillAmount = player.HealthRatio;
        }
    }
}