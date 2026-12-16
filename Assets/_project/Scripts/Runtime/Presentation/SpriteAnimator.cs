using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rogalik
{
    [DefaultExecutionOrder(100)]
    public sealed class SpriteAnimator : MonoBehaviour
    {
        [Serializable]
        private sealed class Sequence
        {
            public string Name;
            public Sprite[] Frames;
            [Min(1f)] public float FramesPerSecond = 10f;
            public bool Loop;
        }

        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private CombatActor _actor;
        [SerializeField] private bool _driveLocomotion = true;
        [SerializeField] private bool _directional = true;
        [SerializeField] private Sequence[] _sequences;
        [SerializeField] private string _autoPlayName = "Idle";
        private bool _initialized;
        private readonly Dictionary<string, Sequence> _lookup = new();
        private Sequence _current;
        private string _idleName = "Idle";
        private float _startedAt;
        private float _lockedUntil;

        private void Awake() => Initialize();

        private void Initialize()
        {
            if (_initialized) return;
            _initialized = true;
            foreach (Sequence sequence in _sequences)
                _lookup.Add(sequence.Name, sequence);
        }

        private void OnEnable()
        {
            if (_actor != null)
            {
                _actor.Health.Died += HandleDeath;
                _actor.Health.Revived += HandleRevive;
            }
            if (!_driveLocomotion) Play(_autoPlayName, true);
        }

        private void OnDisable()
        {
            if (_actor != null)
            {
                _actor.Health.Died -= HandleDeath;
                _actor.Health.Revived -= HandleRevive;
            }
        }

        public void SetIdleName(string name) => _idleName = name;

        public void PlayAction(string action)
        {
            string animation = _directional ? action + GetDirection() : action;
            if (Play(animation, true) && _current.Frames.Length > 0)
                _lockedUntil = Time.time + _current.Frames.Length / _current.FramesPerSecond;
        }

        public bool Play(string animation, bool restart = false)
        {
            Initialize();
            if (!_lookup.TryGetValue(animation, out Sequence sequence)) return false;
            if (_current == sequence && !restart) return true;
            _current = sequence;
            _startedAt = Time.time;
            return true;
        }

        private void Update()
        {
            if (_driveLocomotion && _actor != null && _actor.IsAlive && Time.time >= _lockedUntil)
            {
                string action = _actor.Body.linearVelocity.sqrMagnitude > 0.01f ? "Walk" : _idleName;
                Play(_directional ? action + GetDirection() : action);
            }

            if (_current == null || _current.Frames == null || _current.Frames.Length == 0) return;
            int frame = Mathf.FloorToInt((Time.time - _startedAt) * _current.FramesPerSecond);
            frame = _current.Loop ? frame % _current.Frames.Length : Mathf.Min(frame, _current.Frames.Length - 1);
            _renderer.sprite = _current.Frames[frame];
        }

        private string GetDirection()
        {
            Vector2 facing = _actor.Facing;
            bool horizontal = Mathf.Abs(facing.x) > Mathf.Abs(facing.y);
            _renderer.flipX = horizontal && facing.x < 0f;
            return horizontal ? "Right" : facing.y > 0f ? "Up" : "Down";
        }

        private void HandleDeath()
        {
            _renderer.flipX = false;
            Play("Death", true);
            _lockedUntil = float.PositiveInfinity;
        }

        private void HandleRevive()
        {
            _lockedUntil = 0f;
            _current = null;
        }
    }
}
