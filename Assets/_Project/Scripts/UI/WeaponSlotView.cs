using GunSurprise.Weapons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GunSurprise.UI
{
    public sealed class WeaponSlotView : MonoBehaviour
    {
        [SerializeField] private GameObject _content;

        [SerializeField] private TMP_Text _chargeText;

        [SerializeField] private Image _icon;

        [SerializeField] private GameObject _nextMarker;

        public void SetState(bool occupied, WeaponGift gift, bool isNext)
        {
            _content.SetActive(occupied);
            _nextMarker.SetActive(isNext);

            if (!occupied)
            {
                return;
            }

            _icon.sprite = gift.Data.Icon;
            _chargeText.SetText("{0}%", gift.Charge);
        }
    }
}