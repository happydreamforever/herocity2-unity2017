using System;
using System.Collections.Generic;
using UnityEngine;

// Exact game-copy translations only. Unknown text is preserved verbatim.
// Callers must exclude password fields, user input and user-authored chat.
public static class HeroCityEnglish
{
    [Serializable] public class Entry { public string source; public string target; }
    [Serializable] public class Table { public Entry[] rows; }
    static Dictionary<string, string> translations;

    public static string Translate(string text)
    {
        if (string.IsNullOrEmpty(text) || !Application.isPlaying) return text;
        if (translations == null)
        {
            translations = new Dictionary<string, string>(StringComparer.Ordinal);
            var asset = Resources.Load<TextAsset>("Localization/EnglishGameText");
            if (asset != null)
            {
                var table = JsonUtility.FromJson<Table>(asset.text.TrimStart('\ufeff'));
                foreach (var row in table == null || table.rows == null ? new Entry[0] : table.rows)
                    if (!string.IsNullOrEmpty(row.source) && !string.IsNullOrEmpty(row.target))
                        translations[row.source] = row.target;
            }
        }
        string translated;
        return translations.TryGetValue(text, out translated) ? translated : text;
    }
}
