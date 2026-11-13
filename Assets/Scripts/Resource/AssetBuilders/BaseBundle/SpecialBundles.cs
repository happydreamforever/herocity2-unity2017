﻿using Resource;
using System;
using UnityEngine;

public class SpecialBundles : BaseBundles
{
    private DownloadItem _downloadItem;

    public SpecialBundles(string res_id) : base(res_id)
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
        if ((this._downloadItem.ab != null) && (this._downloadItem.ab.MainAsset() != null))
        {
            base._gameObject = (GameObject) UnityEngine.Object.Instantiate(this._downloadItem.ab.MainAsset(), position, Quaternion.Euler(rotation));
        }
        else
        {
            Debugging.Log("asset bundle is null", 0);
            base._gameObject = null;
        }
        return base._gameObject;
    }

    protected override bool CheckDone()
    {
        return (((this._downloadItem != null) && this._downloadItem.IsDone) && !this._downloadItem.hasError);
    }

    protected override string AssetBunldePath
    {
        get
        {
            return "special/";
        }
    }
}

