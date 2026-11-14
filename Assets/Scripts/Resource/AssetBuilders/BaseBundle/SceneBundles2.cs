using Resource;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SceneBundles2 : BaseBundles
{
    private Hashtable _configTable;
    private DownloadItem _depsDown;
    private List<DownloadItem> _downloadList;
    private DownloadItem _lightMapItem;
    private SceneLoadStatusInfo _loadStatusInfo;
    private DownloadItem _mainData; //.scene资源文件
    private byte[] _mapObs; //.shield资源文件.bytes生成
    private DownloadItem _obsDown; //.shield资源文件
    private Hashtable _renderSetting; //scene名.config下rendersetting文件
    private string _sceneID;
    public static bool enable_lightmaps = true;
    private string[] fileList; //scene名.config下filelist文件.
    public bool PostLoadComplete;
    public bool PostTerrainComplete;

    public SceneBundles2(string config) : base(config)
    {
        this._sceneID = config;
        this._configTable = Id2Config.GetSceneConfig(config);
        this._loadStatusInfo = new SceneLoadStatusInfo();
        this._loadStatusInfo.loadStatus = SceneLoadStatus.LoadStatus_Basic;
        this._loadStatusInfo.downloads = new List<DownloadItem>();
        string name = this.AssetBunldePath + ".config";
        this._depsDown = ResourceManager.GetDownload(name);
        this._depsDown.LoadCompletedEvent += new DownloadItem.LoadCompletedDelegate(this.OnConfigFileLoadOK);
        if (this.IsMainScene)
        {
            this._loadStatusInfo.fileCount = 1;
            this._loadStatusInfo.loadedCount = 0;
            this._loadStatusInfo.totleSize = this._depsDown.size;
            this._loadStatusInfo.downloads.Clear();
            this._loadStatusInfo.downloads.Add(this._depsDown);
        }
    }

    public override UnityEngine.Object _build()
    {
        throw new InvalidOperationException("Using LoadLevel");
    }

    protected override bool CheckDone()
    {
        return ((this._downloadList != null) && DownloadItem.IsAllDone(this._downloadList));
    }

    private void FixProblem()
    {
        foreach (UnityEngine.Object obj2 in UnityEngine.Object.FindObjectsOfType(typeof(Terrain)))
        {
            GameObject gameObject = ((Terrain) obj2).gameObject;
            Terrain component = gameObject.GetComponent<Terrain>();
            TerrainCollider collider = gameObject.GetComponent<TerrainCollider>();
            if ((component != null) || (collider != null))
            {
                TerrainData terrainData = collider.terrainData;
                terrainData.splatPrototypes = terrainData.splatPrototypes;
                terrainData.detailPrototypes = terrainData.detailPrototypes;
                collider.terrainData = terrainData;
                component.terrainData = terrainData;
                collider.terrainData.RefreshPrototypes();
                component.Flush();
            }
        }
        foreach (Rigidbody rigidbody in UnityEngine.Object.FindObjectsOfType(typeof(Rigidbody)))
        {
            if ((rigidbody.gameObject.layer == LayerMask.NameToLayer("Small_IgnoreRayCast")) || (rigidbody.gameObject.layer == LayerMask.NameToLayer("Small_Normal")))
            {
                rigidbody.useGravity = true;
            }
        }
    }

    public SceneLoadStatusInfo GetLoadStatusInfo()
    {
        return this._loadStatusInfo;
    }

    [DebuggerHidden]
    public IEnumerator LoadLevel()
    {
        return new _LoadLevel { __this = this };
    }

    private void OnConfigFileLoadOK(DownloadItem downloadItem)
    {
        this._downloadList = new List<DownloadItem>();
        if (this.IsMainScene)
        {
            string str = this.AssetBunldePath + ".shield";
            this._obsDown = ResourceManager.GetDownload(str);
            this._downloadList.Add(this._obsDown);
        }
        string name = this.AssetBunldePath + ".scene";
        this._mainData = ResourceManager.GetDownload(name);
        this._downloadList.Add(this._mainData);
        StringHolder holder = (StringHolder) downloadItem.ab.LoadAsset("filelist", typeof(StringHolder));
        this.fileList = holder.content;
        foreach (string str3 in this.fileList)
        {
            this._downloadList.Add(ResourceManager.GetDownload(str3));
        }
        StringHolder holder2 = (StringHolder) downloadItem.ab.LoadAsset("rendersetting", typeof(StringHolder));
        this._renderSetting = (Hashtable) MiniJSON.JsonDecode(holder2.content[0]);
        this._loadStatusInfo.loadStatus = SceneLoadStatus.LoadStatus_Terrain;
        this._loadStatusInfo.downloads = this._downloadList;
        this._loadStatusInfo.fileCount = 0;
        this._loadStatusInfo.totleSize = 0;
    }

    [DebuggerHidden]
    private IEnumerator SetLight()
    {
        return new _SetLight { __this = this };
    }

    private void SetRender()
    {
        if (this._renderSetting != null)
        {
            if (this._renderSetting.ContainsKey("fog"))
            {
                RenderSettings.fog = bool.Parse(this._renderSetting["fog"].ToString());
            }
            if (this._renderSetting.ContainsKey("fogColor"))
            {
                Hashtable hashtable = this._renderSetting["fogColor"] as Hashtable;
                if ((((hashtable != null) && hashtable.ContainsKey("r")) && (hashtable.ContainsKey("g") && hashtable.ContainsKey("b"))) && hashtable.ContainsKey("a"))
                {
                    RenderSettings.fogColor = new Color(float.Parse(hashtable["r"].ToString()), float.Parse(hashtable["g"].ToString()), float.Parse(hashtable["b"].ToString()), float.Parse(hashtable["a"].ToString()));
                }
            }
            if (this._renderSetting.ContainsKey("fogMode"))
            {
                RenderSettings.fogMode = (FogMode) int.Parse(this._renderSetting["fogMode"].ToString());
            }
            if (this._renderSetting.ContainsKey("fogDensity"))
            {
                RenderSettings.fogDensity = float.Parse(this._renderSetting["fogDensity"].ToString());
            }
            if (this._renderSetting.ContainsKey("fogStartDistance"))
            {
                RenderSettings.fogStartDistance = float.Parse(this._renderSetting["fogStartDistance"].ToString());
            }
            if (this._renderSetting.ContainsKey("fogEndDistance"))
            {
                RenderSettings.fogEndDistance = float.Parse(this._renderSetting["fogEndDistance"].ToString());
            }
            if (this._renderSetting.ContainsKey("ambientLight"))
            {
                Hashtable hashtable2 = this._renderSetting["ambientLight"] as Hashtable;
                if ((((hashtable2 != null) && hashtable2.ContainsKey("r")) && (hashtable2.ContainsKey("g") && hashtable2.ContainsKey("b"))) && hashtable2.ContainsKey("a"))
                {
                    RenderSettings.ambientLight = new Color(float.Parse(hashtable2["r"].ToString()), float.Parse(hashtable2["g"].ToString()), float.Parse(hashtable2["b"].ToString()), float.Parse(hashtable2["a"].ToString()));
                }
            }
            if (this._renderSetting.ContainsKey("haloStrength"))
            {
                RenderSettings.haloStrength = float.Parse(this._renderSetting["haloStrength"].ToString());
            }
            if (this._renderSetting.ContainsKey("flareStrength"))
            {
                RenderSettings.flareStrength = float.Parse(this._renderSetting["flareStrength"].ToString());
            }
        }
    }

    public void UpdateQuality()
    {
        CoroutineManager.StartCoroutine(this.SetLight(), true);
    }

    protected override string AssetBunldePath
    {
        get
        {
            return this._configTable["path"].ToString();
        }
    }

    protected bool IsMainScene
    {
        get
        {
            if (this._configTable.ContainsKey("main_scene"))
            {
                return bool.Parse(this._configTable["main_scene"].ToString());
            }
            return true;
        }
    }

    public byte[] MapObs
    {
        get
        {
            return this._mapObs;
        }
    }

    [CompilerGenerated] //类名"<LoadLevel>c__Iterator3F"模拟处理
    private sealed class _LoadLevel : IEnumerator, IDisposable, IEnumerator<object>
    {
        internal object _current;
        internal int _PC;
        internal SceneBundles2 __this;

        [DebuggerHidden]
        public void Dispose()
        {
            this._PC = -1;
        }

        public bool MoveNext()
        {
            uint num = (uint) this._PC;
            this._PC = -1;
            switch (num)
            {
                case 0:
                case 1:
                    if (!this.__this.IsDone)
                    {
                        this._current = null;
                        this._PC = 1;
                        goto Label_01C1;
                    }
                    if (this.__this.IsMainScene && (this.__this._mapObs == null))
                    {
                        this.__this._mapObs = this.__this._obsDown.www.bytes;
                    }
                    this.__this.PostLoadComplete = false;
                    this.__this.PostTerrainComplete = false;
                    this.__this._loadStatusInfo.downloads = null;
                    this.__this._loadStatusInfo.loadStatus = SceneLoadStatus.LoadStatus_LoadLevel;
                    this.__this._loadStatusInfo.fileCount = 0;
                    this.__this._loadStatusInfo.totleSize = 0;
                    Application.LoadLevelAdditiveAsync(this.__this._configTable["name"].ToString());
                    break;

                case 2:
                    break;

                default:
                    goto Label_01BF;
            }
            while (Application.isLoadingLevel)
            {
                this._current = null;
                this._PC = 2;
                goto Label_01C1;
            }
            this.__this.PostLoadComplete = true;
            this.__this.PostTerrainComplete = true;
            this.__this._loadStatusInfo.downloads = null;
            this.__this._loadStatusInfo.loadStatus = SceneLoadStatus.LoadStatus_Done;
            this.__this._loadStatusInfo.fileCount = 0;
            this.__this._loadStatusInfo.totleSize = 0;
            if (this.__this.IsMainScene)
            {
                this.__this.SetRender();
                this.__this.UpdateQuality();
            }
            this.__this.FixProblem();
            this._PC = -1;
        Label_01BF:
            return false;
        Label_01C1:
            return true;
        }

        [DebuggerHidden]
        public void Reset()
        {
            throw new NotSupportedException();
        }

        object IEnumerator<object>.Current
        {
            [DebuggerHidden]
            get
            {
                return this._current;
            }
        }

        object IEnumerator.Current
        {
            [DebuggerHidden]
            get
            {
                return this._current;
            }
        }
    }

    [CompilerGenerated] //类名"<SetLight>c__Iterator40"模拟处理
    private sealed class _SetLight : IEnumerator, IDisposable, IEnumerator<object>
    {
        internal object _current;
        internal int _PC;
        internal UnityEngine.Object[] _engineObjs;
        internal int _i;
        internal UnityEngine.Object[] _engineObjs1;
        internal int _i2;
        internal UnityEngine.Object _lightItem;
        internal string _lightmapAssetFile;
        internal LightmapData _lightmapdata;
        internal List<LightmapData> _lightmapdatas;
        internal UnityEngine.Object[] _lightmapstextures;
        internal SceneBundles2 __this;
        internal Exception _err;
        internal Light _light;
        internal UnityEngine.Object[] _lights;
        internal GameObject _goObj;
        internal bool _use_light;
        internal bool _use_lightmaps;

        [DebuggerHidden]
        public void Dispose()
        {
            this._PC = -1;
        }

        public bool MoveNext()
        {
            uint num = (uint) this._PC;
            this._PC = -1;
            switch (num)
            {
                case 0:
                    this._use_light = QualitySettings.GetQualityLevel() > SceneBuilder.LightLevel;
                    this._use_lightmaps = !this._use_light && SceneBundles2.enable_lightmaps;
                    Debugging.Log(string.Format("SetLight, use_light:{0}, use_lightmap:{1}", this._use_light, this._use_lightmaps), 0);
                    this._lights = UnityEngine.Object.FindObjectsOfType(typeof(Light));
                    this._engineObjs = this._lights;
                    this._i = 0;
                    while (this._i < this._engineObjs.Length)
                    {
                        this._light = (Light) this._engineObjs[this._i];
                        this._goObj = this._light.gameObject;
                        //this._goObj.SetActiveRecursively(this._use_light);
                        this._goObj.SetActive(this._use_light);
                        this._i++;
                    }
                    if (!this.__this.IsMainScene)
                    {
                        goto Label_02F6;
                    }
                    if (!this._use_lightmaps)
                    {
                        LightmapSettings.lightmaps = new LightmapData[0];
                        goto Label_02EF;
                    }
                    if (this.__this._lightMapItem == null)
                    {
                        this._lightmapAssetFile = this.__this.AssetBunldePath + ".lightmap";
                        this.__this._lightMapItem = ResourceManager.GetDownload(this._lightmapAssetFile);
                    }
                    break;

                case 1:
                    break;

                default:
                    goto Label_02F6;
            }
            while (!this.__this._lightMapItem.IsDone)
            {
                this._current = new WaitForSeconds(0.5f);
                this._PC = 1;
                return true;
            }
            try
            {
                if (!this.__this._lightMapItem.hasError)
                {
                    this._lightmapstextures = this.__this._lightMapItem.ab.ContentAssets();
                    this._lightmapdatas = new List<LightmapData>();
                    this._engineObjs1 = this._lightmapstextures;
                    this._i2 = 0;
                    while (this._i2 < this._engineObjs1.Length)
                    {
                        this._lightItem = this._engineObjs1[this._i2];
                        this._lightmapdata = new LightmapData();
                        this._lightmapdata.lightmapColor = (Texture2D) this._lightItem;
                        this._lightmapdatas.Add(this._lightmapdata);
                        this._i2++;
                    }
                    LightmapSettings.lightmaps = this._lightmapdatas.ToArray();
                }
                else
                {
                    UnityEngine.Debug.LogError("SceneAsset:SetLight, Download lightmap file error: " + this.__this._lightMapItem.www.error);
                }
            }
            catch (Exception exception)
            {
                this._err = exception;
                UnityEngine.Debug.LogError(this._err.Message + "\n" + this._err.Source + "\n" + this._err.StackTrace);
            }
        Label_02EF:
            this._PC = -1;
        Label_02F6:
            return false;
        }

        [DebuggerHidden]
        public void Reset()
        {
            throw new NotSupportedException();
        }

        object IEnumerator<object>.Current
        {
            [DebuggerHidden]
            get
            {
                return this._current;
            }
        }

        object IEnumerator.Current
        {
            [DebuggerHidden]
            get
            {
                return this._current;
            }
        }
    }
}

