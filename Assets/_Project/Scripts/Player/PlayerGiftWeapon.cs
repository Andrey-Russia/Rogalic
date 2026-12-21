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

        [SerializeField] private WeaponData[] _availableWeapons;
        [SerializeField] private Weapon _burstWeapon;
        [SerializeField] private Weapon _shotgunWeapon;

        private readonly Queue<WeaponGift> _gifts = new Queue<WeaponGift>(Capacity);

        private Weapon _activeWeapon;

        public bool HasSpace => _gifts.Count < Capacity;
        public event Action QueueChanged;
        public event Action ActiveWeaponChanged;
        public int GiftCount => _gifts.Count;
        public Weapon ActiveWeapon => _activeWeapon;
        public WeaponData ActiveWeaponData { get; private set; }
        public void ReceiveGift(float charge)
        {
            if (!HasSpace)
            {
                return;
            }

            int index = UnityEngine.Random.Range(0, _availableWeapons.Length);
            WeaponData data = _availableWeapons[index];

            _gifts.Enqueue(new WeaponGift(data, charge));
            QueueChanged?.Invoke();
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

            if (_activeWeapon != null)
            {
                _activeWeapon.CancelFire();
            }
        }

        private void OnFirePerformed(InputAction.CallbackContext context)
        {
            if (_activeWeapon != null && _activeWeapon.IsBusy)
            {
                return;
            }

            bool continuing = _activeWeapon != null && _activeWeapon.HasRemainingShots;

            if (!continuing && _gifts.Count == 0)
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

            direction.Normalize();

            if (continuing)
            {
                _activeWeapon.FireNext(origin, direction);
                return;
            }

            WeaponGift gift = _gifts.Dequeue();

            switch (gift.Data.Type)
            {
                case WeaponType.Burst:
                    _activeWeapon = _burstWeapon;
                    break;

                case WeaponType.Shotgun:
                    _activeWeapon = _shotgunWeapon;
                    break;

                default:
                    _activeWeapon = _weapon;
                    break;
            }

            ActiveWeaponData = gift.Data;

            QueueChanged?.Invoke();

            _activeWeapon.Fire(origin, direction, gift.Data);

            ActiveWeaponChanged?.Invoke();
        }

        public void CopyGifts(WeaponGift[] destination)
        {
            _gifts.CopyTo(destination, 0);
        }
    }
}