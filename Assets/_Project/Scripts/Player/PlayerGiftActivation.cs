using UnityEngine;
using UnityEngine.InputSystem;

namespace GunSurprise.Player
{
    public sealed class PlayerGiftActivation : MonoBehaviour
    {
        [SerializeField] private PlayerAdrenaline _adrenaline;

        [SerializeField] private PlayerGiftWeapon _giftWeapon;

        [SerializeField] private InputActionReference _activateAction;

        private void OnEnable()
        {
            _activateAction.action.performed += OnActivatePerformed;
            _activateAction.action.Enable();
        }

        private void OnDisable()
        {
            _activateAction.action.Disable();
            _activateAction.action.performed -= OnActivatePerformed;
        }

        private void OnActivatePerformed(InputAction.CallbackContext context)
        {
            if (!_giftWeapon.HasSpace)
            {
                return;
            }

            if (!_adrenaline.TryConsumeCharge(out float charge))
            {
                return;
            }

            _giftWeapon.ReceiveGift(charge);
        }
    }
}