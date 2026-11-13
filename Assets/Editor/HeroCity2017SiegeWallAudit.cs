using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class HeroCity2017SiegeWallAudit
{
    [Serializable] class Input { public Row[] rows; }
    [Serializable] class Row { public string asset; public string main_name; public Node[] nodes; }
    [Serializable] class Node { public string path; public string name; public bool active; }
    [Serializable] class Report
    {
        public string target;
        public int graphs;
        public int hierarchyNodes;
        public int runtimeWallLookups;
        public List<string> errors = new List<string>();
    }

    public static void Run()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        var report = new Report { target = EditorUserBuildSettings.activeBuildTarget.ToString() };
        try
        {
            var input = JsonUtility.FromJson<Input>(File.ReadAllText(System.IO.Path.Combine(root, "Migration/siege-wall-graph-recovery.json")));
            foreach (var row in input.rows)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(row.asset);
                if (prefab == null) throw new InvalidOperationException("Missing siege graph: " + row.asset);
                var all = prefab.GetComponentsInChildren<Transform>(true);
                if (all.Length != row.nodes.Length) throw new InvalidOperationException("Siege hierarchy count differs: " + row.asset);
                foreach (var node in row.nodes)
                {
                    var current = prefab.transform;
                    if (node.path.Length != 0)
                        foreach (var index in node.path.Split('/')) current = current.GetChild(int.Parse(index));
                    if (current.name != node.name || current.gameObject.activeSelf != node.active)
                        throw new InvalidOperationException("Siege hierarchy differs: " + row.asset + ":" + node.path);
                    if (current.GetComponents<Component>().Any(c => c == null))
                        throw new InvalidOperationException("Missing siege component: " + current.name);
                    report.hierarchyNodes++;
                }
                if (row.main_name == "wall_human" || row.main_name == "wall_numen" || row.main_name == "wall_orc" || row.main_name == "wall_undead")
                {
                    var full = prefab.transform.Find("FULL_wall");
                    var collapsed = prefab.transform.Find("wall");
                    if (full == null || collapsed == null) throw new InvalidOperationException("Runtime siege containers missing: " + row.asset);
                    foreach (int suffix in new[] {12, 13, 14, 15, 16})
                    {
                        if (full.Find("FULL_wall_" + suffix) == null || collapsed.Find("wall_" + suffix) == null)
                            throw new InvalidOperationException("Runtime siege part missing: " + row.asset + ":" + suffix);
                        report.runtimeWallLookups += 2;
                    }
                }
                report.graphs++;
            }
            if (report.graphs != 6 || report.hierarchyNodes != 854 || report.runtimeWallLookups != 40)
                throw new InvalidOperationException("Incomplete siege recovery coverage.");
            HeroCity2017ShaderDiagnostics.RequireCleanShaders(new string[0], true);
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        File.WriteAllText(System.IO.Path.Combine(root, "Verification/siege-wall-native-" + report.target + ".json"), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }
}
