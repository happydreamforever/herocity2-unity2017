﻿using Resource;
using System;
using UnityEngine;

public class AnimationBundles : BaseBundles
{
    public DownloadItem item;

    public AnimationBundles(string config) : base(config)
    {
        this.item = ResourceManager.GetDownload(config);
    }

    public override UnityEngine.Object _build()
    {
        return (!this.item.hasError ? this.item.ab.MainAsset() : null);
    }

    protected override bool CheckDone()
    {
        return this.item.IsDone;
    }
}

