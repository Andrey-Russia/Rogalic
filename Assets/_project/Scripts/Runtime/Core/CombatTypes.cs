using UnityEngine;

namespace Rogalik
{
    public enum Faction { Player, Enemy }
    public enum ItemRarity { Common, Rare, Epic, Legendary }
    public enum StatKind { Damage, FireInterval, MovementSpeed, DashCooldown, MaximumHealth }

    public readonly struct DamageInfo
    {
        public DamageInfo(float amount, Vector2 origin)
        {
            Amount = amount;
            Origin = origin;
        }

        public float Amount { get; }
        public Vector2 Origin { get; }
    }

    public interface IDamageable
    {
        bool IsAlive { get; }
        bool TryTakeDamage(DamageInfo damage);
    }
}
