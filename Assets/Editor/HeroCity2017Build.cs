using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Xml;
using UnityEditor;
using UnityEngine;

// Unique staged roots embed each bundle's dependencies independently.
// The manifest gate rejects any cross-bundle dependency introduced by the pipeline.
public static class HeroCity2017Build
{
    [Serializable] public class Generated { public string name; public string content; }
    [Serializable] public class Missing { public string name; public string type; }
    [Serializable] public class RootContract { public string source; public string name; public string[] childPaths; public string[] components; public string[] legacyClips; }
    [Serializable] public class Row
    {
        public string output;
        public string[] sources;
        public Generated[] generated;
        public Missing[] unresolved;
        public string mainAssetName;
        public string mainAssetType;
        public string runtimeMainType;
        public bool mainAssetIsNull;
        public bool legacyEmpty;
        public string legacySha256;
        public bool recoveredNativeGraph;
        // Native graph selected per bundle where a reused historical GUID had
        // different shipped contents in different legacy bundles.
        public bool recoveredVariantGraph;
        public string embeddedFontSource;
        public RootContract[] rootContracts;
    }
    [Serializable] public class Manifest { public Row[] rows; }
    [Serializable] public class DependencyAudit { public string[] unresolved_guids; }
    [Serializable] public class BuildCheck { public string output; public string mainName; public string mainType; public int contentCount; public int dependencyCount; public string sha256; }
    [Serializable] public class BuildReport
    {
        public string unity;
        public string target;
        public string stage;
        public bool installed;
        public string contentRoot;
        public string strategy = "Unique staged roots with embedded dependencies";
        public int resourceCatalogEntries;
        public string resourceCatalogVersion;
        public List<BuildCheck> bundles = new List<BuildCheck>();
        public List<string> errors = new List<string>();
    }
    [Serializable] public class InputCheck { public string output; public string expectedName; public string expectedType; public string[] actual; }
    [Serializable] public class InputReport { public List<InputCheck> rows = new List<InputCheck>(); public List<string> errors = new List<string>(); }
    static string Root { get { return Directory.GetParent(Application.dataPath).FullName; } }
    static string InstalledContentRoot
    {
        get { return EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android
            ? System.IO.Path.Combine(Root, "Builds/Android/Content/StreamingAssets") : Application.streamingAssetsPath; }
    }
    static Manifest ReadManifest()
    {
        return JsonUtility.FromJson<Manifest>(File.ReadAllText(System.IO.Path.Combine(Root, "Migration/bundles.json")));
    }
    static string MainType(Row row) { return string.IsNullOrEmpty(row.runtimeMainType) ? row.mainAssetType : row.runtimeMainType; }
    static void ValidateRootComponents(Row row, UnityEngine.Object[] objects)
    {
        foreach (var contract in row.rootContracts ?? new RootContract[0])
        {
            int index = Array.IndexOf(row.sources, contract.source);
            var go = index < 0 || index >= objects.Length ? null : objects[index] as GameObject;
            if (go == null) throw new InvalidOperationException("Required root is not a GameObject: " + contract.source);
            if (!string.IsNullOrEmpty(contract.name) && go.name != contract.name)
                throw new InvalidOperationException("Original case-sensitive root name changed: " + row.output + ": " + contract.name);
            foreach (string child in contract.childPaths ?? new string[0])
                if (go.transform.Find(child) == null)
                    throw new InvalidOperationException("Original required child path missing: " + row.output + ": " + child);
            var actual = go.GetComponents<Component>().Where(c => c != null).Select(c => c.GetType().Name).ToArray();
            foreach (string component in contract.components)
                if (!actual.Contains(component)) throw new InvalidOperationException("Original component contract missing " + component + ": " + row.output + ": " + contract.source);
            foreach (string clipName in contract.legacyClips ?? new string[0])
            {
                var animation = go.GetComponent<Animation>();
                var clip = animation == null ? null : animation.GetClip(clipName);
                if (clip == null || !clip.legacy)
                    throw new InvalidOperationException("Original legacy animation clip missing or incompatible: " + row.output + ": " + clipName);
            }
        }
    }
    public static void AuditBundleInputs()
    {
        var report = new InputReport();
        try
        {
            foreach (var row in ReadManifest().rows)
            {
                var objects = (row.sources ?? new string[0]).Select(AssetDatabase.LoadMainAssetAtPath).ToArray();
                ValidateRootComponents(row, objects);
                var check = new InputCheck { output = row.output, expectedName = row.mainAssetName, expectedType = MainType(row),
                    actual = objects.Select(o => o == null ? "missing" : o.GetType().Name + ":" + o.name).Concat((row.generated ?? new Generated[0]).Select(g => "SysUIData:" + g.name)).ToArray() };
                report.rows.Add(check);
                if (objects.Any(o => o == null)) report.errors.Add("Missing input: " + row.output);
                if (!row.mainAssetIsNull)
                {
                    int matches = objects.Count(o => o != null && o.name == row.mainAssetName && o.GetType().Name == MainType(row));
                    if (row.mainAssetType == "MonoBehaviour") matches += (row.generated ?? new Generated[0]).Count(g => g.name == row.mainAssetName);
                    bool stagedCaseClone = row.mainAssetType == "GameObject" && objects.Length == 1 && objects[0] is GameObject &&
                        string.Equals(objects[0].name, row.mainAssetName, StringComparison.OrdinalIgnoreCase) &&
                        row.sources[0].EndsWith(".prefab", StringComparison.OrdinalIgnoreCase);
                    if (matches != 1 && !stagedCaseClone) report.errors.Add("Main contract mismatch: " + row.output + " expected " + MainType(row) + ":" + row.mainAssetName + ", actual " + string.Join(", ", check.actual));
                }
            }
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        File.WriteAllText(System.IO.Path.Combine(Root, "Verification/bundle-input-audit.json"), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }

    [MenuItem("HeroCity2 2017/Validate rebuild inputs")]
    public static void Validate()
    {
        if (!Application.unityVersion.StartsWith("2017.4."))
            throw new InvalidOperationException("Open this project with Unity 2017.4.40f1.");
        string graphics = File.ReadAllText(System.IO.Path.Combine(Root, "ProjectSettings/GraphicsSettings.asset"));
        if (!System.Text.RegularExpressions.Regex.IsMatch(graphics, @"(?m)^\s*m_LightmapStripping:\s*1\s*$") ||
            !System.Text.RegularExpressions.Regex.IsMatch(graphics, @"(?m)^\s*m_LightmapKeepPlain:\s*1\s*$"))
            throw new InvalidOperationException("Streamed battle maps require manual lightmap modes with baked non-directional variants retained.");
        var audit = JsonUtility.FromJson<DependencyAudit>(File.ReadAllText(
            System.IO.Path.Combine(Root, "Migration/source-imports.json")));
        if (audit.unresolved_guids != null && audit.unresolved_guids.Length > 0)
            throw new InvalidOperationException("Resolve missing dependency GUIDs in Migration/source-imports.json before building.");
        var manifest = ReadManifest();
        if (manifest == null || manifest.rows == null || manifest.rows.Length == 0)
            throw new InvalidOperationException("Missing bundle manifest.");
        var errors = manifest.rows.Where(r =>
            (r.unresolved != null && r.unresolved.Length > 0) ||
            string.IsNullOrEmpty(r.legacySha256) ||
            (!r.legacyEmpty && (r.sources == null || r.sources.Length == 0) && (r.generated == null || r.generated.Length == 0)) ||
            (r.sources ?? new string[0]).Any(s => !File.Exists(System.IO.Path.Combine(Root, s))))
            .Select(r => r.output).ToArray();
        if (errors.Length > 0)
            throw new InvalidOperationException("Unresolved bundle inputs (not safe to build): " + string.Join(", ", errors));
        var scenes = JsonUtility.FromJson<HeroCity2017SceneAudit.Report>(File.ReadAllText(
            System.IO.Path.Combine(Root, "Verification/scene-prefab-audit.json")));
        if (!scenes.dependencyScopeAudited || scenes.errors.Count != 0 || scenes.requiredFindings != 0 || scenes.scenes != EditorBuildSettings.scenes.Count(s => s.enabled))
            throw new InvalidOperationException("Resolve required scene/prefab dependencies before a full build; retain optional findings in the audit report.");
        Debug.Log("Validated " + manifest.rows.Length + " bundle definitions.");
    }

    [MenuItem("HeroCity2 2017/Rebuild bundles for active platform")]
    public static void RebuildBundles()
    {
        Validate();
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
            using (var settings = new AndroidBuildSettings(false)) BuildRows(ReadManifest().rows, true);
        else BuildRows(ReadManifest().rows, true);
    }

    // Stage recovered graphs, format conversions, legacy casing and empty content.
    // This integration check does not install content or bypass the release gate.
    public static void RebuildRecoverySamples()
    {
        try
        {
            var all = ReadManifest().rows;
            var casing = all.First(r => r.mainAssetType == "GameObject" && r.sources.Length == 1 && r.sources[0].EndsWith(".prefab") &&
                AssetDatabase.LoadMainAssetAtPath(r.sources[0]).name != r.mainAssetName &&
                string.Equals(AssetDatabase.LoadMainAssetAtPath(r.sources[0]).name, r.mainAssetName, StringComparison.OrdinalIgnoreCase));
            // Mapping repairs can give a former case alias its own source.
            // Keep testing independent bundles that share a canonical input.
            var aliases = all.Where(r => r.sources != null && r.sources.Length > 0)
                .GroupBy(r => string.Join("\n", r.sources)).First(g => g.Count() > 1).Take(2).ToArray();
            var generated = all.First(r => r.generated != null && r.generated.Length > 0);
            var rows = all.Where(r => r.recoveredNativeGraph || r.recoveredVariantGraph || r.legacyEmpty || !string.IsNullOrEmpty(r.runtimeMainType) || r == casing || aliases.Contains(r) || r == generated).ToArray();
            if (rows.Length < 8 || rows.Count(r => r.legacyEmpty) != 1) throw new InvalidOperationException("Missing recovery graph/empty-bundle samples.");
            BuildRows(rows, false);
            EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    // Fast platform-compiler gate for the legacy heat-distortion shader.  The
    // full build detects shader errors too, but this isolates every bundle that
    // actually depends on the shader before repeating the complete rebuild.
    public static void RebuildHeatDistortShaderSamples()
    {
        try
        {
            const string shader = "Assets/MigrationDependencies/189adc606b3b36549acb7815af025188/Effect-Additive-HeatDistort.shader";
            var rows = ReadManifest().rows.Where(r => (r.sources ?? new string[0]).Any(source =>
                AssetDatabase.GetDependencies(source, true).Contains(shader))).ToArray();
            if (rows.Length == 0) throw new InvalidOperationException("Heat-distortion shader has no bundle consumer.");
            BuildRows(rows, false);
            EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    sealed class Prepared
    {
        public Row row;
        public string[] sources;
        public UnityEngine.Object[] content;
        public HeroCityBundleEntry entry;
        public string[] contentNames;
        public string[] contentTypes;
        public string mainType;
        public AssetBundleBuild build;
    }

    static void BuildRows(Row[] rows, bool install)
    {
        HeroCity2017ShaderDiagnostics.RequireCleanShaders(rows.SelectMany(r => r.sources ?? new string[0]), false);
        string stage = System.IO.Path.Combine(Root,
            (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android ? "Builds/Android/Bundles/" : "Builds/Bundles/" + EditorUserBuildSettings.activeBuildTarget + "/") + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        var report = new BuildReport { unity = Application.unityVersion,
            target = EditorUserBuildSettings.activeBuildTarget.ToString(), stage = stage, contentRoot = InstalledContentRoot };
        const string generatedDir = "Assets/MigrationGenerated";
        if (AssetDatabase.IsValidFolder(generatedDir))
            throw new InvalidOperationException("Remove a previous incomplete MigrationGenerated build before rebuilding.");
        AssetDatabase.CreateFolder("Assets", "MigrationGenerated");
        var shaderErrors = new List<string>();
        Application.LogCallback captureShaderError = (message, stack, type) => {
            if (message.StartsWith("Shader error", StringComparison.OrdinalIgnoreCase))
                lock (shaderErrors) shaderErrors.Add(message);
        };
        Application.logMessageReceivedThreaded += captureShaderError;
        try
        {
            // Import all copied roots together. Per-row StopAssetEditing caused
            // repeated assembly reloads in Unity 2017 during large rebuilds.
            var stagedSources = new Dictionary<Row, List<string>>();
            double stagingStarted = EditorApplication.timeSinceStartup;
            AssetDatabase.StartAssetEditing();
            try
            {
                int stageIndex = 0;
                foreach (var row in rows)
                {
                    if (row.output.Contains("..") || System.IO.Path.IsPathRooted(row.output))
                        throw new InvalidOperationException("Unsafe bundle path.");
                    string rowDir = generatedDir + "/" + stageIndex++;
                    var sources = new List<string>();
                    // Every explicit root retains its own unique staged GUID;
                    // canonical dependencies remain embedded independently.
                    AssetDatabase.CreateFolder(generatedDir, System.IO.Path.GetFileName(rowDir));
                    int sourceIndex = 0;
                    foreach (var source in row.sources ?? new string[0])
                    {
                        string sourceDir = rowDir + "/source" + sourceIndex++;
                        AssetDatabase.CreateFolder(rowDir, System.IO.Path.GetFileName(sourceDir));
                        string stagedName = System.IO.Path.GetFileName(source);
                        if (row.mainAssetType == "GameObject" && row.sources.Length == 1 && source.EndsWith(".prefab") &&
                            string.Equals(AssetDatabase.LoadMainAssetAtPath(source).name, row.mainAssetName, StringComparison.OrdinalIgnoreCase))
                            stagedName = row.mainAssetName + ".prefab";
                        string clonePath = sourceDir + "/" + stagedName;
                        if (!AssetDatabase.CopyAsset(source, clonePath)) throw new InvalidOperationException("Failed to stage source: " + source);
                        sources.Add(clonePath);
                    }
                    stagedSources.Add(row, sources);
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            Debug.Log("Staged " + rows.Length + " bundle rows in one root import batch (" +
                (EditorApplication.timeSinceStartup - stagingStarted).ToString("F1") + "s).");
            var prepared = new List<Prepared>();
            int index = 0;
            foreach (var row in rows)
            {
                string rowDir = generatedDir + "/" + index++;
                var sources = stagedSources[row];
                if (row.mainAssetType == "GameObject" && sources.Count == 1)
                {
                    var clone = AssetDatabase.LoadAssetAtPath<GameObject>(sources[0]);
                    if (clone != null && clone.name != row.mainAssetName && string.Equals(clone.name, row.mainAssetName, StringComparison.OrdinalIgnoreCase))
                    {
                        clone.name = row.mainAssetName;
                        EditorUtility.SetDirty(clone);
                    }
                }
                if (!string.IsNullOrEmpty(row.embeddedFontSource))
                {
                    if (sources.Count != 1) throw new InvalidOperationException("Expected one original font root.");
                    var originalFont = AssetDatabase.LoadAssetAtPath<Font>(sources[0]);
                    var sourceFont = AssetDatabase.LoadAssetAtPath<Font>(row.embeddedFontSource);
                    if (originalFont == null || sourceFont == null || !sourceFont.dynamic)
                        throw new InvalidOperationException("Missing embedded dynamic font: " + row.output);
                    var font = UnityEngine.Object.Instantiate(sourceFont);
                    font.name = originalFont.name;
                    font.fontNames = originalFont.fontNames;
                    string fontPath = rowDir + "/" + font.name + ".asset";
                    AssetDatabase.CreateAsset(font, fontPath);
                    sources.Clear(); sources.Add(fontPath);
                }
                foreach (var generated in row.generated ?? new Generated[0])
                {
                    var asset = ScriptableObject.CreateInstance<SysUIData>();
                    asset.name = generated.name; asset.content = generated.content;
                    string path = rowDir + "/" + generated.name + ".asset";
                    AssetDatabase.CreateAsset(asset, path); sources.Add(path);
                }
                var content = sources.Select(AssetDatabase.LoadMainAssetAtPath).ToArray();
                if (content.Any(o => o == null)) throw new InvalidOperationException("An input failed to import: " + row.output);
                ValidateRootComponents(row, content);
                foreach (var go in content.OfType<GameObject>())
                    if (go.GetComponentsInChildren<Component>(true).Any(c => c == null))
                        throw new InvalidOperationException("Missing component in bundle root: " + row.output);
                var entry = ScriptableObject.CreateInstance<HeroCityBundleEntry>();
                entry.name = BundleMainAssetShim.EntryName; entry.contentAssets = content;
                entry.legacyPath = row.output; entry.legacyEmpty = row.legacyEmpty;
                if (!row.mainAssetIsNull)
                {
                    var candidates = content.Where(o => o.name == row.mainAssetName &&
                        (o.GetType().Name == MainType(row) || (row.mainAssetType == "MonoBehaviour" && o is SysUIData))).ToArray();
                    if (candidates.Length != 1) throw new InvalidOperationException("Cannot identify original main object: " + row.output);
                    entry.mainAsset = candidates[0];
                }
                if (row.legacyEmpty && (content.Length != 0 || !row.mainAssetIsNull)) throw new InvalidOperationException("Invalid empty-bundle contract: " + row.output);
                string entryPath = rowDir + "/" + BundleMainAssetShim.EntryName + ".asset";
                AssetDatabase.CreateAsset(entry, entryPath); sources.Add(entryPath);
                prepared.Add(new Prepared { row = row, sources = sources.ToArray(), content = content, entry = entry,
                    contentNames = content.Select(o => o.name).ToArray(), contentTypes = content.Select(o => o.GetType().FullName).ToArray(),
                    mainType = entry.mainAsset == null ? "" : entry.mainAsset.GetType().Name,
                    build = new AssetBundleBuild { assetBundleName = row.output.ToLowerInvariant(), assetNames = sources.ToArray() } });
            }
            AssetDatabase.SaveAssets();
            var result = BuildPipeline.BuildAssetBundles(stage, prepared.Select(p => p.build).ToArray(),
                BuildAssetBundleOptions.ForceRebuildAssetBundle, EditorUserBuildSettings.activeBuildTarget);
            lock (shaderErrors)
                if (shaderErrors.Count != 0) throw new InvalidOperationException("Shader compilation failed: " + string.Join("\n", shaderErrors.ToArray()));
            if (result == null) throw new InvalidOperationException("Bundle rebuild failed.");
            foreach (var item in prepared)
            {
                var row = item.row; string name = item.build.assetBundleName;
                if (result.GetAllDependencies(name).Length != 0)
                    throw new InvalidOperationException("Independent bundle acquired an external dependency: " + row.output + ": " + string.Join(",", result.GetAllDependencies(name)));
                var check = AssetBundle.LoadFromFile(System.IO.Path.Combine(stage, name));
                if (check == null) throw new InvalidOperationException("Bundle verification failed: " + row.output);
                try
                {
                    foreach (var source in item.sources)
                        if (check.LoadAsset(source) == null) throw new InvalidOperationException("Missing rebuilt asset: " + source);
                    var main = check.MainAsset(); var loaded = check.ContentAssets();
                    if (loaded.Length != item.content.Length || loaded.Any(o => o == null)) throw new InvalidOperationException("Content contract changed: " + row.output);
                    ValidateRootComponents(row, loaded);
                    if (row.mainAssetIsNull ? main != null : main == null || main.name != row.mainAssetName) throw new InvalidOperationException("Main-object contract changed: " + row.output + " expected=" + row.mainAssetName + " actual=" + (main == null ? "null" : main.name));
                    if (main != null && main.GetType().Name != item.mainType) throw new InvalidOperationException("Main-object type changed: " + row.output);
                    for (int i = 0; i < loaded.Length; i++)
                        if (loaded[i].name != item.contentNames[i] || loaded[i].GetType().FullName != item.contentTypes[i]) throw new InvalidOperationException("Content order/type changed: " + row.output);
                    foreach (var generated in row.generated ?? new Generated[0])
                    {
                        var data = loaded.OfType<SysUIData>().SingleOrDefault(o => o.name == generated.name);
                        if (data == null || data.content != generated.content) throw new InvalidOperationException("UI data changed: " + row.output);
                    }
                    report.bundles.Add(new BuildCheck { output = row.output, mainName = main == null ? "" : main.name,
                        mainType = main == null ? "" : main.GetType().Name, contentCount = loaded.Length,
                        dependencyCount = result.GetAllDependencies(name).Length, sha256 = FileSha256(System.IO.Path.Combine(stage, name)) });
                }
                finally { check.Unload(true); }
                Debug.Log("Rebuilt and verified " + row.output);
            }
            if (install) InstallVerifiedContent(rows, stage, report);
            report.installed = install;
            if (install && EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android) AssetDatabase.Refresh();
        }
        catch (Exception e) { report.errors.Add(e.ToString()); throw; }
        finally
        {
            Application.logMessageReceivedThreaded -= captureShaderError;
            File.WriteAllText(System.IO.Path.Combine(Root, install ? "Verification/bundle-build.json" : "Verification/bundle-recovery-samples.json"), JsonUtility.ToJson(report, true));
            if (install) File.WriteAllText(System.IO.Path.Combine(Root, "Verification/bundle-build-" + report.target + ".json"), JsonUtility.ToJson(report, true));
            AssetDatabase.DeleteAsset(generatedDir);
        }
    }

    static string FileSha256(string path)
    {
        using (var stream = File.OpenRead(path))
        using (var hash = SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
    }

    static void InstallVerifiedContent(Row[] rows, string stage, BuildReport report)
    {
        var catalog = new XmlDocument();
        string originalCatalog = System.IO.Path.Combine(Application.streamingAssetsPath, "ResVersion.xml");
        catalog.Load(originalCatalog);
        var stamp = DateTime.UtcNow;
        report.resourceCatalogVersion = "2017.4." + (int)(stamp.Date - new DateTime(2020, 1, 1)).TotalDays + "." + (int)stamp.TimeOfDay.TotalSeconds;
        catalog.DocumentElement.SetAttribute("Version", report.resourceCatalogVersion);
        foreach (XmlElement entry in catalog.SelectNodes("/VersionAssets/VersionAsset"))
        {
            string expected = entry.GetAttribute("Path") + "/" + entry.GetAttribute("ID") + ".assetBundle";
            var row = rows.SingleOrDefault(r => string.Equals(r.output, expected, StringComparison.OrdinalIgnoreCase));
            if (row == null) throw new InvalidOperationException("Resource catalog entry has no rebuilt bundle: " + expected);
            byte[] bytes = File.ReadAllBytes(System.IO.Path.Combine(stage, row.output.ToLowerInvariant()));
            byte[] checksum;
            using (var md5 = MD5.Create()) checksum = md5.ComputeHash(md5.ComputeHash(bytes));
            // Preserve the original protocol's unpadded uppercase double-MD5.
            entry.SetAttribute("Md5", string.Concat(checksum.Select(b => b.ToString("X")).ToArray()));
            entry.SetAttribute("Size", ((bytes.LongLength + 1023) / 1024).ToString());
            entry.SetAttribute("File", row.output);
            report.resourceCatalogEntries++;
        }
        catalog.Save(System.IO.Path.Combine(stage, "ResVersion.xml"));
        string baseline = System.IO.Path.Combine(Root, "Migration/before-resource-catalog-rebuild/ResVersion.xml");
        if (!File.Exists(baseline)) { Directory.CreateDirectory(System.IO.Path.GetDirectoryName(baseline)); File.Copy(originalCatalog, baseline); }
        string candidate = System.IO.Path.Combine(stage, "StreamingAssets");
        Directory.CreateDirectory(candidate);
        foreach (string path in Directory.GetFiles(Application.streamingAssetsPath, "*", SearchOption.AllDirectories))
        {
            string dest = System.IO.Path.Combine(candidate, path.Substring(Application.streamingAssetsPath.Length + 1));
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(dest)); File.Copy(path, dest);
        }
        foreach (var row in rows)
        {
            string destination = System.IO.Path.Combine(candidate, row.output);
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(destination));
            File.Copy(System.IO.Path.Combine(stage, row.output.ToLowerInvariant()), destination, true);
        }
        File.Copy(System.IO.Path.Combine(stage, "ResVersion.xml"), System.IO.Path.Combine(candidate, "ResVersion.xml"), true);
        ValidateInstalledCandidate(candidate, rows, catalog);
        string destinationRoot = InstalledContentRoot;
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(destinationRoot));
        string previous = System.IO.Path.Combine(stage, "previous-StreamingAssets");
        bool hadPrevious = Directory.Exists(destinationRoot);
        if (hadPrevious) Directory.Move(destinationRoot, previous);
        try { Directory.Move(candidate, destinationRoot); }
        catch { if (hadPrevious) Directory.Move(previous, destinationRoot); throw; }
        report.contentRoot = destinationRoot;
    }

    // The updater uses a historical, unpadded double-MD5 protocol.  Validate the
    // candidate tree before replacing StreamingAssets so a catalog can never point
    // at a missing, mis-cased, or differently hashed rebuilt bundle.
    static void ValidateInstalledCandidate(string candidate, Row[] rows, XmlDocument catalog)
    {
        var outputs = rows.ToDictionary(r => r.output, StringComparer.OrdinalIgnoreCase);
        var cataloged = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (XmlElement entry in catalog.SelectNodes("/VersionAssets/VersionAsset"))
        {
            string file = entry.GetAttribute("File");
            Row row;
            if (string.IsNullOrEmpty(file) || !outputs.TryGetValue(file, out row))
                throw new InvalidOperationException("Resource catalog output is not rebuilt: " + file);
            string path = System.IO.Path.Combine(candidate, row.output);
            if (!File.Exists(path)) throw new InvalidOperationException("Catalog bundle missing from candidate: " + row.output);
            byte[] bytes = File.ReadAllBytes(path);
            byte[] first;
            byte[] second;
            using (var md5 = MD5.Create()) { first = md5.ComputeHash(bytes); second = md5.ComputeHash(first); }
            string checksum = string.Concat(second.Select(b => b.ToString("X")).ToArray());
            if (entry.GetAttribute("Md5") != checksum)
                throw new InvalidOperationException("Catalog checksum mismatch: " + row.output);
            if (entry.GetAttribute("Size") != ((bytes.LongLength + 1023) / 1024).ToString())
                throw new InvalidOperationException("Catalog size mismatch: " + row.output);
            cataloged.Add(row.output);
        }
        if (cataloged.Count != catalog.SelectNodes("/VersionAssets/VersionAsset").Count)
            throw new InvalidOperationException("Duplicate resource catalog output.");
        foreach (var row in rows)
            if (!File.Exists(System.IO.Path.Combine(candidate, row.output)))
                throw new InvalidOperationException("Rebuilt bundle missing from candidate: " + row.output);
    }

    static BuildReport RequireVerifiedContent()
    {
        var target = EditorUserBuildSettings.activeBuildTarget;
        string reportPath = System.IO.Path.Combine(Root, "Verification/bundle-build-" + target + ".json");
        if (!File.Exists(reportPath)) throw new InvalidOperationException("Build and verify all bundles for " + target + " first.");
        var report = JsonUtility.FromJson<BuildReport>(File.ReadAllText(reportPath));
        var rows = ReadManifest().rows;
        if (report == null || !report.installed || report.errors.Count != 0 || report.target != target.ToString() ||
            report.bundles.Count != rows.Length || !new HashSet<string>(report.bundles.Select(b => b.output)).SetEquals(rows.Select(r => r.output)))
            throw new InvalidOperationException("A complete bundle build is required for this platform.");
        foreach (var check in report.bundles)
        {
            string path = System.IO.Path.Combine(InstalledContentRoot, check.output);
            if (!File.Exists(path) || check.sha256 != FileSha256(path) || check.dependencyCount != 0)
                throw new InvalidOperationException("Installed bundle differs from verified independent build: " + check.output);
        }
        var catalog = new XmlDocument();
        catalog.Load(System.IO.Path.Combine(InstalledContentRoot, "ResVersion.xml"));
        ValidateInstalledCandidate(InstalledContentRoot, rows, catalog);
        if (catalog.DocumentElement.GetAttribute("Version") != report.resourceCatalogVersion ||
            catalog.SelectNodes("/VersionAssets/VersionAsset").Count != report.resourceCatalogEntries)
            throw new InvalidOperationException("Installed resource catalog differs from its verified build report.");
        return report;
    }

    // The Android tree is kept outside Assets. Only packaging temporarily exposes
    // it as StreamingAssets; the desktop content is restored even if BuildPlayer fails.
    sealed class AndroidContentScope : IDisposable
    {
        readonly string workspace;
        readonly string previous;
        bool movedOriginal;
        bool installedAndroid;
        public AndroidContentScope()
        {
            workspace = System.IO.Path.Combine(Root, "Builds/Android/Packaging/" + Guid.NewGuid().ToString("N"));
            previous = System.IO.Path.Combine(workspace, "original-StreamingAssets");
            string candidate = System.IO.Path.Combine(workspace, "android-StreamingAssets");
            Directory.CreateDirectory(candidate);
            foreach (string path in Directory.GetFiles(InstalledContentRoot, "*", SearchOption.AllDirectories))
            {
                string destination = System.IO.Path.Combine(candidate, path.Substring(InstalledContentRoot.Length + 1));
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(destination));
                File.Copy(path, destination);
            }
            try
            {
                if (Directory.Exists(Application.streamingAssetsPath))
                { Directory.Move(Application.streamingAssetsPath, previous); movedOriginal = true; }
                Directory.Move(candidate, Application.streamingAssetsPath); installedAndroid = true;
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }
            catch { Dispose(); throw; }
        }
        public void Dispose()
        {
            if (installedAndroid && Directory.Exists(Application.streamingAssetsPath))
            {
                Directory.Move(Application.streamingAssetsPath, System.IO.Path.Combine(workspace, "packaged-StreamingAssets"));
                installedAndroid = false;
            }
            if (movedOriginal) { Directory.Move(previous, Application.streamingAssetsPath); movedOriginal = false; }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            if (Directory.Exists(workspace)) Directory.Delete(workspace, true);
        }
    }

    sealed class AndroidBuildSettings : IDisposable
    {
        readonly ScriptingImplementation backend;
        readonly AndroidArchitecture architectures;
        readonly UIOrientation orientation;
        readonly UnityEngine.Rendering.GraphicsDeviceType[] graphics;
        readonly bool defaultGraphics, expansionFiles, forceInternet, export;
        readonly AndroidBuildSystem buildSystem;
        readonly Dictionary<string, string> externalTools = new Dictionary<string, string>();
        public AndroidBuildSettings(bool gradleExport)
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new InvalidOperationException("Launch Unity with -buildTarget Android before using an Android build method.");
            // This exact 2017 API is internal; inspect the installed editor's
            // implementation just as ShaderDiagnostics does for ShaderUtil.
            var supported = typeof(BuildPipeline).GetMethod("IsBuildTargetSupported",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic,
                null, new[] { typeof(BuildTargetGroup), typeof(BuildTarget) }, null);
            if (supported == null || !(bool)supported.Invoke(null, new object[] { BuildTargetGroup.Android, BuildTarget.Android }))
                throw new InvalidOperationException("Install Unity 2017.4.40f1 Android Build Support before building Android.");
            string identifier = PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android);
            if (string.IsNullOrEmpty(identifier) || identifier.Split('.').Length < 3)
                throw new InvalidOperationException("Configure the Android application identifier in PlayerSettings first.");
            backend = PlayerSettings.GetScriptingBackend(BuildTargetGroup.Android);
            architectures = PlayerSettings.Android.targetArchitectures;
            orientation = PlayerSettings.defaultInterfaceOrientation;
            graphics = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
            defaultGraphics = PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.Android);
            expansionFiles = PlayerSettings.Android.useAPKExpansionFiles;
            forceInternet = PlayerSettings.Android.forceInternetPermission;
            buildSystem = EditorUserBuildSettings.androidBuildSystem;
            export = EditorUserBuildSettings.exportAsGoogleAndroidProject;
            try
            {
                SetExternalTool("HEROCITY_ANDROID_SDK_ROOT", "AndroidSdkRoot");
                SetExternalTool("HEROCITY_ANDROID_JDK_ROOT", "JdkPath");
                PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.Mono2x);
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7;
                PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
                // Source shaders predate GLES3. Use the same compatible renderer
                // for Android bundles and players instead of mixing variants.
                PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
                PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2 });
                PlayerSettings.Android.useAPKExpansionFiles = false;
                PlayerSettings.Android.forceInternetPermission = true;
                EditorUserBuildSettings.androidBuildSystem = gradleExport ? AndroidBuildSystem.Gradle : AndroidBuildSystem.Internal;
                EditorUserBuildSettings.exportAsGoogleAndroidProject = gradleExport;
            }
            catch { Dispose(); throw; }
        }
        void SetExternalTool(string environment, string key)
        {
            string path = Environment.GetEnvironmentVariable(environment);
            if (string.IsNullOrEmpty(path)) return;
            if (!Directory.Exists(path)) throw new DirectoryNotFoundException(environment + " must name an installed tool directory.");
            externalTools[key] = EditorPrefs.HasKey(key) ? EditorPrefs.GetString(key) : null;
            EditorPrefs.SetString(key, System.IO.Path.GetFullPath(path));
        }
        public void Dispose()
        {
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, backend);
            PlayerSettings.Android.targetArchitectures = architectures;
            PlayerSettings.defaultInterfaceOrientation = orientation;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, graphics);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, defaultGraphics);
            PlayerSettings.Android.useAPKExpansionFiles = expansionFiles;
            PlayerSettings.Android.forceInternetPermission = forceInternet;
            EditorUserBuildSettings.androidBuildSystem = buildSystem;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = export;
            foreach (var pair in externalTools)
                if (pair.Value == null) EditorPrefs.DeleteKey(pair.Key); else EditorPrefs.SetString(pair.Key, pair.Value);
            AssetDatabase.SaveAssets();
        }
    }

    static void BuildVerifiedPlayer(bool development)
    {
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
        {
            using (var settings = new AndroidBuildSettings(false)) BuildVerifiedPlayerCore(development, false);
        }
        else BuildVerifiedPlayerCore(development, false);
    }

    static void BuildVerifiedPlayerCore(bool development, bool gradleExport)
    {
        var target = EditorUserBuildSettings.activeBuildTarget;
        var report = RequireVerifiedContent();
        bool android = target == BuildTarget.Android;
        if (gradleExport && !android) throw new InvalidOperationException("Gradle project export requires Android.");
        string extension = target == BuildTarget.StandaloneWindows || target == BuildTarget.StandaloneWindows64
            ? ".exe" : target == BuildTarget.StandaloneOSX ? ".app" : android ? ".apk" : ".x86_64";
        string flavor = development ? "Development" : "Release";
        string output = android
            ? System.IO.Path.Combine(Root, "Builds/Android/" + flavor + (gradleExport ? "/Gradle/HeroCity2" : "/APK/HeroCity2.apk"))
            : System.IO.Path.Combine(Root, "Builds/" + target + "/" + flavor + "/HeroCity2" + extension);
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(output));
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length != 6) throw new InvalidOperationException("Expected all six original build scenes.");
        HeroCity2017ShaderDiagnostics.RequireCleanShaders(scenes, true);
        BuildOptions options = development ? BuildOptions.Development : BuildOptions.None;
        if (gradleExport) options |= BuildOptions.AcceptExternalModificationsToPlayer;
        using (var content = android ? new AndroidContentScope() : null)
        {
            string error = BuildPipeline.BuildPlayer(scenes, output, target, options);
            if (!string.IsNullOrEmpty(error)) throw new InvalidOperationException(error);
        }
        HeroCity2017ShaderDiagnostics.RequireCleanShaders(scenes, true);
        if (gradleExport ? !Directory.Exists(output) : !File.Exists(output) && !Directory.Exists(output))
            throw new InvalidOperationException("Unity did not produce the expected build output: " + output);
        string suffix = (development ? "-development" : "-release") + (gradleExport ? "-gradle" : "");
        File.WriteAllText(System.IO.Path.Combine(Root, "Verification/player-build-" + target + suffix + ".txt"),
            "Unity " + Application.unityVersion + "\n" + output + "\nScenes: " + string.Join(", ", scenes) +
            "\nVerified bundles: " + report.bundles.Count + "\nResource catalog entries: " + report.resourceCatalogEntries +
            (android ? "\nAndroid: Mono, ARMv7, OpenGLES2, landscape left; " + (gradleExport ? "Gradle project export" : "Internal APK") : "") + "\n");
        Debug.Log("Player built: " + output);
    }

    static void RunAndroidBuild(bool development, bool rebuildContent, bool gradleExport)
    {
        try
        {
            using (var settings = new AndroidBuildSettings(gradleExport))
            {
                Validate();
                if (rebuildContent) BuildRows(ReadManifest().rows, true);
                BuildVerifiedPlayerCore(development, gradleExport);
            }
            EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    public static void BatchAndroidDevelopmentBuild() { RunAndroidBuild(true, true, false); }
    public static void BatchAndroidReleaseBuild() { RunAndroidBuild(false, true, false); }
    public static void BatchAndroidDevelopmentPlayerOnly() { RunAndroidBuild(true, false, false); }
    public static void BatchAndroidReleasePlayerOnly() { RunAndroidBuild(false, false, false); }
    public static void BatchAndroidDevelopmentGradleExport() { RunAndroidBuild(true, true, true); }
    public static void BatchAndroidReleaseGradleExport() { RunAndroidBuild(false, true, true); }
    public static void BatchAndroidDevelopmentGradlePlayerOnly() { RunAndroidBuild(true, false, true); }
    public static void BatchAndroidReleaseGradlePlayerOnly() { RunAndroidBuild(false, false, true); }

    public static void BatchDevelopmentBuild()
    {
        try { RebuildBundles(); BuildVerifiedPlayer(true); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    public static void BatchDevelopmentPlayerOnly()
    {
        try { BuildVerifiedPlayer(true); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    [Serializable] public class SpriteMappingRepair { public string bundle; }
    [Serializable] public class SpriteMappingRepairs { public SpriteMappingRepair[] rows; }

    // Bundles are independently loadable. Rebuild only the reviewed mapping
    // corrections, verify unchanged payloads against the prior full report, and
    // atomically install a complete catalog/tree using both verified sets.
    public static void BatchDevelopmentSpriteMappingRepair()
    {
        RebuildReviewedSubsetAndPlayer("Migration/sprite-bundle-mapping-repair.json", 10);
    }

    public static void BatchDevelopmentNativeComponentRepair()
    {
        RebuildReviewedSubsetAndPlayer("Migration/native-component-contract-recovery.json", 65);
    }

    public static void BatchDevelopmentReviewedContractRepair()
    {
        RebuildReviewedSubsetAndPlayer("Migration/reviewed-contract-repairs.json", 68);
    }

    public static void BatchDevelopmentMonsterBubbleRepair()
    {
        RebuildReviewedSubsetAndPlayer("Migration/monster-bubble-mapping-repair.json", 1);
    }

    public static void BatchDevelopmentTerrainShaderRepair()
    {
        RebuildReviewedSubsetAndPlayer("Migration/terrain-shader-repair.json", 16);
    }

    public static void BatchDevelopmentBattleLightmapShaderRepair()
    {
        RebuildReviewedSubsetAndPlayer("Migration/battle-lightmap-shader-repair.json", 14);
    }

    public static void BatchDevelopmentSiegeWallRepair()
    {
        RebuildReviewedSubsetAndPlayer("Migration/siege-wall-graph-recovery.json", 6);
    }

    public static void BatchDevelopmentHierarchyRepair()
    {
        RebuildReviewedSubsetAndPlayer("Migration/hierarchy-graph-recovery.json", 15);
    }

    static void RebuildReviewedSubsetAndPlayer(string repairFile, int expectedCount)
    {
        try
        {
            Validate();
            var all = ReadManifest().rows;
            string reportPath = System.IO.Path.Combine(Root, "Verification/bundle-build-" + EditorUserBuildSettings.activeBuildTarget + ".json");
            var previous = JsonUtility.FromJson<BuildReport>(File.ReadAllText(reportPath));
            if (!previous.installed || previous.errors.Count != 0 || previous.bundles.Count != all.Length ||
                previous.target != EditorUserBuildSettings.activeBuildTarget.ToString())
                throw new InvalidOperationException("Sprite repairs require a verified complete installed build.");
            foreach (var check in previous.bundles)
                if (check.sha256 != FileSha256(System.IO.Path.Combine(Application.streamingAssetsPath, check.output)))
                    throw new InvalidOperationException("Installed baseline changed: " + check.output);
            var repair = JsonUtility.FromJson<SpriteMappingRepairs>(File.ReadAllText(System.IO.Path.Combine(Root, repairFile)));
            var names = new HashSet<string>(repair.rows.Select(r => r.bundle));
            var changed = all.Where(r => names.Contains(r.output)).ToArray();
            if (changed.Length != names.Count || changed.Length != expectedCount)
                throw new InvalidOperationException("Reviewed bundle repair count does not match its recipe.");
            BuildRows(changed, false);
            var fresh = JsonUtility.FromJson<BuildReport>(File.ReadAllText(System.IO.Path.Combine(Root, "Verification/bundle-recovery-samples.json")));
            if (fresh.errors.Count != 0 || fresh.bundles.Count != changed.Length)
                throw new InvalidOperationException("Sprite mapping repair did not verify completely.");
            var checks = previous.bundles.ToDictionary(r => r.output);
            foreach (var check in fresh.bundles) checks[check.output] = check;
            foreach (var check in previous.bundles.Where(r => !names.Contains(r.output)))
            {
                string destination = System.IO.Path.Combine(fresh.stage, check.output.ToLowerInvariant());
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(destination));
                File.Copy(System.IO.Path.Combine(Application.streamingAssetsPath, check.output), destination);
                if (FileSha256(destination) != check.sha256)
                    throw new InvalidOperationException("Unchanged bundle copy differs: " + check.output);
            }
            fresh.bundles = all.Select(r => checks[r.output]).ToList();
            fresh.strategy = expectedCount + " reviewed repairs plus unchanged payloads verified against the complete prior build";
            InstallVerifiedContent(all, fresh.stage, fresh);
            fresh.installed = true;
            File.WriteAllText(reportPath, JsonUtility.ToJson(fresh, true));
            File.WriteAllText(System.IO.Path.Combine(Root, "Verification/bundle-build.json"), JsonUtility.ToJson(fresh, true));
            File.WriteAllText(System.IO.Path.Combine(Root, "Verification/" + System.IO.Path.GetFileNameWithoutExtension(repairFile) + "-bundle-build.json"), JsonUtility.ToJson(fresh, true));
            AssetDatabase.Refresh();
            BuildVerifiedPlayer(true);
            EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    [Serializable] public class PlayerShaderRepairReport
    {
        public string[] shaders;
        public string[] bundleConsumers;
        public List<string> errors = new List<string>();
    }

    // These Resources shaders failed only when the standalone player included
    // the complete Resources tree. Prove they are absent from bundle inputs
    // before reusing the verified bundles for the corrected player build.
    public static void BatchDevelopmentShaderRepair()
    {
        var report = new PlayerShaderRepairReport { shaders = new[] {
            "Assets/Resources/Shader/MapPlane.shader",
            "Assets/Resources/Shader/Diffuse_NGS_HSG.shader" } };
        try
        {
            report.bundleConsumers = ReadManifest().rows.Where(r => AssetDatabase.GetDependencies(
                r.sources ?? new string[0], true).Any(p => report.shaders.Contains(p))).Select(r => r.output).ToArray();
            if (report.bundleConsumers.Length != 0)
                throw new InvalidOperationException("Corrected player shaders also require bundle rebuilds: " + string.Join(", ", report.bundleConsumers));
            BuildVerifiedPlayer(true);
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        File.WriteAllText(System.IO.Path.Combine(Root, "Verification/player-shader-repair.json"), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }

    public static void BatchReleasePlayerOnly()
    {
        try { BuildVerifiedPlayer(false); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    [MenuItem("HeroCity2 2017/Build standalone player")]
    public static void BuildPlayer()
    {
        RebuildBundles();
        BuildVerifiedPlayer(false);
    }

    // For -executeMethod; exceptions produce a nonzero result in batch mode.
    public static void BatchBuild()
    {
        try { BuildPlayer(); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
