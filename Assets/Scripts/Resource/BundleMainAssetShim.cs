using UnityEngine;

// Unity 2017 does not preserve the old BuildAssetBundle main-object argument.
// A bundle may contain many subassets: array order cannot identify its root.
public static class BundleMainAssetShim
{
    public const string EntryName = "__herocity_bundle_entry";

    static HeroCityBundleEntry Entry(AssetBundle ab)
    {
        var entry = ab.LoadAsset<HeroCityBundleEntry>(EntryName);
        if (entry == null)
            throw new System.InvalidOperationException("Bundle lacks Unity 2017 migration metadata; rebuild it: " + ab.name);
        return entry;
    }

    public static UnityEngine.Object MainAsset(this AssetBundle ab)
    {
        if (ab == null) return null;
        return Entry(ab).mainAsset;
    }

    public static UnityEngine.Object[] ContentAssets(this AssetBundle ab)
    {
        if (ab == null) return new UnityEngine.Object[0];
        return Entry(ab).contentAssets ?? new UnityEngine.Object[0];
    }
}
