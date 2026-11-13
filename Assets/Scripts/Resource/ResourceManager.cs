namespace Resource
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Security.Cryptography;
    using System.Text;
    using UnityEngine;

    /// <summary>
    /// 资源管理核心类
    /// @author : tianyt
    /// </summary>
    public static class ResourceManager
    {
        public static string RES_EXT = ".ab";
        public static string RES_PATH = null;
        private static Dictionary<string, DownloadItem> vip_items = new Dictionary<string, DownloadItem>();
        private static List<string> vip_urls = new List<string>();

        /// <summary>
        /// 此方法仅适用于获取本地资源路径(加载param.txt用)
        /// </summary>
        /// <param name="fileName">资源名称</param>
        /// <returns></returns>
        public static string GetLocalFullPath(string fileName)
        {
            string pathName = null;
            if (Global.clientType == ClientType.QC)
                pathName = UrlManager.GAME_CLIENT_CONFIG_DIRECTORY_QC;
            else if (Global.clientType == ClientType.LOCAL)
                pathName = UrlManager.GAME_CLIENT_CONFIG_DIRECTORY_LOCAL;
            else if (Global.clientType == ClientType.INTERNET)
                pathName = UrlManager.GAME_CLIENT_CONFIG_DIRECTORY_INTERNET;
            else if(Global.clientType == ClientType.INTERNET_2)
                pathName = UrlManager.GAME_CLIENT_CONFIG_DIRECTORY_INTERNET_2;
            else if (Global.clientType == ClientType.INTERNET_3)
                pathName = UrlManager.GAME_CLIENT_CONFIG_DIRECTORY_INTERNET_3;
            else
            {
                pathName = GetLocalAssetPath();
                //if (Application.platform == RuntimePlatform.Android)
                //{
                //    pathName = "jar:File://" + Application.dataPath + "!/assets/";
                //}
                //else if (Application.platform == RuntimePlatform.IPhonePlayer)
                //{
                //    pathName = "File://" + Application.dataPath + "/Raw/";
                //}
                //else
                //{
                //    pathName = "file://" + Application.dataPath + "/StreamingAssets/";
                //}
            }

            return pathName + fileName;
        }
        /// <summary>
        /// 获得本地默认本地资源地址
        /// </summary>
        /// <returns></returns>
        public static string GetLocalAssetPath()
        {
            string pathName = "";
            if (Application.platform == RuntimePlatform.Android)
            {
                pathName = "jar:File://" + Application.dataPath + "!/assets/";
            }
            else if (Application.platform == RuntimePlatform.IPhonePlayer)
            {
                pathName = "File://" + Application.dataPath + "/Raw/";
            }
            else
            {
                pathName = "file://" + Application.dataPath + "/StreamingAssets/";
            }
            return pathName;
        }
        /// <summary>
        /// 通过路径和文件名来找到资源的MD5文件名
        /// </summary>
        /// <param name="path"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static string GetParamFullPathAtMD5(string path, string name)
        {
            string pathName = "";
            string m_LocalResRootPath = GlobalUI.GetLocalResRootPath();
            if (Application.platform == RuntimePlatform.Android)
            {
                //pathName = "jar:File://" + m_LocalResRootPath + "/" + path + "/" + StrUtil.GetMd5PathStr(name) + GlobalUI.DependSuffix;
                pathName = "File://" + m_LocalResRootPath + "/" + path + "/" + StrUtil.GetMd5PathStr(name) + GlobalUI.DependSuffix;
            }
            else
            {
                pathName = "File://" + m_LocalResRootPath + "/" + path + "/" + StrUtil.GetMd5PathStr(name) + GlobalUI.DependSuffix;
            }
            return pathName;
        }

        /// <summary>
        /// 获取param.txt配置的资源路径(游戏中通用)
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string GetParamFullPath(string fileName)
        {
            return RES_PATH + fileName;
        }

        public static string GetConfigFullPath(string fileName)
        {
            if (!string.IsNullOrEmpty(ServiceInfo.config_path))
            {
                return ServiceInfo.config_path + fileName;
            }
            else if (Application.platform == RuntimePlatform.Android)
            {
                return "jar:File://" + Application.dataPath + "!/assets/" + fileName;
            }
            else if (Application.platform == RuntimePlatform.IPhonePlayer)
            {
                return "File://" + Application.dataPath + "/Raw/" + fileName;
            }
            else
            {
                return "File://" + Application.dataPath + "/StreamingAssets/" + fileName;
            }
        }

        public static void AddImportantUrl(string url_prefix)
        {
            if (!vip_urls.Contains(url_prefix))
            {
                vip_urls.Add(url_prefix);
            }
        }

        private static void CheckAndAddVipItem(DownloadItem item, string name)
        {
            foreach (string str in vip_urls)
            {
                if (name.StartsWith(str) && !vip_items.ContainsKey(name))
                {
                    vip_items[name] = item;
                    break;
                }
            }
        }

        public static Material CreateMaterial(string shader_name)
        {
            return new Material(Shader.Find(shader_name));
        }

        public static Mesh CreateMesh()
        {
            return new Mesh();
        }

        public static Texture2D CreateTexture2D(int width, int height)
        {
            return new Texture2D(width, height);
        }

        public static Texture2D CreateTexture2D(int width, int height, TextureFormat format, bool mipmap)
        {
            return new Texture2D(width, height, format, mipmap);
        }

        public static void DestroyObject(UnityEngine.Object obj)
        {
            UnityEngine.Object.Destroy(obj);
        }

        public static DownloadItem GetDownload(string name)
        {
            return GetDownload(name, null);
        }

        public static DownloadItem GetDownload(string name, string version)
        {
            string url = RES_PATH + name;
            int size = 0;
            int priority = 0;
            int num3 = 0;
            FileList.FileInfo fileInfo = FileList.GetFileInfo(name);
            if (fileInfo != null)
            {
                url = RES_PATH + fileInfo.pathname;
                version = fileInfo.version.ToString();
                size = fileInfo.size;
            }
            if (!string.IsNullOrEmpty(version))
            {
                num3 = (int)double.Parse(version);
            }
            DownloadItem item = DownloadManager.GetDownload(url, num3, size, priority);
            CheckAndAddVipItem(item, name);
            return item;
        }

        public static UnityEngine.Object LoadResource(string path)
        {
            return LoadResource(path, typeof(UnityEngine.Object));
        }

        public static UnityEngine.Object LoadResource(string path, System.Type type)
        {
            return Resources.Load(path, type);
        }

        private class ObjectInfo
        {
            public string frameinfo;
            public int id;
            public string name;
            public WeakReference objref;
            public string time;

            public ObjectInfo(UnityEngine.Object obj)
            {
                this.id = obj.GetInstanceID();
                this.name = obj.name;
                this.time = DateTime.Now.ToShortTimeString();
                this.frameinfo = GameException.GetFramesDesc(3, 5);
                this.objref = new WeakReference(obj);
            }
        }
    }
}

