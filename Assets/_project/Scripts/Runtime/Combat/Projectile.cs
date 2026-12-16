using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rogalik
{
    public sealed class Projectile : MonoBehaviour
    {
        private sealed class HitComparer : IComparer<RaycastHit2D>
        {
            public int Compare(RaycastHit2D left, RaycastHit2D right) => left.distance.CompareTo(right.distance);
        }

        private static readonly HitComparer s_hitComparer = new();
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Transform _visual;
        [SerializeField] private Sprite _ordinarySprite;
        [SerializeField] private Sprite _greatSprite;
        [SerializeField, Min(0.01f)] private float _radius = 0.1f;
        [SerializeField] private float _spinSpeed = 720f;
        [SerializeField, Min(0.05f)] private float _visualScale = 0.55f;
        [SerializeField] private GameObject _impactPrefab;
        private readonly RaycastHit2D[] _hits = new RaycastHit2D[64];
        private readonly HashSet<CombatActor> _damaged = new();
        private ProjectilePool _pool;
        private CombatWorld _world;
        private CombatActor _owner;
        private Faction _sourceFaction;
        private ProjectileSettings _settings;
        private ContactFilter2D _filter;
        private LayerMask _wallLayers;
        private Vector2 _position;
        private Vector2 _direction;
        private float _returnAt;
        private float _expiresAt;
        private int _targetCount;
        private bool _returning;
        private bool _spawnedShards;

        public void Launch(ProjectilePool pool, CombatWorld world, CombatActor owner,
            Vector2 position, Vector2 direction, ProjectileSettings settings,
            LayerMask collisionLayers, LayerMask wallLayers)
        {
            _pool = pool;
            _world = world;
            _owner = owner;
            _sourceFaction = owner.Faction;
            _settings = settings;
            _position = position;
            _direction = direction.normalized;
            _returning = false;
            _spawnedShards = false;
            _targetCount = 0;
            _damaged.Clear();
            _returnAt = Time.time + settings.TravelDuration;
            _expiresAt = Time.time + settings.TravelDuration * (settings.Returns ? 4f : 1f);
            _wallLayers = wallLayers;
            _filter = new ContactFilter2D { useTriggers = false };
            _filter.SetLayerMask(collisionLayers);
            _renderer.sprite = settings.IsGreat ? _greatSprite : _ordinarySprite;
            _visual.localRotation = Quaternion.identity;
            _visual.localScale = Vector3.one * _visualScale * (settings.IsGreat ? 1.5f : 1f);
            transform.position = position;
            gameObject.SetActive(true);
        }

        private void FixedUpdate()
        {
            if (Time.time >= _expiresAt || _owner == null || !_owner.IsAlive)
            {
                _pool.Release(this);
                return;
            }

            if (_settings.Returns && !_returning && Time.time >= _returnAt) BeginReturn();
            if (_returning)
            {
                Vector2 offset = _owner.Position - _position;
                if (offset.magnitude <= _settings.Speed * Time.fixedDeltaTime + 0.1f)
                {
                    _pool.Release(this);
                    return;
                }
                _direction = offset.normalized;
            }

            float distance = _settings.Speed * Time.fixedDeltaTime;
            int count = Physics2D.CircleCast(_position, _radius, _direction, _filter, _hits, distance);
            Array.Sort(_hits, 0, count, s_hitComparer);
            for (int index = 0; index < count; index++)
            {
                RaycastHit2D hit = _hits[index];
                if (_world.TryResolve(hit.collider, out CombatActor target))
                {
                    if (!target.IsAlive || target.Faction == _sourceFaction || !_damaged.Add(target)) continue;
                    if (_impactPrefab != null) Instantiate(_impactPrefab, hit.point, Quaternion.identity);
                    if (_settings.Powder) target.ApplyPowderMark(6f, 1.2f, _sourceFaction);
                    target.TryTakeDamage(new DamageInfo(_settings.Damage, _position));
                    if (_settings.Slows) target.ApplySlow(0.75f, 2f);
                    if (_settings.Shards && !_spawnedShards) SpawnShards(hit.point);
                    _targetCount++;
                    if (!_settings.PiercesAll && _targetCount >= 1 + _settings.ExtraTargets)
                    {
                        transform.position = _position = hit.centroid;
                        if (_settings.Returns && !_returning) BeginReturn();
                        else _pool.Release(this);
                        return;
                    }
                }
                else if ((_wallLayers.value & (1 << hit.collider.gameObject.layer)) != 0)
                {
                    _position = hit.centroid - _direction * 0.01f;
                    transform.position = _position;
                    if (_settings.Returns && !_returning) BeginReturn();
                    else _pool.Release(this);
                    return;
                }
            }

            _position += _direction * distance;
            transform.position = _position;
            _visual.Rotate(0f, 0f, _spinSpeed * Time.fixedDeltaTime);
        }

        private void BeginReturn()
        {
            _returning = true;
            _damaged.Clear();
            _targetCount = 0;
        }

        private void SpawnShards(Vector2 position)
        {
            _spawnedShards = true;
            var settings = new ProjectileSettings { Damage = 3f, Speed = _settings.Speed,
                TravelDuration = 0.25f };
            for (int index = 0; index < 3; index++)
            {
                Vector2 direction = Quaternion.Euler(0f, 0f, index * 120f) * Vector2.right;
                _pool.SpawnSecondary(_owner, position, direction, settings);
            }
        }
    }
}
