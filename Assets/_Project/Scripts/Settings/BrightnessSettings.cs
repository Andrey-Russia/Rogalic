using System;
using UnityEngine;

namespace GunSuprise.Settings
{
    public sealed class BrightnessSettings : MonoBehaviour
    {
        private const string BrightnessKey = "Settings.Brightness";

        public event Action<float> BrightnessChanged;

        public float Brightness => Mathf.Clamp(PlayerPrefs.GetFloat(BrightnessKey, 1f), 0.5f, 1.5f);

        public void SetBrightness(float brightness)
        {
            brightness = Mathf.Clamp(brightness, 0.5f, 1.5f);

            PlayerPrefs.SetFloat(BrightnessKey, brightness);
         
            BrightnessChanged?.Invoke(brightness);
        }

        public void Save()
        {
            PlayerPrefs.Save();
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