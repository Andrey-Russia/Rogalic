using UnityEngine;
using UnityEngine.Events;

namespace GunSurprise.Player
{
    public sealed class PlayerAdrenaline : MonoBehaviour
    {
        private const float MaximumCharge = 300f;
        private const float GiftThreshold = 100f;

        [SerializeField] private UnityEvent<float> _onChargeChanged = new UnityEvent<float>();

        public float Charge { get; private set; }

        public bool CanActivateGift => Charge >= GiftThreshold;

        private void Start()
        {
            _onChargeChanged.Invoke(Charge);
        }

        public void AddCharge(float amount)
        {
            float newCharge = Mathf.Clamp(Charge + amount, 0f, MaximumCharge);

            if (Mathf.Approximately(Charge, newCharge))
            {
                return;
            }

            Charge = newCharge;
            _onChargeChanged.Invoke(Charge);
        }

        public bool TryConsumeCharge(out float consumedCharge)
        {
            consumedCharge = 0;

            if (!CanActivateGift)
            {
                return false;
            }

            consumedCharge = Charge;
            Charge = 0f;

            _onChargeChanged.Invoke(Charge);
            return true;
        }
    }
}