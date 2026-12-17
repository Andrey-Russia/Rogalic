using GunSuprise.Settings;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GunSuprise.Rendering
{
    public sealed class BrightnessEffect : MonoBehaviour
    {
        [SerializeField]
        private BrightnessSettings _settings;

        [SerializeField]
        private Volume _volume;

        private VolumeProfile _runtimeProfile;
        private ColorAdjustments _colorAdjustments;

        private void Awake()
        {
            _runtimeProfile = _volume.profile;

            if (!_runtimeProfile.TryGet(out _colorAdjustments))
            {
                _colorAdjustments = _runtimeProfile.Add<ColorAdjustments>();
            }

            _colorAdjustments.active = true;
        }

        private void OnEnable()
        {
            ApplyBrightness(_settings.Brightness);
            _settings.BrightnessChanged += ApplyBrightness;
        }

        private void OnDisable()
        {
            _settings.BrightnessChanged -= ApplyBrightness;
            _colorAdjustments.postExposure.overrideState = false;
        }

        private void ApplyBrightness(float brightness)
        {
            float exposure = Mathf.Log(brightness, 2f);
            _colorAdjustments.postExposure.Override(exposure);
        }

        private void OnDestroy()
        {
            foreach (VolumeComponent component in _runtimeProfile.components)
            {
                Destroy(component);
            }

            Destroy(_runtimeProfile);
        }
    }
}