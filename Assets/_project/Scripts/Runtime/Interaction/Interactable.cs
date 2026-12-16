using UnityEngine;

namespace Rogalik
{
    public abstract class Interactable : MonoBehaviour
    {
        [SerializeField] private string _prompt = "Взаимодействовать";
        public string Prompt => _prompt;
        public Vector2 Position => transform.position;
        public abstract bool CanInteract { get; }
        public abstract void Interact();
    }
}
