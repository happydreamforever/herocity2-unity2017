﻿using Resource;
using System;
using UnityEngine;

public class SingleBundles : BaseBundles
{
    private DownloadItem _downloadItem;

    public SingleBundles(string res_id) : base(res_id)
    {
        this._downloadItem = ResourceManager.GetDownload(this.AssetBunldePath + base._configString + ResourceManager.RES_EXT);
    }

    public override UnityEngine.Object _build()
    {
        return this._build(new Vector3(-1000f, -1000f, -1000f), Vector3.zero);
    }

    public UnityEngine.Object _build(Vector3 position, Vector3 rotation)
    {
        if (!base.IsDone)
        {
            return null;
        }
        if (this._downloadItem.hasError)
        {
            return null;
        }
        base._gameObject = (GameObject) UnityEngine.Object.Instantiate(this._downloadItem.ab.MainAsset(), position, Quaternion.Euler(rotation));
        return base._gameObject;
    }

    public UnityEngine.Object _getResource()
    {
        if (!base.IsDone)
        {
            return null;
        }
        if (this._downloadItem.hasError)
        {
            return null;
        }
        return this._downloadItem.ab.MainAsset();
    }

    protected override bool CheckDone()
    {
        return ((this._downloadItem != null) && this._downloadItem.IsDone);
    }

    protected override string AssetBunldePath
    {
        get
        {
            return "SingleObj/";
        }
    }
}

