using UnityEngine;

namespace Kibir
{
    /// <summary>Oyuncu yaklaşınca ona doğru yavaşça süzülür. Duvarların içinden geçer.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class FlyingEnemy : MonoBehaviour
    {
        [SerializeField] private float speed = 2.5f;
        [SerializeField] private float acceleration = 4f;
        [Tooltip("Oyuncuyu fark ettiği uzaklık (birim).")]
        [SerializeField] private float sightRange = 8f;
        [Tooltip("Oyuncunun ayaklarından hedef alınan noktaya uzaklık.")]
        [SerializeField] private Vector2 targetOffset = new Vector2(0f, 1f);
        [SerializeField] private SpriteRenderer body;

        private Rigidbody2D rigidBody;
        private PlayerHealth player;

        private void Awake()
        {
            rigidBody = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
        }

        private void FixedUpdate()
        {
            Vector2 toPlayer = (Vector2)player.transform.position + targetOffset - (Vector2)transform.position;
            bool chasing = !player.IsDead && toPlayer.magnitude <= sightRange;
            Vector2 wanted = chasing ? toPlayer.normalized * speed : Vector2.zero;

            Vector2 velocity = Vector2.MoveTowards(rigidBody.GetVelocity(), wanted, acceleration * Time.deltaTime);
            rigidBody.SetVelocity(velocity);
            if (Mathf.Abs(velocity.x) > 0.1f) body.flipX = velocity.x < 0f;
        }
    }
}
