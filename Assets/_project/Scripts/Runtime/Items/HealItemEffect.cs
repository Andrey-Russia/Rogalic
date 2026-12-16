using UnityEngine;

namespace Rogalik
{
    [CreateAssetMenu(menuName = "Rogalik/Items/Effects/Heal")]
    public sealed class HealItemEffect : ItemEffect
    {
        [SerializeField, Min(1f)] private float _amount = 2f;
        public override void Apply(PlayerContext player) => player.Health.Heal(_amount);
    }
}
