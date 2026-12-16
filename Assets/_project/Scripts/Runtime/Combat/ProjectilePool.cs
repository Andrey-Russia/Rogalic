using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Rogalik
{
    public sealed class ProjectilePool : MonoBehaviour
    {
        [SerializeField] private Projectile _prefab;
        [SerializeField] private Transform _container;
        [SerializeField] private CombatWorld _world;
        [SerializeField] private LayerMask _collisionLayers;
        [SerializeField] private LayerMask _wallLayers;
        [SerializeField] private ProjectilePool _secondaryPool;
        [SerializeField, Min(1)] private int _capacity = 64;
        private ObjectPool<Projectile> _pool;
        private readonly HashSet<Projectile> _active = new();

        private void Awake()
        {
            _pool = new ObjectPool<Projectile>(CreateProjectile, null, null,
                DestroyProjectile, true, _capacity, _capacity * 4);
        }

        public void Spawn(CombatActor owner, Vector2 position, Vector2 direction, ProjectileSettings settings)
        {
            Projectile projectile = _pool.Get();
            _active.Add(projectile);
            projectile.Launch(this, _world, owner, position, direction, settings, _collisionLayers, _wallLayers);
        }

        public void Release(Projectile projectile)
        {
            if (!_active.Remove(projectile)) return;
            projectile.gameObject.SetActive(false);
            _pool.Release(projectile);
        }

        public void SpawnSecondary(CombatActor owner, Vector2 position, Vector2 direction, ProjectileSettings settings)
        {
            ProjectilePool pool = _secondaryPool != null ? _secondaryPool : this;
            pool.Spawn(owner, position, direction, settings);
        }

        public void Clear()
        {
            foreach (Projectile projectile in new List<Projectile>(_active)) Release(projectile);
        }

        private Projectile CreateProjectile()
        {
            Projectile projectile = Instantiate(_prefab, _container);
            projectile.gameObject.SetActive(false);
            return projectile;
        }

        private static void DestroyProjectile(Projectile projectile)
        {
            if (projectile != null) Destroy(projectile.gameObject);
        }

        private void OnDestroy() => _pool?.Dispose();
    }
}
