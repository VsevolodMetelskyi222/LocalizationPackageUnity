using Localization;
using UnityEngine;
using UnityEngine.UI;

namespace Demo
{
    public class CreditsMenu : BaseMenu
    {
        [SerializeField] private Button backButton;
        
        protected override void OnShow()
        {
            base.OnShow();
            
            backButton.onClick.AddListener(OnBackButtonClicked);
            
            LocalizationProvider.LoadFragmentForCurrentLanguageIfNotLoaded(LocalizationKeys.CREDITS_MENU_LOCALIZATION_FOLDER);
        }
        
        private void OnBackButtonClicked()
        {
            MenuRoot.Instance.ShowMainMenu();
        }
        
        protected override void OnHide()
        {
            base.OnHide();
            
            backButton.onClick.RemoveListener(OnBackButtonClicked);
            
            LocalizationProvider.RemoveLanguageFragment(LocalizationKeys.CREDITS_MENU_LOCALIZATION_FOLDER);
        }
    }
}