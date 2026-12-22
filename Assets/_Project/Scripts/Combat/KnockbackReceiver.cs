using UnityEngine;

namespace GunSurprise.Combat
{
    public sealed class KnockbackReceiver : MonoBehaviour
    {
        [SerializeField] private float _deceleration = 20f;

        public Vector2 Velocity { get; private set; }

        public void Apply(Vector2 velocity)
        {
            Velocity = velocity;
        }

        public void Decay(float deltaTime)
        {
            Velocity = Vector2.MoveTowards(Velocity, Vector2.zero, _deceleration * deltaTime);
        }

        private void OnDisable()
        {
            ResetState();
        }

        public void ResetState()
        {
            Velocity = Vector2.zero;
        }
    }
}