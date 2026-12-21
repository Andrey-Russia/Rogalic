using UnityEngine;
using System;

namespace GunSurprise.Weapons
{
    public abstract class Weapon : MonoBehaviour
    {
        public virtual bool IsBusy => false;
        public virtual bool HasRemainingShots => false;
        public event Action ShotsChanged;
        public virtual int RemainingShots => 0;

        public abstract void Fire(Vector2 origin, Vector2 direction, WeaponData data);

        public virtual void CancelFire()
        {

        }

        public virtual void FireNext(Vector2 origin, Vector2 direction)
        {

        }

        protected void NotifyShotsChanged()
        {
            ShotsChanged?.Invoke();
        }
    }
}