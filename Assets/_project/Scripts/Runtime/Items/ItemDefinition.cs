using UnityEngine;

namespace Rogalik
{
    [CreateAssetMenu(menuName = "Rogalik/Items/Item")]
    public sealed class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string _displayName;
        [SerializeField, TextArea] private string _description;
        [SerializeField] private Sprite _icon;
        [SerializeField] private ItemRarity _rarity;
        [SerializeField] private bool _consumable;
        [SerializeField] private ItemEffect[] _effects;
        public string DisplayName => _displayName;
        public string Description => _description;
        public Sprite Icon => _icon;
        public ItemRarity Rarity => _rarity;
        public bool Consumable => _consumable;

        public void Apply(PlayerContext player)
        {
            foreach (ItemEffect effect in _effects) effect.Apply(player);
        }
    }
}
