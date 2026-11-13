namespace Resource
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using UnityEngine;

    /// <summary>
    /// 下载资源项实体
    /// @author : tianyt
    /// </summary>
    public class DownloadItem : IDisposable
    {
        private bool _use_cache;
        public AssetBundle ab;
        public bool hasError;
        public bool IsDone;
        public int priority;
        public int retryTimes;
        public int size;
        public string url;
        public int version;
        public WWW www;

        public delegate void LoadCompletedDelegate(DownloadItem item);
        public event LoadCompletedDelegate LoadCompletedEvent;

        public DownloadItem(string url, int version, int size, int priority, int tryTimes)
        {
            this.url = url;
            this.version = version;
            this.size = size;
            this.priority = priority;
            this.IsDone = false;
            this.retryTimes = tryTimes;
        }

        public void _FireLoadCompleted()
        {
            if (this.LoadCompletedEvent != null)
            {
                this.LoadCompletedEvent(this);
                this.LoadCompletedEvent = null;
            }
        }

        public bool CheckIsDone()
        {
            if (!this.www.isDone)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(this.www.error) && (this.retryTimes > 0))
            {
                Debug.LogError(string.Format("Download error, url: {0}, msg: {1}, retryTimes: {2}", this.url, this.www.error, this.retryTimes));
                this.retryTimes--;
                this.www = null;
                this.version++;
                this.Start(this._use_cache);
                return false;
            }
            return true;
        }

        public void Dispose()
        {
            this.Dispose(true);
            //请求系统不调用指定对象的终结器(Finalize())
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (this.www != null)
            {
                if (disposing)
                {
                    //Release mamaged resources
                }

                // Release unmanaged resources
                AssetBundleDestroyer.Add(this.ab);
                this.www.Dispose();
                this.www = null;
            }
        }

        /// <summary>
        /// 析构函数(由GC调用)
        /// </summary>
        ~DownloadItem()
        {
            this.Dispose(false);
        }

        public static bool GetLoadingProgress(List<DownloadItem> list, out int bytesLoaded, out int bytesTotal, out float prog)
        {
            int num = 0;
            int num2 = 0;
            bool flag = true;

            foreach (DownloadItem item in list)
            {
                if (item.size > 0)
                {
                    num2 += item.size;
                    if (item.www != null)
                    {
                        num += !item.IsDone ? ((int)(item.size * item.www.progress)) : item.size;
                    }
                }
                flag = flag && item.IsDone;
            }

            bytesLoaded = num;
            bytesTotal = num2;
            prog = (num2 != 0) ? ((float) (bytesLoaded / bytesTotal)) : 0f;
            return flag;
        }

        public static bool IsAllDone(List<DownloadItem> list)
        {
            foreach (DownloadItem item in list)
            {
                if (!item.IsDone)
                {
                    return false;
                }
            }
            return true;
        }

        public void Start(bool useCache)
        {
            if (this.www != null)
            {
                throw new InvalidOperationException();
            }
            this._use_cache = useCache;
            if (useCache)
            {
                this.www = WWW.LoadFromCacheOrDownload(this.url, this.version);
            }
            else
            {
                string url = !this.url.StartsWith("http://") ? this.url : (this.url + "?ver=" + this.version);
                this.www = new WWW(url);
            }
        }

        public override string ToString()
        {
            return string.Format("DownloadItem entity info, _use_cache:{0}, ab:{1}, hasError:{2}, IsDone:{3}, priority:{4}, retryTimes:{5}, size:{6}, url:{7}, version:{8}, www:{9}",
                _use_cache, ab, hasError, IsDone, priority, retryTimes, size, url, version, www);
        }
    }
}

