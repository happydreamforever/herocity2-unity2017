using UnityEngine;
using System.Collections;

public class GUIAssetConfig
{
    private string assetBuildName;//资源的父包名称
    public string AssetBuildName
    {
        get { return assetBuildName; }
        set { assetBuildName = value; }
    }

    private string assetID;
    public string AssetID
    {
        get { return assetID; }
        set { assetID = value; }
    }
    private string name;
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    private string path;
    public string Path
    {
        get { return path; }
        set { path = value; }
    }
    private bool need;
    public bool Need
    {
        get { return need; }
        set { need = value; }
    }
    private bool locked;
    public bool Locked
    {
        get { return locked; }
        set { locked = value; }
    }
    private string colligation;
    public string Colligation
    {
        get { return colligation; }
        set { colligation = value; }
    }

    private bool isDefault;
    public bool IsDefault
    {
        get { return isDefault; }
        set { isDefault = value; }
    }

    private bool dontDestroy;
    public bool DontDestroy
    {
        get { return dontDestroy; }
        set { dontDestroy = value; }
    }

    private int hierarchy;
    public int Hierarchy
    {
        get { return hierarchy; }
        set { hierarchy = value; }
    }

    private string loadingContent;
    public string LoadingContent
    {
        get
        {
            return loadingContent;
        }
        set
        {
            loadingContent = value;
        }
    }
}
