using UnityEngine;
using TMPro;

namespace NcbRoguelike
{
    /// <summary>
    /// Attach to any TMP_Text (TextMeshProUGUI / TextMeshPro) to auto-translate via localization key.
    /// Subscribes to NcbLocalizationManager.OnLanguageChanged and updates automatically.
    /// Supports {0} {1} format args via SetArgs().
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public class NcbLocalizedTMP : MonoBehaviour
    {
        [Tooltip("Localization key (e.g. 'weapon.pistol.name')")]
        [SerializeField] string m_LocalizationKey;

        TMP_Text m_Text;
        object[] m_FormatArgs;
        bool m_Subscribed;

        /// <summary>Change the key at runtime and refresh.</summary>
        public void SetKey(string key)
        {
            m_LocalizationKey = key;
            UpdateText();
        }

        /// <summary>Set format arguments (for keys containing {0}, {1}, etc.) and refresh.</summary>
        public void SetArgs(params object[] args)
        {
            m_FormatArgs = args;
            UpdateText();
        }

        /// <summary>Set key + args in one call.</summary>
        public void SetKeyAndArgs(string key, params object[] args)
        {
            m_LocalizationKey = key;
            m_FormatArgs = args;
            UpdateText();
        }

        void Awake()
        {
            m_Text = GetComponent<TMP_Text>();
        }

        void OnEnable()
        {
            TrySubscribe();
            UpdateText();
        }

        void Start()
        {
            // Retry — covers the case where Manager.Awake ran after our OnEnable
            TrySubscribe();
            UpdateText();
        }

        void OnDisable()
        {
            if (m_Subscribed && NcbLocalizationManager.Instance != null)
            {
                NcbLocalizationManager.Instance.OnLanguageChanged -= OnLanguageChanged;
                m_Subscribed = false;
            }
        }

        void TrySubscribe()
        {
            if (!m_Subscribed && NcbLocalizationManager.Instance != null)
            {
                NcbLocalizationManager.Instance.OnLanguageChanged += OnLanguageChanged;
                m_Subscribed = true;
            }
        }

        void OnLanguageChanged(string newLang)
        {
            UpdateText();
        }

        void UpdateText()
        {
            if (m_Text == null) m_Text = GetComponent<TMP_Text>();
            if (m_Text == null || string.IsNullOrEmpty(m_LocalizationKey)) return;

            var mgr = NcbLocalizationManager.Instance;
            if (mgr == null) return;

            if (m_FormatArgs != null && m_FormatArgs.Length > 0)
                m_Text.text = mgr.Get(m_LocalizationKey, m_FormatArgs);
            else
                m_Text.text = mgr.Get(m_LocalizationKey);
        }
    }
}
