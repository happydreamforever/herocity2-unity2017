using UnityEngine;

// Explicitly preserves the Unity 4 bundle's main object and content ordering.
// This metadata is hidden from legacy callers through ContentAssets().
public sealed class HeroCityBundleEntry : ScriptableObject
{
    public Object mainAsset;
    public Object[] contentAssets;
    public string legacyPath;
    public bool legacyEmpty;
}
