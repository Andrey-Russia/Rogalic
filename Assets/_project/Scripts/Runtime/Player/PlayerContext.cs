using UnityEngine;

namespace Rogalik
{
    public sealed class PlayerContext : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private PlayerStats _stats;
        [SerializeField] private PlayerWeapon _weapon;
        private bool _hasLightShield;
        private int _roomsWithoutShield;
        public Health Health => _health;
        public PlayerStats Stats => _stats;
        public PlayerWeapon Weapon => _weapon;

        public void EnableLightShield()
        {
            _hasLightShield = true;
            _roomsWithoutShield = 0;
            _health.GrantShield();
        }

        public void NotifyRoomCleared()
        {
            if (!_hasLightShield) return;
            if (_health.HasShield) { _roomsWithoutShield = 0; return; }
            if (++_roomsWithoutShield < 3) return;
            _roomsWithoutShield = 0;
            _health.GrantShield();
        }
    }
}
