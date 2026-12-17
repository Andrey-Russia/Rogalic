using GunSuprise.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace GunSuprise.UI
{
    public sealed class VolumeSliderView : MonoBehaviour
    {
        [SerializeField] private Audio.AudioSettings _audioSettings;
        [SerializeField] private Slider _slider;

        private void OnEnable()
        {
            _slider.SetValueWithoutNotify(_audioSettings.Volume);
            _slider.onValueChanged.AddListener(OnVolumeChanged);
        }

        private void OnDisable()
        {
            _slider.onValueChanged.RemoveListener(OnVolumeChanged);
            _audioSettings.Save();
        }

        private void OnVolumeChanged(float volume)
        {
            _audioSettings.SetVolume(volume);
        }
    }
}