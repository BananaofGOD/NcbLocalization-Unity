using UnityEngine;

namespace NcbRoguelike
{
    /// <summary>
    /// Centralized save manager using EasySave 3.
    /// All data goes into a single file (NcbSaveData.es3) for easy Steam Cloud sync.
    /// 
    /// Key naming convention:
    ///   settings.language        — language preference
    ///   meta.currency            — meta-progression currency
    ///   meta.upgrades.xxx        — upgrade levels
    ///   stats.xxx                — play statistics
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class NcbSaveManager : MonoBehaviour
    {
        public static NcbSaveManager Instance { get; private set; }

        const string SAVE_FILE = "NcbSaveData.es3";

        [SerializeField] bool m_DontDestroyOnLoad = true;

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
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        // ───────── generic API ─────────

        /// <summary>Save a value with the given key.</summary>
        public void Set<T>(string key, T value)
        {
            ES3.Save<T>(key, value, SAVE_FILE);
        }

        /// <summary>Load a value, returning defaultValue if not found.</summary>
        public T Get<T>(string key, T defaultValue)
        {
            if (ES3.FileExists(SAVE_FILE) && ES3.KeyExists(key, SAVE_FILE))
                return ES3.Load<T>(key, SAVE_FILE);
            return defaultValue;
        }

        /// <summary>Check if a key exists in the save file.</summary>
        public bool HasKey(string key)
        {
            return ES3.FileExists(SAVE_FILE) && ES3.KeyExists(key, SAVE_FILE);
        }

        /// <summary>Delete a specific key from the save file.</summary>
        public void DeleteKey(string key)
        {
            if (ES3.FileExists(SAVE_FILE) && ES3.KeyExists(key, SAVE_FILE))
                ES3.DeleteKey(key, SAVE_FILE);
        }

        /// <summary>Flush to disk. Call after a batch of Set() calls.</summary>
        public void Save()
        {
            // ES3.Save writes immediately per call, so this is a no-op for the basic API.
            // Provided for future ES3File (cached) migration and as a semantic marker.
            Debug.Log("[NcbSave] Save checkpoint.");
        }

        /// <summary>Delete the entire save file (full reset).</summary>
        public void DeleteAll()
        {
            if (ES3.FileExists(SAVE_FILE))
            {
                ES3.DeleteFile(SAVE_FILE);
                Debug.Log("[NcbSave] Save file deleted.");
            }
        }

        /// <summary>Get the relative save file name (for Steam Cloud registration).</summary>
        public string GetSaveFileName()
        {
            return SAVE_FILE;
        }

        /// <summary>
        /// Get the full absolute path of the save file.
        /// ES3 default location = Application.persistentDataPath / SAVE_FILE
        /// Windows: %USERPROFILE%/AppData/LocalLow/CompanyName/ProductName/NcbSaveData.es3
        /// </summary>
        public string GetSaveFileFullPath()
        {
            return System.IO.Path.Combine(Application.persistentDataPath, SAVE_FILE);
        }

        /// <summary>Does the save file exist on disk?</summary>
        public bool SaveFileExists()
        {
            return ES3.FileExists(SAVE_FILE);
        }

        /// <summary>Log the full save path to console (debug helper).</summary>
        [ContextMenu("Log Save File Path")]
        void LogSavePath()
        {
            Debug.Log($"[NcbSave] Save file: {GetSaveFileFullPath()}  (exists: {SaveFileExists()})");
        }
    }
}
