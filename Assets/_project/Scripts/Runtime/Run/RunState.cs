using UnityEngine;

namespace Rogalik
{
    public sealed class RunState : MonoBehaviour
    {
        public int OpenedChests { get; private set; }
        public int Legendaries { get; private set; }
        public int SpentMarks { get; private set; }
        public int Curses { get; private set; }
        public bool BossSealBroken { get; private set; }
        public void RecordChest() => OpenedChests++;
        public void RecordLegendary() => Legendaries++;
        public void RecordSpending(int amount) => SpentMarks += amount;
        public void AddCurse() => Curses = Mathf.Min(2, Curses + 1);
        public void BreakBossSeal() => BossSealBroken = true;
    }
}
