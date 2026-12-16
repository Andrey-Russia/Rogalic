using UnityEngine;

namespace Rogalik
{
    [CreateAssetMenu(menuName = "Rogalik/Items/Effects/Weapon")]
    public sealed class WeaponItemEffect : ItemEffect
    {
        [SerializeField] private WeaponUpgrade _upgrade = new();
        public override void Apply(PlayerContext player) => player.Weapon.AddUpgrade(_upgrade);
    }
}
