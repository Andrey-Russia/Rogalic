using UnityEngine;
using UnityEngine.UI;

namespace GunSurprise.Weapons
{
    [CreateAssetMenu(fileName = "WeaponData", menuName = "Gun Surprise/Weapon Data")]
    public sealed class WeaponData : ScriptableObject
    {
        [SerializeField] private float _damage = 10f;
        [SerializeField] private float _range = 20f;
        [SerializeField] private Sprite _icon;
        [SerializeField] private WeaponData _weapon;
        [SerializeField] private int _burstsCount = 5;
        [SerializeField] private float _burstsInterval = 0.2f;
        [SerializeField] private WeaponType _type;
        [SerializeField] private int _pelletCount = 8;
        [SerializeField] private float _spreadAngle = 100f;
        [SerializeField] private float _shotgunInterval = 0.6f;
        [SerializeField] private float _knockbackSpeed;

        public float Damage => _damage;
        public float Range => _range;
        public Sprite Icon => _icon;
        public WeaponData Weapon => _weapon;
        public int BurstCount => _burstsCount;
        public float BurstInterval => _burstsInterval;
        public WeaponType Type => _type;
        public int PelletCount => _pelletCount;
        public float SpreadAngle => _spreadAngle;
        public float ShotgunInterval => _shotgunInterval;
        public float KnockbackSpeed => _knockbackSpeed;
    }
}