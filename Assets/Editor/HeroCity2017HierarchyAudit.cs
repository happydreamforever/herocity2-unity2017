using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class HeroCity2017HierarchyAudit
{
    [Serializable] class Input { public Row[] rows; }
    [Serializable] class Row
    {
        public string asset;
        public Node[] nodes;
        public OriginalNull[] original_null_shader_materials;
    }
    [Serializable] class Node { public string path; public string name; public bool active; }
    [Serializable] class OriginalNull { public string name; }
    [Serializable] class NullShaderFinding { public string asset; public string material; public string importedShader; }
    [Serializable] class Report
    {
        public string target;
        public int graphs;
        public int hierarchyNodes;
        public List<NullShaderFinding> shippedNullShaders = new List<NullShaderFinding>();
        public List<string> errors = new List<string>();
    }

    public static void Run()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        var report = new Report { target = EditorUserBuildSettings.activeBuildTarget.ToString() };
        try
        {
            var input = JsonUtility.FromJson<Input>(File.ReadAllText(System.IO.Path.Combine(root, "Migration/hierarchy-graph-recovery.json")));
            if (input.rows.Length != 15) throw new InvalidOperationException("Expected all fifteen reviewed hierarchy repairs.");
            foreach (var row in input.rows)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(row.asset);
                if (prefab == null || prefab.GetComponentsInChildren<Transform>(true).Length != row.nodes.Length)
                    throw new InvalidOperationException("Hierarchy count differs: " + row.asset);
                foreach (var node in row.nodes)
                {
                    var current = prefab.transform;
                    if (node.path.Length != 0)
                        foreach (var index in node.path.Split('/')) current = current.GetChild(int.Parse(index));
                    if (current.name != node.name || current.gameObject.activeSelf != node.active)
                        throw new InvalidOperationException("Hierarchy differs: " + row.asset + ":" + node.path);
                    if (current.GetComponents<Component>().Any(c => c == null))
                        throw new InvalidOperationException("Missing component: " + row.asset + ":" + node.path);
                    report.hierarchyNodes++;
                }
                foreach (var original in row.original_null_shader_materials ?? new OriginalNull[0])
                {
                    var material = AssetDatabase.LoadAllAssetsAtPath(row.asset).OfType<Material>().Single(m => m.name == original.name);
                    report.shippedNullShaders.Add(new NullShaderFinding { asset = row.asset, material = material.name,
                        importedShader = material.shader == null ? "null" : material.shader.name });
                }
                report.graphs++;
            }
            if (report.graphs != 15 || report.hierarchyNodes != input.rows.Sum(r => r.nodes.Length))
                throw new InvalidOperationException("Incomplete hierarchy recovery coverage.");
            HeroCity2017ShaderDiagnostics.RequireCleanShaders(new string[0], true);
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        File.WriteAllText(System.IO.Path.Combine(root, "Verification/hierarchy-native-" + report.target + ".json"), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }
}
