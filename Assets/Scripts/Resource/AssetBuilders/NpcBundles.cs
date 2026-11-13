using Resource;
using System;
using System.Collections;
using UnityEngine;

public class NpcBundles : ActorBundle
{
    private DownloadItem _alphaDown;
    private Hashtable _configTable; //rolelist.json
    private Material _mat;
    private DownloadItem _meshDown;
    private DownloadItem _texDown;

    public NpcBundles(string config) : base(config)
    {
        this._configTable = MiniJSON.JsonDecode(config) as Hashtable;
        this._meshDown = ResourceManager.GetDownload(this.AssetBunldePath + "_" + this._configTable["assetname"].ToString() + ResourceManager.RES_EXT);
        this._texDown = ResourceManager.GetDownload(this.AssetBunldePath + "_materials_" + this._configTable["texturename"].ToString() + ResourceManager.RES_EXT);
        if (!string.IsNullOrEmpty(this._configTable["alphaname"].ToString()))
        {
            this._alphaDown = ResourceManager.GetDownload(this.AssetBunldePath + "_materials_" + this._configTable["alphaname"].ToString() + ResourceManager.RES_EXT);
        }
    }

    public override UnityEngine.Object _build()
    {
        if (!base.IsDone)
        {
            return null;
        }
        if (this._meshDown.hasError)
        {
            return null;
        }
        UnityEngine.Object original = this._meshDown.ab.LoadAsset(this._configTable["assetname"].ToString(), typeof(GameObject));
        base._animTable = (Hashtable) MiniJSON.JsonDecode(((StringHolder) this._meshDown.ab.LoadAsset("animstates", typeof(StringHolder))).content[0]);
        base._gameObject = (GameObject) UnityEngine.Object.Instantiate(original);
        Utility.CreatRagDoll(base._gameObject);
        base._gameObject.name = "npc base" + this._configTable["assetname"].ToString();
        this.InitCollider(base._gameObject);
        this.InitRigidbody(base._gameObject);
        if ((this._mat == null) && !this._texDown.hasError)
        {
            Texture2D texture = (Texture2D) this._texDown.ab.LoadAsset(this._configTable["texturename"].ToString(), typeof(Texture2D));
            Texture2D textured2 = null;
            if ((this._alphaDown != null) && !this._alphaDown.hasError)
            {
                textured2 = (Texture2D) this._alphaDown.ab.LoadAsset(this._configTable["alphaname"].ToString(), typeof(Texture2D));
            }
            this._mat = ResourceManager.CreateMaterial("Kunlun/RoleShader");
            Color color = new Color(0.588f, 0.588f, 0.588f, 1f);
            this._mat.SetColor("_Color", color);
            this._mat.SetTexture("_MainTex", texture);
            if (textured2 != null)
            {
                this._mat.SetTexture("_DecalTex", textured2);
            }
        }
        foreach (SkinnedMeshRenderer renderer in base._gameObject.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            renderer.material = this._mat;
            renderer.receiveShadows = false;
        }
        if (base._gameObject.GetComponent<Animation>() == null)
        {
            Animation animation = base._gameObject.AddComponent<Animation>();
        }
        base._gameObject.GetComponentInChildren<SkinnedMeshRenderer>().gameObject.AddComponent<CharacterAnimationControl>();
        return base._gameObject;
    }

    protected override bool CheckDone()
    {
        if (this._meshDown == null)
        {
            return false;
        }
        if (this._texDown == null)
        {
            return false;
        }
        if (!string.IsNullOrEmpty(this._configTable["alphaname"].ToString()) && (this._alphaDown == null))
        {
            return false;
        }
        if (!this._meshDown.IsDone)
        {
            return false;
        }
        if (!this._texDown.IsDone)
        {
            return false;
        }
        if (!string.IsNullOrEmpty(this._configTable["alphaname"].ToString()) && !this._alphaDown.IsDone)
        {
            return false;
        }
        return true;
    }

    public void InitCollider(GameObject go)
    {
        char[] separator = new char[] { '*' };
        string[] strArray = this._configTable["height"].ToString().Split(separator);
        Vector3 vector = new Vector3(float.Parse(strArray[1].ToString()) / 100f, float.Parse(strArray[2].ToString()) / 100f, float.Parse(strArray[0].ToString()) / 100f);
        BoxCollider component = go.GetComponent<BoxCollider>();
        if (component == null)
        {
            component = go.AddComponent<BoxCollider>();
        }
        component.size = vector;
        component.center = new Vector3(0f, vector.y / 2f, 0f);
    }

    public void InitRigidbody(GameObject go)
    {
        Rigidbody component = go.GetComponent<Rigidbody>();
        if (component == null)
        {
            component = go.AddComponent<Rigidbody>();
        }
        component.useGravity = false;
        component.isKinematic = true;
    }

    public override void ResetGameObject()
    {
        if (base._gameObject != null)
        {
            Utility.CreatRagDoll(base._gameObject);
        }
    }

    protected override string AssetBunldePath
    {
        get
        {
            return ("npc/" + this._configTable["assetname"].ToString());
        }
    }
}

