using Resource;
using System;
using System.Collections;
using UnityEngine;

public class GoodsBundles : BaseBundles
{
    private Hashtable _goodsInfo;
    private DownloadItem _iconDown;
    private Material _mat;
    private DownloadItem _matDown;
    private string _matFile;
    private string _matName;
    private DownloadItem _meshDown;
    private string _meshFile;
    private string _partical;
    private DownloadItem _particalDown;

    public GoodsBundles(string config) : base(config)
    {
        this._goodsInfo = (Hashtable) MiniJSON.JsonDecode(config);
        if (this._goodsInfo["mesh"].ToString().Contains("*") && this._goodsInfo["texture"].ToString().Contains("*"))
        {
            char[] separator = new char[] { '*' };
            this._meshFile = this._goodsInfo["mesh"].ToString().Split(separator)[1];
            char[] chArray2 = new char[] { '*' };
            this._matFile = this._goodsInfo["texture"].ToString().Split(chArray2)[1];
            char[] chArray3 = new char[] { '*' };
            this._matName = this._goodsInfo["texture"].ToString().Split(chArray3)[0];
            this._meshDown = ResourceManager.GetDownload(this.AssetBunldePath + this._meshFile);
            this._matDown = ResourceManager.GetDownload(this.AssetBunldePath + this._matFile);
        }
        if (this._goodsInfo.ContainsKey("partical"))
        {
            this._partical = this._goodsInfo["partical"].ToString();
            if (!string.IsNullOrEmpty(this._partical))
            {
                this._particalDown = ResourceManager.GetDownload(this.AssetBunldePath + "special/" + this._partical + ResourceManager.RES_EXT);
            }
        }
    }

    public override UnityEngine.Object _build()
    {
        if (!base.IsDone)
        {
            return null;
        }
        if ((this._meshDown == null) && (this._particalDown == null))
        {
            return null;
        }
        if ((this._meshDown != null) && this._meshDown.hasError)
        {
            return null;
        }
        if ((this._particalDown != null) && this._particalDown.hasError)
        {
            return null;
        }
        try
        {
            if (this._particalDown != null)
            {
                base._gameObject = (GameObject) UnityEngine.Object.Instantiate(this._particalDown.ab.MainAsset(), Vector3.zero, Quaternion.Euler(Vector3.zero));
            }
            else if (this._meshDown != null)
            {
                base._gameObject = (GameObject) UnityEngine.Object.Instantiate(this._meshDown.ab.LoadAsset("rendererobject", typeof(UnityEngine.Object)));
                if (this._mat == null)
                {
                    Texture2D texture = this._matDown.ab.LoadAsset(this._matName, typeof(Texture2D)) as Texture2D;
                    this._mat = ResourceManager.CreateMaterial("Kunlun/RoleShader");
                    this._mat.SetTexture("_MainTex", texture);
                }
                base._gameObject.GetComponent<Renderer>().material = this._mat;
                base._gameObject.transform.position = new Vector3(0f, -1000f, 0f);
                base._gameObject.name = "GoodsAssets_" + this._goodsInfo["id"].ToString();
            }
        }
        catch (Exception exception)
        {
            Debugging.Log("GoodsBundles._build():error:" + exception.Message + "," + exception.StackTrace, 3);
        }
        return base._gameObject;
    }

    protected override bool CheckDone()
    {
        if (this._particalDown != null)
        {
            if (!this._particalDown.IsDone)
            {
                return false;
            }
        }
        else
        {
            if ((this._meshDown != null) && !this._meshDown.IsDone)
            {
                return false;
            }
            if ((this._matDown != null) && !this._matDown.IsDone)
            {
                return false;
            }
        }
        return true;
    }

    public override Texture2D GetHead()
    {
        if (!this.IsHeadLoad)
        {
            return null;
        }
        char[] separator = new char[] { '*' };
        string name = this._goodsInfo["icon"].ToString().Split(separator)[0];
        return (Texture2D) this._iconDown.ab.LoadAsset(name, typeof(Texture2D));
    }

    public override void LoadHead()
    {
        if (this._goodsInfo["icon"].ToString() != string.Empty)
        {
            char[] separator = new char[] { '*' };
            DownloadItem download = ResourceManager.GetDownload(this.AssetBunldePath + this._goodsInfo["icon"].ToString().Split(separator)[1]);
        }
    }

    protected override string AssetBunldePath
    {
        get
        {
            return string.Empty;
        }
    }

    public override bool IsHeadLoad
    {
        get
        {
            return ((this._iconDown != null) && this._iconDown.IsDone);
        }
    }
}

