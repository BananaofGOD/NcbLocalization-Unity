#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace NcbRoguelike
{
    /// <summary>
    /// Editor tools for the NcbSave system.
    /// Tools → Ncb → Save File → ...
    /// </summary>
    public static class NcbSaveEditorTools
    {
        const string SAVE_FILE = "NcbSaveData.es3";
        const string CSV_PATH = "Assets/NcbLocalization/Data/Resources/NcbLocalization.csv";

        // ───────── Localization CSV ─────────

        [MenuItem("Tools/Ncb/Localization/Open CSV Folder")]
        static void OpenCSVFolder()
        {
            EditorUtility.RevealInFinder(CSV_PATH);
        }

        [MenuItem("Tools/Ncb/Localization/Open CSV in Editor")]
        static void OpenCSVInEditor()
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(CSV_PATH);
            if (asset != null)
                AssetDatabase.OpenAsset(asset);
            else
                Debug.LogWarning($"[NcbLocalization] CSV not found at {CSV_PATH}");
        }

        [MenuItem("Tools/Ncb/Localization/Open Localization Editor Window")]
        static void OpenLocalizationWindow()
        {
            EditorApplication.ExecuteMenuItem("Window/Ncb/Localization Editor");
        }

        // ───────── Save File ─────────

        [MenuItem("Tools/Ncb/Save File/Open Save Folder")]
        static void OpenSaveFolder()
        {
            string folder = Application.persistentDataPath;
            Debug.Log($"[NcbSave] Opening: {folder}");
            EditorUtility.RevealInFinder(System.IO.Path.Combine(folder, SAVE_FILE));
        }

        [MenuItem("Tools/Ncb/Save File/Log Save Path")]
        static void LogSavePath()
        {
            string fullPath = System.IO.Path.Combine(Application.persistentDataPath, SAVE_FILE);
            bool exists = System.IO.File.Exists(fullPath);
            Debug.Log($"[NcbSave] Full path: {fullPath}\n  Exists: {exists}");
        }

        [MenuItem("Tools/Ncb/Save File/Delete Save File")]
        static void DeleteSaveFile()
        {
            string fullPath = System.IO.Path.Combine(Application.persistentDataPath, SAVE_FILE);
            if (!System.IO.File.Exists(fullPath))
            {
                Debug.Log("[NcbSave] No save file to delete.");
                return;
            }

            if (EditorUtility.DisplayDialog(
                "Delete Save File",
                $"Are you sure you want to delete the save file?\n\n{fullPath}",
                "Delete", "Cancel"))
            {
                System.IO.File.Delete(fullPath);
                Debug.Log("[NcbSave] Save file deleted.");
            }
        }

        [MenuItem("Tools/Ncb/Save File/Copy Path to Clipboard")]
        static void CopyPathToClipboard()
        {
            string fullPath = System.IO.Path.Combine(Application.persistentDataPath, SAVE_FILE);
            EditorGUIUtility.systemCopyBuffer = fullPath;
            Debug.Log($"[NcbSave] Copied to clipboard: {fullPath}");
        }
    }
}
#endif
