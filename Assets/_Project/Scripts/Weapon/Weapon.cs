using UnityEngine;

namespace GunSurprise.Weapons
{
    public abstract class Weapon : MonoBehaviour
    {
        public virtual bool IsBusy => false;
        public virtual bool HasRemainingShots => false;

        public abstract void Fire(Vector2 origin, Vector2 direction, WeaponData data);

        public virtual void CancelFire()
        {

        }
        public virtual void FireNext(Vector2 origin, Vector2 direction)
        {

        }
    }
}