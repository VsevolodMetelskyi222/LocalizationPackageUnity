using System;
using System.Collections.Generic;
using UnityEngine;

namespace Localization
{
    [Serializable]
    public class LanguageFragment
    {
        [NonSerialized] public int GooglesSheetIndex;
        [NonSerialized] public string PathToFile;
        public List<LanguageLine> Lines;
        public SystemLanguage SystemLanguage;

        public LanguageFragment() {}

        public LanguageFragment(List<LanguageLine> lines, SystemLanguage systemLanguage)
        {
            Lines = lines;
            SystemLanguage = systemLanguage;
        }

        public void AddLanguageLine(LanguageLine line)
        {
            Lines.Add(line);
        }
        
        public void SetPathToFile(string pathToFile)
        {
            PathToFile = pathToFile;
        }
        
        public void SetGooglesSheetIndex(int index)
        {
            GooglesSheetIndex = index;
        }
    }
}
