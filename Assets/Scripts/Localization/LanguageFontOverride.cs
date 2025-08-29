using System;
using TMPro;
using UnityEngine;

namespace Localization
{
    [Serializable]
    public class LanguageFontOverride
    {
        [SerializeField] private FontAlternatives[] fontAlternatives;
        [SerializeField] private MaterialAlternatives[] materialAlternatives;

        public TMP_FontAsset GetFontOverride(TMP_FontAsset originalFont, SystemLanguage language)
        {
            for (int i = 0; i < fontAlternatives.Length; i++)
            {
                var hadAnAlternative = fontAlternatives[i].TryGetFontAlternativeForLanguage(originalFont, language, out TMP_FontAsset newFont);
                
                if (hadAnAlternative)
                {
                    return newFont;
                }
            }

            return originalFont;
        }
        
        public Material GetMaterialOverride(Material originalMaterial, SystemLanguage language)
        {
            for (int i = 0; i < materialAlternatives.Length; i++)
            {
                var hadAnAlternative = materialAlternatives[i].TryGetMaterialAlternativeForLanguage(originalMaterial, language, out Material newMaterial);
                
                if (hadAnAlternative)
                {
                    return newMaterial;
                }
            }

            return originalMaterial;
        }
    }
}