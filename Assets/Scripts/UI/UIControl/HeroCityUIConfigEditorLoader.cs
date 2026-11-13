using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

public class HeroCityUIConfigEditorLoader{
    private static string DOWN_LOAD_XML_URL = "Config/UI/UIConfig";//UI配置文件路径
    private static HeroCityUIConfigEditorLoader _instance;
    public static HeroCityUIConfigEditorLoader Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new HeroCityUIConfigEditorLoader();
            }
            return _instance;
        }
    }

    private Dictionary<string, HeroCityUISceneConfig> uiDic;
    public Dictionary<string, HeroCityUISceneConfig> UIDic
    {
        get 
        {
            if (uiDic == null || uiDic.Count <= 0)
                _instance.CreateConfig();
            return uiDic; 
        }
    }

    private void CreateConfig()
    {
        TextAsset text = Resources.Load(DOWN_LOAD_XML_URL) as TextAsset;
        XmlDocument xmldoc = new XmlDocument();
        xmldoc.LoadXml(text.text);
        if (xmldoc != null)
        {
            XmlNode xn = xmldoc.SelectSingleNode("UIConfig");
            XmlNodeList xl = xn.ChildNodes;
            if (xl != null && xl.Count > 0)
            {
                Dictionary<string, HeroCityUISceneConfig> dic = new Dictionary<string, HeroCityUISceneConfig>();
                foreach(XmlNode node in xl)
                {
                    HeroCityUISceneConfig config = new HeroCityUISceneConfig();
                    string sceneid = ((XmlElement)node).GetAttribute("ID");
                    Dictionary<string, HeroCityUIPanelConfig> panelDic = new Dictionary<string, HeroCityUIPanelConfig>();
                    XmlNodeList list = node.ChildNodes;
                    if (list != null && list.Count > 0)
                    {
                        foreach (XmlNode listNode in list)
                        {
                            XmlElement xe = (XmlElement)listNode;
                            string assetId = xe.GetAttribute("ID");
                            string assetName = xe.GetAttribute("Name");
                            //string assetPath = xe.GetAttribute("Path");
                            HeroCityUIPanelConfig assConfig = new HeroCityUIPanelConfig();
                            assConfig.Id = assetId;
                            assConfig.Name = assetName;
                            assConfig.Path = "UI/Prefab/" + assConfig.Name;
                            panelDic.Add(assetId, assConfig);
                        }
                    }
                    config.SceneId = sceneid;
                    config.Dic = panelDic;
                    dic.Add(sceneid, config);
                }
                _instance.uiDic = dic;
            }
        }
    }
}

public class HeroCityUISceneConfig
{
    private string sceneId;
    public string SceneId
    {
        get { return sceneId; }
        set { sceneId = value; }
    }

    private Dictionary<string, HeroCityUIPanelConfig> dic;
    public Dictionary<string, HeroCityUIPanelConfig> Dic
    {
        get { return dic; }
        set { dic = value; }
    }
}

public class HeroCityUIPanelConfig
{
    private string id;
    public string Id
    {
        get { return id; }
        set { id = value; }
    }
    private string name;
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    private string path;
    public string Path
    {
        get { return path; }
        set { path = value; }
    }
}
