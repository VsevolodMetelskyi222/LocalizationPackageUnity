using System;
using UnityEngine;

namespace Localization
{
    [Serializable]
    public class LocalizationSettings
    {
        public LanguageSettings[] LanguageSettings;

        public LanguageSettings GetSettingsBySystemLanguage(SystemLanguage systemLanguage)
        {
            for (int i = 0; i < LanguageSettings.Length; i++)
            {
                if (LanguageSettings[i].LanguageEnum == systemLanguage)
                {
                    return LanguageSettings[i];
                }
            }

            return null;
        }
    }
}