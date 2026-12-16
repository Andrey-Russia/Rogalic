using UnityEngine;
using UnityEngine.UI;

namespace Rogalik
{
    public sealed class ChestChoicePanel : ModalPanel
    {
        [SerializeField] private Button _curseButton;
        private RewardChest _selected;
        public void Show(RewardChest chest)
        {
            _selected = chest;
            _curseButton.interactable = chest.CanAcceptCurse;
            OpenPanel();
        }

        public void OpenNormally()
        {
            if (_selected != null) _selected.Open(false);
            Close();
        }

        public void OpenCursed()
        {
            if (_selected != null && _selected.CanAcceptCurse) _selected.Open(true);
            Close();
        }
    }
}
