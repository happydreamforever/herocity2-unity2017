using UnityEngine;
using System.Collections;
using System.Xml;
using System.Collections.Generic;

public class UIDependLoad{
    private static UIDependLoad mInstance;
    public static UIDependLoad Instance
    {
        get
        {
            if (mInstance == null)
            {
                mInstance = new UIDependLoad();
            }
            return mInstance;
        }
    }
    private Dictionary<string, List<UIDependConfig>> dic;

    public Dictionary<string, UIDependConfig> GetAllAssetList()
    {
        Dictionary<string, UIDependConfig> _list = new Dictionary<string, UIDependConfig>();
        foreach (List<UIDependConfig> value in dic.Values)
        {
            foreach (UIDependConfig config in value)
            {
                if (!_list.ContainsKey(config.Name))
                    _list.Add(config.Name, config);
            }
        }
        return _list;
    }

    public List<UIDependConfig> GetSceneAssetList(string sceneName)
    {
        return dic.ContainsKey(sceneName) ? dic[sceneName] : null;
    }

    public bool HasAtlas(string name)
    {
        bool b = false;

        foreach (List<UIDependConfig> list in dic.Values)
        {
            foreach (UIDependConfig config in list)
            {
                if (config.Name.Equals(name))
                {
                    b = true;
                    break;
                }
            }
        }
        return b;
    }

    public void Open()
    {
        dic = new Dictionary<string, List<UIDependConfig>>();
        TextAsset text = Resources.Load(GlobalUI.DependXMLUrl) as TextAsset;
        XmlDocument xmldoc = new XmlDocument();
        xmldoc.LoadXml(text.text);
        if (xmldoc != null)
        {
            XmlNode xn = xmldoc.SelectSingleNode("UIDependenceConfig");
            XmlNodeList xl = xn.ChildNodes;
            if (xl != null && xl.Count > 0)
            {
                foreach (XmlNode node in xl)
                {
                    List<UIDependConfig> config = new List<UIDependConfig>();
                    XmlNodeList list = node.ChildNodes;
                    if (list != null && list.Count > 0)
                    {
                        foreach (XmlNode listNode in list)
                        {
                            XmlElement xe = (XmlElement)listNode;
                            UIDependConfig depend = new UIDependConfig();
                            depend.Name = xe.GetAttribute("Name");
                            depend.Url = xe.GetAttribute("Url");
                            config.Add(depend);
                        }
                    }

                    dic.Add(((XmlElement)node).GetAttribute("ID"), config);
                }
            }
        }
    }
}
