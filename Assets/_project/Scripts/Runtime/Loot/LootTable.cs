using System;
using UnityEngine;

namespace Rogalik
{
    [CreateAssetMenu(menuName = "Rogalik/Loot/Table")]
    public sealed class LootTable : ScriptableObject
    {
        [Serializable]
        private sealed class Pool
        {
            public ItemRarity Rarity;
            [Min(0f)] public float Weight;
            public ItemDefinition[] Items;
        }

        [SerializeField] private Pool[] _pools;

        public void Validate()
        {
            var found = new bool[4];
            foreach (Pool pool in _pools)
            {
                int rarity = (int)pool.Rarity;
                if (found[rarity] || pool.Weight <= 0f || pool.Items == null || pool.Items.Length == 0)
                    throw new InvalidOperationException($"Invalid loot pool in {name}.");
                found[rarity] = true;
                foreach (ItemDefinition item in pool.Items)
                    if (item == null || item.Rarity != pool.Rarity)
                        throw new InvalidOperationException($"Wrong item rarity in {name}.");
            }
            foreach (bool present in found)
                if (!present) throw new InvalidOperationException($"All four rarities are required in {name}.");
        }

        public ItemDefinition Roll(bool forceLegendary, bool allowLegendary = true)
        {
            if (forceLegendary)
            {
                foreach (Pool pool in _pools)
                    if (pool.Rarity == ItemRarity.Legendary) return Pick(pool);
                throw new InvalidOperationException("Legendary pool is missing.");
            }

            var weights = new float[_pools.Length];
            for (int index = 0; index < _pools.Length; index++)
                weights[index] = allowLegendary || _pools[index].Rarity != ItemRarity.Legendary
                    ? _pools[index].Weight : 0f;
            return Pick(_pools[WeightedChoice.Select(weights, UnityEngine.Random.value)]);
        }

        private static ItemDefinition Pick(Pool pool) => pool.Items[UnityEngine.Random.Range(0, pool.Items.Length)];
    }
}
