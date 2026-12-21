using GunSurprise.Combat;
using UnityEngine;
using System.Collections.Generic;

namespace GunSurprise.Weapons
{
    public sealed class ShotgunWeapon : Weapon
    {
        [SerializeField] private LineRenderer[] _pelletLines;

        [SerializeField] private LayerMask _hitLayers;

        private WeaponData _data;
        private int _remainingShots;
        private float _nextShotTime;
        private float _hideLinesTime;
        private bool _linesVisible;

        private readonly HashSet<Collider2D> _pushedTargets = new HashSet<Collider2D>(12);

        public override bool IsBusy =>Time.time < _nextShotTime;

        public override bool HasRemainingShots => _remainingShots > 0;
        public override int RemainingShots => _remainingShots;

        public override void Fire(Vector2 origin, Vector2 direction, WeaponData data)
        {
            _data = data;
            _remainingShots = 2;

            FireNext(origin, direction);
        }

        public override void FireNext(Vector2 origin, Vector2 direction)
        {
            HideLines();
            _pushedTargets.Clear();

            for (int i = 0; i < _data.PelletCount; i++)
            {
                float fraction = (float)i / (_data.PelletCount - 1);

                float angle = Mathf.Lerp(-_data.SpreadAngle * 0.5f, _data.SpreadAngle * 0.5f, fraction);

                Vector2 pelletDirection = Quaternion.AngleAxis(angle, Vector3.forward) * direction;

                RaycastHit2D hit = Physics2D.Raycast(origin, pelletDirection, _data.Range, _hitLayers);

                Vector2 end = origin + pelletDirection * _data.Range;

                if (hit.collider != null)
                {
                    end = hit.point;

                    if (_data.KnockbackSpeed > 0f && _pushedTargets.Add(hit.collider) && hit.collider.TryGetComponent(out KnockbackReceiver knockback))
                    {
                        Vector2 pushDirection = ((Vector2)hit.collider.transform.position - origin).normalized;

                        knockback.Apply(pushDirection * _data.KnockbackSpeed);
                    }

                    if (hit.collider.TryGetComponent(out Health health))
                    {
                        float multiplier = Mathf.Lerp(1f, 0.5f, hit.distance / _data.Range);

                        health.TakeDamage(_data.Damage * multiplier);
                    }
                }

                LineRenderer line = _pelletLines[i];

                line.SetPosition(0, origin);
                line.SetPosition(1, end);
                line.enabled = true;
            }

            _remainingShots--;
            _nextShotTime = Time.time + _data.ShotgunInterval;

            _linesVisible = true;
            _hideLinesTime = Time.time + 0.08f;
            NotifyShotsChanged();
        }

        private void Update()
        {
            if (_linesVisible && Time.time >= _hideLinesTime)
            {
                HideLines();
            }
        }

        private void HideLines()
        {
            for (int i = 0; i < _pelletLines.Length; i++)
            {
                _pelletLines[i].enabled = false;
            }

            _linesVisible = false;
        }

        public override void CancelFire()
        {
            _remainingShots = 0;
            _nextShotTime = 0f;
            HideLines();
            NotifyShotsChanged();
        }

        private void OnEnable()
        {
            CancelFire();
        }

        private void OnDisable()
        {
            CancelFire();
        }
    }
}