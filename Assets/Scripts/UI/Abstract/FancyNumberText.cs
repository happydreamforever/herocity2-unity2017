using UnityEngine;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
/// <summary>
/// 该类为自定义数字显示组件，即像Label类似的显示数字的父控制器
/// </summary>
public class FancyNumberText : MonoBehaviour {
    public enum Layout
    {
        Horizontal = 0,
        Vertical = 1
    }
    public Layout layout = Layout.Horizontal;
    public string spritePrefix;
    public string xieGangName;
    public int wordSpace = 2;
    public GameObject fontAtlasSprite;
    //public UIAtlas fontAtlas;

    private string mText;
    private string pattern = @"[\d-/]*";

    public string text
    {
        set
        {
            if (Regex.IsMatch(value, pattern))
            {
                BuildTextDisplay(value);
                mText = value;
            }
            else
                throw new System.Exception("not regular input");
        }
        get
        {
            return mText;
        }
    }

    void BuildTextDisplay(string text)
    {
        List<UISprite> textSprites = new List<UISprite>();
        UISprite[] sprites = GetComponentsInChildren<UISprite>(true);
        if (sprites.Length > text.Length)
        {
            for (int i = 0; i < text.Length; ++i)
            {
                textSprites.Add(sprites[i]);
                sprites[i].gameObject.SetActive(true);
            }
            for (int j = text.Length; j < sprites.Length; ++j)
            {
                sprites[j].gameObject.SetActive(false);
            }
        }
        else
        {
            if(!string.IsNullOrEmpty(text))//
            {
                for (int i = 0; i < sprites.Length; ++i)
                {
                    sprites[i].gameObject.SetActive(true);
                }
                textSprites.AddRange(sprites);
            }
            int forEnd = (sprites != null) ? text.Length - sprites.Length : text.Length;
            //GameObject go = new GameObject() { name = "Char"};
            //UISprite mUIS = go.AddComponent<UISprite>();
            if (fontAtlasSprite == null)
            {
                fontAtlasSprite = transform.parent.parent.Find("Sprite").gameObject;
            }
            //mUIS.atlas = fontAtlasSprite.atlas;//fontAtlas;
            for (int i = 0; i < forEnd; ++i)
            {
                GameObject tmp = NGUITools.AddChild(this.gameObject, fontAtlasSprite);
                textSprites.Add(tmp.GetComponent<UISprite>());
            }
            //Object.Destroy(go);
        }

        char[] textChars = text.ToCharArray();
        float nextCharPos = 0;

        for (int i = 0; i < textSprites.Count; ++i)
        {
            textSprites[i].spriteName = textChars[i].CompareTo('/') == 0 ? xieGangName : spritePrefix + textChars[i];//spritePrefix + "hengang"
            textSprites[i].MakePixelPerfect();
            textSprites[i].gameObject.SetActive(true);
            textSprites[i].transform.localPosition = new Vector3(nextCharPos, 0, 0);
            nextCharPos += textSprites[i].transform.localScale.x;//textSprites[i].GetAtlasSprite().outer.width;
            nextCharPos += wordSpace;
        }
    }
}
