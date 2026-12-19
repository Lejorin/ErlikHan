using Unity.Cinemachine;
using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// Oyuncu başka odaya geçince confiner'ın sınırını o odanınkiyle değiştirir.
    /// Takip yumuşaklığı ve dead zone, aynı objedeki Cinemachine Position Composer'dan ayarlanır.
    /// </summary>
    [RequireComponent(typeof(CinemachineCamera))]
    [RequireComponent(typeof(CinemachineConfiner2D))]
    public class RoomCamera : MonoBehaviour
    {
        // Cinemachine damping süresi dolunca yolun %1'i kalır; biraz daha beklenirse kalan 1 pikselin altına iner.
        private const float SettleFactor = 1.5f;

        [SerializeField] private PlayerMovement player;
        [Tooltip("Odalar arası kamera geçişinin süresi (sn).")]
        [SerializeField] private float transitionTime = 0.6f;
        [Tooltip("Oyuncunun ayaklarından gövde ortasına uzaklık; hangi odada olduğu buradan bakılır.")]
        [SerializeField] private Vector2 playerCenterOffset = new Vector2(0f, 1f);

        private CinemachineCamera virtualCamera;
        private CinemachineConfiner2D confiner;
        private float transitionEndTime;

        public Room CurrentRoom { get; private set; }

        private Vector2 PlayerCenter => (Vector2)player.transform.position + playerCenterOffset;

        private void Awake()
        {
            virtualCamera = GetComponent<CinemachineCamera>();
            confiner = GetComponent<CinemachineConfiner2D>();
        }

        private void OnEnable()
        {
            player.Teleported += CutToPlayer;
        }

        private void OnDisable()
        {
            player.Teleported -= CutToPlayer;
        }

        private void Start()
        {
            CutToPlayer();
        }

        // CinemachineBrain'in LateUpdate'i bundan sonra çalışır, yani değişiklik aynı karede geçerli olur.
        private void LateUpdate()
        {
            // Damping sadece geçişte açık kalır; yoksa normal takipte oda kenarlarında kaymaya yol açar.
            if (Time.time >= transitionEndTime) confiner.Damping = 0f;

            if (CurrentRoom != null && CurrentRoom.Contains(PlayerCenter)) return;

            Room next = Room.At(PlayerCenter);
            if (next == null) return;

            SetRoom(next);
            confiner.Damping = transitionTime;
            transitionEndTime = Time.time + transitionTime * SettleFactor;
        }

        /// <summary>Kamerayı geçiş yapmadan doğrudan oyuncunun yanına alır (başlangıç, yeniden doğma).</summary>
        private void CutToPlayer()
        {
            Room room = Room.At(PlayerCenter);
            if (room != null) SetRoom(room);

            confiner.Damping = 0f;
            transitionEndTime = 0f;
            virtualCamera.PreviousStateIsValid = false;
        }

        private void SetRoom(Room room)
        {
            CurrentRoom = room;
            confiner.BoundingShape2D = room.Boundary;
        }
    }
}
