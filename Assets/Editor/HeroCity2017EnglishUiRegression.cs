using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Finite isolated-editor play-mode checks. No login, network, gameplay or DB
// operations; live screenshot acceptance remains a separate required check.
[InitializeOnLoad]
public static class HeroCity2017EnglishUiRegression
{
    const string Active = "HeroCity2017EnglishUiRegression.Active";
    const string Deadline = "HeroCity2017EnglishUiRegression.Deadline";
    [Serializable] sealed class Check { public string name; public bool passed; }
    [Serializable] sealed class Report
    {
        public string scope = "Actual Unity play-mode clone/lifecycle, material queue and retained UV geometry checks; pixel rendering and real game screens are separate acceptance.";
        public bool passed;
        public List<Check> checks = new List<Check>();
        public List<string> errors = new List<string>();
    }
    static Report report;
    static int stage, nextFrame;
    static GameObject root;
    static UISprite template, clone, compound;
    static UIPanel panel;
    static EnglishSpriteLabelView cloneView;

    static HeroCity2017EnglishUiRegression()
    {
        if (SessionState.GetBool(Active, false)) EditorApplication.update += Tick;
    }
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Run this check in a closed, isolated editor project before entering play mode.");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SessionState.SetBool(Active, true);
        SessionState.SetString(Deadline, DateTime.UtcNow.AddMinutes(2).Ticks.ToString());
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
        EditorApplication.isPlaying = true;
    }
    static void CheckThat(bool value, string name)
    {
        report.checks.Add(new Check { name = name, passed = value });
        if (!value) throw new InvalidOperationException(name);
    }
    static void OnLog(string message, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            report.errors.Add(message);
    }
    static UIAtlas Atlas(string path)
    {
        var prefab = Resources.Load<GameObject>(path);
        if (prefab == null) throw new InvalidOperationException("Missing test atlas: " + path);
        return prefab.GetComponent<UIAtlas>();
    }
    static UISprite Sprite(string name, UIAtlas atlas, string sprite)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root.transform, false);
        go.transform.localScale = new Vector3(114f, 114f, 1f);
        var widget = go.AddComponent<UISprite>();
        widget.atlas = atlas; widget.spriteName = sprite;
        EnglishSpriteLabels.Sync(widget);
        return widget;
    }
    static int VisibleLabels(UISprite sprite)
    {
        int count = 0;
        foreach (var label in sprite.GetComponentsInChildren<UILabel>(true))
            if (label.enabled && label.gameObject.activeInHierarchy) ++count;
        return count;
    }
    static string Caption(UISprite sprite)
    {
        foreach (var label in sprite.GetComponentsInChildren<UILabel>(true))
            if (label.enabled && label.gameObject.activeInHierarchy) return label.text;
        return null;
    }
    static void CheckQueues()
    {
        var label = compound.GetComponentInChildren<UILabel>();
        var mask = compound.GetComponentInChildren<UITexture>();
        CheckThat(label != null && mask != null, "compound caption and backdrop exist");
        CheckThat(mask.material.renderQueue == label.font.material.renderQueue - 1, "backdrop queue follows font material");
        bool found = false, foundFont = false;
        int actualFontQueue = -1;
        var draws = panel.drawCalls;
        for (int i = 0; i < draws.size; ++i)
        {
            var draw = draws.buffer[i];
            if (draw == null || draw.material != label.material) continue;
            var materials = draw.GetComponent<Renderer>().sharedMaterials;
            actualFontQueue = materials[materials.Length - 1].renderQueue;
            CheckThat(actualFontQueue == label.font.material.renderQueue, "actual font clipping material preserves current source queue");
            foundFont = true;
        }
        CheckThat(foundFont, "compound caption has an actual font draw call");
        for (int i = 0; i < draws.size; ++i)
        {
            var draw = draws.buffer[i];
            if (draw == null || draw.material != mask.material) continue;
            var materials = draw.GetComponent<Renderer>().sharedMaterials;
            var material = materials[materials.Length - 1];
            CheckThat(material.renderQueue == mask.material.renderQueue, "actual mask clipping material preserves current source queue");
            CheckThat(material.renderQueue < actualFontQueue, "actual mask draw-call material precedes actual font material");
            found = true;
        }
        CheckThat(found, "compound backdrop has an actual draw call");
    }
    static void CheckRetainedGeometry()
    {
        var art = compound.GetComponentInChildren<EnglishMaskedArtwork>();
        var vertices = new BetterList<Vector3>();
        var uvs = new BetterList<Vector2>();
        var colors = new BetterList<Color32>();
        art.OnFill(vertices, uvs, colors);
        Rect original = compound.outerUV;
        CheckThat(vertices.size > 0 && vertices.size % 4 == 0 && uvs.size == vertices.size && colors.size == vertices.size,
            "compound original border retains complete geometry");
        bool correct = true;
        for (int i = 0; i < vertices.size; ++i)
        {
            var p = vertices.buffer[i];
            Vector2 expected = new Vector2(original.xMin + p.x * original.width, original.yMax + p.y * original.height);
            if ((uvs.buffer[i] - expected).sqrMagnitude > 0.0000001f) correct = false;
        }
        CheckThat(correct, "retained quad UVs remain affine in original sprite without diagonal atlas sampling");
    }
    static void Tick()
    {
        if (!SessionState.GetBool(Active, false)) return;
        try
        {
            if (DateTime.UtcNow.Ticks > long.Parse(SessionState.GetString(Deadline, "0")))
                throw new TimeoutException("English UI play-mode checks exceeded two minutes.");
            if (!EditorApplication.isPlaying || !Application.isPlaying) return;
            if (report == null)
            {
                report = new Report();
                Application.logMessageReceived += OnLog;
            }
            if (Time.frameCount < nextFrame) return;
            if (stage == 0)
            {
                root = new GameObject("English UI isolated regression");
                panel = root.AddComponent<UIPanel>();
                panel.clipping = UIDrawCall.Clipping.SoftClip;
                panel.clipRange = new Vector4(0f, 0f, 1000f, 1000f);
                var army = Atlas("UI/Atlas/armtofuseandmagictower/ArmToFuseAtlas");
                template = Sprite("Live template", army, "hero_bingzhongzhaomu_manxing_07");
                CheckThat(VisibleLabels(template) == 1, "live template initially owns one caption");
                clone = Object.Instantiate(template.gameObject).GetComponent<UISprite>();
                clone.transform.SetParent(root.transform, false);
                clone.enabled = false;
                compound = Sprite("Compound circle", Atlas("UI/Atlas/creactRolePanel/CreactRoleAtlas"), "nan-over");
            }
            else if (stage == 1)
            {
                cloneView = clone.GetComponent<EnglishSpriteLabelView>();
                CheckThat(clone.GetComponents<EnglishSpriteLabelView>().Length == 1, "clone adopts a single copied helper");
                CheckThat(VisibleLabels(clone) == 0 && !EnglishSpriteLabels.IsReplaced(clone), "disabled cloned source has no orphan Max Stars caption");
                CheckThat(Caption(template) == "Max Stars", "clone cleanup leaves live template untouched");
                clone.enabled = true;
            }
            else if (stage == 2)
            {
                CheckThat(VisibleLabels(clone) == 1 && Caption(clone) == "Max Stars", "reenabled clone owns exactly one rebound caption");
                cloneView.enabled = false;
            }
            else if (stage == 3)
            {
                CheckThat(VisibleLabels(clone) == 0 && !EnglishSpriteLabels.IsReplaced(clone), "disabled helper hides children and restores source rendering");
                cloneView.enabled = true;
                clone.spriteName = "hero_bingzhongzhaomu_yizhaohuan_08";
                EnglishSpriteLabels.Sync(clone);
            }
            else if (stage == 4)
            {
                CheckThat(VisibleLabels(clone) == 1 && Caption(clone) == "Summoned", "sprite switch retires previous caption without duplicates");
                clone.enabled = false;
            }
            else if (stage == 5)
            {
                CheckThat(VisibleLabels(clone) == 0, "disabled source also hides Summoned caption");
                clone.enabled = true;
                // Removing an atlas alone still permits intentional wildcard
                // rows. Clear the identifier too to make this truly unmapped.
                clone.spriteName = string.Empty;
                clone.atlas = null;
                EnglishSpriteLabels.Sync(clone);
                CheckQueues();
                CheckRetainedGeometry();
                EnglishSpriteLabels.Font.dynamicFont.RequestCharactersInTexture("Atlas refresh 0123456789", 100, FontStyle.Italic);
            }
            else if (stage == 6)
            {
                CheckThat(VisibleLabels(clone) == 0 && !EnglishSpriteLabels.IsReplaced(clone), "missing translation row removes generated children");
                CheckQueues();
                root.SetActive(false);
            }
            else if (stage == 7)
            {
                CheckThat(VisibleLabels(template) == 0 && VisibleLabels(compound) == 0, "inactive source hierarchy has no visible overlays");
                CheckThat(report.errors.Count == 0, "no Unity runtime errors during clone and caption lifecycle");
                Finish(true);
                return;
            }
            ++stage;
            nextFrame = Time.frameCount + 3;
        }
        catch (Exception error)
        {
            if (report == null) report = new Report();
            report.errors.Add(error.GetType().Name + ": " + error.Message);
            Finish(false);
        }
    }
    static void Finish(bool passed)
    {
        SessionState.SetBool(Active, false);
        EditorApplication.update -= Tick;
        Application.logMessageReceived -= OnLog;
        report.passed = passed;
        string output = Environment.GetEnvironmentVariable("HEROCITY_ENGLISH_UI_TEST_REPORT");
        if (string.IsNullOrEmpty(output)) output = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Application.dataPath), "Verification/english-ui-runtime-regression.json");
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(output));
        File.WriteAllText(output, JsonUtility.ToJson(report, true) + "\n");
        EditorApplication.isPlaying = false;
        EditorApplication.Exit(passed ? 0 : 1);
    }
}
