using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rogalik
{
    public sealed class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private PlayerContext _player;
        private readonly HashSet<ItemDefinition> _owned = new();
        public event Action<ItemDefinition, bool> Received;
        public IReadOnlyCollection<ItemDefinition> Owned => _owned;

        public void Receive(ItemDefinition item)
        {
            bool duplicate = !item.Consumable && !_owned.Add(item);
            if (duplicate)
            {
                if (_player.Health.Current < _player.Health.Maximum) _player.Health.Heal(1f);
                else _player.Health.GrantShield();
            }
            else item.Apply(_player);
            Received?.Invoke(item, duplicate);
        }
    }
}
