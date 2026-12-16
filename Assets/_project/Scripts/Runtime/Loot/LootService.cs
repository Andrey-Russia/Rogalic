using UnityEngine;

namespace Rogalik
{
    public sealed class LootService : MonoBehaviour
    {
        [SerializeField] private LootTable _table;
        [SerializeField] private LuckMeter _luck;
        [SerializeField] private PlayerInventory _inventory;
        [SerializeField] private RunState _runState;
        [SerializeField] private bool _logOpenings;
        public bool CanAcceptCurse => _runState.Curses < 2;
        private void Awake() => _table.Validate();

        public void OpenChest(bool acceptCurse)
        {
            acceptCurse &= CanAcceptCurse;
            ItemDefinition primary = _table.Roll(_luck.GuaranteesNext);
            _luck.RecordPrimaryReward(primary.Rarity);
            _runState.RecordChest();
            if (primary.Rarity == ItemRarity.Legendary) _runState.RecordLegendary();
            _inventory.Receive(primary);
            if (_logOpenings)
                Debug.Log($"Chest {_runState.OpenedChests}: {primary.DisplayName}, {primary.Rarity}, luck {_luck.Marks}.");
            if (!acceptCurse) return;
            _runState.AddCurse();
            _inventory.Receive(_table.Roll(false, false));
        }
    }
}
