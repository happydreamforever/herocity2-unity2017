using UnityEngine;
using System.Collections;

public class SAssetConfig{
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
