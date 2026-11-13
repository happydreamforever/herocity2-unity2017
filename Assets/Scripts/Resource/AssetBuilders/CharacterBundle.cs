using Resource;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterBundle : ActorBundle
{
    private Hashtable _configTable;
    private bool _isCreateMats;
    private Material _mat;
    private List<DownloadItem> alphaDownList;
    private DownloadItem characterBaseDown;
    private List<Material> materials;
    private List<DownloadItem> meshDownList;
    private ArrayList part_arr;
    private List<DownloadItem> texDownList;

    public CharacterBundle(string config)
        : base(config)
    {
        this.meshDownList = new List<DownloadItem>();
        this.texDownList = new List<DownloadItem>();
        this.alphaDownList = new List<DownloadItem>();
        this._configTable = (Hashtable) MiniJSON.JsonDecode(config);
        this.part_arr = (ArrayList) this._configTable["part_arr"];
        this.characterBaseDown = ResourceManager.GetDownload(this.AssetBunldePath + "_characterbase" + ResourceManager.RES_EXT);
        for (int i = 0; i < 4; i++)
        {
            if (!string.IsNullOrEmpty(this.part_arr[i].ToString()))
            {
                DownloadItem download = ResourceManager.GetDownload(this.AssetBunldePath + "_" + this.part_arr[i].ToString() + ResourceManager.RES_EXT);
                this.meshDownList.Add(download);
                download = ResourceManager.GetDownload(this.AssetBunldePath + "_materials_" + this.part_arr[i].ToString() + "_01" + ResourceManager.RES_EXT);
                this.texDownList.Add(download);
                download = ResourceManager.GetDownload(this.AssetBunldePath + "_materials_" + this.part_arr[i].ToString() + "_A" + ResourceManager.RES_EXT);
                this.alphaDownList.Add(download);
            }
        }
    }

    public override UnityEngine.Object _build()
    {
        if (!base.IsDone)
        {
            return null;
        }
        if (this.characterBaseDown.hasError)
        {
            Debug.LogError(this.characterBaseDown.www.error);
            return null;
        }
        return this.BuildSimple();
    }

    private GameObject BuildSimple()
    {
        UnityEngine.Object original = this.characterBaseDown.ab.LoadAsset("characterbase", typeof(UnityEngine.Object));
        if (base._animTable == null)
        {
            base._animTable = (Hashtable) MiniJSON.JsonDecode(((StringHolder) this.characterBaseDown.ab.LoadAsset("animstates", typeof(StringHolder))).content[0]);
        }
        base._gameObject = (GameObject) UnityEngine.Object.Instantiate(original);
        base._gameObject.name = "CharacterBase";
        List<CombineInstance> list = new List<CombineInstance>();
        List<Transform> list2 = new List<Transform>();
        List<SkinnedMeshRenderer> list3 = new List<SkinnedMeshRenderer>();
        List<string[]> list4 = new List<string[]>();
        Transform[] componentsInChildren = base._gameObject.GetComponentsInChildren<Transform>();
        if ((this.materials == null) || (this.materials.Count < 3))
        {
            this.materials = new List<Material>();
            this._isCreateMats = false;
        }
        for (int i = 0; i < this.meshDownList.Count; i++)
        {
            GameObject obj3 = (GameObject) UnityEngine.Object.Instantiate(this.meshDownList[i].ab.LoadAsset("rendererobject", typeof(GameObject)), new Vector3(0f, -1000f, 0f), new Quaternion(0f, 0f, 0f, 0f));
            string[] content = ((StringHolder) this.meshDownList[i].ab.LoadAsset("bonenames", typeof(StringHolder))).content;
            list3.Add(obj3.GetComponent<SkinnedMeshRenderer>());
            list4.Add(content);
            if (!this._isCreateMats)
            {
                Texture2D texture = this.texDownList[i].ab.MainAsset() as Texture2D;
                Texture2D textured2 = this.alphaDownList[i].ab.MainAsset() as Texture2D;
                Material item = ResourceManager.CreateMaterial("Kunlun/RoleShader");
                Color color = new Color(0.588f, 0.588f, 0.588f, 1f);
                item.SetColor("_Color", color);
                item.SetColor("_MaskColor3", Utility.HairColorList[base.ColorID]);
                item.SetTexture("_MainTex", texture);
                item.SetTexture("_DecalTex", textured2);
                if (QualitySettings.GetQualityLevel() > Utility.LightLevel)
                {
                    item.SetFloat("_EmissionLM", Utility.SelfEmisionNumHighQuality);
                }
                else
                {
                    item.SetFloat("_EmissionLM", Utility.SelfEmisionNum);
                }
                this.materials.Add(item);
            }
        }
        this._isCreateMats = true;
        int num2 = 0;
        for (int j = 0; j < list3.Count; j++)
        {
            SkinnedMeshRenderer renderer = list3[j];
            CombineInstance instance = new CombineInstance {
                mesh = renderer.sharedMesh
            };
            list.Add(instance);
            num2++;
            foreach (string str in list4[j])
            {
                foreach (Transform transform in componentsInChildren)
                {
                    if (transform.name == str)
                    {
                        list2.Add(transform);
                        break;
                    }
                }
            }
            UnityEngine.Object.Destroy(list3[j].gameObject);
            list3[j] = null;
        }
        list3.Clear();
        list3 = null;
        if (list.Count > 0)
        {
            SkinnedMeshRenderer component = base._gameObject.GetComponent<SkinnedMeshRenderer>();
            component.sharedMesh = new Mesh();
            component.receiveShadows = false;
            component.sharedMesh.CombineMeshes(list.ToArray(), false, false);
            component.sharedMaterials = this.materials.ToArray();
            component.bones = list2.ToArray();
            if (base._gameObject.GetComponent<BoxCollider>() == null)
            {
                BoxCollider collider = base._gameObject.AddComponent<BoxCollider>();
            }
            Rigidbody rigidbody = base._gameObject.GetComponent<Rigidbody>();
            if (rigidbody == null)
            {
                rigidbody = base._gameObject.AddComponent<Rigidbody>();
            }
            rigidbody.useGravity = false;
            rigidbody.isKinematic = true;
            if (base._gameObject.GetComponent<Animation>() == null)
            {
                Animation animation = base._gameObject.AddComponent<Animation>();
            }
            base._gameObject.AddComponent<CharacterAnimationControl>();
        }
        return base._gameObject;
    }

    private GameObject BuildWithCombine()
    {
        UnityEngine.Object original = this.characterBaseDown.ab.LoadAsset("characterbase", typeof(UnityEngine.Object));
        if (base._animTable == null)
        {
            base._animTable = (Hashtable) MiniJSON.JsonDecode(((StringHolder) this.characterBaseDown.ab.LoadAsset("animstates", typeof(StringHolder))).content[0]);
        }
        base._gameObject = (GameObject) UnityEngine.Object.Instantiate(original);
        base._gameObject.name = "CharacterBase";
        List<CombineInstance> list = new List<CombineInstance>();
        List<Transform> list2 = new List<Transform>();
        List<Texture2D> list3 = new List<Texture2D>();
        List<Texture2D> list4 = new List<Texture2D>();
        List<SkinnedMeshRenderer> list5 = new List<SkinnedMeshRenderer>();
        List<string[]> list6 = new List<string[]>();
        Transform[] componentsInChildren = base._gameObject.GetComponentsInChildren<Transform>();
        for (int i = 0; i < this.meshDownList.Count; i++)
        {
            GameObject obj3 = (GameObject) UnityEngine.Object.Instantiate(this.meshDownList[i].ab.LoadAsset("rendererobject", typeof(GameObject)), new Vector3(0f, -1000f, 0f), new Quaternion(0f, 0f, 0f, 0f));
            string[] content = ((StringHolder) this.meshDownList[i].ab.LoadAsset("bonenames", typeof(StringHolder))).content;
            Texture2D item = this.texDownList[i].ab.MainAsset() as Texture2D;
            Texture2D textured2 = this.alphaDownList[i].ab.MainAsset() as Texture2D;
            list5.Add(obj3.GetComponent<SkinnedMeshRenderer>());
            list6.Add(content);
            list4.Add(textured2);
            list3.Add(item);
            obj3 = null;
            item = null;
            textured2 = null;
        }
        int[] numArray = new int[list5.Count];
        int index = 0;
        for (int j = 0; j < list5.Count; j++)
        {
            SkinnedMeshRenderer renderer = list5[j];
            CombineInstance instance = new CombineInstance {
                mesh = renderer.sharedMesh
            };
            list.Add(instance);
            numArray[index] = instance.mesh.vertexCount;
            index++;
            foreach (string str in list6[j])
            {
                foreach (Transform transform in componentsInChildren)
                {
                    if (transform.name == str)
                    {
                        list2.Add(transform);
                        break;
                    }
                }
            }
            UnityEngine.Object.Destroy(list5[j].gameObject);
            list5[j] = null;
        }
        list5.Clear();
        list5 = null;
        if (list.Count > 0)
        {
            SkinnedMeshRenderer component = base._gameObject.GetComponent<SkinnedMeshRenderer>();
            component.sharedMesh = new Mesh();
            component.sharedMesh.CombineMeshes(list.ToArray(), true, false);
            Texture2D textured3 = ResourceManager.CreateTexture2D(0x80, 0x80);
            Texture2D texture = ResourceManager.CreateTexture2D(0x80, 0x80);
            Rect[] rectArray = textured3.PackTextures(list3.ToArray(), 0);
            Texture2D textured5 = ResourceManager.CreateTexture2D(textured3.width, textured3.height, TextureFormat.ARGB32, true);
            Color32[] colors = textured3.GetPixels32();
            textured5.SetPixels32(colors);
            textured5.mipMapBias = -1f;
            textured5.anisoLevel = 6;
            textured5.Apply();
            ResourceManager.DestroyObject(textured3);
            texture.PackTextures(list4.ToArray(), 0);
            Vector2[] uv = component.sharedMesh.uv;
            Vector2[] vectorArray2 = new Vector2[uv.Length];
            int num6 = 0;
            int num7 = 0;
            for (int k = 0; k < vectorArray2.Length; k++)
            {
                if (k >= (numArray[num6] + num7))
                {
                    num7 += numArray[num6];
                    num6++;
                }
                vectorArray2[k].x = Mathf.Lerp(rectArray[num6].xMin, rectArray[num6].xMax, uv[k].x);
                vectorArray2[k].y = Mathf.Lerp(rectArray[num6].yMin, rectArray[num6].yMax, uv[k].y);
            }
            this._mat = ResourceManager.CreateMaterial("Kunlun/RoleShader");
            Color color = new Color(0.588f, 0.588f, 0.588f, 1f);
            this._mat.SetColor("_Color", color);
            this._mat.SetColor("_MaskColor3", Utility.HairColorList[base.ColorID]);
            this._mat.SetTexture("_MainTex", textured5);
            this._mat.SetTexture("_DecalTex", texture);
            if (QualitySettings.GetQualityLevel() > Utility.LightLevel)
            {
                this._mat.SetFloat("_EmissionLM", Utility.SelfEmisionNumHighQuality);
            }
            else
            {
                this._mat.SetFloat("_EmissionLM", Utility.SelfEmisionNum);
            }
            component.sharedMesh.uv = vectorArray2;
            component.sharedMaterial = this._mat;
            component.bones = list2.ToArray();
            if (base._gameObject.GetComponent<BoxCollider>() == null)
            {
                BoxCollider collider = base._gameObject.AddComponent<BoxCollider>();
            }
            Rigidbody rigidbody = base._gameObject.GetComponent<Rigidbody>();
            if (rigidbody == null)
            {
                rigidbody = base._gameObject.AddComponent<Rigidbody>();
            }
            rigidbody.useGravity = false;
            rigidbody.isKinematic = true;
            if (base._gameObject.GetComponent<Animation>() == null)
            {
                Animation animation = base._gameObject.AddComponent<Animation>();
            }
            base._gameObject.AddComponent<CharacterAnimationControl>();
        }
        return base._gameObject;
    }

    protected override bool CheckDone()
    {
        if ((this.characterBaseDown == null) || !this.characterBaseDown.IsDone)
        {
            return false;
        }
        return ((this.isDownlistOK(this.meshDownList) && this.isDownlistOK(this.texDownList)) && this.isDownlistOK(this.alphaDownList));
    }

    private bool isDownlistOK(List<DownloadItem> list)
    {
        if (list.Count == 0)
        {
            return false;
        }
        foreach (DownloadItem item in list)
        {
            if (!item.IsDone)
            {
                return false;
            }
            if (item.hasError)
            {
                return false;
            }
        }
        return true;
    }

    public override void SetColor(int colorID)
    {
    }

    protected override string AssetBunldePath
    {
        get
        {
            return ("role/" + this._configTable["gender"].ToString());
        }
    }

    private bool IsHasCloak
    {
        get
        {
            if (string.IsNullOrEmpty(this.part_arr[3].ToString()))
            {
                return false;
            }
            return true;
        }
    }
}

