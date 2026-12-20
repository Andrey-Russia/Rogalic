using TMPro;
using UnityEngine;

namespace GunSurprise.UI
{
    public sealed class WeaponSlotView : MonoBehaviour
    {
        [SerializeField] private GameObject _content;

        [SerializeField] private TMP_Text _chargeText;

        [SerializeField] private GameObject _nextMarker;

        public void SetState(bool occupied, float charge, bool isNext)
        {
            _content.SetActive(occupied);
            _nextMarker.SetActive(isNext);

            if (occupied)
            {
                _chargeText.SetText("{0}%", charge);
            }
        }
    }
}