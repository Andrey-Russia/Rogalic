using UnityEngine;

namespace GunSurprise.Enemies
{
    public sealed class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private EnemyPool _pool;

        [SerializeField] private Transform _player;

        [SerializeField] private Transform[] _spawnPoints;

        [SerializeField] private float _spawnInterval = 1.5f;

        [SerializeField] private float _minimumPlayerDistance = 5f;

        private float _nextSpawnTime;
        private bool _isSpawning;

        private void Update()
        {
            if (!_isSpawning || Time.time < _nextSpawnTime)
            {
                return;
            }

            _nextSpawnTime = Time.time + _spawnInterval;

            int index = Random.Range(0, _spawnPoints.Length);
            Vector2 position = _spawnPoints[index].position;

            Vector2 offset = position - (Vector2)_player.position;

            if (offset.sqrMagnitude < _minimumPlayerDistance * _minimumPlayerDistance)
            {
                return;
            }

            _pool.TrySpawn(position);
        }

        public void StartSpawning(float interval)
        {
            _spawnInterval = interval;
            _nextSpawnTime = Time.time;
            _isSpawning = true;
        }

        public void StopSpawning()
        {
            _isSpawning = false;
        }
    }
}