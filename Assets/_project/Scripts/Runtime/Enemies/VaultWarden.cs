using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Rogalik
{
    public sealed class VaultWarden : EnemyBehaviour
    {
        [SerializeField] private CombatWorld _world;
        [SerializeField] private ProjectilePool _projectiles;
        [SerializeField] private AttackWarning _warningPrefab;
        [SerializeField] private Transform _warningParent;
        [SerializeField] private BoxCollider2D _arenaBounds;
        [SerializeField] private CombatActor[] _summons;
        [SerializeField] private Transform[] _summonPoints;
        [SerializeField, Min(0.6f)] private float _warningDuration = 0.7f;
        [SerializeField, Min(0.1f)] private float _attackInterval = 1.6f;
        private readonly List<AttackWarning> _warnings = new();
        private bool _busy;
        private bool _secondPhase;
        private float _nextAttackAt;
        private int _attackIndex;

        private void Awake()
        {
            foreach (CombatActor summon in _summons) summon.gameObject.SetActive(false);
        }

        private void OnEnable() => Actor.Health.Died += CancelAttacks;
        private void OnDisable()
        {
            Actor.Health.Died -= CancelAttacks;
            CancelAttacks();
        }

        protected override Vector2 Tick(float deltaTime)
        {
            Actor.Facing = TargetOffset.normalized;
            if (_busy) return Vector2.zero;
            if (!_secondPhase && Actor.Health.Current <= Actor.Health.Maximum * 0.5f)
            {
                _secondPhase = true;
                StartCoroutine(ChangePhase());
                return Vector2.zero;
            }
            if (Time.time >= _nextAttackAt)
            {
                StartCoroutine(Attack());
                return Vector2.zero;
            }
            return TargetOffset.sqrMagnitude > 4f ? Actor.Facing * Speed : Vector2.zero;
        }

        private IEnumerator ChangePhase()
        {
            _busy = true;
            View.PlayAction("Phase");
            yield return new WaitForSeconds(1f);
            View.SetIdleName("IdlePhase2");
            _busy = false;
        }

        private IEnumerator Attack()
        {
            _busy = true;
            int attack = _attackIndex++ % 3;
            if (attack == 0)
            {
                View.PlayAction("Hammer");
                Vector2 point = Target.Position;
                CreateWarning(point, 1.1f);
                yield return new WaitForSeconds(_warningDuration);
                if (!Actor.IsAlive) yield break;
                _world.DamageArea(point, 1.1f, Damage, Actor.Faction);
            }
            else if (attack == 1)
            {
                View.PlayAction("Volley");
                yield return new WaitForSeconds(_warningDuration);
                if (!Actor.IsAlive) yield break;
                for (int index = -2; index <= 2; index++)
                {
                    Vector2 direction = Quaternion.Euler(0f, 0f, index * 15f) * TargetOffset.normalized;
                    _projectiles.Spawn(Actor, Actor.Position + direction * 0.6f, direction,
                        new ProjectileSettings { Damage = Damage, Speed = 6f, TravelDuration = 3f });
                }
            }
            else
            {
                View.PlayAction("CaveIn");
                var points = new Vector2[3];
                Bounds bounds = _arenaBounds.bounds;
                for (int index = 0; index < points.Length; index++)
                {
                    Vector2 point = Target.Position + Random.insideUnitCircle * 2.5f;
                    point.x = Mathf.Clamp(point.x, bounds.min.x + 0.6f, bounds.max.x - 0.6f);
                    point.y = Mathf.Clamp(point.y, bounds.min.y + 0.6f, bounds.max.y - 0.6f);
                    points[index] = point;
                    CreateWarning(point, 0.7f);
                }
                yield return new WaitForSeconds(_warningDuration);
                if (!Actor.IsAlive) yield break;
                foreach (Vector2 point in points) _world.DamageArea(point, 0.7f, Damage, Actor.Faction);
                if (_secondPhase) SummonSlimes();
            }
            ClearWarnings();
            _nextAttackAt = Time.time + _attackInterval * (_secondPhase ? 0.8f : 1f);
            _busy = false;
        }

        private void SummonSlimes()
        {
            int created = 0;
            for (int index = 0; index < _summons.Length && created < 2; index++)
            {
                CombatActor summon = _summons[index];
                if (summon.isActiveAndEnabled && summon.IsAlive) continue;
                summon.gameObject.SetActive(true);
                summon.ReviveAt(_summonPoints[index % _summonPoints.Length].position);
                created++;
            }
        }

        private void CreateWarning(Vector2 point, float radius)
        {
            AttackWarning warning = Instantiate(_warningPrefab, point, Quaternion.identity, _warningParent);
            warning.Show(radius);
            _warnings.Add(warning);
        }

        private void ClearWarnings()
        {
            foreach (AttackWarning warning in _warnings)
                if (warning != null) Destroy(warning.gameObject);
            _warnings.Clear();
        }

        private void CancelAttacks()
        {
            StopAllCoroutines();
            ClearWarnings();
            _busy = false;
        }
    }
}
