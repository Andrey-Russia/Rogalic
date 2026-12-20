using UnityEngine;

namespace GunSurprise.Weapons
{
    public abstract class Weapon : MonoBehaviour
    {
        public abstract void Fire(Vector2 origin, Vector2 direction);
    }
}