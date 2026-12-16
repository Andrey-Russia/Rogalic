using System;
using UnityEngine;
using UnityEngine.Events;

namespace Rogalik
{
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float _maximum = 6f;
        [SerializeField, Min(0f)] private float _damageInvulnerability = 0.7f;
        [SerializeField] private UnityEvent _damagedEvent = new();
        [SerializeField] private UnityEvent _diedEvent = new();
        private bool _initialized;
        private float _current;
        private float _protectedUntil;

        public event Action Changed;
        public event Action Damaged;
        public event Action Died;
        public event Action Revived;
        public float Current { get { EnsureInitialized(); return _current; } }
        public float Maximum => _maximum;
        public bool IsAlive => Current > 0f;
        public bool HasShield { get; private set; }

        private void Awake() => EnsureInitialized();

        private void EnsureInitialized()
        {
            if (_initialized) return;
            _initialized = true;
            _current = _maximum;
        }

        public void RestoreFull()
        {
            EnsureInitialized();
            _current = _maximum;
            _protectedUntil = 0f;
            HasShield = false;
            Changed?.Invoke();
            Revived?.Invoke();
        }

        public bool TryTakeDamage(DamageInfo damage)
        {
            if (!IsAlive || damage.Amount <= 0f || Time.time < _protectedUntil)
                return false;

            _protectedUntil = Time.time + _damageInvulnerability;
            if (HasShield)
            {
                HasShield = false;
                Changed?.Invoke();
                return false;
            }

            _current = Mathf.Max(0f, _current - damage.Amount);
            Changed?.Invoke();
            Damaged?.Invoke();
            _damagedEvent.Invoke();
            if (!IsAlive)
            {
                Died?.Invoke();
                _diedEvent.Invoke();
            }
            return true;
        }

        public void Heal(float amount)
        {
            if (!IsAlive || amount <= 0f) return;
            _current = Mathf.Min(_maximum, _current + amount);
            Changed?.Invoke();
        }

        public void AddMaximum(float amount)
        {
            if (!IsAlive || amount <= 0f) return;
            _maximum += amount;
            _current += amount;
            Changed?.Invoke();
        }

        public void ScaleMaximum(float multiplier)
        {
            if (!IsAlive) return;
            multiplier = Mathf.Clamp(multiplier, 0.01f, 1f);
            _maximum *= multiplier;
            _current *= multiplier;
            Changed?.Invoke();
        }

        public void ProtectFor(float duration) =>
            _protectedUntil = Mathf.Max(_protectedUntil, Time.time + duration);

        public void GrantShield()
        {
            HasShield = true;
            Changed?.Invoke();
        }
    }
}
