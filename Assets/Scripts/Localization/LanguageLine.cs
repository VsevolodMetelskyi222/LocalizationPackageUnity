using System;

namespace Localization
{
    [Serializable]
    public class LanguageLine
    {
        public string Key;
        public string Value;

        public LanguageLine(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}
