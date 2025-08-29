using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Localization
{
    [Serializable]
    public class Language
    {
        private List<LanguageFragment> _languageFragments;
        public SystemLanguage SystemLanguage;

        public string this[string key] => GetLine(key).Value;
        public List<LanguageFragment> LanguageFragments => _languageFragments;

        public Language(SystemLanguage systemLanguage, params LanguageFragment[] languageFragments)
        {
            SystemLanguage = systemLanguage;
            _languageFragments = languageFragments.ToList();
        }

        public void SetSystemLanguage(SystemLanguage systemLanguage)
        {
            SystemLanguage = systemLanguage;
        }
        
        private LanguageLine GetLine(string key)
        {
            for (int i = 0; i < _languageFragments.Count; i++)
            {
                var line = _languageFragments[i].Lines.FirstOrDefault(l => string.Equals(key, l.Key, StringComparison.OrdinalIgnoreCase));

                if (line != null)
                {
                    return line;
                }
            }

            return null;
        }

        public void AddLanguageFragment(LanguageFragment languageFragment)
        {
            if (!HasFragmentLoaded(languageFragment.PathToFile))
            {
                _languageFragments.Add(languageFragment);
            }
        }

        public bool HasFragmentLoaded(string path)
        {
            for (int i = 0; i < _languageFragments.Count; i++)
            {
                if (string.Equals(_languageFragments[i].PathToFile, path, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public void RemoveLanguageFragment(string pathToLanguageFragmentFile)
        {
            pathToLanguageFragmentFile = pathToLanguageFragmentFile.ToLower();

            for (int i = 0; i < _languageFragments.Count; i++)
            {
                if (string.Equals(_languageFragments[i].PathToFile, pathToLanguageFragmentFile, StringComparison.CurrentCultureIgnoreCase))
                {
                    _languageFragments.RemoveAt(i);
                    break;
                }
            }
        }

        public void RemoveAllLanguageFragments()
        {
            _languageFragments.Clear();
        }
        
        public bool ContainsKey(string key)
        {
            return GetLine(key) != null;
        }
    }
}