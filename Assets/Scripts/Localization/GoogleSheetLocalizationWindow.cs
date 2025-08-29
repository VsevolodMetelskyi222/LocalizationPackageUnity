using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.EditorCoroutines.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace Localization
{
    public class GoogleSheetLocalizationWindow : EditorWindow
    {
        private const string JsonFileFormat = "json";
        private const string LocalizationURL = "https://docs.google.com/spreadsheets/d/e/2PACX-1vShsVEISmO3lH0hdv94CgQ37rsfmy4oR5ZJg-nG8DUcIDupthmkri5Onqo_PMeKuz2B7WSXXAvdKvjp";
        private const string LocalizationURLTsvBase = "https://docs.google.com/spreadsheets/d/e/2PACX-1vShsVEISmO3lH0hdv94CgQ37rsfmy4oR5ZJg-nG8DUcIDupthmkri5Onqo_PMeKuz2B7WSXXAvdKvjp/pub?gid={0}&&output=tsv";
        private const int FilenameFieldIndex = 0;
        private const int KeyFieldIndex = 2;
        private const int ValuesStartIndex = 3;
        private const char CellSplitCharacter = '\t';
        private const char RowSplitCharacter = '\n';
        private static List<LanguageFragment> _languageFragments;

        private int _fileId;
        private readonly Dictionary<int, string> _filesAndIds = new();
        private Vector2 _scrollPosition;
        private bool _isProcessing;

        [MenuItem("Tools/Localization/Google Sheet Localization")]
        private static void OpenWindow()
        {
            var window = GetWindow<GoogleSheetLocalizationWindow>();
            window.titleContent = new GUIContent("Localization");
            window.Show();
        }

        private void OnGUI()
        {
            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

            EditorGUILayout.Space(10);
            DrawHeader();
            EditorGUILayout.Space(10);
            DrawMainControls();
            EditorGUILayout.Space(10);

            EditorGUILayout.EndScrollView();

            if (_isProcessing)
            {
                EditorGUI.ProgressBar(new Rect(0, position.height - 20, position.width, 20), 0.5f, "Processing...");
            }
        }

        private void DrawHeader()
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUILayout.Label("Google Sheet Localization", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
        }

        private void DrawMainControls()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.LabelField("Current File:", GetCurrentFileName());

            EditorGUILayout.Space(5);

            EditorGUILayout.BeginHorizontal();
            GUI.enabled = !_isProcessing;
            if (GUILayout.Button("Download Localization"))
            {
                StartFullSync();
            }
            GUI.enabled = true;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
        }
        
        private string GetCurrentFileName()
        {
            return _filesAndIds.TryGetValue(_fileId, out var id) ? id : string.Empty;
        }

        private string GetFinalLink()
        {
            return string.Format(LocalizationURLTsvBase, _fileId);
        }

        // ===== One-Click Sync =====

        private void StartFullSync()
        {
            if (_isProcessing) return;
            _isProcessing = true;
            EditorCoroutineUtility.StartCoroutine(FullSyncCoroutine(), this);
        }

        private IEnumerator FullSyncCoroutine()
        {
            try
            {
                // 1) Load the file list
                yield return FetchFilesListOnly();

                if (_filesAndIds.Count == 0)
                {
                    Debug.LogError("No files found. Did you publish the sheet and set the correct key?");
                    yield break;
                }

                // 2) Download and process each tab
                int processed = 0;
                int total = _filesAndIds.Count;

                foreach (var file in _filesAndIds)
                {
                    _fileId = file.Key;

                    UnityWebRequest.ClearCookieCache();
                    var request = UnityWebRequest.Get(GetFinalLink());
                    yield return request.SendWebRequest();

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        ParseLocalization(request.downloadHandler.text);
                        Debug.LogWarning($"Processed: {_fileId} - {file.Value}");
                    }
                    else
                    {
                        Debug.LogError($"Failed to download sheet (gid={_fileId}): {request.error}");
                    }

                    processed++;
                    EditorUtility.DisplayProgressBar("Localization Sync", $"Processing {processed}/{total}", (float)processed / total);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                _isProcessing = false;
                Repaint();
            }
        }

        private IEnumerator FetchFilesListOnly()
        {
            Debug.Log("Loading list of files...");
            _filesAndIds.Clear();

            UnityWebRequest.ClearCookieCache();
            var request = UnityWebRequest.Get($"{LocalizationURL}/pub?output=tsv");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                var rows = request.downloadHandler.text.Split(RowSplitCharacter);
                foreach (var row in rows)
                {
                    var cells = row.Split(CellSplitCharacter);

                    if (cells.Length >= 2 && int.TryParse(cells[0], out int id))
                    {
                        _filesAndIds[id] = cells[1];
                        Debug.Log($"Discovered tab: {id} → {cells[1]}");
                    }
                }
                Debug.Log("Files loaded successfully");
            }
            else
            {
                Debug.LogError($"Failed to load files: {request.error}");
            }
        }

        // ===== Parsing & Saving =====

        private static void ParseLocalization(string text)
        {
            _languageFragments = new List<LanguageFragment>();
            var rows = text.Split(new[] { RowSplitCharacter }, StringSplitOptions.RemoveEmptyEntries);
            var pathToFile = string.Empty;

            for (int i = 0; i < rows.Length; i++)
            {
                var cells = rows[i].Split(CellSplitCharacter);

                if (i == 0) // first row = file path
                {
                    pathToFile = cells[FilenameFieldIndex];
                    continue;
                }

                if (i == 1) // header row = languages
                {
                    for (int j = ValuesStartIndex; j < cells.Length; j++)
                    {
                        var languageString = cells[j];
                        if (string.IsNullOrWhiteSpace(languageString)) continue;

                        var systemLanguage = (SystemLanguage)Enum.Parse(typeof(SystemLanguage), languageString);
                        var languageFragment = new LanguageFragment(new List<LanguageLine>(), systemLanguage);
                        var path = $"{pathToFile}_{systemLanguage}";
                        if (pathToFile.EndsWith("/")) path = $"{pathToFile}{systemLanguage}";

                        languageFragment.SetPathToFile(path);
                        languageFragment.SetGooglesSheetIndex(j);
                        _languageFragments.Add(languageFragment);
                    }
                }
                else
                {
                    for (int j = ValuesStartIndex; j < cells.Length; j++)
                    {
                        var key = cells[KeyFieldIndex].Trim();
                        var value = cells[j].Trim();
                        if (string.IsNullOrWhiteSpace(key)) continue;

                        var languageLine = new LanguageLine(key, value);
                        var languageFragment = _languageFragments.FirstOrDefault(frag => frag.GooglesSheetIndex == j);
                        if (languageFragment == null) continue;

                        languageFragment.AddLanguageLine(languageLine);
                    }
                }
            }

            foreach (var frag in _languageFragments)
            {
                var pathToRootDirectory = Directory.GetParent(frag.PathToFile)?.FullName;
                if (pathToRootDirectory != null && !Directory.Exists(pathToRootDirectory))
                {
                    Directory.CreateDirectory(pathToRootDirectory);
                }

                var savePath = $"{frag.PathToFile}.{JsonFileFormat}";
                frag.SetPathToFile(null);
                var json = JsonUtility.ToJson(frag, true).Replace(@"\\", @"\");
                File.WriteAllText(savePath, json);
                Debug.LogWarning($"Saved: {savePath}");
            }

            AssetDatabase.Refresh();
        }
    }
}