using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Read native shader-import diagnostics before changing rendering behavior.
public static class HeroCity2017ShaderDiagnostics
{
    [Serializable] public class Report
    {
        public string shader;
        public string source;
        public List<string> diagnostics = new List<string>();
        public List<string> errors = new List<string>();
    }

    public static void ReimportTerrain()
    {
        var report = new Report { source = "Assets/Resources/Shader/T4M 4 Textures.shader" };
        string root = Directory.GetParent(Application.dataPath).FullName;
        try
        {
            AssetDatabase.ImportAsset(report.source,
                ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(report.source);
            if (shader == null) throw new InvalidOperationException("Terrain shader did not import.");
            report.shader = shader.name;
            var method = typeof(ShaderUtil).GetMethod("GetShaderErrors",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                null, new[] { typeof(Shader) }, null);
            if (method == null) throw new MissingMethodException("Unity 2017 ShaderUtil.GetShaderErrors");
            foreach (object entry in (Array)method.Invoke(null, new object[] { shader }))
            {
                var fields = new List<string>();
                foreach (var field in entry.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                    fields.Add(field.Name + "=" + field.GetValue(entry));
                report.diagnostics.Add(string.Join("; ", fields.ToArray()));
            }
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        File.WriteAllText(System.IO.Path.Combine(root, "Verification/terrain-shader-import.json"), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }

    public static string[] ErrorMessages(string source)
    {
        var shader = AssetDatabase.LoadAssetAtPath<Shader>(source);
        if (shader == null) throw new InvalidOperationException("Shader did not import: " + source);
        var method = typeof(ShaderUtil).GetMethod("GetShaderErrors",
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
            null, new[] { typeof(Shader) }, null);
        if (method == null) throw new MissingMethodException("Unity 2017 ShaderUtil.GetShaderErrors");
        var errors = new List<string>();
        foreach (object entry in (Array)method.Invoke(null, new object[] { shader }))
        {
            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var type = entry.GetType();
            if (!Convert.ToBoolean(type.GetField("warning", flags).GetValue(entry)))
                errors.Add(source + ":" + type.GetField("line", flags).GetValue(entry) + ": " +
                    type.GetField("message", flags).GetValue(entry));
        }
        return errors.ToArray();
    }

    public static void RequireCleanShaders(IEnumerable<string> roots, bool includeResources)
    {
        var paths = AssetDatabase.GetDependencies(roots.ToArray(), true).Where(p => p.EndsWith(".shader"));
        if (includeResources)
            paths = paths.Concat(AssetDatabase.GetAllAssetPaths().Where(p =>
                p.Contains("/Resources/") && p.EndsWith(".shader")));
        var errors = paths.Distinct().SelectMany(ErrorMessages).ToArray();
        if (errors.Length != 0) throw new InvalidOperationException("Native shader import errors:\n" + string.Join("\n", errors));
    }

    [Serializable] public class Audit
    {
        public int shaders;
        public string[] repairedShaders;
        public string[] bundleConsumers;
        public List<string> errors = new List<string>();
    }
    [Serializable] public class RepairRow { public string bundle; }
    [Serializable] public class RepairRecipe { public RepairRow[] rows; }

    public static void AuditSourceShaders()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        var report = new Audit { repairedShaders = new[] {
            "Assets/Resources/Shader/T4M 4 Textures.shader", "Assets/Shader/T4M 4 Textures.shader" } };
        try
        {
            foreach (string source in report.repairedShaders)
                AssetDatabase.ImportAsset(source, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            foreach (string source in AssetDatabase.GetAllAssetPaths().Where(p => p.EndsWith(".shader")))
            {
                report.shaders++;
                report.errors.AddRange(ErrorMessages(source));
            }
            var manifest = JsonUtility.FromJson<HeroCity2017Build.Manifest>(
                File.ReadAllText(System.IO.Path.Combine(root, "Migration/bundles.json")));
            report.bundleConsumers = manifest.rows.Where(r => AssetDatabase.GetDependencies(
                r.sources ?? new string[0], true).Any(p => report.repairedShaders.Contains(p))).Select(r => r.output).ToArray();
            if (report.errors.Count == 0)
                File.WriteAllText(System.IO.Path.Combine(root, "Migration/terrain-shader-repair.json"),
                    JsonUtility.ToJson(new RepairRecipe { rows = report.bundleConsumers.Select(p => new RepairRow { bundle = p }).ToArray() }, true));
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        File.WriteAllText(System.IO.Path.Combine(root, "Verification/source-shader-audit.json"), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }
}
