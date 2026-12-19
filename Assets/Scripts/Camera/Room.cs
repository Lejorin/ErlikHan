using System.Collections.Generic;
using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// Bir odanın sınırı. Kamera, oyuncu bu şeklin içindeyken dışına çıkmaz.
    /// Elle çizerken şekli ekrandan (20 x 11.25 birim) en az 0.01 birim büyük yap, yoksa kamera donar.
    /// Collider trigger değildir; RoomBounds layer'ı hiçbir şeyle çarpışmadığı için oyuncuyu itmez.
    /// </summary>
    [RequireComponent(typeof(PolygonCollider2D))]
    public class Room : MonoBehaviour
    {
        private static readonly List<Room> ActiveRooms = new List<Room>();

        public PolygonCollider2D Boundary { get; private set; }

        private void Awake()
        {
            Boundary = GetComponent<PolygonCollider2D>();
        }

        private void OnEnable()
        {
            ActiveRooms.Add(this);
        }

        private void OnDisable()
        {
            ActiveRooms.Remove(this);
        }

        public bool Contains(Vector2 point)
        {
            return Boundary.OverlapPoint(point);
        }

        /// <returns>Noktanın içinde olduğu oda; yoksa null.</returns>
        public static Room At(Vector2 point)
        {
            foreach (Room room in ActiveRooms)
            {
                if (room.Contains(point)) return room;
            }
            return null;
        }
    }
}
