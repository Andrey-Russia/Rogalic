using System.Collections;
using UnityEngine;

namespace Rogalik
{
    public sealed class CombatActor : MonoBehaviour, IDamageable
    {
        [SerializeField] private CombatWorld _world;
        [SerializeField] private Health _health;
        [SerializeField] private Rigidbody2D _body;
        [SerializeField] private Collider2D[] _hurtColliders;
        [SerializeField] private Faction _faction;
        [SerializeField, Range(0f, 1f)] private float _frontalDamageMultiplier = 1f;
        [SerializeField, Range(-1f, 1f)] private float _frontalDotThreshold = 0.35f;
        private float _slowUntil;
        private float _slowMultiplier = 1f;
        private bool _hasPowderMark;

        public Health Health => _health;
        public Rigidbody2D Body => _body;
        public Faction Faction => _faction;
        public Vector2 Position => _body.position;
        public Vector2 Facing { get; set; } = Vector2.down;
        public bool IsAlive => _health.IsAlive;
        public float MovementMultiplier => Time.time < _slowUntil ? _slowMultiplier : 1f;

        private void OnEnable()
        {
            _world.Register(this, _hurtColliders);
            _health.Died += HandleDeath;
        }

        private void OnDisable()
        {
            _health.Died -= HandleDeath;
            _world.Unregister(this, _hurtColliders);
            StopAllCoroutines();
            _hasPowderMark = false;
        }

        public bool TryTakeDamage(DamageInfo damage)
        {
            Vector2 incoming = damage.Origin - Position;
            float multiplier = Vector2.Dot(Facing.normalized, incoming.normalized)
                >= _frontalDotThreshold ? _frontalDamageMultiplier : 1f;
            return _health.TryTakeDamage(new DamageInfo(damage.Amount * multiplier, damage.Origin));
        }

        public void ApplySlow(float multiplier, float duration)
        {
            _slowMultiplier = Mathf.Clamp(multiplier, 0.05f, 1f);
            _slowUntil = Time.time + duration;
        }

        public void ReviveAt(Vector2 position)
        {
            StopAllCoroutines();
            _hasPowderMark = false;
            _slowUntil = 0f;
            _health.RestoreFull();
            _body.simulated = true;
            _body.position = position;
            _body.linearVelocity = Vector2.zero;
            foreach (Collider2D collider in _hurtColliders)
                if (collider != null) collider.enabled = true;
        }

        public void ApplyPowderMark(float damage, float radius, Faction source)
        {
            if (_hasPowderMark || !IsAlive) return;
            _hasPowderMark = true;
            StartCoroutine(ExplodeAfterDelay(damage, radius, source));
        }

        private IEnumerator ExplodeAfterDelay(float damage, float radius, Faction source)
        {
            yield return new WaitForSeconds(1f);
            _hasPowderMark = false;
            _world.DamageArea(Position, radius, damage, source);
        }

        private void HandleDeath()
        {
            _body.linearVelocity = Vector2.zero;
            _body.simulated = false;
            foreach (Collider2D collider in _hurtColliders)
                if (collider != null) collider.enabled = false;
        }
    }
}
