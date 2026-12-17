using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GunSuprise.UI
{
    public sealed class LanguageDropdownView : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown _dropdown;
        private readonly List<Locale> _locales = new List<Locale>();

        private void OnEnable()
        {
            _dropdown.interactable = false;
            StartCoroutine(Initialize());
        }

        private IEnumerator Initialize()
        {
            yield return LocalizationSettings.InitializationOperation;

            _locales.Clear();
            _locales.AddRange(LocalizationSettings.AvailableLocales.Locales);

            var options = new List<TMP_Dropdown.OptionData>(_locales.Count);

            foreach (Locale locale in _locales)
            {
                options.Add(new TMP_Dropdown.OptionData(GetDisplayName(locale)));
            }

            _dropdown.ClearOptions();
            _dropdown.AddOptions(options);

            UpdateSelection(LocalizationSettings.SelectedLocale);

            _dropdown.onValueChanged.AddListener(OnLanguageChanged);
            LocalizationSettings.SelectedLocaleChanged += UpdateSelection;

            _dropdown.interactable = _locales.Count > 1;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            _dropdown.onValueChanged.RemoveListener(OnLanguageChanged);
            LocalizationSettings.SelectedLocaleChanged -= UpdateSelection;
        }

        private void OnLanguageChanged(int index)
        {
            LocalizationSettings.SelectedLocale = _locales[index];
            PlayerPrefs.Save();
        }

        private void UpdateSelection(Locale locale)
        {
            _dropdown.SetValueWithoutNotify(_locales.IndexOf(locale));
        }

        private static string GetDisplayName(Locale locale)
        {
            switch (locale.Identifier.Code)
            {
                case "ru":
                    return "Русский";

                case "en":
                    return "English";

                default:
                    return locale.LocaleName;
            }
        }
    }
}