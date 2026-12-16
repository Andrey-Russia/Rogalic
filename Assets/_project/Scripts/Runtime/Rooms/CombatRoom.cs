using System;
using UnityEngine;
using UnityEngine.Events;

namespace Rogalik
{
    // Keep this controller active. Only ContentRoot is switched on/off.
    public sealed class CombatRoom : MonoBehaviour
    {
        [SerializeField] private GameObject _contentRoot;
        [SerializeField] private Transform _playerSpawn;
        [SerializeField] private Health[] _enemies;
        [SerializeField] private RewardChest _chest;
        [SerializeField] private RoomExit _exit;
        [SerializeField] private bool _countsAsCombat = true;
        [SerializeField] private bool _isBoss;
        [SerializeField] private UnityEvent _clearedEvent = new();
        private bool _subscribed;
        public event Action<CombatRoom> Cleared;
        public Vector2 SpawnPosition => _playerSpawn.position;
        public bool IsCleared { get; private set; }
        public bool CountsAsCombat => _countsAsCombat;
        public bool IsBoss => _isBoss;

        public void Prepare()
        {
            _contentRoot.SetActive(false);
            _exit.SetUnlocked(false);
        }

        public void Enter()
        {
            _contentRoot.SetActive(true);
            foreach (Health enemy in _enemies) enemy.Died += CheckCleared;
            _subscribed = true;
            CheckCleared();
        }

        public void Leave()
        {
            Unsubscribe();
            _contentRoot.SetActive(false);
        }

        private void CheckCleared()
        {
            if (IsCleared) return;
            foreach (Health enemy in _enemies) if (enemy.IsAlive) return;
            IsCleared = true;
            if (_chest != null) _chest.Unlock();
            _exit.SetUnlocked(true);
            _clearedEvent.Invoke();
            Cleared?.Invoke(this);
        }

        private void OnDisable() => Unsubscribe();
        private void Unsubscribe()
        {
            if (!_subscribed) return;
            foreach (Health enemy in _enemies) enemy.Died -= CheckCleared;
            _subscribed = false;
        }
    }
}
