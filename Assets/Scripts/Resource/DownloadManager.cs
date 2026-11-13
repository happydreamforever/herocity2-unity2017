namespace Resource
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using UnityEngine;

    /// <summary>
    /// 下载管理类
    /// @author : tianyt
    /// </summary>
    public static class DownloadManager
    {
        [CompilerGenerated]
        private static Comparison<DownloadItem> _amCache; //模拟"<>f__am$cacheC" 改名.
        private static Dictionary<string, WeakReference> cache = new Dictionary<string, WeakReference>();
        public static bool CacheAuthorized = false;
        public static bool hasError = false;
        public static bool hasItemDone = false;
        private static List<DownloadItem> loading = new List<DownloadItem>();
        private static MonoBehaviour mainBehaviour;
        public static int maxLoading = 10;
        private static bool needSort;
        public static int retryTimes = 3;
        private static List<DownloadItem> tmpList = new List<DownloadItem>();
        public static int totalLoaded = 0;
        private static List<DownloadItem> waiting = new List<DownloadItem>();


        public static List<DownloadItem> DebugGetAllDownloads()
        {
            List<DownloadItem> list = new List<DownloadItem>();
            foreach (KeyValuePair<string, WeakReference> pair in cache)
            {
                DownloadItem target = pair.Value.Target as DownloadItem;
                if (target != null)
                {
                    list.Add(target);
                }
            }
            return list;
        }

        public static void DebugGetDownloadInfo(out int numItems, out int numLoading, out int numWaiting)
        {
            int num = 0;
            foreach (KeyValuePair<string, WeakReference> pair in cache)
            {
                if (pair.Value.Target is DownloadItem)
                {
                    num++;
                }
            }
            numItems = num;
            numLoading = loading.Count;
            numWaiting = waiting.Count;
        }

        public static DownloadItem GetDownload(string url)
        {
            return GetDownload(url, 0, 0, 0);
        }

        public static DownloadItem GetDownload(string url, int version, int size, int priority)
        {
            
            string key = url;
            DownloadItem target = null;
            if (cache.ContainsKey(key))
            {
                WeakReference reference = cache[key];
                target = reference.Target as DownloadItem;
                if (target != null)
                {
                    return target;
                }
            }
            target = new DownloadItem(url, version, size, priority, retryTimes);
            waiting.Insert(0, target);
            needSort = true;
            cache[key] = new WeakReference(target);
            return target;
        }

        private static bool IsAssetBundle(string url)
        {
            url = url.ToLower();
            if (url.Contains("?"))
            {
                char[] separator = new char[] { '?' };
                url = url.Split(separator)[0];
            }
            return (((url.EndsWith(".ab") || url.EndsWith(".cf")) || (url.EndsWith(".scene") || url.EndsWith(".lightmap"))) || url.EndsWith(".config") || url.EndsWith(".assetbundle"));
        }

        public static void Init(bool bAutoUpdate)
        {
            if (bAutoUpdate)
            {
                CoroutineManager.StartCoroutine(Loop());
            }
        }

        private static IEnumerator Loop()
        {
            while (true)
            {
                try
                {
                    DownloadManager.Update();
                }
                catch (Exception exception)
                {
                    UnityEngine.Debug.LogError(exception.ToString());
                }
                yield return 1;
            }
        }
        
        public static void Update()
        {
            AssetBundleDestroyer.DoDestroy();
            tmpList.Clear();
            foreach (DownloadItem item in loading)
            {
                if (item.CheckIsDone())
                {
                    tmpList.Add(item);
                }
            }
            hasItemDone = tmpList.Count > 0;
            if (hasItemDone)
            {
                foreach (DownloadItem item2 in tmpList)
                {
                    loading.Remove(item2);
                    item2.IsDone = true;
                    if (string.IsNullOrEmpty(item2.www.error))
                    {
                        item2.hasError = false;
                        if (IsAssetBundle(item2.url))
                        {
                            item2.ab = item2.www.assetBundle;
                        }
                    }
                    else
                    {
                        item2.hasError = true;
                        hasError = true;
                        UnityEngine.Debug.LogError(string.Format("Load Error: {0}, url: {1}", item2.www.error, item2.url));
                    }
                    item2._FireLoadCompleted();
                    totalLoaded++;
                }
                tmpList.Clear();
            }
            int count = maxLoading - loading.Count;
            if ((count > 0) && (waiting.Count > 0))
            {
                if (needSort)
                {
                    needSort = false;
                    if (_amCache == null)
                    {
                        _amCache = (a, b) => b.priority - a.priority;
                    }
                    SortUtils.InsertionSort<DownloadItem>(waiting, _amCache);
                }
                if (count > waiting.Count)
                {
                    count = waiting.Count;
                }
                for (int i = 0; i < count; i++)
                {
                    DownloadItem item3 = waiting[0];
                    waiting.Remove(item3);
                    loading.Add(item3);
                    bool useCache = CacheAuthorized && IsAssetBundle(item3.url);
                    item3.Start(useCache);
                }
            }
        }
    }
}

