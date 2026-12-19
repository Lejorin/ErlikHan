using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// Oyuncunun durumuna göre hangi animasyonun oynayacağını seçer.
    /// Controller'da geçiş oku yoktur: hangi state'in oynayacağına sadece ChooseState karar verir.
    /// Form değiştirmek: SetForm(PlayerForm.Blue).
    /// </summary>
    // Hareket ve saldırı aynı karede güncellendikten sonra çalışır, animasyon bir kare geriden gelmez.
    [DefaultExecutionOrder(50)]
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerAttack))]
    [RequireComponent(typeof(PlayerHealth))]
    public class PlayerAnimator : MonoBehaviour
    {
        private static readonly int Idle = Animator.StringToHash("idle");
        private static readonly int Walk = Animator.StringToHash("walk");
        private static readonly int Run = Animator.StringToHash("run");
        private static readonly int Jump = Animator.StringToHash("jump");
        private static readonly int Fall = Animator.StringToHash("fall");
        private static readonly int Land = Animator.StringToHash("land");
        private static readonly int Attack = Animator.StringToHash("attack");
        private static readonly int Hurt = Animator.StringToHash("hurt");
        private static readonly int Die = Animator.StringToHash("die");
        private static readonly int Special = Animator.StringToHash("special");

        [SerializeField] private Animator animator;
        [SerializeField] private RuntimeAnimatorController whiteForm;
        [SerializeField] private RuntimeAnimatorController blueForm;
        [SerializeField] private PlayerForm startingForm = PlayerForm.White;

        [Header("Süreler (sn)")]
        [SerializeField] private float hurtTime = 0.25f;
        [Tooltip("İniş kıvılcımı. Sadece mavi formun iniş karesi var.")]
        [SerializeField] private float blueLandTime = 0.12f;
        [SerializeField] private float minMoveSpeed = 0.1f;

        private PlayerMovement movement;
        private PlayerAttack attack;
        private PlayerHealth health;
        private int currentState;
        private bool wasGrounded = true;
        private float hurtUntil;
        private float landUntil;
        private float specialUntil;

        public PlayerForm Form { get; private set; }

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            attack = GetComponent<PlayerAttack>();
            health = GetComponent<PlayerHealth>();
            SetForm(startingForm);
        }

        private void OnEnable()
        {
            health.Hurt += OnHurt;
        }

        private void OnDisable()
        {
            health.Hurt -= OnHurt;
        }

        private void Update()
        {
            TrackLanding();
            Play(ChooseState());
        }

        /// <summary>Animasyon setini değiştirir; oynayan animasyon yeni formda baştan başlar.</summary>
        public void SetForm(PlayerForm form)
        {
            Form = form;
            animator.runtimeAnimatorController = form == PlayerForm.Blue ? blueForm : whiteForm;
            currentState = 0;
        }

        /// <summary>Special animasyonunu verilen süre boyunca oynatır (kılıç uyanışı, göğe yükseliş).</summary>
        public void PlaySpecial(float duration)
        {
            specialUntil = Time.time + duration;
            currentState = 0;
        }

        private int ChooseState()
        {
            if (health.IsDead) return Die;
            if (Time.time < specialUntil) return Special;
            if (attack.IsAttacking) return Attack;
            if (Time.time < hurtUntil) return Hurt;
            if (!movement.IsGrounded) return movement.Velocity.y > 0f ? Jump : Fall;
            if (Time.time < landUntil) return Land;
            if (Mathf.Abs(movement.Velocity.x) <= minMoveSpeed) return Idle;
            return movement.IsRunning ? Run : Walk;
        }

        private void Play(int state)
        {
            if (state == currentState) return;

            currentState = state;
            animator.Play(state, 0, 0f);
        }

        private void TrackLanding()
        {
            if (movement.IsGrounded && !wasGrounded && Form == PlayerForm.Blue) landUntil = Time.time + blueLandTime;
            wasGrounded = movement.IsGrounded;
        }

        private void OnHurt()
        {
            hurtUntil = Time.time + hurtTime;
        }
    }
}
