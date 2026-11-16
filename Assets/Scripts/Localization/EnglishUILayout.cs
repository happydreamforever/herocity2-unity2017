using UnityEngine;

/// <summary>Fits translated labels inside the space reserved by their existing UI.</summary>
public static class EnglishUILayout
{
    // These helpers never replace text, change identity/input flags, or resize controls.
    // Measure the complete displayed string before UILabel's line-count clipping.
    private static string DisplayText(UILabel label)
    {
        string text = label.preserveUserText ? label.text : HeroCityEnglish.Translate(label.text);
        return (text ?? string.Empty).Replace("\\n", "\n");
    }

    public static void FitSingleLine(UILabel label, float width, float maximumSize)
    {
        if (label == null || label.font == null || label.password || width <= 0f)
            return;
        float naturalWidth = label.font.CalculatePrintedSize(DisplayText(label),
            label.supportEncoding, label.symbolStyle).x;
        float size = naturalWidth > 0f ? Mathf.Min(maximumSize, Mathf.Max(0.1f, width - 2f) / naturalWidth) : maximumSize;
        label.transform.localScale = new Vector3(size, size, 1f);
        label.lineWidth = Mathf.CeilToInt(width);
        label.maxLineCount = 1;
    }

    public static void FitBox(UILabel label, float width, float height, float maximumSize)
    {
        if (label == null || label.font == null || label.password || width <= 0f || height <= 0f)
            return;
        string text = DisplayText(label);
        float size = maximumSize;
        // Wrap without a line cap so a long English name is fitted, never truncated.
        for (int attempt = 0; attempt < 12; ++attempt)
        {
            string wrapped = label.font.WrapText(text, width / size, 0,
                label.supportEncoding, label.symbolStyle);
            Vector2 measured = label.font.CalculatePrintedSize(wrapped,
                label.supportEncoding, label.symbolStyle) * size;
            if (measured.x <= width + 0.01f && measured.y <= height + 0.01f)
                break;
            float ratio = Mathf.Min(width / Mathf.Max(measured.x, 0.01f),
                height / Mathf.Max(measured.y, 0.01f));
            size = Mathf.Max(0.1f, size * Mathf.Min(0.95f, ratio));
        }
        label.transform.localScale = new Vector3(size, size, 1f);
        label.lineWidth = Mathf.CeilToInt(width);
        label.maxLineCount = 0;
    }

    public static void SetX(UILabel label, float x)
    {
        Vector3 position = label.transform.localPosition;
        position.x = x;
        label.transform.localPosition = position;
    }
}
