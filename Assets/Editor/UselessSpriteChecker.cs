using UnityEngine;
using System.Collections;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;

public class SpriteInfo
{
    public string atlasName { get; private set; }
    //public UIAtlas atlas { get; private set; }
    public string spriteName { get; private set; }
    //public SpriteInfo(UIAtlas atlas, string name)
    //{
    //    this.atlas = atlas;
    //    this.name = name;
    //}
    public SpriteInfo(string atlasName, string spriteName)
    {
        this.atlasName = atlasName;
        this.spriteName = spriteName;
    }
}

public class AtlasInfo
{
    //图集名称
    public string atlasName;
    //图集文件路径
    public string atlasPath;
    //图集中的sprite 集合
    public HashSet<string> spriteList;
    public AtlasInfo(string atlasName, string atlasPath, HashSet<string> spriteList)
    {
        this.atlasName = atlasName;
        this.atlasPath = atlasPath;
        this.spriteList = spriteList;
    }
}

public class UselessSpriteChecker : EditorWindow {
    ////所有的UIAtlas的sprite集合
    //private HashSet<SpriteInfo> allSprites = new HashSet<SpriteInfo>();

    //****所有的UIAtlas的spriteName的集合 all spriteNames' collection
    private HashSet<string> spriteNames = new HashSet<string>();
    //****图集信息字典，以图集名称为key
    private Dictionary<string, AtlasInfo> atlasInfos = new Dictionary<string, AtlasInfo>();

    //****反向键值对    spriteName -> atlasName
    private Dictionary<string, string> spritesInAtlas = new Dictionary<string, string>();
    //****图集间重复sprite   spriteName -> List<atlasName>
    private Dictionary<string, List<string>> redundantSprites = new Dictionary<string, List<string>>();

    //****图集间重复sprite在具体哪个prefab中被使用   spriteName -> atlas -> prefabName
    private Dictionary<string, Dictionary<string, string>> redundantSpritesUsed = new Dictionary<string, Dictionary<string, string>>();
    
    //****选中的文件夹中的所有xml文件 xml文件名 -> 各种对应内容
    private Dictionary<string, TextAsset> xmlFiles;
    //                               xml文件名 -> 图集引用
    private Dictionary<string, UIAtlas> xmlAtlas = new Dictionary<string, UIAtlas>();
    //                               xml文件名 -> 需要检索的关键字
    private Dictionary<string, string> xmlKeywords = new Dictionary<string, string>();
    //     该队列集合 是为了在描画编辑器UI时保证遍历和删除操作分开（即记录即将被删除的xml文件名）
    private Queue<string> removeXml = new Queue<string>();

    Vector2 mScroll = Vector2.zero;
    ////显示单个指定xml解析区域 的 标记
    //bool xmlSpecifiedEnabled;
    //TextAsset xmlFile;
    [MenuItem("Window/UselessSprite Checker")]
    static void ShowWin()
    {
        UselessSpriteChecker window = (UselessSpriteChecker)EditorWindow.GetWindow(typeof(UselessSpriteChecker));
        
        window.minSize = new Vector2(200, 300);
        window.Show();
        
    }

    void OnGUI()
    {
        if (GUILayout.Button("Seclect Atlas Folder..."))
        {
            FindAtlas();
        }
        if (GUILayout.Button("Select UIPrefab Folder..."))
        {
            CollectUIPrefab();
        }
        //xmlSpecifiedEnabled = EditorGUILayout.BeginToggleGroup("Optional Settings", xmlSpecifiedEnabled);
        //xmlFile = EditorGUILayout.ObjectField("xml", null, typeof(TextAsset), false) as TextAsset;
        ////myBool = EditorGUILayout.Toggle("Toggle", myBool);
        ////myFloat = EditorGUILayout.Slider("Slider", myFloat, -3, 3);
        //EditorGUILayout.EndToggleGroup();

        if (GUILayout.Button("Select XML Folder..."))
        {
            CollectXmls();
            Repaint();
        }

        if (xmlFiles != null && xmlFiles.Count > 0)
        {
            NGUIEditorTools.DrawHeader("XmlFiles");
            GUILayout.Space(-7f);

            mScroll = GUILayout.BeginScrollView(mScroll);
            int index = 0;
            bool remove = false;
            foreach (string xmlName in xmlFiles.Keys)
            {
                ++index;
                NGUIEditorTools.HighlightLine(new Color(0.6f, 0.6f, 0.6f));
                GUILayout.BeginHorizontal();
                GUILayout.Label(index.ToString(), GUILayout.Width(25f));
                GUILayout.Label(xmlName);
                string text = EditorGUILayout.TextField("KeyWord:", xmlKeywords.ContainsKey(xmlName) ? xmlKeywords[xmlName] : "");
                if (!string.IsNullOrEmpty(text))
                {
                    if (!xmlKeywords.ContainsKey(xmlName))
                        xmlKeywords.Add(xmlName, text);
                    else
                        xmlKeywords[xmlName] = text;
                } 
                else
                    if(xmlKeywords.ContainsKey(xmlName))
                        xmlKeywords.Remove(xmlName);

                UIAtlas atlas = EditorGUILayout.ObjectField(xmlAtlas.ContainsKey(xmlName) ? xmlAtlas[xmlName] : null, typeof(UIAtlas), false) as UIAtlas;
                if (atlas != null)
                {
                    if (!xmlAtlas.ContainsKey(xmlName))
                        xmlAtlas.Add(xmlName, atlas);
                    else
                        xmlAtlas[xmlName] = atlas;
                }
                else
                    if(xmlAtlas.ContainsKey(xmlName))
                        xmlAtlas.Remove(xmlName);

                if (GUILayout.Button("X", GUILayout.Width(22f)))
                {
                    remove = true;
                    removeXml.Enqueue(xmlName);
                }
                GUILayout.EndHorizontal();
			}
			GUILayout.EndScrollView();
            if (remove)
            {
                string xmlName = null;
                while (removeXml.Count > 0)
                {
                    xmlName = removeXml.Dequeue();
                    if (xmlFiles.ContainsKey(xmlName))
                        xmlFiles.Remove(xmlName);
                    if (xmlAtlas.ContainsKey(xmlName))
                        xmlAtlas.Remove(xmlName);
                }
            }

            GUILayout.Space(10f);
            if (GUILayout.Button("OutXml..."))
            {
                AnalyzeXmls();
            }
        }
        GUILayout.Space(10f);
        if (GUILayout.Button("Search In Scripts..."))
        {
            SearchInScripts();
        }
        if (GUILayout.Button("Resource Compare..."))
        {
            CollectFileList();
        }

        if (GUILayout.Button("Compare All and Used..."))
        {
            //CompareAllAndUsed();
            ExceptPrefabUsed();
            ExceptXmlUsed();
            ExceptScriptUsed();
            ExportResult();
        }
        if (GUILayout.Button("Except Resource May Need Files..."))
        {
            ExceptResourceMayUse();
            ExportResult();
        }
    }

    /// <summary>
    /// 根据选择的文件夹或文件本身 查找其下所有可能的atlas，并统计得出atlasInfos，spriteNames,spritesInAtlas,redundantSprites四个集合内容
    /// </summary>
    void FindAtlas()
    {
        if (atlasInfos == null)
            atlasInfos = new Dictionary<string, AtlasInfo>();
        atlasInfos.Clear();
        if (spriteNames == null)
            spriteNames = new HashSet<string>();
        spriteNames.Clear();

        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!(o is GameObject)) continue;
            GameObject go = o as GameObject;
            Debug.Log("-----" + go.name + "-----");
            UIAtlas atlas = go.GetComponent<UIAtlas>();
            if (atlas == null) continue;
            if (atlas.GetListOfSprites().ToArray() == null) continue;
            atlasInfos.Add(atlas.name, new AtlasInfo(atlas.name, AssetDatabase.GetAssetPath(go), new HashSet<string>(atlas.GetListOfSprites().ToArray())));
            spriteNames.UnionWith(atlas.GetListOfSprites().ToArray());
            
            //统计得到反向键值对和图集间重复元素
            foreach (string sprite in atlas.GetListOfSprites())
            {
                if (spritesInAtlas.ContainsKey(sprite))
                {
                    if (!redundantSprites.ContainsKey(sprite))
                    {
                        redundantSprites.Add(sprite, new List<string>());
                    }
                    redundantSprites[sprite].Add(atlas.name);
                }
                else
                    spritesInAtlas.Add(sprite, atlas.name);
            }
        }
        string path = EditorUtility.SaveFilePanel("Save result", "", "sprite", "txt");
        if (path.Length != 0 )
        {
            using (StreamWriter file = new StreamWriter(path))
            {
                foreach (KeyValuePair<string, AtlasInfo> pair in atlasInfos)
                {
                    file.WriteLine("-------------------" + pair.Key + "---------------------");
                    foreach (string spirte in pair.Value.spriteList)
                    {
                        file.Write(spirte);
                        file.Write(file.NewLine);
                    }
                    
                }
            }
            //List<string> spriteNameList = new List<string>(spriteNames);
            //File.WriteAllLines(path, spriteNameList.ToArray());

            Debug.Log("Done!");
        }
    }

    private Dictionary<string, HashSet<string>> usedSprites = new Dictionary<string,HashSet<string>>();
    private Dictionary<string, HashSet<string>> exceptSprites;
    void CollectUIPrefab()
    {
        if (usedSprites == null)
            usedSprites = new Dictionary<string, HashSet<string>>();
        usedSprites.Clear();

        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!(o is GameObject)) continue;
            GameObject go = o as GameObject;
            Debug.Log(go.name);
            UISprite[] sprites = go.GetComponentsInChildren<UISprite>(true);
            foreach (UISprite sprite in sprites)
            {
                if (sprite.atlas == null) continue;
                if (!usedSprites.ContainsKey(sprite.atlas.name))
                    usedSprites.Add(sprite.atlas.name, new HashSet<string>());
                if(!usedSprites[sprite.atlas.name].Contains(sprite.spriteName))
                    usedSprites[sprite.atlas.name].Add(sprite.spriteName);
                //统计图集间重复sprite具体在哪个prefab中被使用
                CollectRedundantSprite(sprite.spriteName, sprite.atlas.name, o);
                //if (redundantSprites.ContainsKey(sprite.spriteName) && redundantSprites[sprite.spriteName].Contains(sprite.atlas.name))
                //{
                //    if (!redundantSpritesUsed.ContainsKey(sprite.spriteName))
                //        redundantSpritesUsed.Add(sprite.spriteName, new Dictionary<string, string>());
                //    if (!redundantSpritesUsed[sprite.spriteName].ContainsKey(sprite.atlas.name))
                //        redundantSpritesUsed[sprite.spriteName].Add(sprite.atlas.name, AssetDatabase.GetAssetPath(o));
                //}
                
            }
            UIImageButton[] imageButtons = go.GetComponentsInChildren<UIImageButton>(true);
            foreach (UIImageButton ib in imageButtons)
            {
                if(!usedSprites.ContainsKey(ib.target.atlas.name))
                    usedSprites.Add(ib.target.atlas.name, new HashSet<string>());
                if (!usedSprites[ib.target.atlas.name].Contains(ib.normalSprite))
                    usedSprites[ib.target.atlas.name].Add(ib.normalSprite);
                if (!usedSprites[ib.target.atlas.name].Contains(ib.hoverSprite))
                    usedSprites[ib.target.atlas.name].Add(ib.hoverSprite);
                if (!usedSprites[ib.target.atlas.name].Contains(ib.pressedSprite))
                    usedSprites[ib.target.atlas.name].Add(ib.pressedSprite);
                if (!string.IsNullOrEmpty(ib.disabledSprite) && !usedSprites[ib.target.atlas.name].Contains(ib.disabledSprite))
                    usedSprites[ib.target.atlas.name].Add(ib.disabledSprite);
                CollectRedundantSprite(ib.normalSprite, ib.target.atlas.name, o);
                CollectRedundantSprite(ib.hoverSprite, ib.target.atlas.name, o);
                CollectRedundantSprite(ib.pressedSprite, ib.target.atlas.name, o);
                CollectRedundantSprite(ib.disabledSprite, ib.target.atlas.name, o);
            }
        }

        string path = EditorUtility.SaveFilePanel("Save result", "", "usedSprites", "txt");
        if (path.Length != 0)
        {
            using (StreamWriter file = new StreamWriter(path))
            {
                foreach (KeyValuePair<string, HashSet<string>> pair in usedSprites)
                {
                    file.WriteLine("-------------------" + pair.Key + "---------------------");
                    foreach (string spirte in pair.Value)
                    {
                        file.Write(spirte);
                        file.Write(file.NewLine);
                    }
                }
            }
            //List<string> spriteNameList = new List<string>(spriteNames);
            //File.WriteAllLines(path, spriteNameList.ToArray());

            Debug.Log("Done!");
        }
        //allSprites.UnionWith(altas.GetListOfSprites());
        //altas.GetListOfSprites(
        //altasCollections.Add(AssetDatabase.GetAssetPath(go), new HashSet<UIAtlas.Sprite>(altas.spriteList));
    }

    //统计图集间重复sprite具体在哪个prefab中被使用，不单独使用
    private void CollectRedundantSprite(string spriteName, string atlasName, Object prefab)
    {
        if (redundantSprites.ContainsKey(spriteName) && redundantSprites[spriteName].Contains(atlasName))
        {
            if (!redundantSpritesUsed.ContainsKey(spriteName))
                redundantSpritesUsed.Add(spriteName, new Dictionary<string, string>());
            if (!redundantSpritesUsed[spriteName].ContainsKey(atlasName))
                redundantSpritesUsed[spriteName].Add(atlasName, AssetDatabase.GetAssetPath(prefab));
        }
    }

    void CollectXmls()
    {
        if (xmlFiles == null)
            xmlFiles = new Dictionary<string, TextAsset>();
        xmlFiles.Clear();
        if (xmlAtlas == null)
            xmlAtlas = new Dictionary<string, UIAtlas>();
        xmlAtlas.Clear();
        if (xmlKeywords == null)
            xmlKeywords = new Dictionary<string, string>();
        xmlKeywords.Clear();

        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!(o is TextAsset)) continue;
            if (!AssetDatabase.GetAssetPath(o).Contains(".xml")) continue;
            TextAsset ta = o as TextAsset;
            if (!xmlFiles.ContainsKey(ta.name))
                xmlFiles.Add(ta.name, ta);
        }
        foreach (TextAsset texta in xmlFiles.Values)
            Debug.Log(texta.name);
    }

    private Dictionary<string, HashSet<string>> xmlSprites = new Dictionary<string, HashSet<string>>();
    void AnalyzeXmls()
    {
        Debug.Log("AnalyzeXmls");
        //exp: Icon-Backpack;HeadImage-Hero;  or Icon;Image  & UIAtlas
        //        atlas -> keywords
        Dictionary<string, List<string>> atlasWithKeywords = new Dictionary<string, List<string>>();
        foreach (string xmlName in xmlKeywords.Keys)
        {
            ////暂不支持模糊搜索（不指定atlas的情形）
            //if (!xmlAtlas.ContainsKey(xmlName) && !xmlKeywords[xmlName].Contains("-"))
            //    continue;

            //支持模糊搜索，即不指定相应atlas
            //方案一：通过查找spritesInAtlas 和 redundantSprites 键值对中所有符合条件的项添加到 atlasWithKeywords中
            //方案二：首先将一个key找到的元素全部添加到一个list中，然后对这个list的元素遍历，找到在某一个atlas中含有该list元素最多的即定位为该atlas
            //这里用方案二实现


            atlasWithKeywords.Clear();
            string[] rawKeywords = xmlKeywords[xmlName].Split(';');
            if (xmlAtlas.ContainsKey(xmlName) || xmlKeywords[xmlName].Contains("-"))
            {
                foreach (string raw in rawKeywords)
                {
                    string[] keyAndAtlas = raw.Split('-');
                    if (keyAndAtlas.Length == 2 && atlasInfos.ContainsKey(keyAndAtlas[1].Trim()))
                    {
                        if (!atlasWithKeywords.ContainsKey(keyAndAtlas[1].Trim()))
                            atlasWithKeywords.Add(keyAndAtlas[1].Trim(), new List<string>());
                        atlasWithKeywords[keyAndAtlas[1]].Add(keyAndAtlas[0].Trim());
                    }
                    else if (keyAndAtlas.Length == 1 && xmlAtlas.ContainsKey(xmlName))
                    {
                        if (!atlasWithKeywords.ContainsKey(xmlAtlas[xmlName].name))
                            atlasWithKeywords.Add(xmlAtlas[xmlName].name, new List<string>());
                        atlasWithKeywords[xmlAtlas[xmlName].name].Add(keyAndAtlas[0].Trim());
                    }
                }
                //debug
                //foreach (KeyValuePair<string, List<string>> pair in atlasWithKeywords)
                //{
                //    foreach (string keyword in pair.Value)
                //    {
                //        Debug.Log(pair.Key + ":" + keyword);
                //    }
                //}
                //end
                foreach (KeyValuePair<string, HashSet<string>> xmlResult in ProcessXMl(xmlName, atlasWithKeywords))
                {
                    if (!xmlSprites.ContainsKey(xmlResult.Key))
                        xmlSprites.Add(xmlResult.Key, new HashSet<string>());
                    xmlSprites[xmlResult.Key].UnionWith(xmlResult.Value);
                }
            }
            else
            {
                List<string> keys = new List<string>(rawKeywords);
                Dictionary<string, int> counts = new Dictionary<string, int>();
                Dictionary<string, HashSet<string>> xmlResult = ProcessXml2(xmlName, keys);
                foreach (HashSet<string> set in xmlResult.Values)
                {
                    counts.Clear();
                    foreach (string spriteName in set)
                    {
                        if (spritesInAtlas.ContainsKey(spriteName))
                        {
                            if (!counts.ContainsKey(spritesInAtlas[spriteName]))
                                counts.Add(spritesInAtlas[spriteName], 0);
                            counts[spritesInAtlas[spriteName]] ++;
                            if (redundantSprites.ContainsKey(spriteName))
                            {
                                foreach (string reddAtlas in redundantSprites[spriteName])
                                {
                                    if (!counts.ContainsKey(reddAtlas))
                                        counts.Add(reddAtlas, 0);
                                    counts[reddAtlas]++;
                                }
                            }
                        }
                    }
                    string atlasName = null;
                    int maxCount = -1;
                    foreach (KeyValuePair<string, int> pair in counts)
                    {
                        if (pair.Value > maxCount)
                        {
                            atlasName = pair.Key;
                            maxCount = pair.Value;
                        }
                    }
                    if (atlasName != null)
                    {
                        if (!xmlSprites.ContainsKey(atlasName))
                            xmlSprites.Add(atlasName, new HashSet<string>());
                        xmlSprites[atlasName].UnionWith(set);
                    }
                }
            }
        }
        Debug.Log("xmlSprites.Count = " + xmlSprites.Count);
        string path = EditorUtility.SaveFilePanel("Save result", "", "xmlSprites", "txt");
        if (path.Length != 0)
        {
            using (StreamWriter file = new StreamWriter(path))
            {
                foreach (KeyValuePair<string, HashSet<string>> pair in xmlSprites)
                {
                    file.WriteLine("-------------------" + pair.Key + "---------------------");
                    foreach (string spirte in pair.Value)
                    {
                        file.Write(spirte);
                        file.Write(file.NewLine);
                    }
                }
            }
            //List<string> spriteNameList = new List<string>(spriteNames);
            //File.WriteAllLines(path, spriteNameList.ToArray());

            Debug.Log("Done!");
        }
    }

    Dictionary<string, HashSet<string>> ProcessXMl(string fileName, Dictionary<string, List<string>> atlasWithKeywords)
    {
        Dictionary<string, HashSet<string>> contents = new Dictionary<string, HashSet<string>>();
        XmlDocument xmlDoc = GetXMLContent(fileName);
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode(FormatString(fileName));
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                foreach (KeyValuePair<string, List<string>> pair in atlasWithKeywords)
                {
                    foreach (string keyword in pair.Value)
                    {
                        string value = element.GetAttribute(keyword);
                        if (!string.IsNullOrEmpty(value))
                        {
                            if (!contents.ContainsKey(pair.Key))
                                contents.Add(pair.Key, new HashSet<string>());
                            contents[pair.Key].Add(value);
                        }
                    }
                }
            }
        }
        return contents;
    }

    //     keyword -> spriteName collection
    Dictionary<string, HashSet<string>> ProcessXml2(string fileName, List<string> keys)
    {
        Dictionary<string, HashSet<string>> contents = new Dictionary<string, HashSet<string>>();
        XmlDocument xmlDoc = GetXMLContent(fileName);
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode(FormatString(fileName));
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                foreach (string key in keys)
                {
                    string value = element.GetAttribute(key);
                    if (!string.IsNullOrEmpty(value))
                    {
                        if (!contents.ContainsKey(key))
                            contents.Add(key, new HashSet<string>());
                        contents[key].Add(value);
                    }
                }
            }
        }
        return contents;
    }

    //Dictionary<string, HashSet<string>> ProcessXMl(string fileName, string[] keywords)
    //{
    //    if (keywords.Length == 1 && keywords[0] == null)
    //        return null;
    //    Dictionary<string, HashSet<string>> contents = new Dictionary<string, HashSet<string>>();
    //    XmlDocument xmlDoc = GetXMLContent(fileName);
    //    if (xmlDoc != null)
    //    {
    //        XmlNode root = xmlDoc.SelectSingleNode(FormatString(fileName));
    //        XmlNodeList list = root.ChildNodes;
    //        foreach (XmlNode node in list)
    //        {
    //            XmlElement element = node as XmlElement;
    //            foreach (string keyword in keywords)
    //            {
    //                string value = element.GetAttribute(keyword);
    //                if (!string.IsNullOrEmpty(value))
    //                {
    //                    if (!contents.ContainsKey(keyword))
    //                        contents.Add(keyword, new HashSet<string>());
    //                    contents[keyword].Add(value);
    //                }
    //            }
    //        }
    //    }
    //    return contents;
    //}

    /// <summary>
    /// 根据XML文件名获取XML内容
    /// </summary>
    /// <param name="?"></param>
    /// <returns></returns>
    public XmlDocument GetXMLContent(string fileName)
    {
        if (xmlFiles != null && xmlFiles.ContainsKey(fileName))
        {
            TextAsset textAsset = xmlFiles[fileName];
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(textAsset.text);

            return xmlDoc;
        }
        return null;
    }

    /// <summary>
    /// 将单词首字母转换为大写,后边保持不变，不是真正意义上的单词规则化
    /// </summary>
    /// <param name="v"></param>
    /// <returns></returns>
    string FormatString(string v)
    {
        if (string.IsNullOrEmpty(v)) return v;
        return v.Substring(0, 1).ToUpper() + (v.Length > 1 ? v.Substring(1) : "");//(v.Length > 1 ? v.Substring(1).ToLower() : "")
    }

    void CollectSpecifiedXml(string fileName, string[] atrributes)
    {
        
    }

    private Dictionary<string, HashSet<string>> scriptSprites = new Dictionary<string, HashSet<string>>();
    private Dictionary<string, string> notSureValues = new Dictionary<string, string>();
    void SearchInScripts()
    {

        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!(o is TextAsset)) continue;
            if (!AssetDatabase.GetAssetPath(o).Contains(".cs")) continue;
            int counter = 0;
            string line;
            using(StreamReader file = new StreamReader(AssetDatabase.GetAssetPath(o)))
            {
                while ((line = file.ReadLine()) != null)
                {
                    if (line.Trim().StartsWith("//")) continue;
                    // sdfd.spriteName = "df";
                    // sdfd.spriteName = icon;
                    if (line.Contains("=") && line.Contains("spriteName"))
                    {
                        string[] raw = line.Split('=');
                        if (raw.Length == 2)
                        {
                            if (raw[1].Contains("\""))
                            {
                                // "public_93";
                                Debug.Log("raw[1].IndexOf('\"') = " + raw[1].IndexOf('"'));
                                string result = raw[1].Substring(raw[1].IndexOf('"') + 1);
                                
                                result = result.Remove(result.IndexOf('"'));
                                Debug.Log("result = " + result);
                                if (!spritesInAtlas.ContainsKey(result))
                                    notSureValues.Add(AssetDatabase.GetAssetPath(o) + " at line " + counter, raw[1].Remove(raw[1].IndexOf(';')));
                                else
                                {
                                    if (!scriptSprites.ContainsKey(spritesInAtlas[result]))
                                        scriptSprites.Add(spritesInAtlas[result], new HashSet<string>());
                                    scriptSprites[spritesInAtlas[result]].Add(result);
                                }
                            }
                            else
                            {
                                notSureValues.Add(AssetDatabase.GetAssetPath(o) + " at line " + counter, raw[1].Remove(raw[1].IndexOf(';')));
                            }
                        }
                    }
                    counter++;
                }
            }

        }

        string path = EditorUtility.SaveFilePanel("Save result", "", "scriptSprites", "txt");
        if (path.Length != 0 )
        {
            using (StreamWriter file = new StreamWriter(path))
            {
                Debug.Log(scriptSprites.Count);
                foreach (KeyValuePair<string, HashSet<string>> pair in scriptSprites)
                {
                    file.WriteLine("-------------------" + pair.Key + "---------------------");
                    foreach (string s in pair.Value)
                    {
                        file.Write(s);
                        file.Write(file.NewLine);
                    }
                }
                foreach (KeyValuePair<string, string> pair in notSureValues)
                {
                    file.WriteLine(pair.Key + ":    " + pair.Value);
                }
            }
        }
        Debug.Log("Done!");
    }

    void ExceptPrefabUsed()
    {
        if (exceptSprites == null)
        {
            exceptSprites = new Dictionary<string, HashSet<string>>();
            foreach (KeyValuePair<string, AtlasInfo> pair in atlasInfos)
                exceptSprites.Add(pair.Key, new HashSet<string>(pair.Value.spriteList));
        }
        if (usedSprites != null)
        {
            foreach (KeyValuePair<string, HashSet<string>> pair in usedSprites)
            {
                if(exceptSprites.ContainsKey(pair.Key))
                    exceptSprites[pair.Key].ExceptWith(pair.Value);
            }
        }

    }

    void ExceptXmlUsed()
    {
        if (exceptSprites == null)
        {
            exceptSprites = new Dictionary<string, HashSet<string>>();
            foreach (KeyValuePair<string, AtlasInfo> pair in atlasInfos)
                exceptSprites.Add(pair.Key, new HashSet<string>(pair.Value.spriteList));
        }
        if (xmlSprites != null)
        {
            foreach (KeyValuePair<string, HashSet<string>> pair in xmlSprites)
            {
                if (exceptSprites.ContainsKey(pair.Key))
                    exceptSprites[pair.Key].ExceptWith(pair.Value);
            }
        }
    }

    void ExceptScriptUsed()
    {
        if (exceptSprites == null)
        {
            exceptSprites = new Dictionary<string, HashSet<string>>();
            foreach (KeyValuePair<string, AtlasInfo> pair in atlasInfos)
                exceptSprites.Add(pair.Key, new HashSet<string>(pair.Value.spriteList));
        }
        if (scriptSprites != null)
        {
            foreach (KeyValuePair<string, HashSet<string>> pair in scriptSprites)
            {
                if (exceptSprites.ContainsKey(pair.Key))
                    exceptSprites[pair.Key].ExceptWith(pair.Value);
            }
        }
    }

    void ExportResult()
    {
        string path = EditorUtility.SaveFilePanel("Save result", "", "unusedSprites", "txt");
        if (path.Length != 0 && exceptSprites != null)
        {
            using (StreamWriter file = new StreamWriter(path))
            {
                foreach (KeyValuePair<string, HashSet<string>> pair in exceptSprites)
                {
                    file.WriteLine("-------------------" + pair.Key + "---------------------");
                    file.WriteLine();
                    foreach (string s in pair.Value)
                    {
                        file.Write(s);
                        file.Write(file.NewLine);
                    }
                }

                int count = 5;
                while (count-- > 0)
                    file.WriteLine("******************************************");
                file.WriteLine("redundantSprites: format spriteName in atlas1, atlas2...");
                file.WriteLine();
                foreach (KeyValuePair<string, List<string>> pair in redundantSprites)
                {
                    if (pair.Value.Count > 1)
                    {
                        file.Write(pair.Key + " in ");
                        StringBuilder sb = new StringBuilder();
                        foreach (string atlas in pair.Value)
                        {
                            sb.Append(atlas);// + ", ");
                            if (redundantSpritesUsed.ContainsKey(pair.Key) && redundantSpritesUsed[pair.Key].ContainsKey(atlas))
                                sb.Append("(" + redundantSpritesUsed[pair.Key][atlas] + ")");
                            sb.Append(", ");
                        }
                        if(sb.Length > 2)
                            sb.Remove(sb.Length - 2, 2);
                        file.Write(sb.ToString());
                        file.Write(file.NewLine);
                    }
                }
            }
        }
    }

    void ExceptResourceMayUse()
    {
        if (exceptSprites == null)
        {
            exceptSprites = new Dictionary<string, HashSet<string>>();
            foreach (KeyValuePair<string, AtlasInfo> pair in atlasInfos)
                exceptSprites.Add(pair.Key, new HashSet<string>(pair.Value.spriteList));
        }
        if (resource != null)
        {
            foreach (HashSet<string> value in exceptSprites.Values)
                value.ExceptWith(resource);
        }
    }

    private HashSet<string> resource = new HashSet<string>();
    /// <summary>
    /// 调用该函数选择文件夹统计其中原始的sprite的资源（即png图片）
    /// </summary>
    void CollectFileList()
    {
        if (resource == null)
            resource = new HashSet<string>();
        resource.Clear();
        string path = EditorUtility.OpenFolderPanel("Collect Resource Name", "", "");
        string[] files = Directory.GetFiles(path, "*.png", SearchOption.AllDirectories);
        foreach (string fileName in files)
        {
            Debug.Log(fileName);
            string name = fileName.Substring(fileName.LastIndexOf('\\') + 1);

            name = name.Substring(0, name.LastIndexOf(".png", System.StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(name) && !resource.Contains(name))
                resource.Add(name);
        }
        //string outPath = EditorUtility.SaveFilePanel("Save result", "", "xmlSprites", "txt");
        //if (path.Length != 0)
        //{
        //    using (StreamWriter file = new StreamWriter(outPath))
        //    {
        //        foreach (string value in resource)
        //        {
        //            file.WriteLine(value);
        //        }
        //    }

        //    Debug.Log("Done!");
        //}
    }

    void CompareAllAndUsed()
    {
        if (usedSprites != null && atlasInfos != null)
        {
            string path = EditorUtility.SaveFilePanel("Save result", "", "unusedSprites", "txt");
            if (path.Length != 0)
            {
                using (StreamWriter file = new StreamWriter(path))
                {
                    foreach (KeyValuePair<string, AtlasInfo> pair in atlasInfos)
                    {
                        file.WriteLine("-------------------" + pair.Key + "---------------------");
                        HashSet<string> clone = new HashSet<string>(pair.Value.spriteList);
                        if(usedSprites.ContainsKey(pair.Key))
                            clone.ExceptWith(usedSprites[pair.Key]);
                        foreach (string s in clone)
                        {
                            file.Write(s);
                            file.Write(file.NewLine);
                        }

                    }
                    //foreach (KeyValuePair<string, HashSet<string>> pair in usedSprites)
                    //{
                    //    file.WriteLine("-------------------" + pair.Key + "---------------------");
                    //    HashSet<string> clone = new HashSet<string>(atlasInfos[pair.Key].spriteList);
                    //    clone.ExceptWith(pair.Value);
                    //    foreach (string s in clone)
                    //    {
                    //        file.Write(s);
                    //        file.Write(file.NewLine);
                    //    }

                    //}

                }
            }
        }
    }
}
