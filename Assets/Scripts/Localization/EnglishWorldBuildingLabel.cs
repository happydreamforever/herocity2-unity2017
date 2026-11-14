using System.Collections.Generic;
using UnityEngine;

public sealed class EnglishWorldBuildingLabel : MonoBehaviour
{
    sealed class Original
    {
        public Renderer renderer;
        public MeshFilter mesh;
    }
    readonly List<Original> originals = new List<Original>();
    Camera cityCamera;
    TextMesh caption;
    TextMesh shadow;

    public void Configure(Camera camera, string text)
    {
        cityCamera = camera;
        foreach (var renderer in GetComponentsInChildren<Renderer>(true))
        {
            var filter = renderer.GetComponent<MeshFilter>();
            if (filter != null && filter.sharedMesh != null)
                originals.Add(new Original { renderer = renderer, mesh = filter });
        }
        if (originals.Count == 0) return;
        caption = MakeText("__EnglishCityCaption", text, new Color(0.86f, 0.82f, 0.68f, 1f));
        shadow = MakeText("__EnglishCityCaptionShadow", text, new Color(0f, 0f, 0f, 0.95f));
        foreach (var original in originals) original.renderer.enabled = false;
        LateUpdate();
    }
    TextMesh MakeText(string name, string text, Color color)
    {
        var child = new GameObject(name);
        child.layer = gameObject.layer;
        child.transform.SetParent(transform, false);
        var mesh = child.AddComponent<TextMesh>();
        mesh.font = EnglishSpriteLabels.Font.dynamicFont;
        mesh.fontSize = 64;
        mesh.characterSize = 1f;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.richText = false;
        mesh.text = text;
        mesh.color = color;
        mesh.GetComponent<Renderer>().sharedMaterial = mesh.font.material;
        return mesh;
    }
    void LateUpdate()
    {
        if (cityCamera == null || caption == null || originals.Count == 0) return;
        var right = cityCamera.transform.right;
        var up = cityCamera.transform.up;
        var forward = cityCamera.transform.forward;
        float left = float.MaxValue, bottom = float.MaxValue, rightEdge = float.MinValue, top = float.MinValue;
        Vector3 center = Vector3.zero;
        int count = 0;
        foreach (var original in originals)
        {
            if (original.renderer == null || original.mesh == null || original.mesh.sharedMesh == null) continue;
            original.renderer.enabled = false;
            Bounds bounds = original.mesh.sharedMesh.bounds;
            for (int i = 0; i < 8; i++)
            {
                var local = bounds.center + Vector3.Scale(bounds.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var point = original.mesh.transform.TransformPoint(local);
                float x = Vector3.Dot(point, right), y = Vector3.Dot(point, up);
                left = Mathf.Min(left, x); rightEdge = Mathf.Max(rightEdge, x);
                bottom = Mathf.Min(bottom, y); top = Mathf.Max(top, y);
                center += point; count++;
            }
        }
        if (count == 0) return;
        center /= count;
        float desiredWidth = Mathf.Max(0.01f, (rightEdge - left) * 0.92f);
        float desiredHeight = Mathf.Max(0.01f, (top - bottom) * 0.82f);
        caption.transform.rotation = cityCamera.transform.rotation;
        caption.transform.localScale = Vector3.one;
        Vector3 inheritedScale = caption.transform.lossyScale;
        caption.transform.localScale = new Vector3(1f / Mathf.Max(0.0001f, Mathf.Abs(inheritedScale.x)), 1f / Mathf.Max(0.0001f, Mathf.Abs(inheritedScale.y)), 1f / Mathf.Max(0.0001f, Mathf.Abs(inheritedScale.z)));
        caption.transform.position = center - forward * 0.001f;
        Bounds printed = caption.GetComponent<Renderer>().bounds;
        float currentWidth = Mathf.Abs(Vector3.Dot(printed.size, new Vector3(Mathf.Abs(right.x), Mathf.Abs(right.y), Mathf.Abs(right.z))));
        float currentHeight = Mathf.Abs(Vector3.Dot(printed.size, new Vector3(Mathf.Abs(up.x), Mathf.Abs(up.y), Mathf.Abs(up.z))));
        if (currentWidth > 0.0001f && currentHeight > 0.0001f)
        {
            float ratio = Mathf.Min(desiredWidth / currentWidth, desiredHeight / currentHeight);
            if (Mathf.Abs(ratio - 1f) > 0.01f) caption.characterSize = Mathf.Max(0.0001f, caption.characterSize * ratio);
        }
        float pixel = cityCamera.orthographic ? 2f * cityCamera.orthographicSize / Mathf.Max(1, cityCamera.pixelHeight) : desiredHeight * 0.03f;
        shadow.characterSize = caption.characterSize;
        shadow.transform.rotation = caption.transform.rotation;
        shadow.transform.localScale = caption.transform.localScale;
        shadow.transform.position = caption.transform.position + right * pixel - up * pixel + forward * 0.0005f;
    }
}
