#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace NcbRoguelike
{
    [CustomEditor(typeof(NcbLocalizedTMP))]
    public class NcbLocalizedTMPEditor : UnityEditor.Editor
    {
        const string CSV_PATH = "Assets/NcbLocalization/Data/Resources/NcbLocalization.csv";

        SerializedProperty m_KeyProp;
        NcbLocalizationCSVParser.ParseResult? m_CachedCSV;
        string m_SearchFilter = "";
        bool m_ShowKeyPicker;

        void OnEnable()
        {
            m_KeyProp = serializedObject.FindProperty("m_LocalizationKey");
            LoadCSVCache();
        }

        void LoadCSVCache()
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(CSV_PATH);
            if (asset != null)
                m_CachedCSV = NcbLocalizationCSVParser.Parse(asset.text);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(m_KeyProp, new GUIContent("Localization Key"));

            string currentKey = m_KeyProp.stringValue;

            // Key picker button
            if (GUILayout.Button(m_ShowKeyPicker ? "Hide Key Picker" : "Browse Keys", EditorStyles.miniButton))
                m_ShowKeyPicker = !m_ShowKeyPicker;

            if (m_ShowKeyPicker && m_CachedCSV.HasValue)
            {
                DrawKeyPicker(m_CachedCSV.Value);
            }

            // Preview translations
            if (!string.IsNullOrEmpty(currentKey) && m_CachedCSV.HasValue)
            {
                var csv = m_CachedCSV.Value;
                if (csv.translations.TryGetValue(currentKey, out var langDict))
                {
                    EditorGUILayout.Space(4);
                    EditorGUILayout.LabelField("Preview", EditorStyles.boldLabel);
                    EditorGUI.indentLevel++;
                    foreach (var lang in csv.languages)
                    {
                        string val = langDict.ContainsKey(lang) ? langDict[lang] : "";
                        if (string.IsNullOrEmpty(val))
                        {
                            var prev = GUI.color;
                            GUI.color = new Color(1f, 0.5f, 0.5f);
                            EditorGUILayout.LabelField(lang, "(MISSING)", EditorStyles.miniLabel);
                            GUI.color = prev;
                        }
                        else
                        {
                            EditorGUILayout.LabelField(lang, val);
                        }
                    }
                    EditorGUI.indentLevel--;
                }
                else
                {
                    EditorGUILayout.HelpBox($"Key '{currentKey}' not found in CSV!", MessageType.Error);
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        void DrawKeyPicker(NcbLocalizationCSVParser.ParseResult csv)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            m_SearchFilter = EditorGUILayout.TextField("Search", m_SearchFilter);

            string filter = m_SearchFilter.ToLowerInvariant();
            int shown = 0;
            foreach (var key in csv.translations.Keys.OrderBy(k => k))
            {
                if (!string.IsNullOrEmpty(filter) && !key.ToLowerInvariant().Contains(filter))
                    continue;

                if (shown >= 30)
                {
                    EditorGUILayout.LabelField("... (type to filter)", EditorStyles.centeredGreyMiniLabel);
                    break;
                }

                string firstLangPreview = "";
                if (csv.languages.Count > 0 && csv.translations[key].TryGetValue(csv.languages[0], out var v))
                    firstLangPreview = v;

                string label = string.IsNullOrEmpty(firstLangPreview) ? key : $"{key}  →  {firstLangPreview}";
                if (GUILayout.Button(label, EditorStyles.miniButton))
                {
                    m_KeyProp.stringValue = key;
                    m_ShowKeyPicker = false;
                    serializedObject.ApplyModifiedProperties();
                }
                shown++;
            }
            EditorGUILayout.EndVertical();
        }
    }
}
#endif
