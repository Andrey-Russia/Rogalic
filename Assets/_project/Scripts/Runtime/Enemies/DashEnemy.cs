using UnityEngine;

namespace Rogalik
{
    // Configure shorter range/speed for slime, longer/faster for possessed pickaxe.
    public sealed class DashEnemy : EnemyBehaviour
    {
        private enum State { Approach, Windup, Dash, Recover }
        [SerializeField, Min(0.1f)] private float _activationRange = 3f;
        [SerializeField, Min(0.1f)] private float _windupDuration = 0.65f;
        [SerializeField, Min(0.05f)] private float _dashDuration = 0.3f;
        [SerializeField, Min(0.1f)] private float _dashSpeed = 7f;
        [SerializeField, Min(0.1f)] private float _recoveryDuration = 0.8f;
        private State _state;
        private float _stateEndsAt;
        private Vector2 _dashDirection;

        private void OnEnable() => _state = State.Approach;

        protected override Vector2 Tick(float deltaTime)
        {
            switch (_state)
            {
                case State.Approach:
                    Actor.Facing = TargetOffset.normalized;
                    if (TargetOffset.magnitude > _activationRange) return Actor.Facing * Speed;
                    _dashDirection = Actor.Facing;
                    _state = State.Windup;
                    _stateEndsAt = Time.time + _windupDuration;
                    View.PlayAction("Windup");
                    return Vector2.zero;
                case State.Windup:
                    if (Time.time < _stateEndsAt) return Vector2.zero;
                    _state = State.Dash;
                    _stateEndsAt = Time.time + _dashDuration;
                    View.PlayAction("Attack");
                    return _dashDirection * _dashSpeed;
                case State.Dash:
                    TryContactAttack();
                    if (Time.time < _stateEndsAt) return _dashDirection * _dashSpeed;
                    _state = State.Recover;
                    _stateEndsAt = Time.time + _recoveryDuration;
                    return Vector2.zero;
                default:
                    if (Time.time >= _stateEndsAt) _state = State.Approach;
                    return Vector2.zero;
            }
        }
    }
}
