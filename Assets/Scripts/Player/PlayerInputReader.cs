using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// Oyuncunun tuşlarını okuyan tek yer (eski Input Manager).
    /// Diyalog, ölüm gibi anlarda InputEnabled = false yapmak bütün kontrolü keser.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private string horizontalAxis = "Horizontal";
        [SerializeField] private KeyCode[] runKeys = { KeyCode.LeftShift, KeyCode.RightShift };
        [SerializeField] private KeyCode[] jumpKeys = { KeyCode.Space, KeyCode.W, KeyCode.UpArrow };
        [SerializeField] private KeyCode[] attackKeys = { KeyCode.J, KeyCode.X, KeyCode.Mouse0 };
        [SerializeField] private KeyCode[] interactKeys = { KeyCode.E };

        public bool InputEnabled { get; set; } = true;

        public float MoveX => InputEnabled ? Input.GetAxisRaw(horizontalAxis) : 0f;
        public bool RunHeld => InputEnabled && AnyKey(runKeys);
        public bool JumpPressed => InputEnabled && AnyKeyDown(jumpKeys);
        public bool JumpHeld => InputEnabled && AnyKey(jumpKeys);
        public bool AttackPressed => InputEnabled && AnyKeyDown(attackKeys);
        public bool AttackHeld => InputEnabled && AnyKey(attackKeys);
        public bool InteractPressed => InputEnabled && AnyKeyDown(interactKeys);
        /// <summary>Konuşmayı ilerletme; kontrol kapalıyken de okunur.</summary>
        public bool AdvancePressed => AnyKeyDown(interactKeys) || AnyKeyDown(jumpKeys);

        private static bool AnyKeyDown(KeyCode[] keys)
        {
            foreach (KeyCode key in keys)
            {
                if (Input.GetKeyDown(key)) return true;
            }
            return false;
        }

        private static bool AnyKey(KeyCode[] keys)
        {
            foreach (KeyCode key in keys)
            {
                if (Input.GetKey(key)) return true;
            }
            return false;
        }
    }
}
