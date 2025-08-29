using System;
using UnityEngine;

namespace Localization
{
    [Serializable]
    public class MaterialAlternativeItem
    {
        [SerializeField] private SystemLanguage language;
        [SerializeField] private Material material;

        public SystemLanguage Language => language;
        public Material Material => material;
    }
}