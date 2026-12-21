using GunSurprise.Combat;
using UnityEngine;

namespace GunSurprise.Weapons
{
    public sealed class SingleShotWeapon : Weapon
    {
        [SerializeField] private LineRenderer _shotLine;
        [SerializeField] private LayerMask _hitLayers;

        private float _hideLineTime;

        private void OnEnable()
        {
            _shotLine.enabled = false;
        }

        public override void Fire(Vector2 origin, Vector2 direction, WeaponData data)
        {
            RaycastHit2D hit = Physics2D.Raycast(origin, direction, data.Range, _hitLayers);

            Vector2 end = origin + direction * data.Range;

            if (hit.collider != null)
            {
                end = hit.point;

                if (hit.collider.TryGetComponent(out Health health))
                {
                    health.TakeDamage(data.Damage);
                }
            }

            _shotLine.SetPosition(0, origin);
            _shotLine.SetPosition(1, end);

            _shotLine.enabled = true;
            _hideLineTime = Time.time + 0.08f;
        }

        private void Update()
        {
            if (_shotLine.enabled && Time.time >= _hideLineTime)
            {
                _shotLine.enabled = false;
            }
        }

        private void OnDisable()
        {
            CancelFire();
        }

        public override void CancelFire()
        {
            _shotLine.enabled = false;
        }
    }
}