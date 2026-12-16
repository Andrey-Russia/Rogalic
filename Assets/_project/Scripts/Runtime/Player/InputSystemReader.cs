using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rogalik
{
    [DefaultExecutionOrder(-100)]
    public sealed class InputSystemReader : PlayerInputSource
    {
        [SerializeField] private InputActionReference _move;
        [SerializeField] private InputActionReference _point;
        [SerializeField] private InputActionReference _attack;
        [SerializeField] private InputActionReference _dash;
        [SerializeField] private InputActionReference _interact;
        [SerializeField] private InputActionReference _pause;
        private readonly HashSet<InputAction> _ownedActions = new();

        public override Vector2 Movement => GameplayEnabled
            ? Vector2.ClampMagnitude(_move.action.ReadValue<Vector2>(), 1f) : Vector2.zero;
        public override Vector2 PointerPosition => _point.action.ReadValue<Vector2>();
        public override bool IsAttacking => GameplayEnabled && _attack.action.IsPressed();

        private void OnEnable()
        {
            foreach (InputActionReference reference in new[] { _move, _point, _attack, _dash, _interact, _pause })
            {
                if (reference == null || reference.action == null)
                    throw new System.InvalidOperationException($"Assign all Input Actions on {name}.");
                if (reference.action.enabled) continue;
                reference.action.Enable();
                _ownedActions.Add(reference.action);
            }
        }

        private void OnDisable()
        {
            foreach (InputAction action in _ownedActions) action.Disable();
            _ownedActions.Clear();
        }

        private void Update()
        {
            if (_pause.action.WasPressedThisFrame()) RequestPause();
            if (!GameplayEnabled || Time.timeScale == 0f) return;
            if (_dash.action.WasPressedThisFrame()) RequestDash();
            if (_interact.action.WasPressedThisFrame()) RequestInteraction();
        }
    }
}
