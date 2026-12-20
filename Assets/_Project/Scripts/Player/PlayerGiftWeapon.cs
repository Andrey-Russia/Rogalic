using System.Collections.Generic;
using GunSurprise.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

namespace GunSurprise.Player
{
    public sealed class PlayerGiftWeapon : MonoBehaviour
    {
        public const int Capacity = 5;

        [SerializeField] private Weapon _weapon;

        [SerializeField] private Camera _camera;

        [SerializeField] private InputActionReference _aimAction;

        [SerializeField] private InputActionReference _fireAction;

        private readonly Queue<float> _giftCharges = new Queue<float>(Capacity);

        public bool HasSpace => _giftCharges.Count < Capacity;
        public event Action QueueChanged;
        public int GiftCount => _giftCharges.Count;

        public void ReceiveGift(float charge)
        {
            if (!HasSpace)
            {
                return;
            }

            _giftCharges.Enqueue(charge);
            QueueChanged?.Invoke();
#if UNITY_EDITOR
            Debug.Log($"Получено оружие. В очереди: {_giftCharges.Count}/{Capacity}", this);
#endif
        }

        private void OnEnable()
        {
            _fireAction.action.performed += OnFirePerformed;

            _aimAction.action.Enable();
            _fireAction.action.Enable();
        }

        private void OnDisable()
        {
            _fireAction.action.Disable();
            _aimAction.action.Disable();

            _fireAction.action.performed -= OnFirePerformed;
        }

        private void OnFirePerformed(
            InputAction.CallbackContext context)
        {
            if (_giftCharges.Count == 0)
            {
                return;
            }

            Vector2 mousePosition = _aimAction.action.ReadValue<Vector2>();

            Vector3 screenPoint = new Vector3(mousePosition.x, mousePosition.y, -_camera.transform.position.z);

            Vector2 aimPoint = _camera.ScreenToWorldPoint(screenPoint);
            Vector2 origin = transform.position;
            Vector2 direction = aimPoint - origin;

            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            float charge = _giftCharges.Dequeue();
            QueueChanged?.Invoke();

            _weapon.Fire(origin, direction.normalized);

#if UNITY_EDITOR
            Debug.Log($"Оружие применено. Заряд подарка: {charge}. " + $"Осталось: {_giftCharges.Count}", this);
#endif
        }

        public void CopyGiftCharges(float[] destination)
        {
            _giftCharges.CopyTo(destination, 0);
        }
    }
}