using UnityEngine;
using System.Collections;
using Resource;
using System.Collections.Generic;
using System;

public class ClientInit
{
    public static IEnumerator LoadInitFiles()
    {
        yield return CoroutineManager.StartCoroutine(LoadInitFiles1());
        yield return CoroutineManager.StartCoroutine(LoadInitFiles2());
    }

    public static IEnumerator LoadStartupParams()
    {
        ServiceInfo.SetDefault();
        string pathName = ResourceManager.GetLocalFullPath("param.txt");
        DownloadItem paramFileDown = DownloadManager.GetDownload(pathName);
        paramFileDown.LoadCompletedEvent += new DownloadItem.LoadCompletedDelegate(OnParamFileDown);

        while (!paramFileDown.IsDone)
        {
            yield return null;
        }
        Debugging.Log("LoadStartupParams is succ!");
        yield return true;
    }

    private static void OnParamFileDown(DownloadItem item)
    {
        string str = item.www.text;
        if (str != null)
        {
            ServiceInfo.ParseStartupParams(str);
            PluginTools.SetPluginPropertys();
			PluginToolsCallback.Instance.Init();
            PlatformLink.InitPlatformLink();//初始化平台SDK
            if (!String.IsNullOrEmpty(ServiceInfo.version_update_path) || !String.IsNullOrEmpty(ServiceInfo.version_update_path_android))
            {
                PluginTools.CheckUpdate();
            }
        }
        if (null != ServiceInfo.res_path && ServiceInfo.res_path.Trim().Length > 0)
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                ResourceManager.RES_PATH = ServiceInfo.res_path+"/Android/";
            }
            else if (Application.platform == RuntimePlatform.IPhonePlayer)
            {
                ResourceManager.RES_PATH = ServiceInfo.res_path + "/IOS/";
            }
            else
            {
                ResourceManager.RES_PATH = ServiceInfo.res_path + "/Standalone/";
            }
        }
        else
        {
            //ResourceManager.RES_PATH = Application.streamingAssetsPath + "/";
            if (Application.platform == RuntimePlatform.Android)
            {
                //ResourceManager.RES_PATH = "jar:File://" + Application.dataPath + "!/assets/";
                ResourceManager.RES_PATH = ResourceManager.GetLocalAssetPath();
            }
            else if (Application.platform == RuntimePlatform.IPhonePlayer)
            {
                ResourceManager.RES_PATH = "File://" + Application.dataPath + "/Raw/";
            }
            else
            {
                ResourceManager.RES_PATH = "file://" + Application.dataPath + "/StreamingAssets";
            }
        }

        if (ServiceInfo.debug)
        {
            Debugging.Init(0);
        }
        else
        {
            Debugging.Init(2);
        }
        Statistics.Init(UrlManager.GAME_BUG_REPORT, 110);
    }


    private static IEnumerator LoadInitFiles1()
    {
        Assert.AssertTrue(!Client.LoadInitFile1Done);
        //List<DownloadItem> downLoadList = new List<DownloadItem>();

        //// download filelist.txt
        //DownloadItem fileListDown = ResourceManager.GetDownload("filelist.txt");
        //fileListDown.LoadCompletedEvent += new DownloadItem.LoadCompletedDelegate(OnFileListDown);
        //downLoadList.Add(fileListDown);

        //// download rolelist.json
        //DownloadItem roleListDown = ResourceManager.GetDownload("rolelist.json");
        //roleListDown.LoadCompletedEvent += new DownloadItem.LoadCompletedDelegate(OnRoleListDown);
        //downLoadList.Add(roleListDown);

        //// download font file
        //string fontName = !SystemInfo.operatingSystem.Contains("Windows 7") ? "simpleMsyh" : "msyh";
        //DownloadItem fontFileDown = ResourceManager.GetDownload("GuiObjects/" + fontName + ResourceManager.RES_EXT);
        //fontFileDown.LoadCompletedEvent += new DownloadItem.LoadCompletedDelegate(OnFontFileDown);
        //downLoadList.Add(fontFileDown);

        //while (!DownloadItem.IsAllDone(downLoadList))
        //{
        //    yield return null;
        //}

        Client.LoadInitFile1Done = true;
        Debugging.Log("LoadInitFiles1 is succ!");
        yield return true;
    }

    private static IEnumerator LoadInitFiles2()
    {
        Assert.AssertTrue(!Client.LoadInitFile2Done);
        //List<DownloadItem> downLoadList = new List<DownloadItem>();

        //DownloadItem errorTextDown = ResourceManager.GetDownload("error");
        //errorTextDown.LoadCompletedEvent += new DownloadItem.LoadCompletedDelegate(OnErrorTextDown);
        //downLoadList.Add(errorTextDown);

        //while (!DownloadItem.IsAllDone(downLoadList))
        //{
        //    yield return null;
        //}
        Client.LoadInitFile2Done = true;
        Debugging.Log("LoadInitFiles2 is succ!");
        yield return true;
    }

    private static void OnFileListDown(DownloadItem item)
    {
        //Debug.Log("OnFileListDown:" + item.www.text);
    }

    private static void OnRoleListDown(DownloadItem item)
    {
        //Debug.Log("OnRoleListDown:" + item.www.text);
    }

    private static void OnFontFileDown(DownloadItem item)
    {
        //Debug.Log("OnFontFileDown:" + item.ToString());
    }

    private static void OnErrorTextDown(DownloadItem item)
    {
        //Debug.Log("OnErrorTextDown:" + item.ToString());
    }
}
