using System.Collections.Generic;
using UnityEngine;

namespace NcbRoguelike
{
    /// <summary>
    /// RFC 4180 compliant CSV parser for the localization system.
    /// Handles quoted fields (commas, newlines inside quotes), TMPro Rich Text tags, and {0} format args.
    /// </summary>
    public static class NcbLocalizationCSVParser
    {
        public struct ParseResult
        {
            public List<string> languages;
            public Dictionary<string, Dictionary<string, string>> translations;
        }

        public static ParseResult Parse(string csvText)
        {
            var result = new ParseResult
            {
                languages = new List<string>(),
                translations = new Dictionary<string, Dictionary<string, string>>(System.StringComparer.Ordinal)
            };

            if (string.IsNullOrEmpty(csvText))
            {
                Debug.LogWarning("[NcbLocalization] CSV text is empty.");
                return result;
            }

            var rows = ParseRows(csvText);
            if (rows.Count < 2)
            {
                Debug.LogWarning("[NcbLocalization] CSV has no data rows (need header + at least 1 row).");
                return result;
            }

            // First row = header: key, lang1, lang2, ...
            var header = rows[0];
            for (int i = 1; i < header.Count; i++)
            {
                string lang = header[i].Trim();
                if (!string.IsNullOrEmpty(lang))
                    result.languages.Add(lang);
            }

            if (result.languages.Count == 0)
            {
                Debug.LogWarning("[NcbLocalization] CSV header has no language columns.");
                return result;
            }

            // Data rows
            for (int r = 1; r < rows.Count; r++)
            {
                var row = rows[r];
                if (row.Count == 0) continue;

                string key = row[0].Trim();
                if (string.IsNullOrEmpty(key) || key.StartsWith("#")) continue;

                var langDict = new Dictionary<string, string>(System.StringComparer.Ordinal);
                for (int c = 0; c < result.languages.Count; c++)
                {
                    int colIndex = c + 1;
                    string value = colIndex < row.Count ? row[colIndex] : string.Empty;
                    langDict[result.languages[c]] = value;
                }

                if (result.translations.ContainsKey(key))
                {
                    Debug.LogWarning($"[NcbLocalization] Duplicate key: '{key}' at row {r + 1}. Overwriting.");
                }
                result.translations[key] = langDict;
            }

            return result;
        }

        static List<List<string>> ParseRows(string text)
        {
            var rows = new List<List<string>>();
            var currentRow = new List<string>();
            int i = 0;
            int len = text.Length;

            while (i < len)
            {
                // Skip BOM
                if (i == 0 && text[i] == '\uFEFF') { i++; continue; }

                string field = ParseField(text, ref i, out bool endOfRow);
                currentRow.Add(field);

                if (endOfRow)
                {
                    rows.Add(currentRow);
                    currentRow = new List<string>();
                }
            }

            if (currentRow.Count > 0)
                rows.Add(currentRow);

            return rows;
        }

        static string ParseField(string text, ref int pos, out bool endOfRow)
        {
            endOfRow = false;
            int len = text.Length;

            if (pos >= len)
            {
                endOfRow = true;
                return string.Empty;
            }

            // Quoted field
            if (text[pos] == '"')
            {
                pos++; // skip opening quote
                var sb = new System.Text.StringBuilder(64);

                while (pos < len)
                {
                    char c = text[pos];
                    if (c == '"')
                    {
                        if (pos + 1 < len && text[pos + 1] == '"')
                        {
                            sb.Append('"');
                            pos += 2;
                        }
                        else
                        {
                            pos++; // skip closing quote
                            break;
                        }
                    }
                    else
                    {
                        sb.Append(c);
                        pos++;
                    }
                }

                // After closing quote, expect comma or newline
                if (pos < len)
                {
                    if (text[pos] == ',')
                    {
                        pos++;
                    }
                    else if (text[pos] == '\r' || text[pos] == '\n')
                    {
                        endOfRow = true;
                        SkipNewline(text, ref pos);
                    }
                }
                else
                {
                    endOfRow = true;
                }

                return sb.ToString();
            }

            // Unquoted field
            int start = pos;
            while (pos < len)
            {
                char c = text[pos];
                if (c == ',')
                {
                    string val = text.Substring(start, pos - start);
                    pos++;
                    return val;
                }
                if (c == '\r' || c == '\n')
                {
                    string val = text.Substring(start, pos - start);
                    endOfRow = true;
                    SkipNewline(text, ref pos);
                    return val;
                }
                pos++;
            }

            endOfRow = true;
            return text.Substring(start, pos - start);
        }

        static void SkipNewline(string text, ref int pos)
        {
            if (pos < text.Length && text[pos] == '\r') pos++;
            if (pos < text.Length && text[pos] == '\n') pos++;
        }
    }
}
