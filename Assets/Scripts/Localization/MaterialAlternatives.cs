using System;
using System.Linq;
using UnityEngine;

namespace Localization
{
    [Serializable]
    public class MaterialAlternatives
    {
        [SerializeField] private MaterialAlternativeItem[] materials;

        private bool HasFontMaterialAsset(Material material)
        {
            return materials.Any(asset => asset.Material == material);
        }

        public bool TryGetMaterialAlternativeForLanguage(Material originalFont, SystemLanguage language, out Material alternativeFont)
        {
            var hasFontAsset = HasFontMaterialAsset(originalFont);

            if (!hasFontAsset)
            {
                alternativeFont = originalFont;
                return false;
            }
            
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i].Language == language)
                {
                    alternativeFont = materials[i].Material;
                    return true;
                }
            }

            alternativeFont = originalFont;
            return false;
        }
    }
}