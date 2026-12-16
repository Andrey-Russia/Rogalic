using System;
using UnityEngine;
using UnityEngine.Events;

namespace Rogalik
{
    public sealed class PlayerWeapon : MonoBehaviour
    {
        [SerializeField] private PlayerInputSource _input;
        [SerializeField] private PlayerStats _stats;
        [SerializeField] private CombatActor _actor;
        [SerializeField] private PlayerMovement _movement;
        [SerializeField] private PlayerAim _aim;
        [SerializeField] private LuckMeter _luck;
        [SerializeField] private ProjectilePool _pool;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private SpriteAnimator _view;
        [SerializeField, Min(0.1f)] private float _projectileSpeed = 12f;
        [SerializeField, Min(0.05f)] private float _travelDuration = 0.7f;
        [SerializeField] private UnityEvent _firedEvent = new();
        private readonly WeaponUpgrade _upgrade = new();
        private float _nextAttackAt;
        private int _attackCount;
        public event Action Fired;

        public void AddUpgrade(WeaponUpgrade upgrade)
        {
            _upgrade.Returns |= upgrade.Returns;
            _upgrade.ExtraTargets += upgrade.ExtraTargets;
            _upgrade.Slows |= upgrade.Slows;
            _upgrade.Powder |= upgrade.Powder;
            _upgrade.Shards |= upgrade.Shards;
            _upgrade.Echo |= upgrade.Echo;
            _upgrade.GreatPickaxe |= upgrade.GreatPickaxe;
            _upgrade.Crown |= upgrade.Crown;
        }

        private void Update()
        {
            if (!_actor.IsAlive || !_input.IsAttacking || _movement.IsDashing
                || Time.timeScale == 0f || Time.time < _nextAttackAt) return;
            _nextAttackAt = Time.time + _stats.FireInterval;
            _attackCount++;
            bool great = _upgrade.GreatPickaxe && _attackCount % 4 == 0;
            var settings = new ProjectileSettings
            {
                Damage = _stats.Damage * (great ? 3f : 1f)
                    * (_upgrade.Crown ? 1f + _luck.Marks * 0.08f : 1f),
                Speed = _projectileSpeed, TravelDuration = _travelDuration,
                Returns = _upgrade.Returns, ExtraTargets = _upgrade.ExtraTargets,
                Slows = _upgrade.Slows, Powder = _upgrade.Powder,
                Shards = _upgrade.Shards, IsGreat = great, PiercesAll = great
            };
            _pool.Spawn(_actor, _muzzle.position, _aim.Direction, settings);
            if (_upgrade.Echo && _attackCount % 3 == 0)
                _pool.Spawn(_actor, _muzzle.position,
                    Quaternion.Euler(0f, 0f, 12f) * _aim.Direction, settings);
            _view.PlayAction("Attack");
            Fired?.Invoke();
            _firedEvent.Invoke();
        }
    }
}
