using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rogalik
{
    public sealed class HudPresenter : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private Health _bossHealth;
        [SerializeField] private LuckMeter _luck;
        [SerializeField] private PlayerInventory _inventory;
        [SerializeField] private PlayerInteractor _interactor;
        [SerializeField] private RoomDirector _rooms;
        [SerializeField] private RunState _state;
        [SerializeField] private TMP_Text _healthText;
        [SerializeField] private TMP_Text _luckText;
        [SerializeField] private TMP_Text _roomText;
        [SerializeField] private TMP_Text _promptText;
        [SerializeField] private TMP_Text _inventoryText;
        [SerializeField] private TMP_Text _rewardText;
        [SerializeField] private Image _rewardIcon;
        [SerializeField] private GameObject _rewardPanel;
        [SerializeField] private Image _bossBar;
        [SerializeField] private GameObject _bossPanel;
        private float _rewardUntil;

        private void OnEnable()
        {
            _health.Changed += Refresh;
            _luck.Changed += Refresh;
            _rooms.ProgressChanged += Refresh;
            _inventory.Received += HandleReward;
        }

        private void OnDisable()
        {
            _health.Changed -= Refresh;
            _luck.Changed -= Refresh;
            _rooms.ProgressChanged -= Refresh;
            _inventory.Received -= HandleReward;
        }

        private void Start() { _rewardPanel.SetActive(false); Refresh(); }

        private void Update()
        {
            _promptText.text = _interactor.Current == null ? string.Empty : $"E — {_interactor.Current.Prompt}";
            if (_rewardPanel.activeSelf && Time.time >= _rewardUntil) _rewardPanel.SetActive(false);
            bool showBoss = _bossHealth.gameObject.activeInHierarchy && _bossHealth.IsAlive;
            _bossPanel.SetActive(showBoss);
            if (showBoss) _bossBar.fillAmount = _bossHealth.Current / _bossHealth.Maximum;
        }

        private void Refresh()
        {
            _healthText.text = $"HP: {_health.Current:0.#}/{_health.Maximum:0.#}"
                + (_health.HasShield ? " + щит" : string.Empty);
            _luckText.text = $"Удача: {_luck.Marks}/{_luck.MaximumMarks}\n"
                + (_luck.GuaranteeEnabled ? $"Гарантия через {_luck.MaximumOpeningsLeft}" : "Гарантия выключена");
            _roomText.text = $"Комнаты: {_rooms.ClearedCombatRooms}/{_rooms.TotalCombatRooms} | Проклятия: {_state.Curses}";
        }

        private void HandleReward(ItemDefinition item, bool duplicate)
        {
            _rewardText.text = $"{item.DisplayName} [{item.Rarity}]\n"
                + (duplicate ? "Повтор: лечение или щит." : item.Description);
            _rewardIcon.sprite = item.Icon;
            _rewardPanel.SetActive(true);
            _rewardUntil = Time.time + 4f;
            var builder = new StringBuilder();
            foreach (ItemDefinition owned in _inventory.Owned) builder.AppendLine(owned.DisplayName);
            _inventoryText.text = builder.ToString();
            Refresh();
        }
    }
}
