using UnityEngine;
using UnityEngine.Events;

namespace Rogalik
{
    public sealed class RewardChest : Interactable
    {
        [SerializeField] private LootService _loot;
        [SerializeField] private SpriteAnimator _view;
        [SerializeField] private bool _cursed;
        [SerializeField] private ChestChoicePanel _choicePanel;
        [SerializeField] private UnityEvent _openedEvent = new();
        private bool _unlocked;
        private bool _opened;
        public override bool CanInteract => _unlocked && !_opened;
        public bool CanAcceptCurse => _cursed && _loot.CanAcceptCurse;
        public void Unlock() => _unlocked = true;

        public override void Interact()
        {
            if (!CanInteract) return;
            if (_cursed) _choicePanel.Show(this);
            else Open(false);
        }

        public void Open(bool acceptCurse)
        {
            if (!CanInteract) return;
            _opened = true;
            _loot.OpenChest(acceptCurse && CanAcceptCurse);
            _view.Play("Open");
            _openedEvent.Invoke();
        }
    }
}
