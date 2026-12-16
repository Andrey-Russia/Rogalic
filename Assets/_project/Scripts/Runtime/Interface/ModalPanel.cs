using UnityEngine;

namespace Rogalik
{
    public abstract class ModalPanel : MonoBehaviour
    {
        [SerializeField] private PlayerInputSource _input;
        [SerializeField] private GameObject _panel;
        private bool _previousInput;
        public bool IsOpen { get; private set; }

        protected void OpenPanel()
        {
            if (IsOpen) return;
            IsOpen = true;
            _previousInput = _input.GameplayEnabled;
            _input.GameplayEnabled = false;
            _panel.SetActive(true);
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            _panel.SetActive(false);
            _input.GameplayEnabled = _previousInput;
        }
    }
}
