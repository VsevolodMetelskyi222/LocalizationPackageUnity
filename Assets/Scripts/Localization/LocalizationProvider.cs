using System;
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using SystemLanguage = UnityEngine.SystemLanguage;

#pragma warning disable CS0649

namespace Localization
{
    public static class LocalizationProvider
    {
        public static event Action OnLocalizationChangedEvent;

        private const string LocalizationPath = "Data/Localization/";
        public static Language CurrentLanguage { get; private set; }
        public static LanguageSettings CurrentSettings => LocalizationSettings.GetSettingsBySystemLanguage(CurrentLanguage.SystemLanguage);
        public static LocalizationSettings LocalizationSettings { get; private set; }
        
        public static string GetStringFormat(string key, params object[] args)
        {
            var value = GetStringForCurrentLanguage(key);
            return string.Format(value, args);
        }
        
        public static string GetString(string key)
        {
            if (CurrentLanguage == null)
            {
                return KeyNotFoundString(key);
            }
            return GetStringForCurrentLanguage(key);
        }

        private static string GetStringForCurrentLanguage(string key)
        {
            key = key.ToUpper();

            var keyNotfound = KeyNotFoundString(key);

            if (CurrentLanguage == null)
            {
                return keyNotfound;
            }

            if (string.IsNullOrWhiteSpace(key))
            {
                return keyNotfound;
            }

            if (!CurrentLanguage.ContainsKey(key))
            {
                return keyNotfound;
            }

            if (string.IsNullOrWhiteSpace(CurrentLanguage[key]))
            {
                return keyNotfound;
            }
            
            var stringBuilder = new StringBuilder(CurrentLanguage[key]);
            return stringBuilder.ToString();
        }

        private static string KeyNotFoundString(string key)
        {
            return $"<<{key}>>";
        }

        public static void GetFontAndMaterial(TMP_FontAsset originalFontAsset, Material originalFontMaterial, out TMP_FontAsset fontAsset, out Material material)
        {
            GetFontAndMaterialForLanguage(CurrentLanguage.SystemLanguage, originalFontAsset, originalFontMaterial, out fontAsset, out material);
        }
        
        public static void GetFontAndMaterialForLanguage(SystemLanguage language, TMP_FontAsset originalFontAsset, Material originalFontMaterial, out TMP_FontAsset fontAsset, out Material material)
        {
            var currentLanguageSettings = LocalizationSettings.GetSettingsBySystemLanguage(language);
            currentLanguageSettings.LanguageSettingOverrides.GetFontAssetAndMaterialOverrides(originalFontAsset, originalFontMaterial, language, out fontAsset, out material);
        }

        public static void LoadBasicLocalizationFragment(SystemLanguage systemLanguage)
        {
            var pathToBasicFragment = GetPathToBasicLanguageFile(systemLanguage);
            LoadFragmentIfNotLoaded(pathToBasicFragment);
        }
        
        public static void LoadLanguage(SystemLanguage systemLanguage)
        {
            if(CurrentLanguage == null || CurrentLanguage.LanguageFragments.Count == 0)
            {
                CurrentLanguage = new Language(systemLanguage);
                LoadBasicLocalizationFragment(systemLanguage);
            }
            else
            {
                var languageFragments = CurrentLanguage.LanguageFragments;
                var pathsToFile = languageFragments.Select(frag => frag.PathToFile).ToArray();
                var previousLanguage = CurrentLanguage.SystemLanguage.ToString();
                CurrentLanguage.SetSystemLanguage(systemLanguage);
                CurrentLanguage.RemoveAllLanguageFragments();

                for (int i = 0; i < pathsToFile.Length; i++)
                {
                    var pathWithoutPrefix = pathsToFile[i].Substring(0, pathsToFile[i].Length - previousLanguage.Length);
                    var newPath = pathWithoutPrefix + systemLanguage;
                    AdditiveLoadLanguageFile(newPath);
                }
            }

            OnLocalizationChangedEvent?.Invoke();
        }
        
        public static bool LoadFragmentForCurrentLanguageIfNotLoaded(string path)
        {
            var isAlreadyLoaded = CurrentLanguage.HasFragmentLoaded(path);

            if (isAlreadyLoaded)
            {
                return false;
            }
            
            var lastFolder = Path.GetFileName(path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));

            path += $"\\{lastFolder}_{CurrentLanguage.SystemLanguage}";
            
            var wasLoaded = TryLoadLanguageFragment(path, out LanguageFragment languageFragment);
            if (wasLoaded)
            {
                CurrentLanguage.AddLanguageFragment(languageFragment);
                OnLocalizationChangedEvent?.Invoke();
            }
            return wasLoaded;
        }

        public static bool LoadFragmentIfNotLoaded(string path)
        {
            var isAlreadyLoaded = CurrentLanguage.HasFragmentLoaded(path);
            return !isAlreadyLoaded && AdditiveLoadLanguageFile(path);
        }

        public static bool AdditiveLoadLanguageFile(string path)
        {
            var wasLoaded = TryLoadLanguageFragment(path, out LanguageFragment languageFragment);
            if (wasLoaded)
            {
                CurrentLanguage.AddLanguageFragment(languageFragment);
                OnLocalizationChangedEvent?.Invoke();
            }
            return wasLoaded;
        }
        
        public static void RemoveAllLanguageFragments()
        {
            for (int i = 0; i < CurrentLanguage.LanguageFragments.Count; i++)
            {
                RemoveLanguageFragment(CurrentLanguage.LanguageFragments[i].PathToFile);
            }
        }

        public static void RemoveLanguageFragment(string path)
        {
            CurrentLanguage.RemoveLanguageFragment(path);
        }

        private static bool TryLoadLanguageFragment(string path, out LanguageFragment languageFragment)
        {
            try
            {
                var languageFragmentFile = Resources.Load<TextAsset>(path);

                if (!languageFragmentFile)
                {
                    languageFragment = null;
                    return false;
                }
                
                var languageFragmentJson = languageFragmentFile.text;
                languageFragment = JsonUtility.FromJson<LanguageFragment>(languageFragmentJson);
                languageFragment.SetPathToFile(path);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }

            languageFragment = null;
            return false;
        }
        
        public static string GetPathToBasicLanguageFile(SystemLanguage systemLanguage)
        {
            return Path.Combine(LocalizationPath, systemLanguage.ToString());
        }

        public static void LoadLocalizationSettings()
        {
            var generalFilePath = LocalizationPath + "Languages";
            var file = Resources.Load<TextAsset>(generalFilePath);
            LocalizationSettings = JsonUtility.FromJson<LocalizationSettings>(file.text);
        }
    }
}