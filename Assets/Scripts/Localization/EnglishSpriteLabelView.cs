using System.Collections.Generic;
using UnityEngine;

// Replacement widgets are children of an inverse-scale container. They retain
// pixel-based NGUI wrapping while preserving original widget/collider identities.
public sealed class EnglishSpriteLabelView : MonoBehaviour
{
    UIWidget source;
    EnglishSpriteLabels.Row row;
    Transform container;
    Vector3 lastScale;
    bool layoutDirty = true;
    bool capturingOriginal;
    EnglishMaskedArtwork artwork;
    readonly List<UILabel> labels = new List<UILabel>();
    readonly List<UITexture> masks = new List<UITexture>();
    public bool HidesOriginal { get { return row != null && labels.Count > 0 && !capturingOriginal; } }

    public void Configure(UIWidget widget, EnglishSpriteLabels.Row next)
    {
        source = widget;
        if (object.ReferenceEquals(row, next)) return;
        foreach (var label in labels) if (label != null) Destroy(label.gameObject);
        foreach (var mask in masks) if (mask != null) Destroy(mask.gameObject);
        labels.Clear(); masks.Clear();
        if (artwork != null) Destroy(artwork.gameObject);
        artwork = null; row = next;
        source.MarkAsChanged();
        if (row == null) return;
        if (container == null)
        {
            var child = new GameObject("__EnglishTextRegions");
            child.layer = gameObject.layer;
            container = child.transform;
            container.SetParent(transform, false);
        }
        if (!row.hideOriginal)
        {
            var artObject = new GameObject("__EnglishRetainedArtwork");
            artObject.layer = gameObject.layer;
            artObject.transform.SetParent(transform, false);
            artwork = artObject.AddComponent<EnglishMaskedArtwork>();
            artwork.Configure(source, this, row);
        }
        for (int i = 0; i < row.regions.Length; i++)
        {
            var region = row.regions[i];
            if (string.IsNullOrEmpty(region.target)) continue;
            var label = Child<UILabel>("__EnglishLabel_" + i);
            label.font = EnglishSpriteLabels.Font;
            label.pivot = UIWidget.Pivot.Center;
            label.supportEncoding = true;
            label.effectStyle = UILabel.Effect.Outline;
            label.effectColor = Color.black;
            label.text = region.target;
            labels.Add(label);
            UITexture mask = null;
            if (region.mask && !row.hideOriginal)
            {
                mask = Child<UITexture>("__EnglishTextMask_" + i);
                mask.pivot = UIWidget.Pivot.Center;
                mask.shader = Shader.Find("Unlit/Transparent Colored");
                mask.mainTexture = Texture2D.whiteTexture;
            }
            masks.Add(mask);
        }
        layoutDirty = true;
        Apply();
    }
    T Child<T>(string name) where T : Component
    {
        var child = new GameObject(name);
        child.layer = gameObject.layer;
        child.transform.SetParent(container, false);
        return child.AddComponent<T>();
    }
    void LateUpdate() { Apply(); }
    public Rect RegionBounds(EnglishSpriteLabels.Region region)
    {
        float x = region.x, y = region.y, width = region.width, height = region.height;
        var texture = source as UITexture;
        if (texture != null)
        {
            var uv = texture.uvRect;
            if (uv.width > 0f && uv.height > 0f)
            {
                x = (x - uv.x) / uv.width;
                y = (y - (1f - uv.yMax)) / uv.height;
                width /= uv.width; height /= uv.height;
            }
        }
        float right = Mathf.Clamp01(x + width), bottom = Mathf.Clamp01(y + height);
        x = Mathf.Clamp01(x); y = Mathf.Clamp01(y);
        return new Rect(x, y, Mathf.Max(0.001f, right - x), Mathf.Max(0.001f, bottom - y));
    }
    public void CaptureOriginal(BetterList<Vector3> vertices, BetterList<Vector2> uvs, BetterList<Color32> colors)
    {
        capturingOriginal = true;
        try { source.OnFill(vertices, uvs, colors); }
        finally { capturingOriginal = false; }
    }
    static float FitFont(UILabel label, float width, float height, bool singleLine)
    {
        float pixels = Mathf.Min(48f, height * 0.72f);
        if (singleLine)
        {
            float printedWidth = label.font.CalculatePrintedSize(label.text, true, UIFont.SymbolStyle.None).x;
            return Mathf.Max(4f, Mathf.Min(pixels, width * 0.94f / Mathf.Max(0.01f, printedWidth)));
        }
        for (int attempt = 0; attempt < 96; attempt++)
        {
            string wrapped = label.font.WrapText(label.text, width / Mathf.Max(1f, pixels), 0, true, UIFont.SymbolStyle.None);
            Vector2 size = label.font.CalculatePrintedSize(wrapped, true, UIFont.SymbolStyle.None);
            if (size.y * pixels <= height + 0.5f || pixels <= 4f) return Mathf.Max(4f, pixels);
            pixels = Mathf.Max(4f, pixels - 0.5f);
        }
        return Mathf.Max(4f, pixels);
    }
    void Apply()
    {
        if (source == null || row == null || container == null) return;
        var scale = source.transform.localScale;
        float sx = Mathf.Max(0.001f, Mathf.Abs(scale.x)), sy = Mathf.Max(0.001f, Mathf.Abs(scale.y));
        bool resize = layoutDirty || scale != lastScale;
        container.localScale = new Vector3(1f / sx, 1f / sy, 1f);
        var pivot = source.pivotOffset;
        int index = 0;
        foreach (var region in row.regions)
        {
            if (string.IsNullOrEmpty(region.target)) continue;
            var label = labels[index]; var mask = masks[index]; index++;
            bool visible = source.enabled && source.gameObject.activeInHierarchy;
            label.enabled = visible;
            label.depth = source.depth + 2;
            label.color = new Color(source.color.r, source.color.g * 0.87f, source.color.b * 0.61f, source.alpha);
            Rect bounds = RegionBounds(region);
            float width = Mathf.Max(0.003f, bounds.width), height = Mathf.Max(0.003f, bounds.height);
            float widthPixels = width * sx, heightPixels = height * sy;
            var center = new Vector3((pivot.x + bounds.x + width * 0.5f) * sx, (pivot.y - bounds.y - height * 0.5f) * sy, -0.001f);
            label.transform.localPosition = center;
            if (resize)
            {
                bool singleLine = region.target.Length <= 40 && region.target.IndexOf('\n') < 0;
                float pixels = FitFont(label, widthPixels, heightPixels, singleLine);
                label.lineWidth = singleLine ? 0 : Mathf.Max(1, Mathf.FloorToInt(widthPixels));
                label.maxLineCount = singleLine ? 1 : Mathf.Max(1, Mathf.FloorToInt(heightPixels / pixels));
                label.transform.localScale = new Vector3(pixels, pixels, 1f);
            }
            if (mask != null)
            {
                mask.enabled = visible;
                mask.depth = source.depth + 1;
                mask.color = new Color(region.red, region.green, region.blue, source.alpha);
                mask.transform.localPosition = new Vector3(center.x, center.y, 0f);
                mask.transform.localScale = new Vector3(widthPixels, heightPixels, 1f);
            }
        }
        if (artwork != null)
        {
            artwork.enabled = source.enabled && source.gameObject.activeInHierarchy;
            artwork.depth = source.depth;
            artwork.RefreshSource();
        }
        lastScale = scale;
        layoutDirty = false;
    }
    void OnDestroy() { EnglishSpriteLabels.Forget(source); }
}
