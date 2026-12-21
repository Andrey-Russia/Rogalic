using GunSurprise.Player;
using GunSurprise.Weapons;
using TMPro;
using UnityEngine;

namespace GunSurprise.UI
{
    public sealed class WeaponQueueView : MonoBehaviour
    {
        [SerializeField] private PlayerGiftWeapon _source;

        [SerializeField] private WeaponSlotView[] _slots = new WeaponSlotView[PlayerGiftWeapon.Capacity];

        [SerializeField] private TMP_Text _countText;

        private readonly WeaponGift[] _gifts = new WeaponGift[PlayerGiftWeapon.Capacity];

        private void OnEnable()
        {
            _source.QueueChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            _source.QueueChanged -= Refresh;
        }

        private void Refresh()
        {
            int count = _source.GiftCount;
            _source.CopyGifts(_gifts);

            for (int i = 0; i < _slots.Length; i++)
            {
                bool occupied = i < count;

                _slots[i].SetState(occupied, _gifts[i], occupied && i == 0);
            }

            _countText.SetText("{0}/{1}", count, PlayerGiftWeapon.Capacity);
        }
    }
}