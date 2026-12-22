using GunSurprise.Combat;
using UnityEngine;
using UnityEngine.Events;

namespace GunSurprise.Rendering
{
    public sealed class CharacterAnimation : MonoBehaviour
    {
        private static readonly int MovingId = Animator.StringToHash("Moving");

        private static readonly int IdleId = Animator.StringToHash("Base Layer.Idle");

        private static readonly int AttackId = Animator.StringToHash("Base Layer.Attack");

        private static readonly int HurtId = Animator.StringToHash("Base Layer.Hurt");

        private static readonly int DeathId = Animator.StringToHash("Base Layer.Death");

        [SerializeField] private Health _health;

        [SerializeField] private Rigidbody2D _body;

        [SerializeField] private SpriteRenderer _sprite;

        [SerializeField] private Animator _animator;

        [SerializeField] private Animator _attackAnimator;

        [SerializeField] private UnityEvent _onDeathAnimationFinished = new UnityEvent();

        private float _lastHealth;

        private void OnEnable()
        {
            _lastHealth = _health.CurrentHealth;
            _health.Changed += OnHealthChanged;

            _sprite.flipX = false;

            _animator.SetBool(MovingId, false);
            _animator.Play(IdleId, 0, 0f);
            _animator.Update(0f);

            if (_attackAnimator != _animator)
            {
                _attackAnimator.Play(IdleId, 0, 0f);
                _attackAnimator.Update(0f);
            }
        }

        private void OnDisable()
        {
            _health.Changed -= OnHealthChanged;
        }

        private void LateUpdate()
        {
            if (_health.IsDead)
            {
                return;
            }

            Vector2 velocity = _body.linearVelocity;

            _animator.SetBool(MovingId, velocity.sqrMagnitude > 0.01f);

            if (Mathf.Abs(velocity.x) > 0.01f)
            {
                _sprite.flipX = velocity.x < 0f;
            }
        }

        public void PlayAttack()
        {
            if (!_health.IsDead)
            {
                _attackAnimator.Play(AttackId, 0, 0f);
            }
        }

        private void OnHealthChanged()
        {
            float currentHealth = _health.CurrentHealth;

            if (currentHealth < _lastHealth)
            {
                if (_health.IsDead)
                {
                    _animator.Play(DeathId, 0, 0f);

                    if (_attackAnimator != _animator)
                    {
                        _attackAnimator.Play(IdleId, 0, 0f);
                    }
                }
                else
                {
                    _animator.Play(HurtId, 0, 0f);
                }
            }

            _lastHealth = currentHealth;
        }

        public void OnDeathAnimationFinished()
        {
            if (_health.IsDead)
            {
                _onDeathAnimationFinished.Invoke();
            }
        }
    }
}