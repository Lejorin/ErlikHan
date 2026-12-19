using UnityEngine;

namespace Kibir
{
    /// <summary>Platformda ileri geri yürür; duvara veya boşluğa gelince döner.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class WalkingEnemy : MonoBehaviour
    {
        [SerializeField] private float speed = 2f;
        [SerializeField] private bool startsRight;
        [SerializeField] private LayerMask groundMask;
        [Tooltip("Duvar ve boşluğa bakılan mesafe (birim).")]
        [SerializeField] private float probeDistance = 0.1f;
        [SerializeField] private SpriteRenderer body;

        private Rigidbody2D rigidBody;
        private BoxCollider2D box;
        private int direction;

        private void Awake()
        {
            rigidBody = GetComponent<Rigidbody2D>();
            box = GetComponent<BoxCollider2D>();
            direction = startsRight ? 1 : -1;
        }

        private void FixedUpdate()
        {
            if (IsBlocked(direction)) direction = -direction;

            // İki yanı da kapalıysa yerinde bekler.
            float velocity = IsBlocked(direction) ? 0f : direction * speed;
            rigidBody.SetVelocity(new Vector2(velocity, 0f));
            body.flipX = direction < 0;
        }

        private bool IsBlocked(int side)
        {
            Bounds bounds = box.bounds;
            float edge = bounds.center.x + side * (bounds.size.x * 0.5f + probeDistance);
            bool wall = Physics2D.OverlapPoint(new Vector2(edge, bounds.center.y), groundMask) != null;
            bool floor = Physics2D.OverlapPoint(new Vector2(edge, bounds.min.y - probeDistance), groundMask) != null;
            return wall || !floor;
        }
    }
}
