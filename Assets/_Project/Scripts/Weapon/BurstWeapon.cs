using UnityEngine;

namespace GunSurprise.Weapons
{
    public sealed class BurstWeapon : Weapon
    {
        [SerializeField] private SingleShotWeapon _shot;

        private WeaponData _data;
        private Vector2 _direction;
        private int _remainingShots;
        private float _nextShotTime;

        public override bool IsBusy => _remainingShots > 0;
        public override int RemainingShots => _remainingShots;

        public override void Fire(Vector2 origin, Vector2 direction, WeaponData data)
        {
            _data = data;
            _direction = direction;
            _remainingShots = data.BurstCount;

            Shoot(origin);
        }

        private void Update()
        {
            if (IsBusy && Time.time >= _nextShotTime)
            {
                Shoot(transform.position);
            }
        }

        private void Shoot(Vector2 origin)
        {
            _shot.Fire(origin, _direction, _data);

            _remainingShots--;
            _nextShotTime = Time.time + _data.BurstInterval;
            NotifyShotsChanged();
        }

        public override void CancelFire()
        {
            _remainingShots = 0;
            _shot.CancelFire();
            NotifyShotsChanged();
        }

        private void OnDisable()
        {
            CancelFire();
        }
    }
}