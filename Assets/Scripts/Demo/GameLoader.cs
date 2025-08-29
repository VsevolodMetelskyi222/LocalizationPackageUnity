using Localization;
using UnityEngine;

namespace Demo
{
    public class GameLoader : MonoBehaviour
    {
        [SerializeField] private MenuRoot menuRoot;
        
        private void Awake()
        {
            LocalizationProvider.LoadLanguage(SystemLanguage.Japanese);
            LocalizationProvider.LoadLocalizationSettings();
            menuRoot.gameObject.SetActive(true);
        }
    }
}