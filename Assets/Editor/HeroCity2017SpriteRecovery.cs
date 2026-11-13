using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// UISprite derives its rendering resources from its atlas. Repair only dangling
// cached references when the original atlas and named sprite both resolve.
// The project-wide audit remains the acceptance check after saving.
public static class HeroCity2017SpriteRecovery
{
    [Serializable] public class Change
    {
        public string asset;
        public string hierarchy;
        public string property;
        public string atlas;
        public string sprite;
        public string replacement;
    }
    [Serializable] public class Report
    {
        public List<Change> repaired = new List<Change>();
        public List<string> skipped = new List<string>();
        public List<string> errors = new List<string>();
    }
    class Pending { public UISprite sprite; public string asset; public string property; public UnityEngine.Object replacement; }

    public static void Run()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        var report = new Report();
        try
        {
            var audit = JsonUtility.FromJson<HeroCity2017SceneAudit.Report>(File.ReadAllText(System.IO.Path.Combine(root, "Verification/scene-prefab-audit.json")));
            var pending = new List<Pending>();
            foreach (string path in audit.findings.Where(f => f.component == "UISprite" && (f.property == "mMat" || f.property == "mTex")).Select(f => f.asset).Distinct())
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                foreach (var sprite in prefab.GetComponentsInChildren<UISprite>(true))
                {
                    var serialized = new SerializedObject(sprite);
                    foreach (string field in new[] { "mMat", "mTex" })
                    {
                        var property = serialized.FindProperty(field);
                        if (property.objectReferenceValue != null || property.objectReferenceInstanceIDValue == 0) continue;
                        if (sprite.atlas == null || !sprite.isValid || sprite.atlas.spriteMaterial == null || sprite.atlas.texture == null)
                        {
                            report.skipped.Add(path + ":" + sprite.name + ":" + field + " has no valid atlas/sprite/texture");
                            continue;
                        }
                        pending.Add(new Pending { sprite = sprite, asset = path, property = field,
                            replacement = field == "mMat" ? (UnityEngine.Object)sprite.atlas.spriteMaterial : sprite.atlas.texture });
                    }
                }
            }
            foreach (string path in pending.Select(p => p.asset).Distinct())
            {
                string backup = System.IO.Path.Combine(root, "Migration/before-sprite-cache-repair/" + path);
                if (File.Exists(backup)) throw new InvalidOperationException("Recovery backup already exists: " + path);
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(backup));
                File.Copy(System.IO.Path.Combine(root, path), backup);
            }
            foreach (var change in pending)
            {
                var serialized = new SerializedObject(change.sprite);
                serialized.FindProperty(change.property).objectReferenceValue = change.replacement;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(change.sprite);
                var names = new List<string>();
                for (var t = change.sprite.transform; t != null; t = t.parent) names.Insert(0, t.name);
                report.repaired.Add(new Change { asset = change.asset, hierarchy = string.Join("/", names.ToArray()),
                    property = change.property, atlas = AssetDatabase.GetAssetPath(change.sprite.atlas),
                    sprite = change.sprite.spriteName, replacement = AssetDatabase.GetAssetPath(change.replacement) });
            }
            AssetDatabase.SaveAssets();
            foreach (string path in pending.Select(p => p.asset).Distinct())
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        File.WriteAllText(System.IO.Path.Combine(root, "Verification/sprite-cache-repair.json"), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }
}
