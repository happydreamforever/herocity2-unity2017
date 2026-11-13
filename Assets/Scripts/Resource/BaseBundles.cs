using Resource;
using System;
using UnityEngine;

public abstract class BaseBundles
{
    private int _check_count;
    private bool _check_is_done;
    protected string _configString;
    protected GameObject _gameObject;
    protected int ColorID;

    public BaseBundles(string config)
    {
        this._configString = config;
    }

    public abstract UnityEngine.Object _build();
    protected abstract bool CheckDone();
    public virtual Texture2D GetHead()
    {
        return null;
    }

    public virtual void LoadHead()
    {
    }

    public virtual void ResetGameObject()
    {
    }

    public virtual void SetColor(int colorID)
    {
        this.ColorID = colorID;
    }

    protected virtual string AssetBunldePath
    {
        get
        {
            return string.Empty;
        }
    }

    public string ConfigString
    {
        get
        {
            return this._configString;
        }
    }

    public bool IsDone
    {
        get
        {
            if (this._check_is_done)
            {
                return true;
            }
            if (this._check_count == DownloadManager.totalLoaded)
            {
                return false;
            }
            this._check_count = DownloadManager.totalLoaded;
            return (this._check_is_done = this.CheckDone());
        }
    }

    public virtual bool IsHeadLoad
    {
        get
        {
            return false;
        }
    }
}

