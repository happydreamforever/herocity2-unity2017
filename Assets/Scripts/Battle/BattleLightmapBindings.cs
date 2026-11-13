using System;
using UnityEngine;

// Unity 2017 prefab serialization drops renderer lightmap indices. The table
// retains the exact shipped hierarchy, atlas slot and UV scale/offset.
public static class BattleLightmapBindings
{
    [Serializable] private class Table { public Map[] maps; }
    [Serializable] private class Map { public string name; public Binding[] renderers; }
    [Serializable] private class Binding
    {
        public int[] path;
        public string name;
        public int renderer;
        public int index;
        public Vector4 scaleOffset;
    }
    private static Table table;

    public static void Apply(GameObject map, string mapName)
    {
        // The original runtime loads only the far/color atlas, never a
        // directional atlas. Unity 4's serialized mode 1 imports differently.
        LightmapSettings.lightmapsMode = LightmapsMode.NonDirectional;
        if (table == null)
        {
            var data = Resources.Load<TextAsset>("MigrationBattleLightmaps");
            if (data == null) throw new InvalidOperationException("Missing battle lightmap bindings.");
            table = JsonUtility.FromJson<Table>(data.text);
        }
        var key = mapName.Replace("(Clone)", "");
        foreach (var item in table.maps)
        {
            if (!string.Equals(item.name, key, StringComparison.OrdinalIgnoreCase)) continue;
            foreach (var binding in item.renderers)
            {
                Transform target = map.transform;
                foreach (int index in binding.path) target = target.GetChild(index);
                var renderers = target.GetComponents<MeshRenderer>();
                if (target.name != binding.name || binding.renderer >= renderers.Length)
                    throw new InvalidOperationException("Battle lightmap hierarchy differs: " + item.name);
                var renderer = renderers[binding.renderer];
                renderer.lightmapScaleOffset = binding.scaleOffset;
                renderer.lightmapIndex = binding.index;
            }
            Debug.Log("Migration battle lightmap bindings: " + item.name + " count=" + item.renderers.Length);
            return;
        }
        throw new InvalidOperationException("Unknown battle lightmap map: " + key);
    }
}
