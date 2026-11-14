using System.Collections.Generic;
using UnityEngine;

// Legacy UIPanel batches by material, not global widget depth. Removing the
// source text geometry is deterministic even when material draw calls reorder.
public sealed class EnglishMaskedArtwork : UIWidget
{
    UIWidget source;
    EnglishSpriteLabelView owner;
    EnglishSpriteLabels.Row row;
    readonly BetterList<Vector3> originalVertices = new BetterList<Vector3>();
    readonly BetterList<Vector2> originalUvs = new BetterList<Vector2>();
    readonly BetterList<Color32> originalColors = new BetterList<Color32>();
    Color previousColor;
    Rect previousUv;
    Vector3 previousScale;

    public void Configure(UIWidget widget, EnglishSpriteLabelView view, EnglishSpriteLabels.Row definition)
    {
        source = widget; owner = view; row = definition;
        pivot = source.pivot;
        RefreshSource();
        MarkAsChanged();
    }
    public override Vector2 relativeSize { get { return source != null ? source.relativeSize : base.relativeSize; } }
    public override Vector4 relativePadding { get { return source != null ? source.relativePadding : base.relativePadding; } }
    public void RefreshSource()
    {
        if (source == null) return;
        var sprite = source as UISprite;
        var texture = source as UITexture;
        var uv = sprite != null ? sprite.outerUV : texture != null ? texture.uvRect : new Rect(0f, 0f, 1f, 1f);
        if (material != source.material || previousColor != source.color || previousUv != uv || previousScale != source.transform.localScale)
        {
            material = source.material;
            previousColor = source.color; previousUv = uv; previousScale = source.transform.localScale;
            MarkAsChanged();
        }
    }
    static void Subtract(Rect input, Rect hole, List<Rect> output)
    {
        float left = Mathf.Max(input.xMin, hole.xMin), right = Mathf.Min(input.xMax, hole.xMax);
        float bottom = Mathf.Max(input.yMin, hole.yMin), top = Mathf.Min(input.yMax, hole.yMax);
        if (left >= right || bottom >= top) { output.Add(input); return; }
        if (input.xMin < left) output.Add(Rect.MinMaxRect(input.xMin, input.yMin, left, input.yMax));
        if (right < input.xMax) output.Add(Rect.MinMaxRect(right, input.yMin, input.xMax, input.yMax));
        if (input.yMin < bottom) output.Add(Rect.MinMaxRect(left, input.yMin, right, bottom));
        if (top < input.yMax) output.Add(Rect.MinMaxRect(left, top, right, input.yMax));
    }
    public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
    {
        if (source == null || owner == null || row == null) return;
        originalVertices.Clear(); originalUvs.Clear(); originalColors.Clear();
        owner.CaptureOriginal(originalVertices, originalUvs, originalColors);
        for (int start = 0; start + 3 < originalVertices.size; start += 4)
        {
            float left = float.MaxValue, bottom = float.MaxValue, right = float.MinValue, top = float.MinValue;
            for (int k = 0; k < 4; k++)
            {
                var p = originalVertices.buffer[start + k];
                left = Mathf.Min(left, p.x); right = Mathf.Max(right, p.x);
                bottom = Mathf.Min(bottom, p.y); top = Mathf.Max(top, p.y);
            }
            if (right <= left || top <= bottom) continue;
            var pieces = new List<Rect> { Rect.MinMaxRect(left, bottom, right, top) };
            foreach (var region in row.regions)
            {
                var bounds = owner.RegionBounds(region);
                var hole = new Rect(bounds.x, -bounds.y - bounds.height, bounds.width, bounds.height);
                var next = new List<Rect>();
                foreach (var piece in pieces) Subtract(piece, hole, next);
                pieces = next;
            }
            int lb = start, rb = start, lt = start;
            for (int k = 0; k < 4; k++)
            {
                int i = start + k; var p = originalVertices.buffer[i];
                if (Mathf.Approximately(p.x, left) && Mathf.Approximately(p.y, bottom)) lb = i;
                if (Mathf.Approximately(p.x, right) && Mathf.Approximately(p.y, bottom)) rb = i;
                if (Mathf.Approximately(p.x, left) && Mathf.Approximately(p.y, top)) lt = i;
            }
            foreach (var piece in pieces)
            {
                var points = new[] { new Vector2(piece.xMax, piece.yMax), new Vector2(piece.xMax, piece.yMin), new Vector2(piece.xMin, piece.yMin), new Vector2(piece.xMin, piece.yMax) };
                foreach (var point in points)
                {
                    float tx = (point.x - left) / (right - left), ty = (point.y - bottom) / (top - bottom);
                    Vector2 uv = originalUvs.buffer[lb] + tx * (originalUvs.buffer[rb] - originalUvs.buffer[lb]) + ty * (originalUvs.buffer[lt] - originalUvs.buffer[lb]);
                    verts.Add(new Vector3(point.x, point.y, originalVertices.buffer[start].z));
                    uvs.Add(uv); cols.Add(originalColors.buffer[start]);
                }
            }
        }
    }
}
