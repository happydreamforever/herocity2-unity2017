using UnityEngine;

// Localized tables ship with the player. Downloaded legacy bundles retain their
// verified gameplay/asset contracts but must not overwrite the English copy.
public static class HeroCityEnglishConfig
{
    public static TextAsset Select(TextAsset original, string resourcePath)
    {
        var localized = Resources.Load(resourcePath, typeof(TextAsset)) as TextAsset;
        return localized != null ? localized : original;
    }
}
