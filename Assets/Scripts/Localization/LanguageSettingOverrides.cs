using System;
using TMPro;
using UnityEngine;

namespace Localization
{
    [Serializable, CreateAssetMenu(menuName = "ScriptableObjects/Localization/WordSplitters/LanguageSettingOverrides", fileName = nameof(LanguageSettingOverrides))]
    public class LanguageSettingOverrides : ScriptableObject
    {
        [SerializeField] private LanguageFontOverride fontOverride;

        public void GetFontAssetAndMaterialOverrides(TMP_FontAsset originalFontAsset, Material originalFontMaterial, SystemLanguage language, out TMP_FontAsset fontAsset, out Material material)
        {
            fontAsset = fontOverride.GetFontOverride(originalFontAsset, language);
            material = fontOverride.GetMaterialOverride(originalFontMaterial, language);
        }
    }
}