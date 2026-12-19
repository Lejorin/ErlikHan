using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// Sadece test odası için: 1 beyaz form, 2 mavi form, 3 special animasyonu.
    /// Oyunda form değişimini oyuncu değil, hikâye yapar.
    /// </summary>
    public class AnimationTester : MonoBehaviour
    {
        [SerializeField] private PlayerAnimator player;
        [SerializeField] private float specialTime = 1f;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) player.SetForm(PlayerForm.White);
            if (Input.GetKeyDown(KeyCode.Alpha2)) player.SetForm(PlayerForm.Blue);
            if (Input.GetKeyDown(KeyCode.Alpha3)) player.PlaySpecial(specialTime);
        }
    }
}
