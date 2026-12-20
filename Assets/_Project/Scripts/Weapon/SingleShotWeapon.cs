using GunSurprise.Combat;
using UnityEngine;

namespace GunSurprise.Weapons
{
    public sealed class SingleShotWeapon : Weapon
    {
        [SerializeField] private LineRenderer _shotLine;

        [SerializeField] private LayerMask _hitLayers;

        [SerializeField] private float _damage = 10f;

        [SerializeField] private float _range = 20f;

        private float _hideLineTime;

        private void OnEnable()
        {
            _shotLine.enabled = false;
        }

        public override void Fire(Vector2 origin, Vector2 direction)
        {
            RaycastHit2D hit = Physics2D.Raycast(origin, direction, _range, _hitLayers);

            Vector2 end = origin + direction * _range;

            if (hit.collider != null)
            {
                end = hit.point;

                if (hit.collider.TryGetComponent(out Health health))
                {
                    health.TakeDamage(_damage);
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
            _shotLine.enabled = false;
        }
    }
}