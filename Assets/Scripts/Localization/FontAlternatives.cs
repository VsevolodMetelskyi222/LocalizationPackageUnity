using System;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Localization
{
    [Serializable]
    public class FontAlternatives
    {
        [SerializeField] private FontAlternativeItem[] fontAssets;

        private bool HasFontAsset(TMP_FontAsset fontAsset)
        {
            return fontAssets.Any(asset => asset.FontAsset == fontAsset);
        }

        public bool TryGetFontAlternativeForLanguage(TMP_FontAsset originalFont, SystemLanguage language, out TMP_FontAsset alternativeFont)
        {
            var hasFontAsset = HasFontAsset(originalFont);

            if (!hasFontAsset)
            {
                alternativeFont = originalFont;
                return false;
            }
            
            for (int i = 0; i < fontAssets.Length; i++)
            {
                if (fontAssets[i].Language == language)
                {
                    alternativeFont = fontAssets[i].FontAsset;
                    return true;
                }
            }

            alternativeFont = originalFont;
            return false;
        }
    }
}