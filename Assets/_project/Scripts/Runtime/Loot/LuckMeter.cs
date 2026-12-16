using System;
using UnityEngine;

namespace Rogalik
{
    public sealed class LuckMeter : MonoBehaviour
    {
        [SerializeField] private RunState _runState;
        [SerializeField, Min(1)] private int _maximumMarks = 9;
        [SerializeField] private bool _guaranteeEnabled = true;
        private LuckCounter _counter;
        private LuckCounter Counter => _counter ??= new LuckCounter(_maximumMarks, _guaranteeEnabled);
        public event Action Changed;
        public int Marks => Counter.Marks;
        public int MaximumMarks => Counter.MaximumMarks;
        public bool GuaranteesNext => Counter.GuaranteesNext;
        public bool GuaranteeEnabled => Counter.GuaranteeEnabled;
        public int MaximumOpeningsLeft => Counter.MaximumOpeningsLeft;

        public void RecordPrimaryReward(ItemRarity rarity)
        {
            Counter.RecordReward(rarity == ItemRarity.Legendary);
            Changed?.Invoke();
        }

        public bool TrySpend(int amount)
        {
            if (!Counter.TrySpend(amount)) return false;
            _runState.RecordSpending(amount);
            Changed?.Invoke();
            return true;
        }

        public void SetGuarantee(bool enabled)
        {
            _guaranteeEnabled = enabled;
            Counter.GuaranteeEnabled = enabled;
            Changed?.Invoke();
        }
    }
}
