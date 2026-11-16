using System;
using System.Collections.Generic;
using UnityEngine;

// Text-only atlas glyphs use an English label; compound images keep their
// original artwork and cover only the reviewed Chinese text rectangles.
public static class EnglishSpriteLabels
{
    [Serializable] public class Region
    {
        public string source;
        public string target;
        public float x;
        public float y;
        public float width;
        public float height;
        public bool mask;
        public float red = 0.10f;
        public float green = 0.08f;
        public float blue = 0.06f;
    }
    [Serializable] public class Row
    {
        public string atlas;
        public string sprite;
        public string texture;
        public bool hideOriginal;
        public Region[] regions;
    }
    [Serializable] public class Table { public Row[] rows; }
    static Dictionary<string, Row> rows;
    static Dictionary<UIWidget, EnglishSpriteLabelView> views = new Dictionary<UIWidget, EnglishSpriteLabelView>();
    static UIFont font;

    static void Load()
    {
        if (rows != null) return;
        rows = new Dictionary<string, Row>(StringComparer.Ordinal);
        var asset = Resources.Load<TextAsset>("Localization/EnglishSpriteLabels");
        if (asset == null) return;
        var table = JsonUtility.FromJson<Table>(asset.text.TrimStart('\ufeff'));
        foreach (var row in table == null || table.rows == null ? new Row[0] : table.rows)
        {
            if (row.regions == null || row.regions.Length == 0) continue;
            var key = !string.IsNullOrEmpty(row.texture) ? "texture|" + row.texture : (row.atlas ?? "*") + "|" + row.sprite;
            rows[key] = row;
        }
    }

    static string CleanName(string name)
    {
        return name != null && name.EndsWith("(Clone)", StringComparison.Ordinal) ? name.Substring(0, name.Length - 7).TrimEnd() : name;
    }

    public static void Sync(UISprite sprite)
    {
        if (!Application.isPlaying || sprite == null) return;
        Load();
        Row row = null;
        if (sprite.atlas != null)
            rows.TryGetValue(CleanName(sprite.atlas.name) + "|" + sprite.spriteName, out row);
        if (row == null) rows.TryGetValue("*|" + sprite.spriteName, out row);
        SyncWidget(sprite, row);
    }

    public static void Sync(UITexture texture)
    {
        if (!Application.isPlaying || texture == null) return;
        Load();
        Row row = null;
        if (texture.mainTexture != null)
            rows.TryGetValue("texture|" + CleanName(texture.mainTexture.name), out row);
        SyncWidget(texture, row);
    }

    static void SyncWidget(UIWidget widget, Row row)
    {
        EnglishSpriteLabelView view;
        if (!views.TryGetValue(widget, out view) || view == null)
        {
            // Instantiate copies helper components from live UI templates. Adopt
            // that component instead of creating a second, untracked owner.
            view = widget.GetComponent<EnglishSpriteLabelView>();
            if (view == null)
            {
                if (row == null) return;
                view = widget.gameObject.AddComponent<EnglishSpriteLabelView>();
            }
            views[widget] = view;
        }
        if (view != null) view.Configure(widget, row);
    }

    public static bool IsReplaced(UISprite sprite) { return IsReplacedWidget(sprite); }
    public static bool IsReplaced(UITexture texture) { return IsReplacedWidget(texture); }
    static bool IsReplacedWidget(UIWidget widget)
    {
        EnglishSpriteLabelView view;
        return Application.isPlaying && widget != null && views.TryGetValue(widget, out view) && view != null && view.HidesOriginal;
    }
    public static void Forget(UIWidget widget, EnglishSpriteLabelView owner)
    {
        EnglishSpriteLabelView registered;
        if (!object.ReferenceEquals(widget, null) && views.TryGetValue(widget, out registered) && object.ReferenceEquals(registered, owner))
            views.Remove(widget);
    }
    public static UIFont Font
    {
        get
        {
            if (font == null)
            {
                // Builtin Arial has no embedded font bytes in Unity 2017
                // Windows players and depends on an OS-installed font. Reuse
                // the game's embedded font so fresh Windows/Wine installs draw
                // the same captions as the existing serialized UI labels.
                var embeddedFont = Resources.Load<Font>("UI/Font/ywmh");
                if (embeddedFont == null)
                    throw new InvalidOperationException("Missing embedded English UI font: Resources/UI/Font/ywmh.ttf");
                var root = new GameObject("English UI Font");
                root.hideFlags = HideFlags.HideInHierarchy;
                UnityEngine.Object.DontDestroyOnLoad(root);
                font = root.AddComponent<UIFont>();
                font.dynamicFont = embeddedFont;
                // Match NGUI dynamic-font clipping variants used by existing panels.
                var shader = Shader.Find("Unlit/Transparent Colored (DynamicFont)");
                if (shader != null) font.dynamicFontMaterial = new Material(shader);
                font.dynamicFontSize = 32;
                font.dynamicFontStyle = FontStyle.Bold;
                font.ttfSize = 32f;
            }
            return font;
        }
    }
}
