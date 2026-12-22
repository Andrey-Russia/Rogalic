using GunSurprise.Combat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GunSurprise.UI
{
    public sealed class HealthHudView : MonoBehaviour
    {
        [SerializeField] private Health _source;

        [SerializeField] private Slider _bar;

        [SerializeField] private TMP_Text _healthText;

        private void OnEnable()
        {
            _source.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            _source.Changed -= Refresh;
        }

        private void Refresh()
        {
            _bar.SetValueWithoutNotify(_source.CurrentHealth / _source.MaxHealth);

            _healthText.SetText("{0}/{1}", Mathf.CeilToInt(_source.CurrentHealth), Mathf.CeilToInt(_source.MaxHealth));
        }
    }
}