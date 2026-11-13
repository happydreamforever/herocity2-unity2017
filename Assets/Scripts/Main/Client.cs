using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using System.Text;
using System;
using System.Xml;
using System.IO;
using Resource;

public class Client
{
    public static MonoBehaviour main;
    public static Network network;
    public static DateTime frame_current_server_datetime;
    public static bool LoadInitFile1Done;
    public static bool LoadInitFile2Done;

    public static bool StartEngine(MonoBehaviour main)
    {
        Client.main = main;
        network = new Network();
        UnityEngine.Object.DontDestroyOnLoad(main.gameObject);
        
        Client.Initialization();
        return true;
    }

    public static IEnumerator SynLoadStartupParams()
    {
        yield return CoroutineManager.StartCoroutine(ClientInit.LoadStartupParams());
    }

    public static IEnumerator SynLoadLoadInitFiles()
    {
        yield return CoroutineManager.StartCoroutine(ClientInit.LoadInitFiles());
    }


    private static bool Initialization()
    {
        if (InitStartupParams() &&
            LoadConfig())
        {
            MachineInfo.AutoChooseQualityLevel();
        }
        return true;
    }

    private static bool InitStartupParams()
    {
        CoroutineManager.Init(main);
        DownloadManager.Init(true);
        SceneBuilder.Init();
        EventManager.Init();
        ModelManager.Init();
        ViewManager.Init();
        ControlManager.Init();
        //InitGUI.Instance.Init();
        //InitGUI.Instance.LoadUIFont();
        return true;
    }

    private static bool LoadConfig()
    {
        //游戏配置文件
       XMLManager.Create();
        Config.getInstance().loadConfig();
        ReadErrorCodeXML(UrlManager.GAME_ERROR_INFO);
        ReadTextXML(UrlManager.GAME_TEXT_INFO);
        ReadMapFiles(UrlManager.GAME_MAP_DIRECTORY);
        ReadAudioXML(UrlManager.GAME_AUDIO_INFO);
        return true;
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

    private static void ReadMapXml(TextAsset textAsset)
    {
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
                        case "collide" : collideRate = int.Parse(xab.Value); break;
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

                        if(scopeY > 1)
                            gridY += (int)(scopeY / 2);

                        goodInfo.screenX = screenX;
                        goodInfo.screenY = screenY;
                        goodInfo.gridX = gridX;
                        goodInfo.gridY = gridY;
                        goodInfo.tips = element.GetAttribute("tips");
                        goodInfo.icon =  element.GetAttribute("thingImg");

                        goods.Add(goodInfo.no, goodInfo);
                    }
                    mapData.Goods = goods;
                }

                // 缓存地图数据
                GameMapCache.addMap(mapData.MapNo, mapData);
            }
        }
    }

    private static bool ReadErrorCodeXML(string filePath)
    {
        try
        {
            TextAsset xmlPath = Resources.Load(filePath, typeof(TextAsset)) as TextAsset;
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlPath.text);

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

    private static bool ReadAudioXML(string filePath)
    {
        try
        {
            TextAsset xmlPath = Resources.Load(filePath, typeof(TextAsset)) as TextAsset;
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlPath.text);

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

    private static bool ReadTextXML(string filePath)
    {
        try
        {
            TextAsset xmlPath = Resources.Load(filePath, typeof(TextAsset)) as TextAsset;
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlPath.text);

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


    public static void HideMainWindow()
    {
    }
    public static void DisplayMainWindow()
    {
    }
    public static void RestartAppliction()
    {
    }
    public static void StartWindow()
    {
    }
    public static void OnExitWindow()
    {
        Debug.Log("==OnExitWindow()==");
        //network.ReConnect();
    }
    public static void ShowSystemTray()
    {
    }
}
