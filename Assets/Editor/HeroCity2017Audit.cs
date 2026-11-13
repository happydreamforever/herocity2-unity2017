using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class HeroCity2017Audit
{
    [Serializable] public class InputRow { public string asset; public string guid; public string expectedType; public string expectedName; public int expectedWidth; public int expectedHeight; public int expectedMipCount; }
    [Serializable] public class TextureLink { public string material; public string property; public string texture; }
    [Serializable] public class Input { public InputRow[] rows; public TextureLink[] textureLinks; }
    [Serializable] public class AssetResult
    {
        public string path;
        public string expectedGuid;
        public string actualGuid;
        public string importer;
        public string mainType;
        public int subassets;
        public string mainName;
        public int missingScripts;
        public bool dynamicFont;
        public string[] fontNames;
        public int vertices;
        public int bindPoses;
        public int width;
        public int height;
        public int mipCount;
        public string textureFormat;
        public bool avatarValid;
        public bool avatarHuman;
    }
    [Serializable] public class Report
    {
        public string unity;
        public int audioReimported;
        public int textureLinksChecked;
        public List<string> errors = new List<string>();
        public List<AssetResult> assets = new List<AssetResult>();
    }
    static string Root { get { return Directory.GetParent(Application.dataPath).FullName; } }

    [Serializable] public class MaterialInput { public string[] paths; }
    [Serializable] public class MaterialResult { public string asset; public string name; public string shader; public string[] properties; }
    [Serializable] public class MaterialReport { public List<MaterialResult> rows = new List<MaterialResult>(); public List<string> errors = new List<string>(); }
    public static void InspectRequiredMaterials()
    {
        var report = new MaterialReport();
        try
        {
            var input = JsonUtility.FromJson<MaterialInput>(File.ReadAllText(System.IO.Path.Combine(Root, "Verification/material-audit-input.json")));
            foreach (string path in input.paths)
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null || material.shader == null) { report.errors.Add("Missing material/shader: " + path); continue; }
                var properties = new List<string>();
                for (int i = 0; i < ShaderUtil.GetPropertyCount(material.shader); i++) properties.Add(ShaderUtil.GetPropertyName(material.shader, i));
                report.rows.Add(new MaterialResult { asset = path, name = material.name, shader = material.shader.name, properties = properties.ToArray() });
            }
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        File.WriteAllText(System.IO.Path.Combine(Root, "Verification/material-source-audit.json"), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }

    [Serializable] public class MaterialUsageReport { public List<string> materials = new List<string>(); public List<string> runtimeMaterials = new List<string>(); public List<string> errors = new List<string>(); public int sceneCount; public int assetRoots; public bool runtimeObjectScopeAudited; }
    static void CollectRuntimeMaterials(UnityEngine.Object obj, HashSet<int> visited, HashSet<string> paths)
    {
        if (obj == null || !visited.Add(obj.GetInstanceID())) return;
        var material = obj as Material;
        if (material != null)
        {
            string path = AssetDatabase.GetAssetPath(material);
            if (path.StartsWith("Assets/")) paths.Add(path);
            return;
        }
        var go = obj as GameObject;
        if (go != null)
        {
            foreach (var c in go.GetComponents<Component>()) CollectRuntimeMaterials(c, visited, paths);
            foreach (Transform child in go.transform) CollectRuntimeMaterials(child.gameObject, visited, paths);
            return;
        }
        if (obj is Texture || obj is Mesh || obj is Shader || obj is Avatar || obj is AnimationClip || obj is AudioClip || obj is MonoScript) return;
        var component = obj as Component;
        if (component != null) CollectRuntimeMaterials(component.gameObject, visited, paths);
        var font = obj as Font;
        if (font != null) { CollectRuntimeMaterials(font.material, visited, paths); return; }
        var serialized = new SerializedObject(obj);
        var property = serialized.GetIterator();
        while (property.Next(true))
        {
            if (property.propertyType != SerializedPropertyType.ObjectReference) continue;
            // These are editor correspondence/ownership links, stripped from
            // player serialization. Following them pulls unused FBX prototypes.
            if (property.name == "m_PrefabParentObject" || property.name == "m_PrefabInternal" ||
                property.name == "m_CorrespondingSourceObject" || property.name == "m_PrefabInstance" ||
                property.name == "m_PrefabAsset" || property.name == "m_GameObject" || property.name == "m_Father") continue;
            CollectRuntimeMaterials(property.objectReferenceValue, visited, paths);
        }
    }
    static void CollectMaterials(UnityEngine.Object[] roots, HashSet<string> paths)
    {
        foreach (var material in EditorUtility.CollectDependencies(roots).OfType<Material>())
        {
            string path = AssetDatabase.GetAssetPath(material);
            if (path.StartsWith("Assets/")) paths.Add(path);
        }
    }
    public static void InspectMaterialUsage()
    {
        var report = new MaterialUsageReport();
        var paths = new HashSet<string>();
        var runtimePaths = new HashSet<string>();
        var visited = new HashSet<int>();
        try
        {
            foreach (var entry in EditorBuildSettings.scenes.Where(s => s.enabled))
            {
                visited.Clear();
                var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(entry.path, UnityEditor.SceneManagement.OpenSceneMode.Single);
                CollectMaterials(scene.GetRootGameObjects(), paths);
                foreach (var go in scene.GetRootGameObjects()) CollectRuntimeMaterials(go, visited, runtimePaths);
                if (RenderSettings.skybox != null) CollectMaterials(new UnityEngine.Object[] { RenderSettings.skybox }, paths);
                CollectRuntimeMaterials(RenderSettings.skybox, visited, runtimePaths);
                report.sceneCount++;
            }
            var manifest = JsonUtility.FromJson<HeroCity2017Build.Manifest>(File.ReadAllText(System.IO.Path.Combine(Root, "Migration/bundles.json")));
            visited.Clear();
            var sources = manifest.rows.SelectMany(r => r.sources ?? new string[0]).ToList();
            sources.AddRange(manifest.rows.Where(r => !string.IsNullOrEmpty(r.embeddedFontSource)).Select(r => r.embeddedFontSource));
            sources.AddRange(AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/") && p.Contains("/Resources/") && !p.Contains("/Editor/") && !AssetDatabase.IsValidFolder(p)));
            foreach (string source in sources.Distinct())
            {
                var objects = AssetDatabase.LoadAllAssetsAtPath(source);
                CollectMaterials(objects, paths);
                foreach (var obj in objects) CollectRuntimeMaterials(obj, visited, runtimePaths);
                report.assetRoots++;
            }
            report.materials = paths.OrderBy(p => p).ToList();
            report.runtimeMaterials = runtimePaths.OrderBy(p => p).ToList();
            report.runtimeObjectScopeAudited = true;
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
        File.WriteAllText(System.IO.Path.Combine(Root, "Verification/material-runtime-usage.json"), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }

    [Serializable] public class MeshInputRow { public string guid; public long fileID; }
    [Serializable] public class MeshInput { public MeshInputRow[] rows; }
    [Serializable] public class Subasset { public string asset; public string name; public string type; public long fileID; }
    [Serializable] public class SubassetReport { public List<Subasset> rows = new List<Subasset>(); }

    public static void InspectModelSubassets()
    {
        var input = JsonUtility.FromJson<MeshInput>(File.ReadAllText(System.IO.Path.Combine(Root, "Verification/broken-mesh-reference-input.json")));
        var report = new SubassetReport();
        var mode = typeof(SerializedObject).GetProperty("inspectorMode", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        foreach (string guid in input.rows.Select(r => r.guid).Distinct())
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (string.IsNullOrEmpty(path)) continue;
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (!(obj is Mesh) && !(obj is Avatar)) continue;
                var serialized = new SerializedObject(obj);
                mode.SetValue(serialized, InspectorMode.Debug, null);
                var id = serialized.FindProperty("m_LocalIdentfierInFile");
                report.rows.Add(new Subasset { asset = path, name = obj.name, type = obj.GetType().Name,
                    fileID = id == null ? -1 : id.longValue });
            }
        }
        File.WriteAllText(System.IO.Path.Combine(Root, "Verification/model-subassets.json"), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(0);
    }

    public static void ImportAndReport()
    {
        Run(true);
    }

    public static void RecheckAssets()
    {
        Run(false);
    }

    static void Run(bool reimportAudio)
    {
        var report = new Report { unity = Application.unityVersion };
        try
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach (string path in AssetDatabase.GetAllAssetPaths().Where(p => reimportAudio && p.StartsWith("Assets/")))
            {
                string extension = System.IO.Path.GetExtension(path).ToLowerInvariant();
                if (extension != ".ogg" && extension != ".mp3" && extension != ".wav") continue;
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                report.audioReimported++;
                if (clip == null || clip.samples <= 0) report.errors.Add("Audio import failed: " + path);
            }
            var input = JsonUtility.FromJson<Input>(File.ReadAllText(System.IO.Path.Combine(Root, "Verification/import-audit-input.json")));
            foreach (var row in input.rows)
            {
                var importer = AssetImporter.GetAtPath(row.asset);
                var main = AssetDatabase.LoadMainAssetAtPath(row.asset);
                var result = new AssetResult {
                    path = row.asset, expectedGuid = row.guid,
                    actualGuid = AssetDatabase.AssetPathToGUID(row.asset),
                    importer = importer == null ? "missing" : importer.GetType().Name,
                    mainType = main == null ? "missing" : main.GetType().Name,
                    subassets = AssetDatabase.LoadAllAssetsAtPath(row.asset).Length
                };
                report.assets.Add(result);
                result.mainName = main == null ? "" : main.name;
                var go = main as GameObject;
                if (go != null)
                {
                    result.missingScripts = go.GetComponentsInChildren<Component>(true).Count(c => c == null);
                    if (result.missingScripts > 0) report.errors.Add("Missing components: " + row.asset);
                }
                var font = main as Font;
                if (font != null) { result.dynamicFont = font.dynamic; result.fontNames = font.fontNames; }
                var mesh = main as Mesh;
                if (mesh != null) { result.vertices = mesh.vertexCount; result.bindPoses = mesh.bindposes.Length; }
                var avatar = main as Avatar;
                if (avatar != null)
                {
                    result.avatarValid = avatar.isValid;
                    result.avatarHuman = avatar.isHuman;
                    if (!avatar.isValid) report.errors.Add("Recovered avatar invalid: " + row.asset);
                }
                var texture = main as Texture2D;
                if (texture != null)
                {
                    result.width = texture.width;
                    result.height = texture.height;
                    result.mipCount = texture.mipmapCount;
                    result.textureFormat = texture.format.ToString();
                    if (row.expectedWidth > 0 && (result.width != row.expectedWidth || result.height != row.expectedHeight || result.mipCount != row.expectedMipCount))
                        report.errors.Add("Texture dimensions/mip count changed: " + row.asset);
                }
                if (result.actualGuid != row.guid) report.errors.Add("GUID mismatch: " + row.asset);
                if (main == null) report.errors.Add("No main asset: " + row.asset);
                if (!string.IsNullOrEmpty(row.expectedType) && result.mainType != row.expectedType)
                    report.errors.Add("Main type mismatch: " + row.asset);
                if (!string.IsNullOrEmpty(row.expectedName) && result.mainName != row.expectedName)
                    report.errors.Add("Main name mismatch: " + row.asset);
            }
            foreach (var link in input.textureLinks ?? new TextureLink[0])
            {
                AssetDatabase.ImportAsset(link.material, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
                var material = AssetDatabase.LoadAssetAtPath<Material>(link.material);
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(link.texture);
                report.textureLinksChecked++;
                if (material == null || texture == null || !material.HasProperty(link.property) || material.GetTexture(link.property) != texture)
                    report.errors.Add("Recovered material texture link failed: " + link.material + ":" + link.property +
                        "; shader=" + (material == null || material.shader == null ? "missing" : material.shader.name) +
                        "; actual=" + (material == null || !material.HasProperty(link.property) ? "no property" : AssetDatabase.GetAssetPath(material.GetTexture(link.property))) +
                        "; expected=" + AssetDatabase.GetAssetPath(texture));
            }
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        File.WriteAllText(System.IO.Path.Combine(Root, reimportAudio ? "Verification/native-import-audit.json" : "Verification/native-assets-audit.json"), JsonUtility.ToJson(report, true));
        Debug.Log("Native import audit: " + report.assets.Count + " recovered assets; " + report.audioReimported +
                  " audio files; " + report.errors.Count + " audit failures.");
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }
}
