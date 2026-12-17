using UnityEngine;
using UnityEngine.Audio;

namespace GunSuprise.Audio
{
    public sealed class AudioSettings : MonoBehaviour
    {
        [SerializeField] private AudioMixer _audioMixer;

        private const string VolumeKey = "Settings.MasterVolume";
        private const string MixerParameter = "MasterVolume";
        private const float MinimumDecibels = -80f;

        private bool _isReady;
        private bool _hasUnsavedChanges;

        public float Volume => Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));

        private void Start()
        {
            _isReady = true;
            ApplyVolume(Volume);
        }

        public void SetVolume(float volume)
        {
            volume = Mathf.Clamp01(volume);

            PlayerPrefs.SetFloat(VolumeKey, volume);
            _hasUnsavedChanges = true;

            if (_isReady)
            {
                ApplyVolume(volume);
            }
        }

        public void Save()
        {
            PlayerPrefs.Save();
            _hasUnsavedChanges = false;
        }

        private void ApplyVolume(float volume)
        {
            float decibels = volume <= 0.0001f ? MinimumDecibels : 20f * Mathf.Log10(volume);

            _audioMixer.SetFloat(MixerParameter, decibels);
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused)
            {
                Save();
            }
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        private void OnDestroy()
        {
            Save();
        }
    }
}