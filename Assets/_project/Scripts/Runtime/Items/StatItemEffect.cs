using UnityEngine;

namespace Rogalik
{
    [CreateAssetMenu(menuName = "Rogalik/Items/Effects/Stat")]
    public sealed class StatItemEffect : ItemEffect
    {
        [SerializeField] private StatKind _stat;
        [SerializeField, Min(0.01f)] private float _multiplier = 1.2f;
        [SerializeField, Min(1f)] private float _extraHealth = 1f;
        public override void Apply(PlayerContext player)
        {
            if (_stat == StatKind.MaximumHealth) player.Health.AddMaximum(_extraHealth);
            else player.Stats.Multiply(_stat, _multiplier);
        }
    }
}
