#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace NcbRoguelike
{
    /// <summary>
    /// Editor window: Window → Ncb → Localization Editor
    /// Table view of all translation keys, search/filter, missing-translation highlight.
    /// </summary>
    public class NcbLocalizationEditorWindow : EditorWindow
    {
        const string CSV_PATH = "Assets/NcbLocalization/Data/Resources/NcbLocalization.csv";

        List<string> m_Languages = new List<string>();
        List<RowData> m_Rows = new List<RowData>();
        string m_SearchFilter = "";
        Vector2 m_ScrollPos;
        bool m_Dirty;

        struct RowData
        {
            public string key;
            public Dictionary<string, string> values;
        }

        [MenuItem("Window/Ncb/Localization Editor")]
        static void Open()
        {
            var win = GetWindow<NcbLocalizationEditorWindow>("Ncb Localization");
            win.minSize = new Vector2(700, 400);
            win.LoadCSV();
        }

        void OnEnable()
        {
            LoadCSV();
        }

        void LoadCSV()
        {
            m_Rows.Clear();
            m_Languages.Clear();
            m_Dirty = false;

            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(CSV_PATH);
            if (asset == null)
            {
                Debug.LogWarning($"[NcbLocalization Editor] CSV not found at {CSV_PATH}");
                return;
            }

            var parsed = NcbLocalizationCSVParser.Parse(asset.text);
            m_Languages = parsed.languages;

            foreach (var kvp in parsed.translations)
            {
                m_Rows.Add(new RowData { key = kvp.Key, values = kvp.Value });
            }

            m_Rows.Sort((a, b) => string.Compare(a.key, b.key, System.StringComparison.Ordinal));
        }

        void OnGUI()
        {
            DrawToolbar();
            DrawTable();
        }

        void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Button("Reload", EditorStyles.toolbarButton, GUILayout.Width(60)))
                LoadCSV();

            if (GUILayout.Button("Save", EditorStyles.toolbarButton, GUILayout.Width(50)))
                SaveCSV();

            if (GUILayout.Button("+ Key", EditorStyles.toolbarButton, GUILayout.Width(50)))
                AddNewKey();

            if (GUILayout.Button("Open CSV", EditorStyles.toolbarButton, GUILayout.Width(70)))
                EditorUtility.RevealInFinder(CSV_PATH);

            GUILayout.Space(10);
            GUILayout.Label("Search:", GUILayout.Width(50));
            m_SearchFilter = EditorGUILayout.TextField(m_SearchFilter, EditorStyles.toolbarSearchField);

            if (GUILayout.Button("X", EditorStyles.toolbarButton, GUILayout.Width(20)))
                m_SearchFilter = "";

            GUILayout.Space(10);

            int totalKeys = m_Rows.Count;
            int missingCount = CountMissing();
            var style = missingCount > 0 ? new GUIStyle(EditorStyles.toolbarButton) { normal = { textColor = Color.red } } : EditorStyles.toolbarButton;
            GUILayout.Label($"Keys: {totalKeys}  |  Missing: {missingCount}", style);

            if (m_Dirty)
            {
                var dirtyStyle = new GUIStyle(EditorStyles.toolbarButton) { normal = { textColor = new Color(1f, 0.5f, 0f) } };
                GUILayout.Label("* Unsaved", dirtyStyle, GUILayout.Width(70));
            }

            EditorGUILayout.EndHorizontal();
        }

        void DrawTable()
        {
            if (m_Languages.Count == 0)
            {
                EditorGUILayout.HelpBox("No CSV loaded or no languages found.", MessageType.Warning);
                return;
            }

            // Header
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Key", EditorStyles.boldLabel, GUILayout.Width(200));
            foreach (var lang in m_Languages)
                GUILayout.Label(lang, EditorStyles.boldLabel, GUILayout.MinWidth(150));
            GUILayout.Label("", GUILayout.Width(30)); // delete col
            EditorGUILayout.EndHorizontal();

            DrawSeparator();

            m_ScrollPos = EditorGUILayout.BeginScrollView(m_ScrollPos);

            string filter = m_SearchFilter.ToLowerInvariant();
            int deleteIndex = -1;

            for (int i = 0; i < m_Rows.Count; i++)
            {
                var row = m_Rows[i];

                if (!string.IsNullOrEmpty(filter))
                {
                    bool match = row.key.ToLowerInvariant().Contains(filter);
                    if (!match)
                    {
                        foreach (var v in row.values.Values)
                        {
                            if (v != null && v.ToLowerInvariant().Contains(filter))
                            { match = true; break; }
                        }
                    }
                    if (!match) continue;
                }

                EditorGUILayout.BeginHorizontal();

                // Key
                string newKey = EditorGUILayout.TextField(row.key, GUILayout.Width(200));
                if (newKey != row.key)
                {
                    row.key = newKey;
                    m_Rows[i] = row;
                    m_Dirty = true;
                }

                // Language values
                foreach (var lang in m_Languages)
                {
                    string oldVal = row.values.ContainsKey(lang) ? row.values[lang] : "";
                    bool isMissing = string.IsNullOrEmpty(oldVal);

                    if (isMissing)
                    {
                        var prevBg = GUI.backgroundColor;
                        GUI.backgroundColor = new Color(1f, 0.6f, 0.6f);
                        string newVal = EditorGUILayout.TextField(oldVal, GUILayout.MinWidth(150));
                        GUI.backgroundColor = prevBg;
                        if (newVal != oldVal) { row.values[lang] = newVal; m_Rows[i] = row; m_Dirty = true; }
                    }
                    else
                    {
                        string newVal = EditorGUILayout.TextField(oldVal, GUILayout.MinWidth(150));
                        if (newVal != oldVal) { row.values[lang] = newVal; m_Rows[i] = row; m_Dirty = true; }
                    }
                }

                if (GUILayout.Button("X", GUILayout.Width(25)))
                    deleteIndex = i;

                EditorGUILayout.EndHorizontal();
            }

            if (deleteIndex >= 0)
            {
                m_Rows.RemoveAt(deleteIndex);
                m_Dirty = true;
            }

            EditorGUILayout.EndScrollView();
        }

        void AddNewKey()
        {
            var newRow = new RowData
            {
                key = "new.key",
                values = new Dictionary<string, string>()
            };
            foreach (var lang in m_Languages)
                newRow.values[lang] = "";
            m_Rows.Add(newRow);
            m_Dirty = true;
        }

        void SaveCSV()
        {
            var sb = new System.Text.StringBuilder();

            // Header
            sb.Append("key");
            foreach (var lang in m_Languages)
                sb.Append(",").Append(lang);
            sb.AppendLine();

            // Rows
            foreach (var row in m_Rows)
            {
                sb.Append(EscapeCSV(row.key));
                foreach (var lang in m_Languages)
                {
                    string val = row.values.ContainsKey(lang) ? row.values[lang] : "";
                    sb.Append(",").Append(EscapeCSV(val));
                }
                sb.AppendLine();
            }

            File.WriteAllText(CSV_PATH, sb.ToString(), System.Text.Encoding.UTF8);
            AssetDatabase.Refresh();
            m_Dirty = false;
            Debug.Log($"[NcbLocalization Editor] Saved {m_Rows.Count} keys to {CSV_PATH}");
        }

        static string EscapeCSV(string field)
        {
            if (string.IsNullOrEmpty(field)) return "";
            bool needQuote = field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("<");
            if (!needQuote) return field;
            return "\"" + field.Replace("\"", "\"\"") + "\"";
        }

        int CountMissing()
        {
            int count = 0;
            foreach (var row in m_Rows)
            {
                foreach (var lang in m_Languages)
                {
                    if (!row.values.ContainsKey(lang) || string.IsNullOrEmpty(row.values[lang]))
                        count++;
                }
            }
            return count;
        }

        static void DrawSeparator()
        {
            var rect = EditorGUILayout.GetControlRect(false, 1);
            EditorGUI.DrawRect(rect, new Color(0.5f, 0.5f, 0.5f, 0.5f));
        }
    }
}
#endif
