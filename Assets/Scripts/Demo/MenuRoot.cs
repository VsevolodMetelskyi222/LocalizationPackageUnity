using UnityEngine;

namespace Demo
{
    public class MenuRoot : MonoBehaviour
    {
        public static MenuRoot Instance { get; private set; }

        [SerializeField] private MainMenu mainMenu;
        [SerializeField] private SettingsMenu settingsMenu;
        [SerializeField] private CreditsMenu creditsMenu;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            ShowMainMenu();
        }
        
        public void ShowMainMenu()
        {
            mainMenu.Show();
            settingsMenu.Hide();
            creditsMenu.Hide();
        }

        public void ShowSettings()
        {
            mainMenu.Hide();
            settingsMenu.Show();
            creditsMenu.Hide();
        }

        public void ShowCredits()
        {
            mainMenu.Hide();
            settingsMenu.Hide();
            creditsMenu.Show();
        }
    }
}