using UnityEngine;
using UnityEngine.Events;

namespace Rogalik
{
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private PlayerInputSource _input;
        [SerializeField] private PlayerStats _stats;
        [SerializeField] private CombatActor _actor;
        [SerializeField] private SpriteAnimator _view;
        [SerializeField, Min(0.01f)] private float _dashDuration = 0.18f;
        [SerializeField, Min(0.1f)] private float _dashSpeed = 12f;
        [SerializeField] private UnityEvent _dashEvent = new();
        private Vector2 _dashDirection;
        private float _dashUntil;
        private float _nextDashAt;

        public bool IsDashing => Time.time < _dashUntil;
        private void OnEnable() => _input.DashRequested += TryDash;
        private void OnDisable()
        {
            _input.DashRequested -= TryDash;
            _actor.Body.linearVelocity = Vector2.zero;
        }

        private void FixedUpdate()
        {
            if (!_actor.IsAlive || !_input.GameplayEnabled)
            {
                _actor.Body.linearVelocity = Vector2.zero;
                return;
            }

            _actor.Body.linearVelocity = IsDashing ? _dashDirection * _dashSpeed
                : _input.Movement * _stats.MovementSpeed * _actor.MovementMultiplier;
        }

        private void TryDash()
        {
            if (!_actor.IsAlive || IsDashing || Time.time < _nextDashAt) return;
            _dashDirection = _input.Movement.sqrMagnitude > 0.01f
                ? _input.Movement.normalized : _actor.Facing.normalized;
            _dashUntil = Time.time + _dashDuration;
            _nextDashAt = Time.time + _stats.DashCooldown;
            _actor.Health.ProtectFor(_dashDuration);
            _view.PlayAction("Dash");
            _dashEvent.Invoke();
        }
    }
}
