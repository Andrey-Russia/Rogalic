using System;
using UnityEngine;

namespace Rogalik
{
    public abstract class PlayerInputSource : MonoBehaviour
    {
        public event Action DashRequested;
        public event Action InteractRequested;
        public event Action PauseRequested;
        public bool GameplayEnabled { get; set; } = true;
        public abstract Vector2 Movement { get; }
        public abstract Vector2 PointerPosition { get; }
        public abstract bool IsAttacking { get; }
        protected void RequestDash() => DashRequested?.Invoke();
        protected void RequestInteraction() => InteractRequested?.Invoke();
        protected void RequestPause() => PauseRequested?.Invoke();
    }
}
