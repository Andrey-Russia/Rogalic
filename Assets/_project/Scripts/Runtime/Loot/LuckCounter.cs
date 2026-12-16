using System;

namespace Rogalik
{
    // Pure game rule: independent of Unity, input and UI.
    public sealed class LuckCounter
    {
        public LuckCounter(int maximumMarks = 9, bool guaranteeEnabled = true)
        {
            if (maximumMarks < 1) throw new ArgumentOutOfRangeException(nameof(maximumMarks));
            MaximumMarks = maximumMarks;
            GuaranteeEnabled = guaranteeEnabled;
        }

        public int Marks { get; private set; }
        public int MaximumMarks { get; }
        public bool GuaranteeEnabled { get; set; }
        public bool GuaranteesNext => GuaranteeEnabled && Marks >= MaximumMarks;
        public int MaximumOpeningsLeft => MaximumMarks - Marks + 1;

        public void RecordReward(bool legendary) => Marks = legendary ? 0 : Math.Min(MaximumMarks, Marks + 1);

        public bool TrySpend(int amount)
        {
            if (amount <= 0 || amount > Marks) return false;
            Marks -= amount;
            return true;
        }
    }
}
