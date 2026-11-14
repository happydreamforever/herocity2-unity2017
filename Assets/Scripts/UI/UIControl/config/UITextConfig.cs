using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class UITextConfig{
    private static string DOWN_LOAD_XML_URL = "Config/UI/UILabelText";
    private Dictionary<string, string> UITextDic = new Dictionary<string, string>();
    private static UITextConfig mInstance;
    public static UITextConfig Instance
    {
        get
        {
            if (mInstance == null)
            {
                mInstance = new UITextConfig();
                mInstance.Open();
            }
            return mInstance;
        }
    }

    public void Reload(TextAsset textAsset)
    {
        textAsset = HeroCityEnglishConfig.Select(textAsset, DOWN_LOAD_XML_URL);
        XmlDocument xmldoc = new XmlDocument();
        xmldoc.LoadXml(textAsset.text);
        if (xmldoc != null)
        {
            UITextDic.Clear();
            XmlNode xn = xmldoc.SelectSingleNode("Language");
            XmlNodeList xl = xn.ChildNodes;
            if (xl != null && xl.Count > 0)
            {
                foreach (XmlNode listNode in xl)
                {
                    XmlElement xe = (XmlElement)listNode;
                    string key = xe.GetAttribute("Name");
                    string content = xe.GetAttribute("Text");
                    if (!UITextDic.ContainsKey(key))
                    {
                        UITextDic.Add(key, content);
                    }
                }
            }
        }
    }

    public void Open()
    {
        TextAsset text = Resources.Load(DOWN_LOAD_XML_URL) as TextAsset;
        XmlDocument xmldoc = new XmlDocument();
        xmldoc.LoadXml(text.text);
        if (xmldoc != null)
        {
            XmlNode xn = xmldoc.SelectSingleNode("Language");
            XmlNodeList xl = xn.ChildNodes;
            if (xl != null && xl.Count > 0)
            {
                foreach (XmlNode listNode in xl)
                {
                    XmlElement xe = (XmlElement)listNode;
                    string key = xe.GetAttribute("Name");
                    string content = xe.GetAttribute("Text");
                    if (!UITextDic.ContainsKey(key))
                    {
                        UITextDic.Add(key, content);
                    }
                }
            }
        }
    }

    public string GetUIText(string key)
    {
        return UITextDic.ContainsKey(key) ? UITextDic[key] : key;
    }
}
