using UnityEngine;
using System.Collections;
using System.Xml;
using System.Collections.Generic;
using System.Text;
using System;
using Resource;
using System.IO;
using System.Security.Cryptography;

public class LoadConfigs {
      static string   m_StreamResRootPath = "File://" + Application.dataPath + "/StreamingAssets";
      static string m_LocalResRootPath = Application.persistentDataPath;

    private static bool LoadConfig()
    {

        //游戏配置文件
        XMLManager.Create();
        //Config.getInstance().loadConfig();
        //ReadErrorCodeXML(UrlManager.GAME_ERROR_INFO);
        //ReadTextXML(UrlManager.GAME_TEXT_INFO);
        ReadMapFiles(UrlManager.GAME_MAP_DIRECTORY);

        return true;
    }

    public static IEnumerator LoadConfigFromAB()
    {
        yield return CoroutineManager.StartCoroutine(CheckConfigList());
        yield return CoroutineManager.StartCoroutine(DownloadConfigBundle(UrlManager.GAME_DATA_XML_DIRECTORY.Substring(UrlManager.GAME_DATA_XML_DIRECTORY.LastIndexOf('/') + 1)));
        yield return CoroutineManager.StartCoroutine(DownloadConfigBundle(UrlManager.GAME_MAP_DIRECTORY.Substring(UrlManager.GAME_MAP_DIRECTORY.LastIndexOf('/') + 1)));
        yield return CoroutineManager.StartCoroutine(DownloadConfigBundle("System"));
        yield return CoroutineManager.StartCoroutine(DownloadConfigBundle("UI"));
     
    }

    private static void ReadMapFiles(string path)
    {
        GameMapCache.map.Clear();
        object[] xmls = Resources.LoadAll(path, typeof(TextAsset));

        for (int i = 0; i < xmls.Length; i++)
        {
            TextAsset textAsset = xmls[i] as TextAsset;
            ReadMapXml(textAsset);
            Debugging.Log("Read mapfile name:" + textAsset.name);
        }
    }

    private static void ReadMapFilesFromAB(object[] xmls)
    {
        GameMapCache.map.Clear();
        for (int i = 0; i < xmls.Length; i++)
        {
            TextAsset textAsset = xmls[i] as TextAsset;
            Debug.Log("ReadMapFilesFromAB --- textAsset.name = " + textAsset.name);
            ReadMapXml(textAsset);
            Debugging.Log("Read mapfile name:" + textAsset.name);
        }
    }

    private static void ReadMapXml(TextAsset textAsset)
    {
        if (textAsset != null) textAsset = HeroCityEnglishConfig.Select(textAsset, "Config/Maps/" + textAsset.name);

        if (textAsset != null)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(textAsset.text);

            if (xmlDoc != null)
            {
                Dictionary<string, MapGoodsInfo> goods = new Dictionary<string, MapGoodsInfo>();

                XmlNode xn = xmlDoc.SelectSingleNode("Map");

                string no = string.Empty;
                string upTileImg = string.Empty;
                int upTileTurn = 0;
                string downTileImg = string.Empty;
                int downTileTurn = 0;
                int collideRate = 0;

                foreach (XmlAttribute xab in xn.Attributes)
                {
                    switch (xab.Name)
                    {
                        case "MapNo": no = xab.Value; break;
                        case "MapImgName1": upTileImg = xab.Value; break;
                        case "MapImgTurn1": upTileTurn = int.Parse(xab.Value); break;
                        case "MapImgName2": downTileImg = xab.Value; break;
                        case "MapImgTurn2": downTileTurn = int.Parse(xab.Value); break;
                        case "collide": collideRate = int.Parse(xab.Value); break;
                        default: break;
                    }
                }

                XmlNodeList xnl = xn.ChildNodes;
                XmlElement xe = (XmlElement)xnl[0];
                int _tileWidth = int.Parse(xe.GetAttribute("tileWidth"));
                int _tileHeight = int.Parse(xe.GetAttribute("tileWidth"));
                int _row = int.Parse(xe.GetAttribute("rowNum"));
                int _col = int.Parse(xe.GetAttribute("colNum"));

                string _mapData = xe.InnerText;

                LandMapData mapData = null;

                if (_mapData != null)
                {
                    mapData = new LandMapData();

                    byte[,] mapDatas = new byte[_col, _row];
                    string[] datas = _mapData.Split(',');

                    for (int r = 0; r < _row; r++)
                    {
                        for (int c = 0; c < _col; c++)
                        {
                            mapDatas[c, r] = Byte.Parse(datas[r * _col + c]);
                        }
                    }
                    mapData.MapNo = no;
                    mapData.setRow(_row);
                    mapData.setCol(_col);
                    mapData.setTileHeight(_tileHeight);
                    mapData.setTileWidth(_tileWidth);
                    mapData.setMapData(mapDatas);
                    mapData.TopTileName = upTileImg;
                    mapData.TopTileRotation_Y = upTileTurn;
                    mapData.BottomTileName = downTileImg;
                    mapData.BottomTile_Y = downTileTurn;
                    mapData.CollideRate = collideRate > 0 ? (float)collideRate / 100 : 0;
                }
                XmlElement xe1 = (XmlElement)xnl[1];
                if (xe1 != null)
                {
                    foreach (XmlNode node in xe1.ChildNodes)
                    {
                        XmlElement element = node as XmlElement;
                        MapGoodsInfo goodInfo = new MapGoodsInfo();

                        goodInfo.no = element.GetAttribute("No");
                        goodInfo.name = element.GetAttribute("Name");

                        int eventType;
                        if (int.TryParse(element.GetAttribute("EventType"), out eventType))
                        {
                            goodInfo.eventType = eventType;
                        }

                        int eventDataNo;
                        if (int.TryParse(element.GetAttribute("EventDate"), out eventDataNo))
                        {
                            goodInfo.eventDataNo = eventDataNo;
                        }
                        int nextEventDataNo;
                        if (int.TryParse(element.GetAttribute("NextEvent"), out nextEventDataNo))
                        {
                            goodInfo.nextEventDataNo = nextEventDataNo;
                        }
                        int nextEventType;
                        if (int.TryParse(element.GetAttribute("NextEventType"), out nextEventType))
                        {
                            goodInfo.nextEventType = nextEventType;
                        }
                        int screenX;
                        int screenY;
                        int gridX;
                        int gridY;
                        int scopeX;
                        int scopeY;

                        int.TryParse(element.GetAttribute("screenX"), out screenX);
                        int.TryParse(element.GetAttribute("screenY"), out screenY);
                        int.TryParse(element.GetAttribute("directX"), out gridX);
                        int.TryParse(element.GetAttribute("directY"), out gridY);
                        int.TryParse(element.GetAttribute("holdX"), out scopeX);
                        int.TryParse(element.GetAttribute("holdY"), out scopeY);

                        if (scopeX > 1)
                            gridX += (int)(scopeX / 2);

                        if (scopeY > 1)
                            gridY += (int)(scopeY / 2);

                        goodInfo.screenX = screenX;
                        goodInfo.screenY = screenY;
                        goodInfo.gridX = gridX;
                        goodInfo.gridY = gridY;
                        goodInfo.tips = element.GetAttribute("tips");
                        goodInfo.icon = element.GetAttribute("thingImg");

                        goods.Add(goodInfo.no, goodInfo);
                    }
                    mapData.Goods = goods;
                }

                // 缓存地图数据
                GameMapCache.addMap(mapData.MapNo, mapData);
            }
        }
    }

    private static bool ReadErrorCodeXML(TextAsset textAsset)
    {
        if (textAsset != null) textAsset = HeroCityEnglishConfig.Select(textAsset, "Config/System/" + textAsset.name);

        try
        {
            Debug.Log("ReadErrorCodeXML, from assetbundle");
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(textAsset.text);

            XmlNode xn = xmlDoc.SelectSingleNode("error");
            XmlNodeList xnList = xn.ChildNodes;

            foreach (XmlNode itemNode in xnList)
            {
                XmlElement xe = (XmlElement)itemNode;
                string code = xe.GetAttribute("code");
                string value = xe.GetAttribute("value").ToString();

                if (code != null && code.Trim().Length > 0 && value != null && value.Trim().Length > 0)
                {
                    //将错误信息加入缓存
                    Global.Result.addErrorInfo(int.Parse(code), value);
                }
            }
            return true;
        }
        catch (Exception e)
        {
            Debugging.LogError("ReadErrorCodeXML is failed," + e.Data);
        }
        return false;
    }

    private static bool ReadAudioXML(TextAsset textAsset)
    {
        try
        {
            Debug.Log("ReadAudioXML, from assetbundle");
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(textAsset.text);

            XmlNode xn = xmlDoc.SelectSingleNode("Audio");
            XmlNodeList xnList = xn.ChildNodes;

            foreach (XmlNode itemNode in xnList)
            {
                XmlElement xe = (XmlElement)itemNode;
                int id = int.Parse(xe.GetAttribute("Id"));
                string fileName = xe.GetAttribute("FileName").ToString();
                int type = int.Parse(xe.GetAttribute("Type"));
                float volume = float.Parse(xe.GetAttribute("Volume"));
                
                if (!string.IsNullOrEmpty(fileName))
                {
                    AudioInfo audioInfo = new AudioInfo(id, fileName, type, volume);
                    AudioInfoCache.AddAudioInfo(id, audioInfo);
                }
            }
            return true;
        }
        catch (Exception e)
        {
            Debugging.LogError("ReadAudioXML is failed," + e.Data);
        }
        return false;
    }

    private static bool ReadTextXML(TextAsset textAsset)
    {
        if (textAsset != null) textAsset = HeroCityEnglishConfig.Select(textAsset, "Config/System/" + textAsset.name);

        try
        {
            Debug.Log("ReadTextXML, from assetbundle");
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(textAsset.text);

            XmlNode xn = xmlDoc.SelectSingleNode("Language");
            XmlNodeList xnList = xn.ChildNodes;

            foreach (XmlNode itemNode in xnList)
            {
                XmlElement xe = (XmlElement)itemNode;
                string code = xe.GetAttribute("Name");
                string value = xe.GetAttribute("Text");
                if (code != null && code.Trim().Length > 0 && value != null && value.Trim().Length > 0)
                {
                    //将错误信息加入缓存
                    Global.Text.AddData(code, value);
                }
            }
            return true;
        }
        catch (Exception e)
        {
            Debugging.LogError("ReadTextXML is failed," + e.Data);
        }
        return false;
    }

    public static IEnumerator CheckConfigList()
    {
        ///根据平台选择合适的路径
#if UNITY_STANDALONE || UNITY_EDITOR
        m_StreamResRootPath = "File://" + Application.dataPath + "/StreamingAssets";
        m_LocalResRootPath = Application.persistentDataPath + "/HeroCity2-Unity2017";
#elif UNITY_IPHONE
        m_StreamResRootPath = "File://" + Application.dataPath + "/Raw";
        m_LocalResRootPath = Application.persistentDataPath;
#elif UNITY_ANDROID
        m_StreamResRootPath = Application.streamingAssetsPath.TrimEnd('/');
        m_LocalResRootPath = Application.persistentDataPath;
#endif

        //如果资源服务器上和本地streamingasset文件夹下都不存在configList则不进行接下来的操作
        string pathName = ResourceManager.GetConfigFullPath("Config/configList.bin");
        Debug.Log("pathName = " + pathName + ", this is the server's path of config, or it will be the streamingasset path");
        if (string.IsNullOrEmpty(pathName) ||
            (!pathName.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
             !pathName.StartsWith("https://", StringComparison.OrdinalIgnoreCase) &&
             !pathName.StartsWith("file://", StringComparison.OrdinalIgnoreCase) &&
             !pathName.StartsWith("jar:file://", StringComparison.OrdinalIgnoreCase)))
       {
            yield break;
        }
        Debug.Log("!pathName.Contains(\"http://\")");
        //读写文件夹下不存在 而 streamingasset文件夹下存在则进行本地拷贝
        Directory.CreateDirectory(m_LocalResRootPath + "/Config");
        if (!System.IO.File.Exists(m_LocalResRootPath + "/Config/configList.bin"))
        {
            if (!Application.streamingAssetsPath.Contains("://"))
            {
                if (System.IO.File.Exists(Application.streamingAssetsPath + "/Config/configList.bin"))
                {
                    Debug.Log("Now will copy the config file from the streamingasset floder.");
                    string[] configFilePathes = Directory.GetFiles(Application.streamingAssetsPath + "/Config");
                    foreach (string configPath in configFilePathes)
                    {
                        Debug.Log(configPath);
                        if (configPath.EndsWith(".assetbundle") || configPath.EndsWith(".bin"))
                        {
                            File.Copy(configPath, m_LocalResRootPath + "/Config/" + System.IO.Path.GetFileName(configPath),true);
                        }
                    }
                }
            }
            else
            {
                Debug.Log("www method copy configList.bin");
                WWW www = new WWW(ResourceManager.GetLocalAssetPath() + "Config/configList.bin");
                yield return www;
                if (www.error != null)
                {
                    yield break;
                }
                File.WriteAllBytes(m_LocalResRootPath + "/Config/configList.bin", www.bytes);
                string[] pairs = www.text.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                foreach (string pair in pairs)
                {
                    string[] rawStr = pair.Split('-');
                    WWW configFile = new WWW(ResourceManager.GetLocalAssetPath() + "Config/" + rawStr[0] + ".assetbundle");
                    yield return configFile;
                    if (configFile.error != null)
                    {
                        yield break;
                    }
                    File.WriteAllBytes(m_LocalResRootPath + "/Config/" + rawStr[0] + ".assetbundle", configFile.bytes);
                }
            }
            //如果本地没有，则从服务器上拿到config原始数据
            if (!System.IO.File.Exists(m_LocalResRootPath + "/Config/configList.bin"))
            {
                WWW configList = new WWW(pathName);
                yield return configList;
                if (configList.error != null)
                {
                    yield break;
                }
                File.WriteAllBytes(m_LocalResRootPath + "/Config/configList.bin", configList.bytes);
                string[] pairs = configList.text.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                foreach (string pair in pairs)
                {
                    string[] rawStr = pair.Split('-');
                    WWW configFile = new WWW(ResourceManager.GetConfigFullPath("Config/" + rawStr[0] + ".assetbundle"));
                    yield return configFile;
                    if (configFile.error != null)
                    {
                        yield break;
                    }
                    File.WriteAllBytes(m_LocalResRootPath + "/Config/" + rawStr[0] + ".assetbundle", configFile.bytes);   
                }
                yield break;
            }
        }

        //对比本地和服务器上配置list文件差异
        //step1:读取本地list文件
        Dictionary<string, string> configMD5s = new Dictionary<string, string>();
        using (StreamReader file = new StreamReader(m_LocalResRootPath + "/Config/configList.bin"))
        {
            string raw = file.ReadLine();
            string[] rawPair = raw.Split('-');
            configMD5s.Add(rawPair[0], rawPair[1]);
        }
        //step2:开始检测服务器list文件
        WWW configListOnServer = new WWW(pathName);
        yield return configListOnServer;
        if (configListOnServer.error != null)
        {
            yield break;
        }
        string[] filePairs = configListOnServer.text.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
        foreach (string pair in filePairs)
        {
            string[] rawStr = pair.Split('-');
            Debug.Log(ResourceManager.GetConfigFullPath("Config/" + rawStr[0] + ".assetbundle"));
            WWW configFile = new WWW(ResourceManager.GetConfigFullPath("Config/" + rawStr[0] + ".assetbundle"));
            yield return configFile;
            if (configFile.error != null)
            {
                yield break;
            }
            MD5 md5Test = MD5.Create();
            byte[] md5b = md5Test.ComputeHash(configFile.bytes);
            StringBuilder md5sb = new StringBuilder();
            for (int i = 0; i < md5b.Length; i++)
            {
                md5sb.Append(md5b[i].ToString("X"));
            }
            if (rawStr[1].Equals(md5sb.ToString()))
            {
                File.WriteAllBytes(m_LocalResRootPath + "/Config/" + rawStr[0] + ".assetbundle", configFile.bytes);
                if (configMD5s.ContainsKey(rawStr[0]) && (!configMD5s[rawStr[0]].Equals(rawStr[1])))
                {
                    configMD5s[rawStr[0]] = rawStr[1];
                }
                else if (!configMD5s.ContainsKey(rawStr[0]))
                {
                    configMD5s.Add(rawStr[0], rawStr[1]);
                }
            }
            //step3:更新本地list表
            using (StreamWriter file = new StreamWriter(m_LocalResRootPath + "/Config/configList.bin"))
            {
                foreach (KeyValuePair<string, string> kvPair in configMD5s)
                {
                    file.WriteLine(kvPair.Key + "-" + kvPair.Value);
                }
            }
            
        }
    }

    public static IEnumerator DownloadConfigBundle(string directoryName)
    {
        //ServiceInfo.SetDefault();
        //Debug.Log("DownloadConfigBundle - " + directoryName);
        string pathName = m_LocalResRootPath + "/Config/" + directoryName + ".assetbundle";//ResourceManager.GetConfigFullPath("Config/" + directoryName + ".assetbundle");
        if (!System.IO.File.Exists(pathName))
        {
            Debug.Log(pathName + "~~~~~is not exist");
            yield break;
        }
        DownloadItem paramFileDown = DownloadManager.GetDownload("File://"+pathName);
        if (directoryName.Equals("Games"))
        {//(DownloadConfigBundle(UrlManager.GAME_DATA_XML_DIRECTORY.Substring(UrlManager.GAME_DATA_XML_DIRECTORY.LastIndexOf('/') + 1)))))
            //paramFileDown = DownloadManager.GetDownload(pathName);
            paramFileDown.LoadCompletedEvent += new DownloadItem.LoadCompletedDelegate(OnGameXmlFileDown);
        }
        else if (directoryName.Equals("Maps"))
            paramFileDown.LoadCompletedEvent += new DownloadItem.LoadCompletedDelegate(OnMapXmlFileDown);
        else if (directoryName.Equals("System"))
            paramFileDown.LoadCompletedEvent += new DownloadItem.LoadCompletedDelegate(OnSystemXmlFileDown);
        else if (directoryName.Equals("UI"))
            paramFileDown.LoadCompletedEvent += new DownloadItem.LoadCompletedDelegate(OnUIXmlFileDown);
        while (!paramFileDown.IsDone)
        {
            yield return null;
        }
        //Debugging.Log("Load config from server is succ!");
        yield return true;
    }

    private static void OnConfigFileDown(DownloadItem item)
    {
        //Debug.Log("OnConfigFileDown - item.ab.name = " + item.ab.name);
        if (item.ab.name.Equals(DownloadConfigBundle(UrlManager.GAME_DATA_XML_DIRECTORY.Substring(UrlManager.GAME_DATA_XML_DIRECTORY.LastIndexOf('/') + 1))))
        {
            //Debug.Log("GAME Xml");
            UnityEngine.Object[] obs = item.ab.ContentAssets();
            foreach (UnityEngine.Object ob in obs)
                Debug.Log(ob.name);
            XMLManager.Create(obs);
        }
        else if (item.ab.name.Equals(DownloadConfigBundle(UrlManager.GAME_DATA_XML_DIRECTORY.Substring(UrlManager.GAME_MAP_DIRECTORY.LastIndexOf('/') + 1))))
        {
            //Debug.Log("MAP Xml");
            UnityEngine.Object[] obs = item.ab.ContentAssets();
            foreach (UnityEngine.Object ob in obs)
                Debug.Log(ob.name);
            ReadMapFilesFromAB(obs);
        }
    }

    private static void OnGameXmlFileDown(DownloadItem item)
    {
        //Debug.Log("GAME Xml-------------------------START");
        UnityEngine.Object[] obs = item.ab.ContentAssets();
        //foreach (UnityEngine.Object ob in obs)
        //    Debug.Log(ob.name);
        //Debug.Log("GAME Xml-------------------------END");
        XMLManager.Create(obs);
    }

    private static void OnMapXmlFileDown(DownloadItem item)
    {
        //Debug.Log("MAP Xml-------------------------START");
        UnityEngine.Object[] obs = item.ab.ContentAssets();
        //foreach (UnityEngine.Object ob in obs)
        //    Debug.Log(ob.name);

        //Debug.Log("MAP Xml-------------------------END");
        ReadMapFilesFromAB(obs);
    }

    private static void OnSystemXmlFileDown(DownloadItem item)
    {
        UnityEngine.Object obj = item.ab.LoadAsset(UrlManager.GAME_ERROR_INFO.Substring(UrlManager.GAME_ERROR_INFO.LastIndexOf("/") + 1));
        if (obj != null)
            ReadErrorCodeXML(obj as TextAsset);
        obj = item.ab.LoadAsset(UrlManager.GAME_TEXT_INFO.Substring(UrlManager.GAME_TEXT_INFO.LastIndexOf("/") + 1));
        if (obj != null)
            ReadTextXML(obj as TextAsset);
        obj = item.ab.LoadAsset("Audio");
        if (obj != null)
            ReadAudioXML(obj as TextAsset);
    }

    private static void OnUIXmlFileDown(DownloadItem item)
    {
        UnityEngine.Object obj = item.ab.LoadAsset("UILabelText");
        if (obj != null)
            UITextConfig.Instance.Reload(obj as TextAsset);
    }
}
