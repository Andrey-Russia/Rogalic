using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rogalik
{
    public sealed class ShrinePanel : ModalPanel
    {
        [SerializeField] private Button _healButton;
        [SerializeField] private Button _sealButton;
        [SerializeField] private TMP_Text _description;
        private LuckShrine _selected;

        public void Show(LuckShrine shrine)
        {
            _selected = shrine;
            Refresh();
            OpenPanel();
        }

        public void Heal() { _selected.Heal(); Refresh(); }
        public void BreakSeal() { _selected.BreakSeal(); Refresh(); }

        private void Refresh()
        {
            _healButton.interactable = _selected.CanHeal;
            _sealButton.interactable = _selected.CanBreakSeal;
            _description.text = $"Цена: {_selected.Cost} удачи. После расхода легендарка максимум через "
                + $"{_selected.OpeningsAfterSpending} сундуков. Лечение: +2 HP. Печать: −15% HP босса.";
        }
    }
}
