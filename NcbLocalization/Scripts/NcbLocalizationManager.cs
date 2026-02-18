using System;
using System.Collections.Generic;
using UnityEngine;

namespace NcbRoguelike
{
    /// <summary>
    /// Localization singleton — loads CSV from Resources, provides Get(key) API,
    /// fires OnLanguageChanged for all NcbLocalizedTMP subscribers.
    /// </summary>
    [DefaultExecutionOrder(-99)]
    public class NcbLocalizationManager : MonoBehaviour
    {
        public static NcbLocalizationManager Instance { get; private set; }

        const string CSV_RESOURCE_NAME = "NcbLocalization";
        const string DEFAULT_LANGUAGE = "en";

        public event Action<string> OnLanguageChanged;

        public string CurrentLanguage => m_CurrentLanguage;
        public IReadOnlyList<string> AvailableLanguages => m_AvailableLanguages;
        public int EntryCount => m_Translations?.Count ?? 0;

        [SerializeField] bool m_DontDestroyOnLoad = true;

        string m_CurrentLanguage = DEFAULT_LANGUAGE;
        List<string> m_AvailableLanguages = new List<string>();
        Dictionary<string, Dictionary<string, string>> m_Translations;

        // ───────── lifecycle ─────────

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (m_DontDestroyOnLoad)
                DontDestroyOnLoad(gameObject);

            LoadCSV();
            LoadSavedLanguage();
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        // ───────── public API ─────────

        /// <summary>Get translated string for current language. Returns key itself if missing.</summary>
        public string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;

            if (m_Translations != null && m_Translations.TryGetValue(key, out var langDict))
            {
                if (langDict.TryGetValue(m_CurrentLanguage, out string val) && !string.IsNullOrEmpty(val))
                    return val;

                // Fallback to default language
                if (m_CurrentLanguage != DEFAULT_LANGUAGE &&
                    langDict.TryGetValue(DEFAULT_LANGUAGE, out string fallback) && !string.IsNullOrEmpty(fallback))
                    return fallback;
            }

            return key;
        }

        /// <summary>Get translated string with string.Format args.</summary>
        public string Get(string key, params object[] args)
        {
            string raw = Get(key);
            if (args == null || args.Length == 0) return raw;

            try
            {
                return string.Format(raw, args);
            }
            catch (FormatException)
            {
                Debug.LogWarning($"[NcbLocalization] Format error for key='{key}', raw='{raw}'");
                return raw;
            }
        }

        /// <summary>Switch language and broadcast to all listeners.</summary>
        public void SetLanguage(string langCode)
        {
            if (string.IsNullOrEmpty(langCode) || langCode == m_CurrentLanguage) return;

            if (!m_AvailableLanguages.Contains(langCode))
            {
                Debug.LogWarning($"[NcbLocalization] Language '{langCode}' not found in CSV. Available: {string.Join(", ", m_AvailableLanguages)}");
                return;
            }

            m_CurrentLanguage = langCode;
            SaveLanguagePreference();
            OnLanguageChanged?.Invoke(m_CurrentLanguage);
        }

        /// <summary>Check if a key exists in the translation table.</summary>
        public bool HasKey(string key)
        {
            return m_Translations != null && m_Translations.ContainsKey(key);
        }

        /// <summary>Force reload CSV at runtime (for development hot-reload).</summary>
        public void ReloadCSV()
        {
            LoadCSV();
            OnLanguageChanged?.Invoke(m_CurrentLanguage);
        }

        /// <summary>Get all keys (for editor tooling).</summary>
        public IEnumerable<string> GetAllKeys()
        {
            return m_Translations?.Keys ?? (IEnumerable<string>)Array.Empty<string>();
        }

        /// <summary>Get raw translation for a specific language (for editor tooling).</summary>
        public string GetRaw(string key, string langCode)
        {
            if (m_Translations != null &&
                m_Translations.TryGetValue(key, out var langDict) &&
                langDict.TryGetValue(langCode, out string val))
                return val;
            return string.Empty;
        }

        // ───────── internal ─────────

        void LoadCSV()
        {
            var asset = Resources.Load<TextAsset>(CSV_RESOURCE_NAME);
            if (asset == null)
            {
                Debug.LogError($"[NcbLocalization] Cannot load Resources/{CSV_RESOURCE_NAME}.csv — make sure the file exists.");
                m_Translations = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
                return;
            }

            var parsed = NcbLocalizationCSVParser.Parse(asset.text);
            m_AvailableLanguages = parsed.languages;
            m_Translations = parsed.translations;

            Debug.Log($"[NcbLocalization] Loaded {m_Translations.Count} keys, {m_AvailableLanguages.Count} languages: [{string.Join(", ", m_AvailableLanguages)}]");
        }

        const string SAVE_FILE = "NcbSaveData.es3";
        const string SAVE_KEY = "settings.language";

        void LoadSavedLanguage()
        {
            // 1) Try NcbSaveManager singleton
            if (NcbSaveManager.Instance != null)
            {
                string saved = NcbSaveManager.Instance.Get<string>(SAVE_KEY, null);
                if (!string.IsNullOrEmpty(saved) && m_AvailableLanguages.Contains(saved))
                {
                    m_CurrentLanguage = saved;
                    Debug.Log($"[NcbLocalization] Loaded saved language: {saved}");
                    return;
                }
            }

            // 2) Fallback: read ES3 directly (in case SaveManager hasn't initialized yet)
            try
            {
                if (ES3.FileExists(SAVE_FILE) && ES3.KeyExists(SAVE_KEY, SAVE_FILE))
                {
                    string saved = ES3.Load<string>(SAVE_KEY, SAVE_FILE);
                    if (!string.IsNullOrEmpty(saved) && m_AvailableLanguages.Contains(saved))
                    {
                        m_CurrentLanguage = saved;
                        Debug.Log($"[NcbLocalization] Loaded saved language (ES3 direct): {saved}");
                        return;
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[NcbLocalization] ES3 direct read failed: {e.Message}");
            }

            // 3) First launch — auto-detect from OS language
            m_CurrentLanguage = DetectSystemLanguage();
            Debug.Log($"[NcbLocalization] No saved language, detected system: {m_CurrentLanguage}");
        }

        /// <summary>
        /// Map Unity SystemLanguage to the closest available CSV column.
        /// zh_TW / zh_HK / zh_MO → zh_TR (Traditional Chinese)
        /// zh_CN / zh_SG → zh_CN (Simplified Chinese)
        /// Falls back to "en" if no match.
        /// </summary>
        string DetectSystemLanguage()
        {
            var sysLang = Application.systemLanguage;
            string mapped;

            switch (sysLang)
            {
                case SystemLanguage.ChineseTraditional:
                    mapped = "zh_TR";
                    break;
                case SystemLanguage.ChineseSimplified:
                case SystemLanguage.Chinese:
                    mapped = "zh_CN";
                    break;
                case SystemLanguage.Japanese:
                    mapped = "ja";
                    break;
                case SystemLanguage.Korean:
                    mapped = "ko";
                    break;
                case SystemLanguage.French:
                    mapped = "fr";
                    break;
                case SystemLanguage.German:
                    mapped = "de";
                    break;
                case SystemLanguage.Spanish:
                    mapped = "es";
                    break;
                case SystemLanguage.Portuguese:
                    mapped = "pt";
                    break;
                case SystemLanguage.Russian:
                    mapped = "ru";
                    break;
                case SystemLanguage.Thai:
                    mapped = "th";
                    break;
                default:
                    mapped = DEFAULT_LANGUAGE;
                    break;
            }

            if (m_AvailableLanguages.Contains(mapped))
                return mapped;

            Debug.Log($"[NcbLocalization] System language '{sysLang}' mapped to '{mapped}' but not in CSV, falling back to '{DEFAULT_LANGUAGE}'");
            return DEFAULT_LANGUAGE;
        }

        void SaveLanguagePreference()
        {
            if (NcbSaveManager.Instance != null)
            {
                NcbSaveManager.Instance.Set(SAVE_KEY, m_CurrentLanguage);
            }
            else
            {
                // Fallback: write directly via ES3
                ES3.Save<string>(SAVE_KEY, m_CurrentLanguage, SAVE_FILE);
            }
            Debug.Log($"[NcbLocalization] Saved language preference: {m_CurrentLanguage}");
        }
    }
}
