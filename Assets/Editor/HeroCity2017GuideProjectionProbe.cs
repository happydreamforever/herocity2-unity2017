using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

[InitializeOnLoad]
public static class HeroCity2017GuideProjectionProbe
{
    const string Active = "HeroCity2017GuideProjectionProbe.Active";
    const string Deadline = "HeroCity2017GuideProjectionProbe.Deadline";
    [Serializable] sealed class Check { public string name; public bool passed; }
    [Serializable] sealed class Report
    {
        public bool passed;
        public string scope = "Isolated actual Guide prefab and Switch iterator; synthetic cameras/target, no input, account, network, DB or game progression. Animation geometry sampled on normal engine frames.";
        public List<Check> checks = new List<Check>();
        public List<string> facts = new List<string>();
        public List<string> errors = new List<string>();
    }
    static Report report;
    static int stage, nextFrame, animationFrames, geometryFrames;
    static float resumeAt;
    static Transform finger;
    static UISprite graphic;
    static Camera worldCamera, uiCamera;
    static GameObject target, child;
    static IEnumerator iterator;
    static HashSet<string> frameNames = new HashSet<string>();
    static FieldInfo geometryField = typeof(UIWidget).GetField("mGeom", BindingFlags.Instance | BindingFlags.NonPublic);
    static HeroCity2017GuideProjectionProbe()
    {
        if (SessionState.GetBool(Active, false)) EditorApplication.update += Tick;
    }
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Use a closed isolated project.");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SessionState.SetBool(Active, true);
        SessionState.SetString(Deadline, DateTime.UtcNow.AddMinutes(2).Ticks.ToString());
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        EditorApplication.isPlaying = true;
    }
    static void CheckThat(bool value, string name)
    {
        report.checks.Add(new Check { name = name, passed = value });
        if (!value) throw new InvalidOperationException(name);
    }
    static void OnLog(string message, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) report.errors.Add(message);
    }
    static Camera CameraObject(string name, Vector3 position, float size, string tag)
    {
        var go = new GameObject(name); go.transform.position = position; go.tag = tag;
        var camera = go.AddComponent<Camera>(); camera.orthographic = true; camera.orthographicSize = size;
        camera.aspect = 1100f / 700f; camera.nearClipPlane = -200f; camera.farClipPlane = 1000f;
        return camera;
    }
    static void Tick()
    {
        if (!SessionState.GetBool(Active, false)) return;
        try
        {
            if (DateTime.UtcNow.Ticks > long.Parse(SessionState.GetString(Deadline, "0"))) throw new TimeoutException("Guide probe exceeded two minutes.");
            if (!Application.isPlaying || !EditorApplication.isPlaying) return;
            if (report == null) { report = new Report(); Application.logMessageReceived += OnLog; }
            if (Time.frameCount < nextFrame) return;
            if (stage == 0)
            {
                worldCamera = CameraObject("Probe world camera", new Vector3(650f, -450f, -85f), 384f, "MainCamera");
                var root = new GameObject("Probe UITips"); root.layer = 10; root.transform.position = new Vector3(-1000f, 0f, 0f);
                root.transform.localScale = Vector3.one / 350f;
                root.AddComponent<UIPanel>();
                uiCamera = CameraObject("Probe UI camera", root.transform.position, 1f, "Untagged");
                uiCamera.transform.SetParent(root.transform, true); uiCamera.transform.localScale = Vector3.one;
                uiCamera.cullingMask = 1 << 10; uiCamera.depth = 11;
                var prefab = Resources.Load<GameObject>("UI/Prefab/Guide");
                CheckThat(prefab != null, "actual Guide prefab available");
                var guideObject = Object.Instantiate(prefab); guideObject.name = "Guide";
                guideObject.transform.SetParent(uiCamera.transform, false);
                foreach (var anchor in guideObject.GetComponentsInChildren<UIAnchor>(true)) anchor.uiCamera = uiCamera;
                var mapping = JsonUtility.FromJson<EnglishSpriteLabels.Table>(Resources.Load<TextAsset>("Localization/EnglishSpriteLabels").text);
                foreach (var id in new[] { "hero_xinshouyindao_34", "hero_xinshouyindao_35" })
                {
                    bool mapped = false;
                    foreach (var row in mapping.rows)
                        if (row.atlas == "GuideAtlas" && row.sprite == id && row.regions.Length == 1 && row.regions[0].target == "Tap Here") mapped = true;
                    CheckThat(mapped, "actual animation frame mapping exists: " + id);
                }
                var control = guideObject.GetComponent<GuideControl>();
                if (control == null) control = guideObject.AddComponent<GuideControl>();
                var type2 = guideObject.transform.Find("type2"); type2.gameObject.SetActive(true);
                finger = type2.Find("mFingure"); graphic = finger.GetComponentInChildren<UISprite>(true);
                CheckThat(graphic != null && graphic.enabled && graphic.alpha == 1f, "prefab marker graphic enabled with full alpha");
                target = new GameObject("410105"); target.transform.position = new Vector3(730f, -460f, 0f);
                target.AddComponent<BoxCollider>();
                child = new GameObject("410105"); child.transform.SetParent(type2.Find("content"), false);
                var sprite = child.AddComponent<UISprite>(); sprite.atlas = graphic.atlas; sprite.spriteName = graphic.spriteName;
                child.AddComponent<BoxCollider>(); child.transform.localScale = new Vector3(92f, 78f, 1f);
                var info = new GuideInfo { MouseIconPic = "2", MouseIconPos = "-114:90:1", SpeakText = "" };
                var method = typeof(GuideControl).GetMethod("Switch", BindingFlags.Instance | BindingFlags.NonPublic);
                iterator = (IEnumerator)method.Invoke(control, new object[] { target, child, finger, info });
                CheckThat(iterator.MoveNext(), "actual Switch yields its initial delay");
                resumeAt = Time.realtimeSinceStartup + 0.6f;
            }
            else if (stage == 1)
            {
                if (Time.realtimeSinceStartup < resumeAt) return;
                CheckThat(!iterator.MoveNext(), "actual Switch completes after resumed delay");
                Vector3 expected = worldCamera.WorldToViewportPoint(target.transform.position);
                Vector3 projected = uiCamera.WorldToViewportPoint(child.transform.position);
                report.facts.Add("worldViewport=" + expected.ToString("F5") + ";uiViewport=" + projected.ToString("F5"));
                CheckThat(Vector2.Distance(new Vector2(expected.x, expected.y), new Vector2(projected.x, projected.y)) < 0.0001f,
                    "Switch preserves world-to-UI viewport XY");
                CheckThat(finger.gameObject.activeInHierarchy && graphic.enabled && graphic.alpha > 0.99f, "Switch activates visible marker source without disabling it");
                CheckThat(!child.GetComponent<UISprite>().enabled, "Switch disables only the copied target sprite");
            }
            else if (stage == 2)
            {
                var animation = graphic.GetComponent<UISpriteAnimation>();
                CheckThat(animation != null && animation.frames == 2, "actual marker has two animation frames");
                animation.framesPerSecond = 1000000;
                report.facts.Add("Per-frame row switching models a 3fps animation running on a player at3fps or slower.");
                nextFrame = Time.frameCount + 6; ++stage; return;
            }
            else if (stage == 3)
            {
                frameNames.Add(graphic.spriteName); ++animationFrames;
                bool hasGeometry = false;
                foreach (var label in graphic.GetComponentsInChildren<UILabel>(true))
                {
                    if (!label.enabled || !label.gameObject.activeInHierarchy || !label.name.StartsWith("__EnglishLabel_")) continue;
                    if (label.transform.parent == null || label.transform.parent.name != "__EnglishTextRegions" || label.transform.parent.parent != graphic.transform) continue;
                    CheckThat(label.text == "Tap Here", "sampled geometry belongs to current marker caption");
                    var geometry = geometryField.GetValue(label) as UIGeometry;
                    if (geometry != null && geometry.hasVertices) hasGeometry = true;
                }
                if (hasGeometry) ++geometryFrames;
                if (animationFrames < 12) { nextFrame = Time.frameCount + 1; return; }
                report.facts.Add("animationFrames=" + animationFrames + ";geometryFrames=" + geometryFrames + ";distinctSourceFrames=" + frameNames.Count);
                CheckThat(frameNames.Count == 2, "animation really alternated both source frame identifiers");
                CheckThat(geometryFrames == animationFrames, "animated English marker retains filled label geometry on every sampled changing frame");
                var art = graphic.GetComponentInChildren<EnglishMaskedArtwork>();
                CheckThat(art != null, "compound Guide marker retains directional arrow artwork");
                var vertices = new BetterList<Vector3>(); var uvs = new BetterList<Vector2>(); var colors = new BetterList<Color32>();
                art.OnFill(vertices, uvs, colors);
                CheckThat(vertices.size > 0, "retained Guide arrow has actual source geometry");
                CheckThat(report.errors.Count == 0, "no Unity errors during actual marker projection and animation");
                Finish(true); return;
            }
            ++stage; nextFrame = Time.frameCount + 3;
        }
        catch (Exception error)
        {
            if (report == null) report = new Report(); report.errors.Add(error.GetType().Name + ": " + error.Message); Finish(false);
        }
    }
    static void Finish(bool passed)
    {
        SessionState.SetBool(Active, false); EditorApplication.update -= Tick; Application.logMessageReceived -= OnLog;
        report.passed = passed;
        var output = Environment.GetEnvironmentVariable("HEROCITY_GUIDE_PROBE_REPORT");
        if (string.IsNullOrEmpty(output)) output = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Application.dataPath), "Verification/guide-projection-probe.json");
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(output)); File.WriteAllText(output, JsonUtility.ToJson(report, true) + "\n");
        EditorApplication.isPlaying = false; EditorApplication.Exit(passed ? 0 : 1);
    }
}
