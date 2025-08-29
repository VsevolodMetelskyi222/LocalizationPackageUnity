using System;
using TMPro;
using UnityEngine;

namespace Localization
{
    [Serializable]
    public class FontAlternativeItem
    {
        [SerializeField] private SystemLanguage language;
        [SerializeField] private TMP_FontAsset fontAsset;

        public SystemLanguage Language => language;
        public TMP_FontAsset FontAsset => fontAsset;
    }
}