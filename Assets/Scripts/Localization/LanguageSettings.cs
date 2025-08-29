using System;
using UnityEngine;

namespace Localization
{
    [Serializable]
    public class LanguageSettings
    {
        public SystemLanguage LanguageEnum
        {
            get
            {
                if (Enum.TryParse(Language, out SystemLanguage parsed))
                {
                    return parsed;
                }

                return SystemLanguage.English;
            }
        }
        
        public string Language;
        
        private LanguageSettingOverrides _languageSettingOverrides;
        
        public LanguageSettingOverrides LanguageSettingOverrides
        {
            get
            {
                if (_languageSettingOverrides == null)
                {
                    var path = "Data/Localization/SettingsOverrides/Overrides";
                    _languageSettingOverrides = Resources.Load<LanguageSettingOverrides>(path);
                }

                return _languageSettingOverrides;
            }
        }
    }
}