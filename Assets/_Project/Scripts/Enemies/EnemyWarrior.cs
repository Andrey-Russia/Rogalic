using GunSurprise.Combat;
using UnityEngine;

namespace GunSurprise.Enemies
{
    public sealed class EnemyWarrior : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rigidbody;

        [SerializeField] private Health _target;

        [SerializeField] private float _moveSpeed = 2f;

        [SerializeField] private float _damage = 1f;

        [SerializeField] private float _attackInterval = 1f;
        
        [SerializeField] private KnockbackReceiver _knockback;

        private bool _isTouchingTarget;
        private float _nextAttackTime;

        private void FixedUpdate()
        {
            if (_target.IsDead)
            {
                _rigidbody.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 direction = (Vector2)_target.transform.position - _rigidbody.position;

            _rigidbody.linearVelocity = direction.normalized * _moveSpeed + _knockback.Velocity;

            _knockback.Decay(Time.fixedDeltaTime);

            if (_isTouchingTarget && Time.time >= _nextAttackTime)
            {
                _nextAttackTime = Time.time + _attackInterval;
                _target.TakeDamage(_damage);
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject == _target.gameObject)
            {
                _isTouchingTarget = true;
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject == _target.gameObject)
            {
                _isTouchingTarget = false;
            }
        }

        private void OnDisable()
        {
            _rigidbody.linearVelocity = Vector2.zero;
            _isTouchingTarget = false;
            _nextAttackTime = 0f;
        }
    }
}