using UnityEngine;

namespace Rogalik
{
    public sealed class RoomExit : Interactable
    {
        [SerializeField] private RoomDirector _director;
        [SerializeField] private Collider2D _blockingCollider;
        [SerializeField] private SpriteAnimator _view;
        private bool _unlocked;
        public override bool CanInteract => _unlocked;
        public void SetUnlocked(bool unlocked)
        {
            _unlocked = unlocked;
            _blockingCollider.enabled = !unlocked;
            _view.Play(unlocked ? "Open" : "Closed");
        }

        public override void Interact()
        {
            if (_unlocked) _director.Advance();
        }
    }
}
