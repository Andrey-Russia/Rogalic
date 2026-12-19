using UnityEngine;
using UnityEngine.InputSystem;

namespace GunSurprise.Player
{
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rigidbody;

        [SerializeField] private InputActionReference _moveAction;

        [SerializeField] private float _moveSpeed = 4f;

        private Vector2 _moveInput;

        private void OnEnable()
        {
            _moveAction.action.Enable();
        }

        private void OnDisable()
        {
            _moveAction.action.Disable();

            _moveInput = Vector2.zero;
            _rigidbody.linearVelocity = Vector2.zero;
        }

        private void Update()
        {
            _moveInput = Vector2.ClampMagnitude(_moveAction.action.ReadValue<Vector2>(), 1f);
        }

        private void FixedUpdate()
        {
            _rigidbody.linearVelocity = _moveInput * _moveSpeed;
        }
    }
}