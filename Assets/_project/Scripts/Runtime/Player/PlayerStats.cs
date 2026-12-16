using UnityEngine;

namespace Rogalik
{
    public sealed class PlayerStats : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float _damage = 10f;
        [SerializeField, Min(0.05f)] private float _fireInterval = 0.6f;
        [SerializeField, Min(0.1f)] private float _movementSpeed = 4.5f;
        [SerializeField, Min(0.1f)] private float _dashCooldown = 1.2f;
        public float Damage => _damage;
        public float FireInterval => _fireInterval;
        public float MovementSpeed => _movementSpeed;
        public float DashCooldown => _dashCooldown;

        public void Multiply(StatKind stat, float multiplier)
        {
            multiplier = Mathf.Max(0.05f, multiplier);
            switch (stat)
            {
                case StatKind.Damage: _damage *= multiplier; break;
                case StatKind.FireInterval: _fireInterval = Mathf.Max(0.05f, _fireInterval * multiplier); break;
                case StatKind.MovementSpeed: _movementSpeed *= multiplier; break;
                case StatKind.DashCooldown: _dashCooldown = Mathf.Max(0.1f, _dashCooldown * multiplier); break;
                default: throw new System.ArgumentOutOfRangeException(nameof(stat));
            }
        }
    }
}
