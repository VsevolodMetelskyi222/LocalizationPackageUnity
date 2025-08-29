using TMPro;
using UnityEngine;

namespace Localization
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    [RequireComponent(typeof(TMProFontController))]
    public abstract class BaseTmProLocalizer : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI text;

        private TextMeshProUGUI Text
        {
            get
            {
                if (text == null)
                {
                    text = GetComponentInChildren<TextMeshProUGUI>();
                }

                return text;
            }
        }
        
        private string displayText => GetTranslatedString();
        private void OnEnable()
        {
            Translate();
            LocalizationProvider.OnLocalizationChangedEvent += Translate;
        }

        private void OnDisable()
        {
            LocalizationProvider.OnLocalizationChangedEvent -= Translate;
        }

        protected void Translate()
        {
            Text.text = GetTranslatedString();
        }

        protected abstract string GetTranslatedString();
        
        private void Reset()
        {
            text = GetComponentInChildren<TextMeshProUGUI>();
        }
    }
}