using System.Collections.Generic;
using GunSurprise.Combat;
using UnityEngine;
using UnityEngine.Events;

namespace GunSurprise.Player
{
    public sealed class PlayerAutoAttack : MonoBehaviour
    {
        [SerializeField] private LayerMask _enemyLayers;

        [SerializeField] private float _attackRadius = 1.5f;

        [SerializeField] private float _attackInterval = 0.6f;

        [SerializeField] private float _damage = 3f;

        [SerializeField] private UnityEvent _onHit = new UnityEvent();

        private readonly List<Collider2D> _hits = new List<Collider2D>(16);

        private ContactFilter2D _contactFilter;
        private float _nextAttackTime;

        private void Awake()
        {
            _contactFilter.SetLayerMask(_enemyLayers);
            _contactFilter.useTriggers = false;
        }

        private void Update()
        {
            if (Time.time < _nextAttackTime)
            {
                return;
            }

            _nextAttackTime = Time.time + _attackInterval;
            Attack();
        }

        private void Attack()
        {
            Vector2 origin = transform.position;

            int count = Physics2D.OverlapCircle(origin, _attackRadius, _contactFilter, _hits);

            Collider2D nearest = null;
            float nearestDistance = float.PositiveInfinity;

            for (int i = 0; i < count; i++)
            {
                Collider2D candidate = _hits[i];

                float distance = ((Vector2)candidate.transform.position - origin).sqrMagnitude;

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = candidate;
                }
            }

            if (nearest == null)
            {
                return;
            }

            Health targetHealth = nearest.GetComponent<Health>();
            float healthBeforeHit = targetHealth.CurrentHealth;

            targetHealth.TakeDamage(_damage);

            if (targetHealth.CurrentHealth < healthBeforeHit)
            {
                _onHit.Invoke();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _attackRadius);
        }
    }
}