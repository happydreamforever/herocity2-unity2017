using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// A separate project-wide gate; recovered-file import alone cannot establish
// that every prefab or enabled scene is free of missing components/references.
public static class HeroCity2017SceneAudit
{
    [Serializable] public class Finding
    {
        public string asset;
        public string gameObject;
        public string component;
        public string property;
        public string issue;
        public bool required;
    }
    [Serializable] public class Report
    {
        public int prefabs;
        public int nativeGraphs;
        public int scenes;
        public int legacyUiLayer;
        public int builtinUiLayer;
        public bool dependencyScopeAudited;
        public int requiredRoots;
        public int requiredFindings;
        public string[] requiredAssetPaths;
        public List<Finding> findings = new List<Finding>();
        public List<string> errors = new List<string>();
    }

    public static void Run()
    {
        var report = new Report();
        try
        {
            report.legacyUiLayer = LayerMask.NameToLayer("LegacyUI");
            report.builtinUiLayer = LayerMask.NameToLayer("UI");
            if (report.legacyUiLayer != 8 || report.builtinUiLayer != 5)
                report.errors.Add("UI layer mapping must retain legacy layer 8 and built-in layer 5.");
            foreach (string path in AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/") && p.EndsWith(".prefab")))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null) { report.errors.Add("Prefab did not load: " + path); continue; }
                Inspect(path, prefab, report);
                report.prefabs++;
            }
            var nativeManifest = JsonUtility.FromJson<HeroCity2017Build.Manifest>(File.ReadAllText(System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Migration/bundles.json")));
            foreach (string path in nativeManifest.rows.SelectMany(r => r.sources ?? new string[0]).Where(p => p.EndsWith(".asset")).Distinct())
            {
                var graph = AssetDatabase.LoadMainAssetAtPath(path) as GameObject;
                if (graph == null) continue;
                Inspect(path, graph, report);
                report.nativeGraphs++;
            }
            foreach (var entry in EditorBuildSettings.scenes.Where(s => s.enabled))
            {
                var scene = EditorSceneManager.OpenScene(entry.path, OpenSceneMode.Single);
                foreach (var root in scene.GetRootGameObjects()) Inspect(entry.path, root, report);
                report.scenes++;
            }
            var roots = AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/") &&
                p.Contains("/Resources/") && !p.Contains("/Editor/") && !AssetDatabase.IsValidFolder(p)).ToList();
            roots.AddRange(EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path));
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            var bundles = JsonUtility.FromJson<HeroCity2017Build.Manifest>(File.ReadAllText(System.IO.Path.Combine(projectRoot, "Migration/bundles.json")));
            foreach (var row in bundles.rows)
            {
                roots.AddRange(row.sources ?? new string[0]);
                if (!string.IsNullOrEmpty(row.embeddedFontSource)) roots.Add(row.embeddedFontSource);
            }
            roots = roots.Distinct().ToList();
            report.requiredRoots = roots.Count;
            var dependencies = new HashSet<string>(AssetDatabase.GetDependencies(roots.ToArray(), true));
            report.requiredAssetPaths = dependencies.OrderBy(p => p).ToArray();
            foreach (var finding in report.findings) finding.required = dependencies.Contains(finding.asset);
            report.requiredFindings = report.findings.Count(f => f.required);
            report.dependencyScopeAudited = true;
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        // Auditing never saves scene changes triggered by old editor components.
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        string rootPath = Directory.GetParent(Application.dataPath).FullName;
        File.WriteAllText(System.IO.Path.Combine(rootPath, "Verification/scene-prefab-audit.json"), JsonUtility.ToJson(report, true));
        Debug.Log("Scene/prefab audit: " + report.prefabs + " prefabs, " + report.scenes + " scenes, " + report.findings.Count + " findings.");
        // Findings outside the shipped runtime dependency closure remain in the
        // forensic report, but must not block a player build.  Required findings
        // are computed only after the full bundle/Resources/scene closure is known.
        EditorApplication.Exit(report.errors.Count == 0 && report.requiredFindings == 0 ? 0 : 1);
    }

    static void Inspect(string path, GameObject root, Report report)
    {
        foreach (var transform in root.GetComponentsInChildren<Transform>(true))
        {
            var names = new List<string>();
            for (var parent = transform; parent != null; parent = parent.parent) names.Insert(0, parent.name);
            string hierarchy = string.Join("/", names.ToArray());
            foreach (var component in transform.GetComponents<Component>())
            {
                if (component == null)
                {
                    report.findings.Add(new Finding { asset = path, gameObject = hierarchy, issue = "Missing script" });
                    continue;
                }
                var serialized = new SerializedObject(component);
                var property = serialized.GetIterator();
                while (property.Next(true))
                {
                    if (property.propertyType == SerializedPropertyType.ObjectReference &&
                        property.objectReferenceValue == null && property.objectReferenceInstanceIDValue != 0)
                        report.findings.Add(new Finding { asset = path, gameObject = hierarchy,
                            component = component.GetType().FullName, property = property.propertyPath,
                            issue = "Unresolved serialized object reference" });
                }
            }
        }
    }
}
