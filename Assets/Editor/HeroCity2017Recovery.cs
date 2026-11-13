using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Replace obsolete platform-compiled shaders using reviewed original source.
// Keep material texture/color/float values and the recovered object graph intact.
public static class HeroCity2017Recovery
{
    [Serializable] public class Row { public string asset; public string material; public long materialFileId; public string shader; public string shaderName; }
    [Serializable] public class Input { public Row[] rows; }
    [Serializable] public class Report
    {
        public int materials;
        public List<string> restoredSerializedProperties = new List<string>();
        public List<string> errors = new List<string>();
    }

    public static void RestoreMaterialShaders()
    {
        RestoreMaterialShaders(false);
    }

    public static void RestoreRootMappingShaders()
    {
        RestoreMaterialShaders(true);
    }

    public static void RestoreSiegeWallShaders()
    {
        RestoreMaterialShaders(false, "Assets/MigrationRecoveredSiegeWalls/");
    }

    public static void RestoreHierarchyShaders()
    {
        RestoreMaterialShaders(false, "Assets/MigrationRecoveredHierarchies/", "Verification/hierarchy-shader-recovery.json");
    }

    static void RestoreMaterialShaders(bool rootMappingsOnly, string prefix = null, string reportFile = null)
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        var report = new Report();
        try
        {
            var input = JsonUtility.FromJson<Input>(File.ReadAllText(System.IO.Path.Combine(root, "Migration/material-shader-recovery.json")));
            if (rootMappingsOnly) input.rows = input.rows.Where(r => r.asset.StartsWith("Assets/MigrationRecoveredRootMappings/")).ToArray();
            if (prefix != null) input.rows = input.rows.Where(r => r.asset.StartsWith(prefix)).ToArray();
            if (input.rows.Length == 0) throw new InvalidOperationException("No reviewed shader recovery rows.");
            // Validate the entire recipe before modifying assets.
            foreach (var row in input.rows)
            {
                var shader = ResolveShader(row);
                if (shader == null || (shader.name != row.shaderName && shader.name != "Legacy Shaders/" + row.shaderName))
                    throw new InvalidOperationException("Source shader invalid: " + row.shader);
                var matches = Materials(row);
                if (matches.Length != 1) throw new InvalidOperationException("Ambiguous material: " + row.asset + ":" + row.material);
            }
            foreach (var row in input.rows)
            {
                string backup = System.IO.Path.Combine(root, "Migration/before-shader-recovery/" + row.asset);
                if (!File.Exists(backup))
                {
                    Directory.CreateDirectory(System.IO.Path.GetDirectoryName(backup));
                    File.Copy(System.IO.Path.Combine(root, row.asset), backup);
                }
                var material = Materials(row).Single();
                string properties = SavedProperties(new SerializedObject(material));
                var snapshot = new Material(material);
                try
                {
                    EditorUtility.CopySerialized(material, snapshot);
                    snapshot.hideFlags = HideFlags.HideAndDontSave;
                    if (SavedProperties(new SerializedObject(snapshot)) != properties)
                        throw new InvalidOperationException("Material snapshot differs: " + row.material);
                    material.shader = ResolveShader(row);
                    // Shader assignment can materialize new default properties.
                    // Restore the exact shipped serialized arrays, then retain
                    // the same strict value/reference comparison as before.
                    if (SavedProperties(new SerializedObject(material)) != properties)
                    {
                        var target = new SerializedObject(material);
                        target.CopyFromSerializedProperty(new SerializedObject(snapshot).FindProperty("m_SavedProperties"));
                        target.ApplyModifiedPropertiesWithoutUndo();
                        report.restoredSerializedProperties.Add(row.asset + ":" + row.material);
                    }
                    EditorUtility.SetDirty(material);
                    if (SavedProperties(new SerializedObject(material)) != properties)
                        throw new InvalidOperationException("Material values changed: " + row.material);
                    report.materials++;
                }
                finally { UnityEngine.Object.DestroyImmediate(snapshot); }
            }
            AssetDatabase.SaveAssets();
            foreach (var group in input.rows.GroupBy(r => r.asset))
            {
                AssetDatabase.ImportAsset(group.Key, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
                var materials = AssetDatabase.LoadAllAssetsAtPath(group.Key).OfType<Material>().ToArray();
                foreach (var row in group)
                    if (Materials(row).Single().shader != ResolveShader(row))
                        throw new InvalidOperationException("Shader binding did not persist: " + row.material);
            }
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        File.WriteAllText(System.IO.Path.Combine(root, reportFile ?? (prefix != null ? "Verification/siege-wall-shader-recovery.json" : rootMappingsOnly ? "Verification/root-mapping-shader-recovery.json" : "Verification/material-shader-recovery.json")), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }

    static Shader ResolveShader(Row row)
    {
        if (!string.IsNullOrEmpty(row.shader)) return AssetDatabase.LoadAssetAtPath<Shader>(row.shader);
        return Shader.Find(row.shaderName) ?? Shader.Find("Legacy Shaders/" + row.shaderName);
    }

    static Material[] Materials(Row row)
    {
        return AssetDatabase.LoadAllAssetsAtPath(row.asset).OfType<Material>().Where(m => m.name == row.material &&
            (row.materialFileId == 0 || LocalId(m) == row.materialFileId)).ToArray();
    }

    static long LocalId(UnityEngine.Object obj)
    {
        var serialized = new SerializedObject(obj);
        var mode = typeof(SerializedObject).GetProperty("inspectorMode", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        mode.SetValue(serialized, InspectorMode.Debug, null);
        var id = serialized.FindProperty("m_LocalIdentfierInFile");
        if (id == null) throw new InvalidOperationException("Native object ID unavailable: " + obj.name);
        return id.longValue;
    }

    static string SavedProperties(SerializedObject material)
    {
        var property = material.FindProperty("m_SavedProperties");
        var end = property.GetEndProperty();
        var values = new List<string>();
        while (property.Next(true) && !SerializedProperty.EqualContents(property, end))
        {
            string value = property.propertyPath + ":" + property.propertyType;
            switch (property.propertyType)
            {
                case SerializedPropertyType.ObjectReference: value += ":" + property.objectReferenceInstanceIDValue; break;
                case SerializedPropertyType.Float: value += ":" + property.floatValue.ToString("R"); break;
                case SerializedPropertyType.String: value += ":" + property.stringValue; break;
                case SerializedPropertyType.Integer: value += ":" + property.intValue; break;
                case SerializedPropertyType.Color: value += ":" + property.colorValue.ToString("R"); break;
                case SerializedPropertyType.Vector2: value += ":" + property.vector2Value.ToString("R"); break;
            }
            values.Add(value);
        }
        return string.Join("\n", values.ToArray());
    }
}
