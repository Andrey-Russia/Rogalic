using GunSuprise.Settings;
using UnityEngine;
using UnityEngine.UI;


namespace GunSuprise.UI
{
    public sealed class BrightnessSliderView : MonoBehaviour
    {
        [SerializeField] private BrightnessSettings _settings;
        [SerializeField] private Slider _slider;

        private void OnEnable()
        {
            _slider.SetValueWithoutNotify(_settings.Brightness);
            _slider.onValueChanged.AddListener(OnBrightnessChanged);
        }

        private void OnDisable()
        {
            _slider.onValueChanged.RemoveListener(OnBrightnessChanged);
            _settings.Save();
        }

        private void OnBrightnessChanged(float brightness)
        {
            _settings.SetBrightness(brightness);
        }
    }
}