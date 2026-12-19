using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// Unity 6'da "velocity" alanının adı "linearVelocity" oldu.
    /// Bütün scriptler hızı buradan okuyup yazar, böylece iki sürümde de çalışır.
    /// </summary>
    public static class Rigidbody2DExtensions
    {
        public static Vector2 GetVelocity(this Rigidbody2D body)
        {
#if UNITY_6000_0_OR_NEWER
            return body.linearVelocity;
#else
            return body.velocity;
#endif
        }

        public static void SetVelocity(this Rigidbody2D body, Vector2 velocity)
        {
#if UNITY_6000_0_OR_NEWER
            body.linearVelocity = velocity;
#else
            body.velocity = velocity;
#endif
        }
    }
}
