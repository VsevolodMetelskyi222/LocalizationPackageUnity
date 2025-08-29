using TMPro;
using UnityEngine;

namespace Localization
{
    public class TMProFontController : MonoBehaviour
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

        private void OnEnable()
        {
            RefreshFont();
            LocalizationProvider.OnLocalizationChangedEvent += RefreshFont;
        }

        private void OnDisable()
        {
            LocalizationProvider.OnLocalizationChangedEvent -= RefreshFont;
        }

        private void RefreshFont()
        {
            LocalizationProvider.GetFontAndMaterial(Text.font, Text.fontSharedMaterial, out TMP_FontAsset fontOverride, out Material materialOverride);

            Text.font = fontOverride;
            Text.fontMaterial = materialOverride;
            Text.UpdateFontAsset();
        }
        
        private void Reset()
        {
            text = GetComponentInChildren<TextMeshProUGUI>();
        }
    }
}