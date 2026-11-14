#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using IOPath = System.IO.Path;
using UnityEngine;

// Opt-in, once-only visual evidence before the existing loading coroutine starts.
// This never changes account data, network requests, or the requested destination.
public static class EnglishLoadingArtworkAudit
{
    const string RuntimeRoot = "/home/dev/codes/coh/migration-runtime";
    const string EnvironmentKey = "COH_ENGLISH_LOADING_AUDIT_DIR";
    static bool started;

    [Serializable] public sealed class Capture
    {
        public string background;
        public string texture;
        public bool originalActive;
        public string screenshot;
        public bool captured;
        public int settledFrames;
        public float settledSeconds;
        public string error;
    }
    [Serializable] public sealed class Report
    {
        public string scope = "Development-only rendered LoadingPanel artwork capture; no gameplay or translation-quality assertion.";
        public bool passed;
        public int width;
        public int height;
        public bool originalBackgroundParentActive;
        public bool originalBackgroundStatesRestored;
        public bool originalLoadingCoroutineReleased;
        public float elapsedSeconds;
        public Capture[] captures;
        public List<string> errors = new List<string>();
    }

    public static bool TryStart(MonoBehaviour owner, IEnumerator originalLoading)
    {
        if (started || owner == null || originalLoading == null) return false;
        string directory;
        if (!TryDirectory(Environment.GetEnvironmentVariable(EnvironmentKey), out directory)) return false;
        started = true;
        owner.StartCoroutine(CaptureThenLoad(owner.transform, directory, originalLoading));
        return true;
    }

    static bool TryDirectory(string requested, out string directory)
    {
        directory = null;
        if (string.IsNullOrEmpty(requested) || !IOPath.IsPathRooted(requested)) return false;
        try
        {
            string full = IOPath.GetFullPath(requested).TrimEnd(IOPath.DirectorySeparatorChar);
            string boundary = RuntimeRoot + IOPath.DirectorySeparatorChar;
            if (!full.StartsWith(boundary, StringComparison.Ordinal)) return false;
            // Reject existing symlink/reparse-point components so an apparent
            // child path cannot redirect diagnostic writes outside this runtime.
            string current = RuntimeRoot;
            if (!Directory.Exists(current) || (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) return false;
            foreach (string part in full.Substring(boundary.Length).Split(IOPath.DirectorySeparatorChar))
            {
                current = IOPath.Combine(current, part);
                if ((Directory.Exists(current) || File.Exists(current)) && (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) return false;
            }
            Directory.CreateDirectory(full);
            directory = full;
            return true;
        }
        catch { return false; }
    }

    static IEnumerator CaptureThenLoad(Transform loading, string directory, IEnumerator originalLoading)
    {
        var report = new Report { width = Screen.width, height = Screen.height, captures = new Capture[6] };
        var backgrounds = new GameObject[6];
        Transform parent = null;
        float began = Time.realtimeSinceStartup;
        bool ready = Prepare(loading, backgrounds, report, out parent);
        try
        {
            if (ready)
            {
                for (int i = 0; i < backgrounds.Length; i++)
                {
                    if (!Show(parent, backgrounds, i, report)) break;
                    float settled = Time.realtimeSinceStartup;
                    int frames = 0;
                    // Realtime avoids a paused game's time scale. Both minimums
                    // must elapse, with a 45-second ceiling for the entire audit.
                    while ((frames < 8 || Time.realtimeSinceStartup - settled < 0.5f) && frames < 600 && Time.realtimeSinceStartup - began < 45f)
                    {
                        frames++;
                        yield return null;
                    }
                    report.captures[i].settledFrames = frames;
                    report.captures[i].settledSeconds = Time.realtimeSinceStartup - settled;
                    if (frames < 8 || report.captures[i].settledSeconds < 0.5f)
                    {
                        report.errors.Add("settling_deadline");
                        break;
                    }
                    yield return new WaitForEndOfFrame();
                    SaveScreenshot(directory, report.captures[i], report);
                }
            }
        }
        finally
        {
            Restore(parent, backgrounds, report);
            report.elapsedSeconds = Time.realtimeSinceStartup - began;
            report.passed = ready && report.originalBackgroundStatesRestored && report.errors.Count == 0;
            foreach (var capture in report.captures)
                if (capture == null || !capture.captured) report.passed = false;
            SaveReport(directory, report);
        }
        // An aborted coroutine records restored state without claiming that
        // normal loading resumed. Successful capture releases this enumerator.
        report.originalLoadingCoroutineReleased = true;
        SaveReport(directory, report);
        yield return originalLoading;
    }

    static bool Prepare(Transform loading, GameObject[] backgrounds, Report report, out Transform parent)
    {
        parent = null;
        try
        {
            parent = loading.Find("bgs");
            if (parent == null) { report.errors.Add("missing_background_parent"); return false; }
            report.originalBackgroundParentActive = parent.gameObject.activeSelf;
            bool ready = loading.gameObject.activeInHierarchy;
            if (!ready) report.errors.Add("inactive_loading_panel");
            for (int i = 0; i < backgrounds.Length; i++)
            {
                var capture = new Capture { background = "bg" + i, screenshot = "loading-bg" + i + ".png" };
                report.captures[i] = capture;
                var child = parent.Find(capture.background);
                if (child == null) { capture.error = "missing_background"; report.errors.Add(capture.background + ":missing_background"); ready = false; continue; }
                backgrounds[i] = child.gameObject;
                capture.originalActive = child.gameObject.activeSelf;
                var texture = child.GetComponentInChildren<UITexture>(true);
                capture.texture = texture != null && texture.mainTexture != null ? texture.mainTexture.name : "";
            }
            return ready;
        }
        catch (Exception exception) { report.errors.Add("prepare:" + exception.GetType().Name); return false; }
    }

    static bool Show(Transform parent, GameObject[] backgrounds, int selected, Report report)
    {
        try
        {
            parent.gameObject.SetActive(true);
            for (int i = 0; i < backgrounds.Length; i++) backgrounds[i].SetActive(i == selected);
            return true;
        }
        catch (Exception exception) { report.errors.Add("show:" + exception.GetType().Name); return false; }
    }

    static void SaveScreenshot(string directory, Capture capture, Report report)
    {
        Texture2D image = null;
        RenderTexture previous = RenderTexture.active;
        try
        {
            if (Screen.width <= 0 || Screen.height <= 0 || (long)Screen.width * Screen.height > 16777216) throw new InvalidOperationException();
            RenderTexture.active = null;
            image = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0, false);
            image.Apply(false, false);
            File.WriteAllBytes(IOPath.Combine(directory, capture.screenshot), image.EncodeToPNG());
            capture.captured = true;
        }
        catch (Exception exception) { capture.error = exception.GetType().Name; report.errors.Add(capture.background + ":capture:" + exception.GetType().Name); }
        finally { RenderTexture.active = previous; if (image != null) UnityEngine.Object.Destroy(image); }
    }

    static void Restore(Transform parent, GameObject[] backgrounds, Report report)
    {
        try
        {
            for (int i = 0; i < backgrounds.Length; i++)
                if (backgrounds[i] != null && report.captures[i] != null) backgrounds[i].SetActive(report.captures[i].originalActive);
            if (parent != null) parent.gameObject.SetActive(report.originalBackgroundParentActive);
            report.originalBackgroundStatesRestored = true;
        }
        catch (Exception exception) { report.errors.Add("restore:" + exception.GetType().Name); }
    }

    static void SaveReport(string directory, Report report)
    {
        try { File.WriteAllText(IOPath.Combine(directory, "loading-artwork-audit.json"), JsonUtility.ToJson(report, true)); }
        catch { Debug.LogWarning("English loading artwork audit could not save its report."); }
    }
}
#endif
