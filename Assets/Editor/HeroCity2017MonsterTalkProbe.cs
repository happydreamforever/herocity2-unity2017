using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Runs only in an isolated empty Editor scene. It uses the shipped prefab and
// production component/coroutines; it never enters a game scene or sends input.
[InitializeOnLoad]
public static class HeroCity2017MonsterTalkProbe
{
    const string Active = "HeroCity2017MonsterTalkProbe.Active";
    const string Deadline = "HeroCity2017MonsterTalkProbe.Deadline";
    [Serializable] sealed class Check { public string name; public bool passed; }
    [Serializable] sealed class Report
    {
        public bool passed;
        public string scope = "Isolated native Play-mode regression using the actual Single/monsterTalkPanel prefab, MonsterTalkPanelControl, UILabel, UISprite and UnityTimer. Controlled cache/lifetime changes only; no account, network, input, DB or game progress.";
        public List<Check> checks = new List<Check>();
        public List<string> errors = new List<string>();
    }
    static Report report;
    static int stage, nextFrame;
    static float resumeAt;
    static GameObject prefab, owner, panel, oldPanel, doomedOwner;
    static MonsterTalkPanelControl control;
    static FieldInfo cache = typeof(InitGame).GetField("currentSceneAssetPrefab", BindingFlags.Instance | BindingFlags.NonPublic);

    static HeroCity2017MonsterTalkProbe()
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

    static void OnLog(string message, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) report.errors.Add(message);
    }

    static void CheckThat(bool value, string name)
    {
        report.checks.Add(new Check { name = name, passed = value });
        if (!value) throw new InvalidOperationException(name);
    }

    static void Delay(float seconds) { resumeAt = Time.realtimeSinceStartup + seconds; nextFrame = Time.frameCount + 2; }

    static GameObject BoundPanel(GameObject root)
    {
        Transform found = root.transform.Find("monsterTalkPanel");
        return found == null ? null : found.gameObject;
    }

    static void Tick()
    {
        if (!SessionState.GetBool(Active, false)) return;
        try
        {
            if (DateTime.UtcNow.Ticks > long.Parse(SessionState.GetString(Deadline, "0"))) throw new TimeoutException("Monster talk probe exceeded two minutes.");
            if (!Application.isPlaying || !EditorApplication.isPlaying) return;
            if (report == null) { report = new Report(); Application.logMessageReceived += OnLog; }
            if (Time.frameCount < nextFrame || Time.realtimeSinceStartup < resumeAt) return;

            if (stage == 0)
            {
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/PVE/Single/monsterTalkPanel.prefab");
                CheckThat(prefab != null && prefab.transform.Find("Background").GetComponent<UISprite>() != null &&
                    prefab.transform.Find("Text").GetComponent<UILabel>() != null,
                    "actual shipped prefab has case-sensitive Background sprite and Text label");
                cache.SetValue(InitGame.Instance, null);
                owner = new GameObject("Isolated NPC talk owner");
                control = owner.AddComponent<MonsterTalkPanelControl>();
                CheckThat(owner.transform.childCount == 0 && report.errors.Count == 0,
                    "Awake safely tolerates an unavailable scene prefab cache");
                control.SetData("Pending native speech", 0.8f);
                CheckThat(owner.transform.childCount == 0, "SetData retains a pending request without inventing a fallback prefab");
                InitGame.Instance.SetCurrentSceneAssetPrefab("monsterTalkPanel", prefab);
                Delay(0.4f);
            }
            else if (stage == 1)
            {
                panel = BoundPanel(owner);
                UILabel label = panel == null ? null : panel.transform.Find("Text").GetComponent<UILabel>();
                Vector3 bg = panel == null ? Vector3.zero : panel.transform.Find("Background").localScale;
                CheckThat(panel != null && panel.activeSelf && label.text == "Pending native speech" &&
                    label.font == GlobalUI.GetUIFont() && bg.x > 20f && bg.y > 40f,
                    "real retry binds the late prefab and renders uppercase Text with font and fitted background");
                control.SetData("Older native speech", 0.2f);
                Delay(0.08f);
            }
            else if (stage == 2)
            {
                control.SetData("Newer native speech", 0.65f);
                Delay(0.3f);
            }
            else if (stage == 3)
            {
                CheckThat(panel.activeSelf && panel.transform.Find("Text").GetComponent<UILabel>().text == "Newer native speech" &&
                    owner.transform.childCount == 1,
                    "older real timer cannot hide newer content or create duplicate panel clones");
                Delay(0.45f);
            }
            else if (stage == 4)
            {
                CheckThat(!panel.activeSelf, "current message hides after its own real UnityTimer deadline");
                control.SetData("Disable native speech", 0.2f);
                control.enabled = false;
                Delay(0.3f);
            }
            else if (stage == 5)
            {
                CheckThat(!panel.activeSelf && report.errors.Count == 0, "component disable immediately hides speech and invalidates delayed work");
                control.enabled = true;
                control.SetData("Destroyed panel speech", 0.2f);
                oldPanel = panel;
                Object.Destroy(panel);
                Delay(0.05f);
            }
            else if (stage == 6)
            {
                control.SetData("Replacement native speech", 0.7f);
                panel = BoundPanel(owner);
                CheckThat(oldPanel == null && panel != null && panel.activeSelf && owner.transform.childCount == 1,
                    "destroyed owned panel rebinds one actual prefab clone");
                Delay(0.3f);
            }
            else if (stage == 7)
            {
                CheckThat(panel.activeSelf && panel.transform.Find("Text").GetComponent<UILabel>().text == "Replacement native speech",
                    "destroyed panel timer cannot hide its replacement");
                doomedOwner = new GameObject("Destroyed NPC talk owner");
                var doomed = doomedOwner.AddComponent<MonsterTalkPanelControl>();
                doomed.SetData("Destroy owner speech", 0.2f);
                Object.Destroy(doomedOwner);
                Delay(0.3f);
            }
            else if (stage == 8)
            {
                CheckThat(doomedOwner == null && report.errors.Count == 0, "destroying an NPC owner before its timer produces no Unity errors");
                cache.SetValue(InitGame.Instance, null);
                var missingOwner = new GameObject("Unavailable NPC talk owner");
                var missing = missingOwner.AddComponent<MonsterTalkPanelControl>();
                missing.SetData("Unavailable pending speech", 0.2f);
                Object.Destroy(missingOwner);
                Delay(0.4f);
            }
            else if (stage == 9)
            {
                CheckThat(report.errors.Count == 0, "pending cache retry is safe when its owner is destroyed");
                CheckThat(owner.transform.childCount == 1 && !panel.activeSelf, "complete native lifecycle leaves one hidden owned panel");
                Finish(true); return;
            }
            ++stage;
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
        var output = Environment.GetEnvironmentVariable("HEROCITY_MONSTER_TALK_PROBE_REPORT");
        if (string.IsNullOrEmpty(output)) output = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Application.dataPath), "Verification/monster-talk-native-probe.json");
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(output)); File.WriteAllText(output, JsonUtility.ToJson(report, true) + "\n");
        EditorApplication.isPlaying = false; EditorApplication.Exit(passed ? 0 : 1);
    }
}
