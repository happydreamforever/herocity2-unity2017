using Resource;
using System;
using System.Collections;
using UnityEngine;

public class FlagBundles : BaseBundles
{
    private Hashtable _configTable;
    private DownloadItem _flagDown;
    private DownloadItem _flagTextures;

    public FlagBundles(string config) : base(config)
    {
        base._configString = config;
        this._configTable = (Hashtable) MiniJSON.JsonDecode(config);
        this._flagDown = ResourceManager.GetDownload(this.AssetBunldePath + "907" + ResourceManager.RES_EXT);
        this._flagTextures = ResourceManager.GetDownload(this.AssetBunldePath + "/907_textures" + ResourceManager.RES_EXT);
    }

    public override UnityEngine.Object _build()
    {
        if (!base.IsDone)
        {
            return null;
        }
        base._gameObject = (GameObject) UnityEngine.Object.Instantiate(this._flagDown.ab.MainAsset());
        Material material = ResourceManager.CreateMaterial("Kunlun/FlagShader");
        material.SetTexture("_MainTex", (Texture2D) this._flagTextures.ab.LoadAsset("907"));
        if (int.Parse(this._configTable["tex"].ToString()) >= 0)
        {
            string s = int.Parse(this._configTable["tex"].ToString()).ToString();
            if (int.Parse(s) < 10)
            {
                s = "0" + s;
            }
            material.SetTexture("_SecTex", (Texture2D) this._flagTextures.ab.LoadAsset("907_" + s));
            if (this._flagTextures.ab.LoadAsset("907_" + s + "_A") != null)
            {
                material.SetTexture("_Decal2Tex", (Texture2D) this._flagTextures.ab.LoadAsset("907_" + s + "_A"));
            }
        }
        material.SetTexture("_DecalTex", (Texture2D) this._flagTextures.ab.LoadAsset("907_A"));
        material.SetColor("_MaskColor", this.PictureAndFlagColor(int.Parse(this._configTable["c3"].ToString())));
        material.SetColor("_MaskColor2", this.JobColor(int.Parse(this._configTable["c2"].ToString())));
        material.SetColor("_MaskColor3", this.PictureAndFlagColor(int.Parse(this._configTable["c1"].ToString())));
        base._gameObject.GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial = material;
        base._gameObject.name = "GoodsAssets_GangFlag";
        Transform[] componentsInChildren = base._gameObject.GetComponentsInChildren<Transform>();
        int num = LayerMask.NameToLayer("Player");
        foreach (Transform transform in componentsInChildren)
        {
            GameObject gameObject = transform.gameObject;
            if (gameObject.layer != num)
            {
                gameObject.layer = num;
            }
        }
        base._gameObject.GetComponent<Animation>()["idle_copy"].wrapMode = WrapMode.Loop;
        base._gameObject.GetComponent<Animation>().Play("idle_copy");
        Animation component = base._gameObject.GetComponent<Animation>();
        base._gameObject.GetComponentInChildren<SkinnedMeshRenderer>().gameObject.AddComponent<CharacterAnimationControl>();
        return base._gameObject;
    }

    protected override bool CheckDone()
    {
        return (((this._flagDown != null) && this._flagDown.IsDone) && ((this._flagTextures != null) && this._flagTextures.IsDone));
    }

    private Color JobColor(int job)
    {
        switch (job)
        {
            case 1:
                return Color.white;

            case 2:
                return Color.white;

            case 3:
                return (Color) new Color32(0x4a, 0x3b, 0xb7, 0xff);

            case 4:
                return (Color) new Color32(0xff, 0xff, 0, 0xff);
        }
        return Color.white;
    }

    private Color PictureAndFlagColor(int index)
    {
        switch (index)
        {
            case 1:
                return Color.yellow;

            case 2:
                return new Color(0.9254902f, 0.5176471f, 0f);

            case 3:
                return new Color(0.8588235f, 0.07450981f, 0.0627451f);

            case 4:
                return new Color(0.7529412f, 0.282353f, 0.6784314f);

            case 5:
                return new Color(0.2901961f, 0.2313726f, 0.7215686f);

            case 6:
                return new Color(0f, 0.5960785f, 0.9137255f);

            case 7:
                return new Color(0.5921569f, 0.7803922f, 0f);

            case 8:
                return Color.black;
        }
        Debug.LogError("Invalid guild flag color index" + index);
        return Color.white;
    }

    protected override string AssetBunldePath
    {
        get
        {
            return "SingleObj/";
        }
    }
}

