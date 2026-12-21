using GunSurprise.Player;
using GunSurprise.Weapons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GunSurprise.UI
{
    public sealed class ActiveWeaponView : MonoBehaviour
    {
        [SerializeField] private PlayerGiftWeapon _source;

        [SerializeField] private GameObject _content;

        [SerializeField] private Image _icon;

        [SerializeField] private TMP_Text _shotsText;

        private Weapon _observedWeapon;

        private void OnEnable()
        {
            _source.ActiveWeaponChanged += OnActiveWeaponChanged;
            OnActiveWeaponChanged();
        }

        private void OnDisable()
        {
            _source.ActiveWeaponChanged -= OnActiveWeaponChanged;

            if (_observedWeapon != null)
            {
                _observedWeapon.ShotsChanged -= Refresh;
            }
        }

        private void OnActiveWeaponChanged()
        {
            if (_observedWeapon != null)
            {
                _observedWeapon.ShotsChanged -= Refresh;
            }

            _observedWeapon = _source.ActiveWeapon;

            bool hasWeapon = _observedWeapon != null;
            _content.SetActive(hasWeapon);

            if (!hasWeapon)
            {
                return;
            }

            _icon.sprite = _source.ActiveWeaponData.Icon;
            _observedWeapon.ShotsChanged += Refresh;

            Refresh();
        }

        private void Refresh()
        {
            _shotsText.SetText("{0}", _observedWeapon.RemainingShots);
        }
    }
}