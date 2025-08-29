using System;
using System.Linq;
using Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Demo
{
    public class SettingsMenu : BaseMenu
    {
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Dropdown languagesDropdown;
        
        protected override void OnShow()
        {
            base.OnShow();
            
            languagesDropdown.onValueChanged.AddListener(OnLanguagesDropdownValueChanged);
            
            backButton.onClick.AddListener(OnBackButtonClicked);

            InitializeLanguagesDropdown();
            
            LocalizationProvider.LoadFragmentForCurrentLanguageIfNotLoaded(LocalizationKeys.SETTINGS_MENU_LOCALIZATION_FOLDER);
        }

        private void InitializeLanguagesDropdown()
        {
            var availableLanguages = GetAvailableLanguages();
            var options = availableLanguages.Select(l => new TMP_Dropdown.OptionData(l.ToString()));
            languagesDropdown.options = options.ToList();
            
            var currentSelectedLanguageIndex = Array.IndexOf(availableLanguages, LocalizationProvider.CurrentLanguage.SystemLanguage);
            languagesDropdown.SetValueWithoutNotify(currentSelectedLanguageIndex);
        }

        private SystemLanguage[] GetAvailableLanguages()
        {
            return LocalizationProvider.LocalizationSettings.LanguageSettings.Select(l => l.LanguageEnum).ToArray();
        }

        private void OnLanguagesDropdownValueChanged(int value)
        {
            var availableLanguages = GetAvailableLanguages();
            LocalizationProvider.LoadLanguage(availableLanguages[value]);
        }

        private void OnBackButtonClicked()
        {
            MenuRoot.Instance.ShowMainMenu();
        }
        
        protected override void OnHide()
        {
            base.OnHide();
            
            backButton.onClick.RemoveListener(OnBackButtonClicked);
            
            languagesDropdown.onValueChanged.RemoveListener(OnLanguagesDropdownValueChanged);
            
            LocalizationProvider.RemoveLanguageFragment(LocalizationKeys.SETTINGS_MENU_LOCALIZATION_FOLDER);
        }
    }
}