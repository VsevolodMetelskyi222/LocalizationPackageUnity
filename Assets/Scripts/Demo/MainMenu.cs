using Localization;
using UnityEngine;
using UnityEngine.UI;

namespace Demo
{
    public class MainMenu : BaseMenu
    {
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button exitButton;
        
        protected override void OnShow()
        {
            base.OnShow();
            
            settingsButton.onClick.AddListener(OnSettingsButtonClicked);
            creditsButton.onClick.AddListener(OnCreditsButtonClicked);
            exitButton.onClick.AddListener(OnExitButtonClicked);
            
            LocalizationProvider.LoadFragmentForCurrentLanguageIfNotLoaded(LocalizationKeys.MAIN_MENU_LOCALIZATION_FOLDER);
        }

        private void OnSettingsButtonClicked()
        {
            MenuRoot.Instance.ShowSettings();
        }
        
        private void OnCreditsButtonClicked()
        {
            MenuRoot.Instance.ShowCredits();
        }
        
        private void OnExitButtonClicked()
        {
            Application.Quit();
        }
        
        protected override void OnHide()
        {
            base.OnHide();
            
            settingsButton.onClick.RemoveListener(OnSettingsButtonClicked);
            creditsButton.onClick.RemoveListener(OnCreditsButtonClicked);
            exitButton.onClick.RemoveListener(OnExitButtonClicked);
            
            LocalizationProvider.RemoveLanguageFragment(LocalizationKeys.MAIN_MENU_LOCALIZATION_FOLDER);
        }
    }
}