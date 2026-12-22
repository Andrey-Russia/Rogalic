using System.Collections.Generic;
using GunSurprise.Combat;
using UnityEngine;
using UnityEngine.Pool;

namespace GunSurprise.Enemies
{
    public sealed class EnemyPool : MonoBehaviour
    {
        [SerializeField] private EnemyWarrior _prefab;

        [SerializeField] private Health _target;

        [SerializeField] private int _limit = 20;

        private ObjectPool<EnemyWarrior> _pool;
        private List<EnemyWarrior> _active;

        public int ActiveCount => _active.Count;

        private void Awake()
        {
            _active = new List<EnemyWarrior>(_limit);

            _pool = new ObjectPool<EnemyWarrior>(createFunc: CreateEnemy, actionOnGet: null, actionOnRelease: OnReturned, actionOnDestroy: OnDestroyed, collectionCheck: true, defaultCapacity: _limit, maxSize: _limit);

            var warmup = new EnemyWarrior[_limit];

            for (int i = 0; i < warmup.Length; i++)
            {
                warmup[i] = _pool.Get();
            }

            for (int i = 0; i < warmup.Length; i++)
            {
                _pool.Release(warmup[i]);
            }
        }

        private EnemyWarrior CreateEnemy()
        {
            EnemyWarrior enemy = Instantiate(_prefab, transform);
            enemy.Initialize(this);

            return enemy;
        }

        public bool TrySpawn(Vector2 position)
        {
            if (_active.Count >= _limit || _target.IsDead)
            {
                return false;
            }

            EnemyWarrior enemy = _pool.Get();

            enemy.PrepareForSpawn(position, _target);
            _active.Add(enemy);

            enemy.gameObject.SetActive(true);
            return true;
        }

        public void Despawn(EnemyWarrior enemy)
        {
            _active.Remove(enemy);
            _pool.Release(enemy);
        }

        public void DespawnAll()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                Despawn(_active[i]);
            }
        }

        private void OnReturned(EnemyWarrior enemy)
        {
            enemy.gameObject.SetActive(false);
        }

        private void OnDestroyed(EnemyWarrior enemy)
        {
            Destroy(enemy.gameObject);
        }

        private void OnDestroy()
        {
            _pool.Dispose();
        }
    }
}