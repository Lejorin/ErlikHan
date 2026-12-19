using UnityEngine;

namespace Kibir
{
    /// <summary>Hasar alabilen her şey (oyuncu, düşman, boss) bunu uygular.</summary>
    public interface IDamageable
    {
        /// <param name="amount">Hasar miktarı.</param>
        /// <param name="sourcePosition">Hasarın geldiği nokta; geri savrulma yönü buradan bulunur.</param>
        void TakeDamage(int amount, Vector2 sourcePosition);
    }
}
