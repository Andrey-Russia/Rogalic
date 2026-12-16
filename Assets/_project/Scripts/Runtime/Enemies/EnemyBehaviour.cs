using UnityEngine;

namespace Rogalik
{
    public abstract class EnemyBehaviour : MonoBehaviour
    {
        [SerializeField] private CombatActor _actor;
        [SerializeField] private CombatActor _target;
        [SerializeField] private RunState _runState;
        [SerializeField] private SpriteAnimator _view;
        [SerializeField, Min(0f)] private float _movementSpeed = 2f;
        [SerializeField, Min(0.1f)] private float _contactRange = 0.55f;
        [SerializeField, Min(0.1f)] private float _contactInterval = 0.8f;
        [SerializeField, Min(1f)] private float _damage = 1f;
        private float _nextContactAt;

        protected CombatActor Actor => _actor;
        protected CombatActor Target => _target;
        protected SpriteAnimator View => _view;
        protected float Speed => _movementSpeed * _actor.MovementMultiplier;
        protected float Damage => _damage + _runState.Curses;
        protected Vector2 TargetOffset => _target.Position - _actor.Position;

        protected virtual void FixedUpdate()
        {
            if (!_actor.IsAlive || !_target.IsAlive)
            {
                _actor.Body.linearVelocity = Vector2.zero;
                return;
            }
            _actor.Body.linearVelocity = Tick(Time.fixedDeltaTime);
        }

        protected abstract Vector2 Tick(float deltaTime);

        protected void TryContactAttack()
        {
            if (Time.time < _nextContactAt || TargetOffset.sqrMagnitude > _contactRange * _contactRange) return;
            _nextContactAt = Time.time + _contactInterval;
            _target.TryTakeDamage(new DamageInfo(Damage, _actor.Position));
        }
    }
}
