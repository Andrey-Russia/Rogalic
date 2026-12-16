using UnityEngine;

namespace Rogalik
{
    [CreateAssetMenu(menuName = "Rogalik/Items/Effects/Light Shield")]
    public sealed class ShieldItemEffect : ItemEffect
    {
        public override void Apply(PlayerContext player) => player.EnableLightShield();
    }
}
