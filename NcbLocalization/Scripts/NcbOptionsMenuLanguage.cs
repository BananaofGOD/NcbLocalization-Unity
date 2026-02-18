using UnityEngine;
using NeoFPS.Samples;

namespace NcbRoguelike
{
    /// <summary>
    /// Language options panel for NeoFPS menu system.
    /// Follows the same pattern as OptionsMenuAudio / OptionsMenuGameplay.
    /// 
    /// Setup in Unity:
    /// 1. Duplicate an existing options panel GameObject (e.g. Audio panel)
    /// 2. Replace the OptionsMenuAudio component with this NcbOptionsMenuLanguage
    /// 3. Add a MultiInputMultiChoice widget and drag it into Language Choice field
    /// 4. Add the panel to the Options tab navigation (OptionsNavControls)
    /// </summary>
    public class NcbOptionsMenuLanguage : OptionsMenuPanel
    {
        [SerializeField] private MultiInputMultiChoice m_LanguageChoice = null;

        string[] m_LangCodes;

        public override void Initialise(BaseMenu menu)
        {
            base.Initialise(menu);

            if (m_LanguageChoice != null)
                m_LanguageChoice.onIndexChanged.AddListener(OnLanguageChanged);

            BuildLanguageOptions();
        }

        void BuildLanguageOptions()
        {
            var mgr = NcbLocalizationManager.Instance;
            if (mgr == null || m_LanguageChoice == null) return;

            var langs = mgr.AvailableLanguages;
            m_LangCodes = new string[langs.Count];
            string[] displayNames = new string[langs.Count];

            for (int i = 0; i < langs.Count; i++)
            {
                m_LangCodes[i] = langs[i];
                // Use localized language name if available, otherwise use the code
                string nameKey = $"settings.language.{langs[i]}";
                displayNames[i] = mgr.HasKey(nameKey) ? mgr.GetRaw(nameKey, langs[i]) : langs[i];
            }

            m_LanguageChoice.options = displayNames;
        }

        void OnLanguageChanged(int index)
        {
            if (m_LangCodes == null || index < 0 || index >= m_LangCodes.Length) return;
            var mgr = NcbLocalizationManager.Instance;
            if (mgr == null) return;

            mgr.SetLanguage(m_LangCodes[index]);

            // Rebuild display names in the new language
            BuildLanguageOptions();
        }

        protected override void SaveOptions()
        {
            // Language is saved immediately in NcbLocalizationManager.SetLanguage
        }

        protected override void ResetOptions()
        {
            if (m_LangCodes == null || m_LanguageChoice == null) return;

            var mgr = NcbLocalizationManager.Instance;
            if (mgr == null) return;

            string current = mgr.CurrentLanguage;
            for (int i = 0; i < m_LangCodes.Length; i++)
            {
                if (m_LangCodes[i] == current)
                {
                    m_LanguageChoice.index = i;
                    return;
                }
            }
        }
    }
}
