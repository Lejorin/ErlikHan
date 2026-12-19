using UnityEngine;

namespace Kibir
{
    /// <summary>Yürüme, koşma, zıplama (coyote time, jump buffer, basılı tutma) ve geri savrulma.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Yürüme ve koşma (1 birim = 1 tile = 32 px)")]
        [SerializeField] private float walkSpeed = 6f;
        [Tooltip("Koşma tuşu (Shift) basılıyken.")]
        [SerializeField] private float runSpeed = 9f;
        [SerializeField] private float groundAcceleration = 80f;
        [SerializeField] private float airAcceleration = 50f;

        [Header("Zıplama")]
        [Tooltip("Tuş basılı tutulunca çıkılan yükseklik (tile).")]
        [SerializeField] private float jumpHeight = 3.25f;
        [Tooltip("Tepe noktasına çıkma süresi (sn). Küçüldükçe zıplama daha sert olur.")]
        [SerializeField] private float timeToApex = 0.38f;
        [Tooltip("Tuş erken bırakılınca yukarı hız bununla çarpılır.")]
        [Range(0f, 1f)]
        [SerializeField] private float jumpCutMultiplier = 0.45f;
        [SerializeField] private float fallGravityMultiplier = 1.5f;
        [SerializeField] private float maxFallSpeed = 16f;
        [Tooltip("Platformdan düştükten sonra hâlâ zıplanabilen süre (sn).")]
        [SerializeField] private float coyoteTime = 0.1f;
        [Tooltip("Yere değmeden önce basılan zıplamanın hatırlandığı süre (sn).")]
        [SerializeField] private float jumpBufferTime = 0.12f;

        [Header("Zemin kontrolü")]
        [SerializeField] private LayerMask groundMask;
        [SerializeField] private float groundCheckDistance = 0.06f;

        private Rigidbody2D body;
        private BoxCollider2D box;
        private PlayerInputReader input;

        private float lastGroundedTime = float.NegativeInfinity;
        private float lastJumpPressedTime = float.NegativeInfinity;
        private float controlLockedUntil = float.NegativeInfinity;
        private bool isJumping;

        /// <summary>Işınlanınca tetiklenir; kamera geçiş yapmadan oyuncunun yanına atlar.</summary>
        public event System.Action Teleported;

        /// <summary>1 = sağa, -1 = sola bakıyor.</summary>
        public int Facing { get; private set; } = 1;
        public bool IsGrounded { get; private set; }
        /// <summary>Koşma hızında mı; sadece yerdeyken değişir.</summary>
        public bool IsRunning { get; private set; }
        public Vector2 Velocity => body.GetVelocity();

        private bool ControlLocked => Time.time < controlLockedUntil;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            box = GetComponent<BoxCollider2D>();
            input = GetComponent<PlayerInputReader>();
        }

        private void Update()
        {
            // Tuşa basma anı sadece Update'te güvenle yakalanır; FixedUpdate bu zamanı kullanır.
            if (input.JumpPressed) lastJumpPressedTime = Time.time;

            float moveX = input.MoveX;
            if (!ControlLocked && moveX != 0f) Facing = moveX > 0f ? 1 : -1;
        }

        private void FixedUpdate()
        {
            Vector2 velocity = body.GetVelocity();

            IsGrounded = velocity.y <= 0.01f && TouchesGround();
            if (IsGrounded)
            {
                lastGroundedTime = Time.time;
                // Havada Shift'e basmak veya bırakmak hızı değiştirmez; zıplama mesafesi yerden ayrılırken bellidir.
                IsRunning = input.RunHeld;
            }

            float gravity = 2f * jumpHeight / (timeToApex * timeToApex);

            if (!ControlLocked)
            {
                velocity.x = Walk(velocity.x);
                velocity.y = Jump(velocity.y, gravity);
            }

            velocity.y = Mathf.Max(velocity.y, -maxFallSpeed);
            body.SetVelocity(velocity);

            float gravityMultiplier = velocity.y < 0f ? fallGravityMultiplier : 1f;
            body.gravityScale = gravity * gravityMultiplier / Mathf.Abs(Physics2D.gravity.y);
        }

        /// <summary>Oyuncuyu verilen hızla savurur ve kontrolü kısa süre kilitler.</summary>
        public void Knockback(Vector2 velocity, float lockTime)
        {
            isJumping = false;
            controlLockedUntil = Time.time + lockTime;
            body.SetVelocity(velocity);
        }

        /// <summary>Işınlama: yeniden doğma ve oda geçişi için.</summary>
        public void Teleport(Vector2 position)
        {
            isJumping = false;
            controlLockedUntil = float.NegativeInfinity;
            lastJumpPressedTime = float.NegativeInfinity;
            body.SetVelocity(Vector2.zero);
            transform.position = position;
            Teleported?.Invoke();
        }

        private float Walk(float currentSpeed)
        {
            float acceleration = IsGrounded ? groundAcceleration : airAcceleration;
            float speed = IsRunning ? runSpeed : walkSpeed;
            return Mathf.MoveTowards(currentSpeed, input.MoveX * speed, acceleration * Time.deltaTime);
        }

        private float Jump(float verticalSpeed, float gravity)
        {
            if (verticalSpeed <= 0f) isJumping = false;

            if (isJumping && !input.JumpHeld)
            {
                isJumping = false;
                verticalSpeed *= jumpCutMultiplier;
            }

            bool jumpRequested = Time.time - lastJumpPressedTime <= jumpBufferTime;
            bool canJump = Time.time - lastGroundedTime <= coyoteTime;
            if (!jumpRequested || !canJump) return verticalSpeed;

            isJumping = true;
            IsGrounded = false;
            lastJumpPressedTime = float.NegativeInfinity;
            lastGroundedTime = float.NegativeInfinity;

            // Son terim, fizik adımının yuttuğu yarım adımı geri verir; böylece jumpHeight gerçek yüksekliktir.
            return gravity * timeToApex + gravity * Time.deltaTime * 0.5f;
        }

        private bool TouchesGround()
        {
            Bounds bounds = box.bounds;
            Vector2 center = new Vector2(bounds.center.x, bounds.min.y - groundCheckDistance * 0.5f);
            Vector2 size = new Vector2(bounds.size.x - 0.1f, groundCheckDistance);
            return Physics2D.OverlapBox(center, size, 0f, groundMask) != null;
        }
    }
}
