using System;
using GunSurprise.Combat;
using GunSurprise.Enemies;
using UnityEngine;
using UnityEngine.Events;

namespace GunSurprise.Gameplay
{
    public sealed class WaveController : MonoBehaviour
    {
        [SerializeField] private EnemySpawner _spawner;

        [SerializeField] private EnemyPool _pool;

        [SerializeField] private Health _playerHealth;

        [SerializeField] private float _waveDuration = 40f;

        [SerializeField] private float[] _spawnIntervals = { 1.5f, 1f, 0.7f };

        [SerializeField] private UnityEvent _onFinished = new UnityEvent();

        [SerializeField] private UnityEvent _onVictory = new UnityEvent();

        [SerializeField] private UnityEvent _onDefeat = new UnityEvent();

        private float _waveEndTime;
        private bool _isRunning;
        private bool _waitingForDefeat;

        public event Action HudChanged;

        public int CurrentWave { get; private set; }
        public int TotalWaves => _spawnIntervals.Length;
        public int RemainingSeconds { get; private set; }

        private void Start()
        {
            _isRunning = true;
            StartNextWave();
        }

        private void Update()
        {
            if (!_isRunning)
            {
                return;
            }

            if (_playerHealth.IsDead)
            {
                FinishRun(false);
                return;
            }

            if (Time.time >= _waveEndTime)
            {
                if (CurrentWave == TotalWaves)
                {
                    FinishRun(true);
                }
                else
                {
                    ClearArena();
                    StartNextWave();
                }

                return;
            }

            int seconds = Mathf.CeilToInt(
                _waveEndTime - Time.time);

            if (seconds != RemainingSeconds)
            {
                RemainingSeconds = seconds;
                HudChanged?.Invoke();
            }
        }

        private void StartNextWave()
        {
            CurrentWave++;
            RemainingSeconds = Mathf.CeilToInt(_waveDuration);
            _waveEndTime = Time.time + _waveDuration;

            _spawner.StartSpawning(_spawnIntervals[CurrentWave - 1]);

            HudChanged?.Invoke();
        }

        private void ClearArena()
        {
            _spawner.StopSpawning();
            _pool.DespawnAll();
        }

        private void FinishRun(bool victory)
        {
            _isRunning = false;
            _waitingForDefeat = !victory;

            ClearArena();

            if (victory)
            {
                RemainingSeconds = 0;
            }

            HudChanged?.Invoke();
            _onFinished.Invoke();

            if (victory)
            {
                _onVictory.Invoke();
            }
        }

        public void ShowDefeat()
        {
            if (!_waitingForDefeat)
            {
                return;
            }

            _waitingForDefeat = false;
            _onDefeat.Invoke();
        }
    }
}