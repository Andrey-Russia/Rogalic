using UnityEngine;

namespace Rogalik
{
    public sealed class RangedEnemy : EnemyBehaviour
    {
        [SerializeField] private ProjectilePool _projectiles;
        [SerializeField, Min(0.1f)] private float _preferredRange = 4f;
        [SerializeField, Min(0.1f)] private float _minimumRange = 2f;
        [SerializeField, Min(0.1f)] private float _attackInterval = 1.8f;
        [SerializeField, Min(0.1f)] private float _windup = 0.65f;
        [SerializeField, Min(0.1f)] private float _projectileSpeed = 5f;
        private bool _preparing;
        private float _attackAt;
        private float _nextAttackAt;

        protected override Vector2 Tick(float deltaTime)
        {
            Actor.Facing = TargetOffset.normalized;
            if (_preparing)
            {
                if (Time.time >= _attackAt)
                {
                    _preparing = false;
                    _nextAttackAt = Time.time + _attackInterval;
                    _projectiles.Spawn(Actor, Actor.Position + Actor.Facing * 0.4f, Actor.Facing,
                        new ProjectileSettings { Damage = Damage, Speed = _projectileSpeed, TravelDuration = 3f });
                }
                return Vector2.zero;
            }
            if (TargetOffset.magnitude <= _preferredRange && Time.time >= _nextAttackAt)
            {
                _preparing = true;
                _attackAt = Time.time + _windup;
                View.PlayAction("Attack");
                return Vector2.zero;
            }
            if (TargetOffset.magnitude < _minimumRange) return -Actor.Facing * Speed;
            return TargetOffset.magnitude > _preferredRange ? Actor.Facing * Speed : Vector2.zero;
        }
    }
}
