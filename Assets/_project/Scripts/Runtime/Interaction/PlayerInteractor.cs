using UnityEngine;

namespace Rogalik
{
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private PlayerInputSource _input;
        [SerializeField] private CombatActor _player;
        [SerializeField] private Interactable[] _candidates;
        [SerializeField, Min(0.1f)] private float _range = 1.5f;
        public Interactable Current { get; private set; }
        private void OnEnable() => _input.InteractRequested += TryInteract;
        private void OnDisable() => _input.InteractRequested -= TryInteract;

        private void Update() => Current = SelectNearest();

        private Interactable SelectNearest()
        {
            if (!_input.GameplayEnabled || !_player.IsAlive) return null;
            Interactable nearest = null;
            float minimum = _range * _range;
            foreach (Interactable candidate in _candidates)
            {
                if (candidate == null || !candidate.isActiveAndEnabled || !candidate.CanInteract) continue;
                float distance = (candidate.Position - _player.Position).sqrMagnitude;
                if (distance >= minimum) continue;
                nearest = candidate;
                minimum = distance;
            }
            return nearest;
        }

        private void TryInteract()
        {
            Current = SelectNearest();
            if (Current != null) Current.Interact();
        }
    }
}
