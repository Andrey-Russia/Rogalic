using UnityEngine;

namespace Rogalik
{
    public sealed class LuckShrine : Interactable
    {
        [SerializeField] private LuckMeter _luck;
        [SerializeField] private Health _playerHealth;
        [SerializeField] private Health _bossHealth;
        [SerializeField] private RunState _runState;
        [SerializeField] private ShrinePanel _panel;
        [SerializeField] private bool _allowsBossSeal;
        [SerializeField, Min(1)] private int _cost = 3;
        private bool _healed;
        public override bool CanInteract => true;
        public int Cost => _cost;
        public int OpeningsAfterSpending => _luck.MaximumOpeningsLeft + _cost;
        public bool CanHeal => !_healed && _playerHealth.IsAlive
            && _playerHealth.Current < _playerHealth.Maximum && _luck.Marks >= _cost;
        public bool CanBreakSeal => _allowsBossSeal && !_runState.BossSealBroken && _luck.Marks >= _cost;
        public override void Interact() => _panel.Show(this);

        public void Heal()
        {
            if (!CanHeal || !_luck.TrySpend(_cost)) return;
            _healed = true;
            _playerHealth.Heal(2f);
        }

        public void BreakSeal()
        {
            if (!CanBreakSeal || !_luck.TrySpend(_cost)) return;
            _runState.BreakBossSeal();
            _bossHealth.ScaleMaximum(0.85f);
        }
    }
}
