using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class HeroCity2017BattleLightmapAudit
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
    [Serializable] private class Report
    {
        public string target;
        public int maps;
        public int bindings;
        public List<string> errors = new List<string>();
    }

    public static void Run()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        var report = new Report { target = EditorUserBuildSettings.activeBuildTarget.ToString() };
        var previous = LightmapSettings.lightmaps;
        var previousMode = LightmapSettings.lightmapsMode;
        try
        {
            var table = JsonUtility.FromJson<Table>(File.ReadAllText(System.IO.Path.Combine(root, "Assets/Resources/MigrationBattleLightmaps.json")));
            var manifest = JsonUtility.FromJson<HeroCity2017Build.Manifest>(File.ReadAllText(System.IO.Path.Combine(root, "Migration/bundles.json")));
            LightmapSettings.lightmaps = new[] { new LightmapData { lightmapColor = Texture2D.whiteTexture } };
            foreach (var map in table.maps)
            {
                HeroCity2017Build.Row source = null;
                foreach (var row in manifest.rows)
                    if (row.output.StartsWith("MapOfFight/") && row.mainAssetName == map.name) { source = row; break; }
                if (source == null) throw new InvalidOperationException("No battle source: " + map.name);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(source.sources[0]);
                var instance = UnityEngine.Object.Instantiate(prefab);
                try
                {
                    BattleLightmapBindings.Apply(instance, map.name);
                    if (LightmapSettings.lightmapsMode != LightmapsMode.NonDirectional)
                        throw new InvalidOperationException("Color-only battle atlas requires non-directional lightmaps.");
                    foreach (var binding in map.renderers)
                    {
                        var target = instance.transform;
                        foreach (int index in binding.path) target = target.GetChild(index);
                        var renderer = target.GetComponents<MeshRenderer>()[binding.renderer];
                        if (target.name != binding.name || renderer.lightmapIndex != binding.index ||
                            (renderer.lightmapScaleOffset - binding.scaleOffset).sqrMagnitude > 1e-12f)
                            throw new InvalidOperationException("Lightmap binding mismatch: " + map.name + "/" + binding.name);
                        report.bindings++;
                    }
                    report.maps++;
                }
                finally { UnityEngine.Object.DestroyImmediate(instance); }
            }
            if (report.maps != 7 || report.bindings != 495) throw new InvalidOperationException("Incomplete battle lightmap coverage.");
            HeroCity2017ShaderDiagnostics.RequireCleanShaders(new string[0], true);
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        finally { LightmapSettings.lightmaps = previous; LightmapSettings.lightmapsMode = previousMode; }
        File.WriteAllText(System.IO.Path.Combine(root, "Verification/battle-lightmap-bindings-" + report.target + ".json"), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }
}
