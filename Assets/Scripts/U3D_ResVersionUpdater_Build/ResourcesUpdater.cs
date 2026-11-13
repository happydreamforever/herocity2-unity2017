#region
//@Author:lvwugang Date: 2013.9.18 Version:2.0
//@Resoureces Updater : Update resources on resources server
//1.get resources version list(RVL) from resources server in root directory
//2.compare server RVL with local RVL,if local RVL is exist.or not exist, you should new a RVL on local
//3.after comparing RVL, delete low version asset, and you can get update list of assetbundle file
//4.download assetbundle and update RVL when every asset is downloaded
//Note:void CheckUpdater()--检测更新器
//     void StartUpdate()--开始更新
//     CheckUpdateEvent(bool isNeedUpdate)---检测更新事件返回 isNeedUpdate false不需更新或更新完成 true需要更新
//     OnUpdatingEvent() ---正在更新事件 每次进度更新将调用此事件
//     UpdateErrorEvent(int code) --更新错误返回 错误码：100-服务器不存在RVL
//     101--本地不存在RVL 201--写入磁盘文件错误 202--删除磁盘文件错误 401--下载的文件不合法
//     void PrepareResource() ---资源准备，移动资源
//     MoveResFinishedEvent() ---资源移动完成事件返回
//fixed:修复PC更新路径问题
//Add: 增加资源整包方式更新
#endregion

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.IO;
using System.Xml;

public class ResourcesUpdater : MonoBehaviour
{
    /// <summary>
    /// 本地资源根目录路径
    /// </summary>
    private string m_LocalResRootPath = null;

    /// <summary>
    /// 流媒体资源路径
    /// </summary>
    private string m_StreamResRootPath = null;

    /// <summary>
    /// 资源服务器根目录路径
    /// </summary>
    private string m_ServerResRootPath = null;

    /// <summary>
    /// 资源列表名称
    /// </summary>
    public const string RVL = "ResVersion.xml";

    /// <summary>
    /// 当前更新大小(KB)
    /// </summary>
    private int m_CurrentUpdateSize = 0;

    /// <summary>
    /// 已更新大小
    /// </summary>
    private int m_UpdatedSize = 0;

    /// <summary>
    /// 已更新资源数量
    /// </summary>
    private int m_UpdatedResNumber = 0;

    /// <summary>
    /// 更新资源总数量
    /// </summary>
    private int m_UpdateTotalNumber = 0;

    /// <summary>
    /// 本地资源版本号
    /// </summary>
    private string m_LocalVersion = "";

    /// <summary>
    /// 服务器资源版本号
    /// </summary>
    private string m_ServerVersion = "";

    /// <summary>
    /// 本地资源版本列表数据
    /// </summary>
    private Dictionary<string, VersionAssetData> m_LocalRVLDic = null;

    /// <summary>
    /// 资源版本列表数据
    /// </summary>
    public Dictionary<string, VersionAssetData> m_ServerRVLDic = null;

    /// <summary>
    /// 资源更新数据列表
    /// </summary>
    private List<VersionAssetData> m_UpdateResList = null;

    /// <summary>
    /// 是否在移动资源
    /// </summary>
    private bool m_IsMovingRes = false;

    /// <summary>
    /// 资源移动完成
    /// </summary>
    public event UpdateStateDelegate MoveResFinishedEvent;

    /// <summary>
    /// 检查更新事件结果
    /// </summary>
    public event CheckUpdateDelegate CheckUpdateEvent;

    /// <summary>
    /// 更新错误事件
    /// </summary>
    public event UpdateErrorDelegate UpdateErrorEvent;

    /// <summary>
    /// 更新中事件（更新进度刷新）
    /// </summary>
    public event UpdateStateDelegate OnUpdatingEvent;

    public string Version { get { return m_LocalVersion; } }
    public int UpdatedSize { get { return m_UpdatedSize; } }
    public int UpdateTotalSize { get { return m_CurrentUpdateSize; } }
    public int UpdateTotalNumber { get { return m_UpdateTotalNumber; } }
    public int UpdatedNumber { get { return m_UpdatedResNumber; } }

    void Awake()
    {
        m_StreamResRootPath = "File://" + Application.dataPath + "/StreamingAssets";
        m_LocalResRootPath = Application.persistentDataPath;
#if UNITY_STANDALONE || UNITY_EDITOR
        m_StreamResRootPath = "File://" + Application.dataPath + "/StreamingAssets";
        m_LocalResRootPath = Application.persistentDataPath + "/HeroCity2-Unity2017";
#elif UNITY_IPHONE
        m_StreamResRootPath = "File://" + Application.dataPath + "/Raw";
        m_LocalResRootPath = Application.persistentDataPath;
#elif UNITY_ANDROID
        m_StreamResRootPath = "jar:File://" + Application.dataPath + "!/assets";
        m_LocalResRootPath = Application.persistentDataPath;
#endif
    }

    /// <summary>
    /// 设置资源服务地址
    /// </summary>
    /// <param name="url"></param>
    public void SetResServerUrl(string url)
    {
        m_ServerResRootPath = url;
    }

    /// <summary>
    /// 准备资源
    /// （将资源从m_StreamResRootPath文件夹中移动到m_LocalResRootPath）
    /// 为之后资源更新做准备
    /// </summary>
    public void PrepareResource()
    {
        m_UpdatedSize = 0;
        m_CurrentUpdateSize = 0;
        m_UpdatedResNumber = 0;
        m_UpdateTotalNumber = 0;

        StartCoroutine(MoveStreamingAssets());
    }

    /// <summary>
    /// 检查资源更新
    /// </summary>
    public void CheckUpdater()
    {
        if (m_ServerResRootPath == null)
        {
            Debug.LogError("Resources Server Url is null...");
            return;
        }

        m_UpdatedSize = 0;
        m_CurrentUpdateSize = 0;
        m_UpdatedResNumber = 0;
        m_UpdateTotalNumber = 0;
        StartCoroutine(OnUpdateVersionRes());
    }

    /// <summary>
    /// 开始更新
    /// </summary>
    public void StartUpdate()
    {
        if (m_UpdateResList.Count > 0)
        {
            StartCoroutine(UpdateNewRes(m_UpdateResList));
        }
    }

    /// <summary>
    /// 移动流媒体资源
    /// </summary>
    /// <returns></returns>
    private IEnumerator MoveStreamingAssets()
    {
        if (m_LocalRVLDic == null)
        {
            yield return StartCoroutine(ParserLocalRVL());
        }

        ///>获取流媒体文件夹内的资源列表
        string path = m_StreamResRootPath + "/" + RVL;
        WWW streamWWW = new WWW(path);
        yield return streamWWW;
        if (streamWWW.error == null)
        {
            m_ServerRVLDic = ParserResVersionList(streamWWW.text, ref m_ServerVersion);
            streamWWW.Dispose();

            if (CompareVersion(m_LocalVersion, m_ServerVersion))
            {
                MoveResFinished();
            }
            else
            {
                yield return StartCoroutine(CompareWithRVL());
                ///>是否需要移动资源
                if (m_UpdateResList != null && m_UpdateResList.Count > 0)
                {
                    m_IsMovingRes = true;
                    StartCoroutine(UpdateNewRes(m_UpdateResList));
                }
                else
                {
                    MoveResFinished();
                }
            }
        }
        else
        {
            MoveResFinished();
        }
    }

    /// <summary>
    /// 解析本地列表
    /// </summary>
    /// <returns></returns>
    private IEnumerator ParserLocalRVL()
    {
        ///>获取本地资源版本数据
        string localPath = m_LocalResRootPath + "/" + RVL;
        if (File.Exists(localPath))
        {
            WWW localWWW = new WWW("File://" + localPath);
            yield return localWWW;
            if (localWWW.error != null)
            {
                Debug.LogError(localWWW.error);
                SendErrorCode(101);
            }
            else
            {
                m_LocalRVLDic = ParserResVersionList(localWWW.text, ref m_LocalVersion);
            }
            localWWW.Dispose();
        }
    }

    /// <summary>
    /// 更新版本资源
    /// </summary>
    /// <returns></returns>
    private IEnumerator OnUpdateVersionRes()
    {
        if (m_LocalRVLDic == null)
        {
            yield return StartCoroutine(ParserLocalRVL());
        }

        ///>获取服务器资源版本数据
        string path = m_ServerResRootPath + "/" + RVL;
        WWW serverWWW = new WWW(path);
        yield return serverWWW;
        if (serverWWW.error != null)
        {
            Debug.LogError(serverWWW.error);
            SendErrorCode(100);
        }
        m_ServerRVLDic =
            ParserResVersionList(serverWWW.text, ref m_ServerVersion);
        serverWWW.Dispose();

        yield return StartCoroutine(CompareWithRVL());

        ///>是否需要更新资源
        if (m_UpdateResList != null && m_UpdateResList.Count > 0)
        {
            if (CheckUpdateEvent != null)
            {
                CheckUpdateEvent(true);
            }
        }
        else
        {
            EndUpdate();
        }
    }

    /// <summary>
    /// 比较资源列表
    /// </summary>
    /// <returns></returns>
    private IEnumerator CompareWithRVL()
    {
        ///>删除旧版本无用资源
        if (m_LocalRVLDic != null)
        {
            List<string> deleteResList = new List<string>();
            foreach (string key in m_LocalRVLDic.Keys)
            {
                if (!m_ServerRVLDic.ContainsKey(key))
                {
                    deleteResList.Add(key);
                }
            }

            yield return StartCoroutine(DeleteLowVersionRes(deleteResList));
        }

        ///>获取更新资源列表
        m_UpdateResList = new List<VersionAssetData>();
        foreach (string key in m_ServerRVLDic.Keys)
        {
            if (m_LocalRVLDic != null && m_LocalRVLDic.ContainsKey(key))
            {
                if (m_LocalRVLDic[key].Md5 != m_ServerRVLDic[key].Md5)
                {
                    m_UpdateResList.Add(m_ServerRVLDic[key]);
                    m_CurrentUpdateSize += m_ServerRVLDic[key].Size;
                }
            }
            else
            {
                m_UpdateResList.Add(m_ServerRVLDic[key]);
                m_CurrentUpdateSize += m_ServerRVLDic[key].Size;
            }
        }
        m_UpdateTotalNumber = m_UpdateResList.Count;
    }

    /// <summary>
    /// 删除旧版本资源
    /// </summary>
    /// <param name="list"></param>
    /// <returns></returns>
    private IEnumerator DeleteLowVersionRes(List<string> list)
    {
        if (list != null && list.Count > 0)
        {
            Debug.Log("Delete low version resources...");
            string localPath = "";
            foreach (string name in list)
            {
                localPath = GetAssetLocalPath(m_LocalRVLDic[name]);
                DeleteAsset(localPath);
                m_LocalRVLDic.Remove(name);
            }
        }

        yield return null;
    }

    /// <summary>
    /// 版本1是否比版本2新
    /// </summary>
    /// <param name="versionStr1"></param>
    /// <param name="versionStr2"></param>
    /// <returns></returns>
    private bool CompareVersion(string versionStr1, string versionStr2)
    {
        if (string.IsNullOrEmpty(versionStr1))
            return false;

        if (string.IsNullOrEmpty(versionStr2))
            return true;

        System.Version version1 = new System.Version(versionStr1);
        System.Version version2 = new System.Version(versionStr2);

        return version1 >= version2;
    }

    /// <summary>
    /// 更新新资源
    /// </summary>
    /// <param name="list"></param>
    /// <returns></returns>
    private IEnumerator UpdateNewRes(List<VersionAssetData> list)
    {
        //Debug.Log("Start update new resources...");

        if (list != null && list.Count > 0)
        {
            foreach (VersionAssetData assetData in list)
            {
                yield return StartCoroutine(DownloadAssetBundle(assetData));
                m_UpdatedResNumber++;
                m_UpdatedSize += assetData.Size;
                if (OnUpdatingEvent != null)
                {
                    OnUpdatingEvent();
                }
            }
        }
        yield return new WaitForSeconds(1.0f);

        if (m_IsMovingRes)
        {
            MoveResFinished();
        }
        else
        {
            EndUpdate();
        }
    }

    /// <summary>
    /// 下载资源包
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    private IEnumerator DownloadAssetBundle(VersionAssetData data)
    {
        string loadPath = GetAssetServerPath(data);
        //Debug.Log(loadPath);
        WWW www = new WWW(loadPath);
        yield return www;
        if (www.error != null)
        {
            Debug.LogError(www.error);
        }
        else
        {
            if (CheckDataValid(data, www.bytes))
            {
                WriteAssetOnLocal(data, www.bytes);
            }
        }

        www.Dispose();
    }

    /// <summary>
    /// 写入资源到本地
    /// </summary>
    /// <param name="data"></param>
    /// <param name="bytes"></param>
    private void WriteAssetOnLocal(VersionAssetData data, byte[] bytes)
    {
        string localPath = GetAssetLocalPath(data);
        FileInfo t = new FileInfo(localPath);
        if (t.Exists)
        {
            DeleteAsset(localPath);
        }

        try
        {
            if (!t.Exists)
            {
                Directory.CreateDirectory(t.DirectoryName);
            }

            File.WriteAllBytes(localPath, bytes);
        }
        catch (System.Exception ex)
        {
            Debug.LogError(ex.ToString());
            SendErrorCode(201);
        }

        UpdateLocalRVL(data);
    }

    /// <summary>
    /// 更新本地资源版本列表
    /// </summary>
    /// <param name="data"></param>
    private void UpdateLocalRVL(VersionAssetData data)
    {
        if (m_LocalRVLDic == null)
        {
            m_LocalRVLDic = new Dictionary<string, VersionAssetData>();
        }

        string name = GetAssetName(data.ID, data.Path);
        if (m_LocalRVLDic.ContainsKey(name))
        {
            m_LocalRVLDic[name] = data;
        }
        else
        {
            m_LocalRVLDic.Add(name, data);
        }

        WriteLocalRVL();
    }

    /// <summary>
    /// 删除资源
    /// </summary>
    /// <param name="path"></param>
    private void DeleteAsset(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError(ex.ToString());
            SendErrorCode(202);
        }
    }

    /// <summary>
    /// 删除目录
    /// </summary>
    /// <param name="dir"></param>
    private void DeleteDir(string dir)
    {
        try
        {
            if (Directory.Exists(dir))
            {
                Directory.Delete(dir, true);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError(ex.ToString());
            SendErrorCode(202);
        }
    }

    /// <summary>
    /// 移动资源完成
    /// </summary>
    private void MoveResFinished()
    {
        //Debug.Log("Move Finished...");
        if (!CompareVersion(m_LocalVersion, m_ServerVersion))
        {
            m_LocalVersion = m_ServerVersion;
        }
        WriteLocalRVL();
        if (MoveResFinishedEvent != null)
        {
            MoveResFinishedEvent();
        }

        if (m_ServerRVLDic != null)
        {
            m_ServerRVLDic.Clear();
            m_ServerRVLDic = null;
        }

        if (m_UpdateResList != null)
        {
            m_UpdateResList.Clear();
            m_UpdateResList = null;
        }
        m_IsMovingRes = false;

//#if UNITY_IPHONE
//        DeleteDir(Application.dataPath + "/Raw");
//#endif
    }

    /// <summary>
    /// 结束更新
    /// </summary>
    private void EndUpdate()
    {
        m_LocalVersion = m_ServerVersion;
        WriteLocalRVL();
        if (CheckUpdateEvent != null)
        {
            CheckUpdateEvent(false);
        }

        RemoveUpdater();
    }

    /// <summary>
    /// 发送错误码
    /// </summary>
    /// <param name="error"></param>
    private void SendErrorCode(int error)
    {
        Debug.LogError(error);
        if (UpdateErrorEvent != null)
        {
            UpdateErrorEvent(error);
        }
    }

    /// <summary>
    /// 检测资源完整合理性
    /// </summary>
    /// <param name="data"></param>
    /// <param name="bytes"></param>
    /// <returns></returns>
    private bool CheckDataValid(VersionAssetData data, byte[] bytes)
    {
        string md5 = GetMd5(bytes);
        if (data.Md5 != md5)
        {
            SendErrorCode(401);
            return false;
        }

        return true;
    }

    /// <summary>
    /// 获取Md5码
    /// </summary>
    /// <param name="bytes"></param>
    /// <returns></returns>
    private string GetMd5(byte[] bytes)
    {
        MD5 md5 = MD5.Create();
        byte[] mdss = md5.ComputeHash(bytes);
        byte[] mds = md5.ComputeHash(mdss);
        string md5Str = "";
        for (int i = 0; i < mds.Length; i++)
        {
            md5Str = md5Str + mds[i].ToString("X");
        }

        return md5Str;
    }

    /// <summary>
    /// 获取资源名称（由路径与Id组合，防止重复）
    /// </summary>
    /// <param name="id"></param>
    /// <param name="path"></param>
    /// <returns></returns>
    private string GetAssetName(string id, string path)
    {
        string name = path + id;
        name.ToLower();
        name.Replace(" ", "");

        return name;
    }

    /// <summary>
    /// 获取服务器资源地址
    /// </summary>
    /// <param name="id"></param>
    /// <param name="path"></param>
    /// <returns></returns>
    private string GetAssetServerPath(VersionAssetData data)
    {
        string relative = GetAssetRelativePath(data);
        string loadPath = m_ServerResRootPath + "/" + relative;
        if (m_IsMovingRes)
        {
            loadPath = m_StreamResRootPath + "/" + relative;
        }

        loadPath.ToLower();
        loadPath.Replace(" ", "");

        return loadPath;
    }

    /// <summary>
    /// 获取本地路径地址
    /// </summary>
    /// <returns></returns>
    private string GetAssetLocalPath(VersionAssetData data)
    {
        string localPath = m_LocalResRootPath + "/" + GetAssetRelativePath(data);

        localPath.ToLower();
        localPath.Replace(" ", "");

        return localPath;
    }

    // New migration catalogs retain the exact StreamingAssets filename so
    // case-sensitive standalone platforms use one path for copy, cache and delete.
    private string GetAssetRelativePath(VersionAssetData data)
    {
        return string.IsNullOrEmpty(data.FileName) ? data.Path + "/" + data.ID + GlobalUI.DependAssetSuffix : data.FileName;
    }

    /// <summary>
    /// 移除更新器
    /// </summary>
    private void RemoveUpdater()
    {
        if (m_LocalRVLDic != null)
        {
            m_LocalRVLDic.Clear();
            m_LocalRVLDic = null;
        }
        if (m_UpdateResList != null)
        {
            m_UpdateResList.Clear();
            m_UpdateResList = null;
        }
        if (m_ServerRVLDic != null)
        {
            m_ServerRVLDic.Clear();
            m_ServerRVLDic = null;
        }


        UnityEngine.Object.Destroy(this);
        System.GC.Collect();
    }

    /// <summary>
    /// 解析资源版本列表
    /// </summary>
    /// <param name="xml"></param>
    /// <returns></returns>
    private Dictionary<string, VersionAssetData> ParserResVersionList(string xml, ref string version)
    {
        XmlDocument document = new XmlDocument();
        document.LoadXml(xml);

        Dictionary<string, VersionAssetData> resVersionList = new Dictionary<string, VersionAssetData>();

        XmlNode root = document.SelectSingleNode("VersionAssets");
        XmlElement rootNode = root as XmlElement;
        if (rootNode != null)
        {
            version = rootNode.GetAttribute("Version");
        }
        foreach (XmlNode _node in root.ChildNodes)
        {
            XmlElement node = _node as XmlElement;
            if (node == null) { continue; }
            if (node.Name == "VersionAsset")
            {
                VersionAssetData loadAsset = new VersionAssetData();
                loadAsset.ID = node.GetAttribute("ID");
                loadAsset.FileName = node.GetAttribute("File");
                loadAsset.Md5 = node.GetAttribute("Md5");
                loadAsset.Path = node.GetAttribute("Path");
                loadAsset.Size = System.Convert.ToInt32(node.GetAttribute("Size"));

                string name = GetAssetName(loadAsset.ID, loadAsset.Path);
                if (!resVersionList.ContainsKey(name))
                {
                    resVersionList.Add(name, loadAsset);
                }
            }
        }

        return resVersionList;
    }

    /// <summary>
    /// 写入本地版本列表
    /// </summary>
    private void WriteLocalRVL()
    {
        if (m_LocalRVLDic == null || m_LocalRVLDic.Count == 0)
            return;

        XmlDocument document = new XmlDocument();
        document.CreateXmlDeclaration("1.0", "uft-8", "yes");
        XmlElement rootNode = document.CreateElement("VersionAssets");
        rootNode.SetAttribute("Version", m_LocalVersion);
        foreach (VersionAssetData assetData in m_LocalRVLDic.Values)
        {
            XmlElement assetNode = document.CreateElement("VersionAsset");
            assetNode.SetAttribute("ID", assetData.ID);
            if (!string.IsNullOrEmpty(assetData.FileName)) assetNode.SetAttribute("File", assetData.FileName);
            assetNode.SetAttribute("Md5", assetData.Md5);
            assetNode.SetAttribute("Path", assetData.Path);
            assetNode.SetAttribute("Size", assetData.Size.ToString());
            rootNode.AppendChild(assetNode);
        }
        document.AppendChild(rootNode);
        document.Save(m_LocalResRootPath + "/" + RVL);
    }
}
public delegate void UpdateErrorDelegate(int error);
public delegate void UpdateStateDelegate();
public delegate void CheckUpdateDelegate(bool isNeedUpdate);
