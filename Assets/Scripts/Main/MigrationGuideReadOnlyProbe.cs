using System;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;

// Optional development diagnostics only. No input dispatch, state mutation,
// packet, login, role progress, widget text or credential access.
public sealed class MigrationGuideReadOnlyProbe : MonoBehaviour
{
    static readonly FieldInfo Geometry = typeof(UIWidget).GetField("mGeom", BindingFlags.Instance | BindingFlags.NonPublic);
    static bool installed;
    readonly HashSet<string> completedSteps = new HashSet<string>(StringComparer.Ordinal);
    string currentStep;
    int lastChild, phase, captures;
    float seenAt, nextCheck;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        if (installed || !Debug.isDebugBuild || Array.IndexOf(Environment.GetCommandLineArgs(), "-coh-migration-probe") < 0) return;
        installed = true;
        var owner = new GameObject("Read-only Guide probe");
        DontDestroyOnLoad(owner); owner.AddComponent<MigrationGuideReadOnlyProbe>();
    }
    void Update()
    {
        if (captures >= 8) { enabled = false; return; }
        if (Time.realtimeSinceStartup < nextCheck) return;
        nextCheck = Time.realtimeSinceStartup + 0.25f;
        if (Application.loadedLevelName != "2_GamePVE") return;
        var guide = GameObject.Find("UITips/UICamera/Guide");
        if (guide == null) return;
        var content = guide.transform.Find("type2/content");
        if (content == null || content.childCount == 0) return;
        var child = content.GetChild(0);
        var controller = guide.GetComponent<GuideControl>();
        string step = Application.loadedLevelName + "|" + GuideStatic.GuideNo + "|" +
            (controller == null ? -1 : controller.GuideIndex) + "|" + child.name;
        if (completedSteps.Contains(step)) return;
        if (currentStep != step || child.GetInstanceID() != lastChild)
        {
            if (currentStep != step) phase = 0;
            currentStep = step; lastChild = child.GetInstanceID(); seenAt = Time.realtimeSinceStartup;
        }
        if (phase >= 2 || Time.realtimeSinceStartup - seenAt < (phase == 0 ? 1.5f : 3f)) return;
        ++phase; ++captures;
        if (phase == 2) completedSteps.Add(step);
        Debug.Log("MigrationGuideAuto seq=" + captures + " frame=" + Time.frameCount + " dt=" + Time.deltaTime.ToString("F4") +
            " timeScale=" + Time.timeScale + " guide=" + GuideStatic.GuideNo + " step=" +
            (controller == null ? -1 : controller.GuideIndex) + " child=" + child.name);
        var camera = guide.transform.parent.GetComponent<Camera>();
        var worldCamera = Camera.main;
        Debug.Log("MigrationGuideAutoCamera ui=" + (camera == null ? "<none>" : camera.name + " enabled=" + camera.enabled + " ortho=" + camera.orthographic +
            " size=" + camera.orthographicSize + " position=" + camera.transform.position.ToString("F4") + " mask=" + camera.cullingMask) +
            " world=" + (worldCamera == null ? "<none>" : worldCamera.name + " position=" + worldCamera.transform.position.ToString("F4")));
        var collider = child.GetComponent<Collider>();
        Vector3 point = collider == null ? child.position : collider.bounds.center;
        Debug.Log("MigrationGuideAutoChild active=" + child.gameObject.activeInHierarchy + " local=" + child.localPosition.ToString("F4") + " world=" + child.position.ToString("F4") +
            " boundsCenter=" + point.ToString("F4") + " viewport=" + (camera == null ? "<none>" : camera.WorldToViewportPoint(point).ToString("F4")));
        int numeric;
        if (int.TryParse(child.name, out numeric))
        {
            var target = GameObject.Find("EventPoints/" + child.name + "/" + child.name);
            if (target != null) Debug.Log("MigrationGuideAutoWorldTarget position=" + target.transform.position.ToString("F4") +
                " viewport=" + (worldCamera == null ? "<none>" : worldCamera.WorldToViewportPoint(target.transform.position).ToString("F4")));
        }
        var finger = guide.transform.Find("type2/mFingure");
        if (finger != null)
        {
            Debug.Log("MigrationGuideAutoFinger active=" + finger.gameObject.activeInHierarchy + " local=" + finger.localPosition.ToString("F4") + " world=" + finger.position.ToString("F4"));
            foreach (var sprite in finger.GetComponentsInChildren<UISprite>(true))
            {
                if (sprite == null) continue;
                Debug.Log("MigrationGuideAutoSprite name=" + sprite.spriteName + " enabled=" + sprite.enabled + " active=" + sprite.gameObject.activeInHierarchy +
                    " alpha=" + sprite.alpha + " world=" + sprite.transform.position.ToString("F4"));
                foreach (var label in sprite.GetComponentsInChildren<UILabel>(true))
                {
                    if (label == null || !label.name.StartsWith("__EnglishLabel_")) continue;
                    var geometry = Geometry == null ? null : Geometry.GetValue(label) as UIGeometry;
                    Debug.Log("MigrationGuideAutoLabel enabled=" + label.enabled + " active=" + label.gameObject.activeInHierarchy +
                        " alpha=" + label.alpha + " hasGeometry=" + (geometry != null && geometry.hasVertices) + " local=" + label.transform.localPosition.ToString("F4"));
                }
            }
        }
        foreach (var panel in guide.GetComponentsInParent<UIPanel>()) Debug.Log("MigrationGuideAutoPanel name=" + panel.name + " alpha=" + panel.alpha);
        if (camera != null)
        {
            Vector3 screen = camera.WorldToScreenPoint(point);
            float range = camera.farClipPlane - camera.nearClipPlane;
            if (!Finite(screen.x) || !Finite(screen.y) || !Finite(screen.z) || !Finite(range) || range <= 0f)
            {
                Debug.Log("MigrationGuideAutoRay invalidProjection=True");
                return;
            }
            var ray = camera.ScreenPointToRay(screen);
            if (ray.direction.sqrMagnitude < 0.0000001f)
            {
                Debug.Log("MigrationGuideAutoRay invalidDirection=True");
                return;
            }
            var hits = Physics.RaycastAll(ray, range, camera.cullingMask, QueryTriggerInteraction.Collide);
            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            for (int i = 0; i < Math.Min(8, hits.Length); ++i)
                Debug.Log("MigrationGuideAutoRay rank=" + i + " path=" + Path(hits[i].collider.transform) + " distance=" + hits[i].distance.ToString("F5"));
        }
    }
    static bool Finite(float value) { return !float.IsNaN(value) && !float.IsInfinity(value); }
    static string Path(Transform value)
    {
        string result = value.name;
        for (int i = 0; value.parent != null && i < 12; ++i) { value = value.parent; result = value.name + "/" + result; }
        return result.StartsWith("UI/") || result.StartsWith("UITips/") ? result : "<non-UI collider>";
    }
}
