using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

// Offline, edit-mode visual inspection only. Run in a closed isolated copy on
// a cookie-protected private X display, with graphics enabled, never -nographics.
// No Play mode, game scenes, account, network, progress or AssetDatabase saves.
public static class HeroCity2017ModelArtProbe
{
    [Serializable] sealed class Input { public Row[] rows; }
    [Serializable] sealed class Row
    {
        public string id;
        public string asset;
        public string approved_image;
        public string texture_name;
    }
    [Serializable] sealed class MeshResult
    {
        public string name;
        public int vertices;
        public int triangles;
        public int uv_count;
        public string uv_image;
    }
    [Serializable] sealed class TextureResult
    {
        public string name;
        public int width;
        public int height;
        public string format;
        public int mips;
    }
    [Serializable] sealed class ModelResult
    {
        public string id;
        public string asset;
        public string pose;
        public string approved_image;
        public bool temporary_material_override;
        public int active_renderers;
        public string bounds_center;
        public string bounds_size;
        public List<string> materials = new List<string>();
        public List<string> images = new List<string>();
        public List<MeshResult> meshes = new List<MeshResult>();
        public List<TextureResult> textures = new List<TextureResult>();
    }
    [Serializable] sealed class Report
    {
        public string scope = "Offline native model/UV inspection. Exact source GameObject and shader/material bindings, sampled stand/idle/default clip, four orthographic views. Optional approved image is assigned only to cloned materials. No asset saves or gameplay. A render does not approve UV fidelity or costume coverage.";
        public string unity;
        public string graphics;
        public bool passed;
        public List<ModelResult> models = new List<ModelResult>();
        public List<string> errors = new List<string>();
    }
    static Report report;

    static void OnLog(string message, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            report.errors.Add(message);
    }

    static string Safe(string text)
    {
        return new string(text.Select(c => char.IsLetterOrDigit(c) || c == '-' || c == '_' ? c : '_').ToArray());
    }

    static void Pixel(Color32[] pixels, int width, int height, int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height) pixels[y * width + x] = new Color32(25, 220, 245, 255);
    }

    static void Line(Color32[] pixels, int width, int height, Vector2 from, Vector2 to)
    {
        int x = Mathf.RoundToInt(from.x * (width - 1)), y = Mathf.RoundToInt(from.y * (height - 1));
        int tx = Mathf.RoundToInt(to.x * (width - 1)), ty = Mathf.RoundToInt(to.y * (height - 1));
        // Reject nonfinite/extreme out-of-sheet UVs; never draw an unbounded line.
        if (Mathf.Abs(x) > width * 4 || Mathf.Abs(tx) > width * 4 || Mathf.Abs(y) > height * 4 || Mathf.Abs(ty) > height * 4) return;
        int dx = Mathf.Abs(tx - x), sx = x < tx ? 1 : -1;
        int dy = -Mathf.Abs(ty - y), sy = y < ty ? 1 : -1, error = dx + dy;
        for (int guard = 0; guard < width * 16 + height * 16; guard++)
        {
            Pixel(pixels, width, height, x, y);
            if (x == tx && y == ty) return;
            int twice = error * 2;
            if (twice >= dy) { error += dy; x += sx; }
            if (twice <= dx) { error += dx; y += sy; }
        }
    }

    static MeshResult MeshInfo(Mesh mesh, string output, string prefix, int width, int height)
    {
        var uv = mesh.uv;
        var triangles = mesh.triangles;
        var result = new MeshResult { name = mesh.name, vertices = mesh.vertexCount,
            triangles = triangles.Length / 3, uv_count = uv.Length };
        if (uv.Length == mesh.vertexCount && uv.Length != 0)
        {
            var pixels = new Color32[width * height];
            for (int n = 0; n < pixels.Length; n++) pixels[n] = new Color32(28, 28, 28, 255);
            for (int n = 0; n < triangles.Length; n += 3)
            {
                Line(pixels, width, height, uv[triangles[n]], uv[triangles[n + 1]]);
                Line(pixels, width, height, uv[triangles[n + 1]], uv[triangles[n + 2]]);
                Line(pixels, width, height, uv[triangles[n + 2]], uv[triangles[n]]);
            }
            var image = new Texture2D(width, height, TextureFormat.RGBA32, false);
            try
            {
                image.SetPixels32(pixels); image.Apply(false, false);
                result.uv_image = prefix + "-uv-" + Safe(mesh.name) + ".png";
                File.WriteAllBytes(System.IO.Path.Combine(output, result.uv_image), image.EncodeToPNG());
            }
            finally { Object.DestroyImmediate(image); }
        }
        return result;
    }

    static void RenderModel(Row row, string output, Camera camera)
    {
        if (string.IsNullOrEmpty(row.id) || string.IsNullOrEmpty(row.asset) || !row.asset.StartsWith("Assets/", StringComparison.Ordinal))
            throw new InvalidOperationException("Explicit model ID and in-project asset are required.");
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(row.asset);
        if (prefab == null) throw new InvalidOperationException("Cannot load model GameObject: " + row.asset);
        var instance = Object.Instantiate(prefab);
        Texture2D overrideImage = null;
        var temporaryMaterials = new List<Material>();
        try
        {
            instance.name = "Offline model " + row.id;
            instance.transform.position = Vector3.zero;
            foreach (var child in instance.GetComponentsInChildren<Transform>(true)) child.gameObject.layer = 30;
            var result = new ModelResult { id = row.id, asset = row.asset, approved_image = row.approved_image };
            var animation = instance.GetComponent<Animation>();
            if (animation != null)
            {
                var clips = animation.Cast<AnimationState>().Select(s => s.clip).Where(c => c != null).ToArray();
                var clip = clips.FirstOrDefault(c => c.name.IndexOf("stand", StringComparison.OrdinalIgnoreCase) >= 0) ??
                    clips.FirstOrDefault(c => c.name.IndexOf("idle", StringComparison.OrdinalIgnoreCase) >= 0) ?? animation.clip;
                if (clip != null) { clip.SampleAnimation(instance, Mathf.Min(0.1f, clip.length * 0.1f)); result.pose = clip.name; }
            }
            if (!string.IsNullOrEmpty(row.approved_image))
            {
                if (string.IsNullOrEmpty(row.texture_name)) throw new InvalidOperationException("An override must name its exact bound body texture.");
                overrideImage = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!overrideImage.LoadImage(File.ReadAllBytes(row.approved_image), false)) throw new InvalidOperationException("Cannot decode approved image.");
            }
            var renderers = instance.GetComponentsInChildren<Renderer>(false).Where(r => r.enabled).ToArray();
            if (renderers.Length == 0) throw new InvalidOperationException("Model has no active renderer: " + row.asset);
            result.active_renderers = renderers.Length;
            var meshes = new HashSet<Mesh>();
            var textures = new HashSet<Texture2D>();
            int overrides = 0;
            foreach (var renderer in renderers)
            {
                var materials = renderer.sharedMaterials;
                foreach (var material in materials.Where(m => m != null))
                {
                    result.materials.Add(material.name + "|" + (material.shader == null ? "NULL SHADER" : material.shader.name) + "|" +
                        (material.mainTexture == null ? "NO TEXTURE" : material.mainTexture.name));
                    var sourceTexture = material.mainTexture as Texture2D;
                    if (sourceTexture != null && textures.Add(sourceTexture))
                        result.textures.Add(new TextureResult { name = sourceTexture.name, width = sourceTexture.width,
                            height = sourceTexture.height, format = sourceTexture.format.ToString(), mips = sourceTexture.mipmapCount });
                }
                if (overrideImage != null)
                {
                    for (int n = 0; n < materials.Length; n++)
                    {
                        var material = materials[n];
                        if (material == null || material.mainTexture == null || material.mainTexture.name != row.texture_name) continue;
                        if (material.mainTexture.width != overrideImage.width || material.mainTexture.height != overrideImage.height)
                            throw new InvalidOperationException("Approved image dimensions differ from bound native texture.");
                        var copy = new Material(material); copy.mainTexture = overrideImage;
                        materials[n] = copy; temporaryMaterials.Add(copy); overrides++;
                    }
                    renderer.sharedMaterials = materials;
                }
                var skinned = renderer as SkinnedMeshRenderer;
                var filter = renderer.GetComponent<MeshFilter>();
                var mesh = skinned != null ? skinned.sharedMesh : filter != null ? filter.sharedMesh : null;
                if (skinned != null) skinned.updateWhenOffscreen = true;
                if (mesh != null && meshes.Add(mesh))
                {
                    var texture = renderer.sharedMaterial == null ? null : renderer.sharedMaterial.mainTexture;
                    result.meshes.Add(MeshInfo(mesh, output, Safe(row.id), texture == null ? 512 : texture.width, texture == null ? 512 : texture.height));
                }
            }
            if (overrideImage != null && overrides == 0) throw new InvalidOperationException("Approved texture override matched no active material.");
            result.temporary_material_override = overrides != 0;
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
            if (bounds.size.sqrMagnitude <= 0.000001f) throw new InvalidOperationException("Model bounds are empty.");
            result.bounds_center = bounds.center.ToString("F5"); result.bounds_size = bounds.size.ToString("F5");
            float radius = bounds.extents.magnitude;
            camera.orthographicSize = radius * 1.12f;
            camera.nearClipPlane = Mathf.Max(0.001f, radius * 0.001f);
            camera.farClipPlane = radius * 20f + 10f;
            var target = new RenderTexture(1024, 1024, 24, RenderTextureFormat.ARGB32);
            try
            {
                target.Create(); camera.targetTexture = target;
                for (int side = 0; side < 4; side++)
                {
                    float angle = side * 90f * Mathf.Deg2Rad;
                    camera.transform.position = bounds.center + new Vector3(Mathf.Sin(angle), 0.08f, Mathf.Cos(angle)) * radius * 4f;
                    camera.transform.LookAt(bounds.center); camera.Render();
                    var previous = RenderTexture.active; RenderTexture.active = target;
                    var image = new Texture2D(1024, 1024, TextureFormat.RGB24, false);
                    try
                    {
                        image.ReadPixels(new Rect(0, 0, 1024, 1024), 0, 0); image.Apply(false, false);
                        string file = Safe(row.id) + "-view-" + (side * 90) + ".png";
                        File.WriteAllBytes(System.IO.Path.Combine(output, file), image.EncodeToPNG()); result.images.Add(file);
                    }
                    finally { Object.DestroyImmediate(image); RenderTexture.active = previous; }
                }
            }
            finally { camera.targetTexture = null; target.Release(); Object.DestroyImmediate(target); }
            report.models.Add(result);
        }
        finally
        {
            Object.DestroyImmediate(instance);
            foreach (var material in temporaryMaterials) Object.DestroyImmediate(material);
            if (overrideImage != null) Object.DestroyImmediate(overrideImage);
        }
    }

    public static void Run()
    {
        string inputPath = Environment.GetEnvironmentVariable("HEROCITY_MODEL_PROBE_INPUT");
        string output = Environment.GetEnvironmentVariable("HEROCITY_MODEL_PROBE_OUTPUT");
        if (string.IsNullOrEmpty(inputPath) || string.IsNullOrEmpty(output)) throw new InvalidOperationException("Explicit private input/output paths are required.");
        Directory.CreateDirectory(output);
        report = new Report { unity = Application.unityVersion, graphics = SystemInfo.graphicsDeviceType.ToString() };
        Application.logMessageReceived += OnLog;
        try
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) throw new InvalidOperationException("Visual inspection requires graphics; omit -nographics.");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AudioListener.pause = true; AudioListener.volume = 0f;
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.white * 0.65f;
            var light = new GameObject("Offline model light").AddComponent<Light>();
            light.type = LightType.Directional; light.intensity = 0.9f; light.transform.rotation = Quaternion.Euler(40f, 35f, 0f);
            var camera = new GameObject("Offline model camera").AddComponent<Camera>();
            camera.orthographic = true; camera.aspect = 1f; camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.28f, 0.28f, 0.28f, 1f); camera.cullingMask = 1 << 30;
            var input = JsonUtility.FromJson<Input>(File.ReadAllText(inputPath));
            if (input == null || input.rows == null || input.rows.Length == 0) throw new InvalidOperationException("Explicit nonempty model rows are required.");
            foreach (var row in input.rows)
                try { RenderModel(row, output, camera); }
                catch (Exception e) { report.errors.Add(row.id + ": " + e); }
            Object.DestroyImmediate(camera.gameObject); Object.DestroyImmediate(light.gameObject);
        }
        catch (Exception e) { report.errors.Add(e.ToString()); }
        finally
        {
            Application.logMessageReceived -= OnLog;
            report.passed = report.errors.Count == 0;
            File.WriteAllText(System.IO.Path.Combine(output, "model-art-probe.json"), JsonUtility.ToJson(report, true));
            EditorApplication.Exit(report.passed ? 0 : 1);
        }
    }
}
