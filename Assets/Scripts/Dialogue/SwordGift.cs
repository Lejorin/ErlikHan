using UnityEngine;

namespace Kibir
{
    /// <summary>Bu karakterle ilk konuşma bitince oyuncunun saldırısını açar (tüccarın verdiği kılıç).</summary>
    [RequireComponent(typeof(Npc))]
    public class SwordGift : MonoBehaviour
    {
        private Npc npc;

        private void Awake()
        {
            npc = GetComponent<Npc>();
        }

        private void OnEnable()
        {
            npc.FirstTalkFinished += GiveSword;
        }

        private void OnDisable()
        {
            npc.FirstTalkFinished -= GiveSword;
        }

        private static void GiveSword(PlayerInputReader player)
        {
            player.GetComponent<PlayerAttack>().AttackUnlocked = true;
        }
    }
}
