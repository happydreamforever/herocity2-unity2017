using System;
using UnityEngine;

public class FogOfWarRT : FogOfWarBase
{
    private Material _blurMaterial;
    private static RenderTexture _bufferTexture;
    private Transform _dotTransform;
    private MeshFilter _filter;
    private static RenderTexture _fowTexture;
    private Mesh _quad;
    private Camera _renderCamera;
    private MeshRenderer _renderer;
    public RenderTextureFormat fowTextureFormat;
    public int TextureScale = 1;
    public int workingLayer;

    private void Awake()
    {
        GameObject obj2 = new GameObject("FoW_Sattelite") {
            transform = { parent = base.gameObject.transform }
        };
        this._dotTransform = obj2.transform;
        this._dotTransform.gameObject.layer = this.workingLayer;
        this._filter = this._dotTransform.gameObject.AddComponent<MeshFilter>();
        this._renderer = this._dotTransform.gameObject.AddComponent<MeshRenderer>();
        this.TextureScale = Mathf.Clamp(this.TextureScale, 1, 4);
    }

    protected void BlurRenderTexture(RenderTexture source, RenderTexture destination)
    {
        RenderTexture dest = RenderTexture.GetTemporary(source.width / 2, source.height / 2, 0, RenderTextureFormat.ARGB32);
        RenderTexture texture2 = RenderTexture.GetTemporary(source.width / 2, source.height / 2, 0, RenderTextureFormat.ARGB32);
        texture2.filterMode = FilterMode.Trilinear;
        int blurPass = 0;//App.Instance().quality.BlurPass;
        this._blurMaterial.SetVector("offsets", new Vector4(1f, 0f, 0f, 0f));
        Graphics.Blit(source, dest, this._blurMaterial, blurPass);
        this._blurMaterial.SetVector("offsets", new Vector4(0f, 1f, 0f, 0f));
        Graphics.Blit(dest, texture2, this._blurMaterial, blurPass);
        Graphics.Blit(texture2, destination);
        RenderTexture.ReleaseTemporary(dest);
        RenderTexture.ReleaseTemporary(texture2);
    }

    public override void Deserialize(byte[] data)
    {
        base.Deserialize(data);
        this.DeserializeTexture();
    }

    private void DeserializeTexture()
    {
        Texture2D source = new Texture2D(this.TexWidth, this.TexHeight, TextureFormat.Alpha8, false);
        Color[] colors = new Color[this.TexWidth * this.TexHeight];
        for (int i = 0; i < this.TexHeight; i++)
        {
            for (int j = 0; j < this.TexWidth; j++)
            {
                colors[j + (i * this.TexWidth)] = this.GetPixel(j / this.TextureScale, i / this.TextureScale);
            }
        }
        source.SetPixels(colors);
        source.Apply();
        Graphics.Blit(source, _bufferTexture);
        this.BlurRenderTexture(_bufferTexture, _fowTexture);
        UnityEngine.Object.Destroy(source);
    }

    private int GetNearestMaskSize(int size)
    {
        int num = 0;
        int num2 = 0x7fffffff;
        for (int i = 0; i < base.maskSizes.Length; i++)
        {
            int num4 = Mathf.Abs((int) (base.maskSizes[i] - size));
            if (num4 < num2)
            {
                num2 = num4;
                num = base.maskSizes[i];
            }
        }
        return num;
    }

    protected override Color GetSmoothedPixel(int x, int y)
    {
        return base.GetSmoothedPixel(x / this.TextureScale, y / this.TextureScale);
    }

    protected override void Init()
    {
        base.Init();
        this.InitRenderTextures();
        this.InitCamera();
        this.InitMesh();
        this.InitMaterial();
    }

    protected void InitCamera()
    {
        this._renderCamera = base.gameObject.AddComponent<Camera>();
        this._renderCamera.orthographic = true;
        this._renderCamera.aspect = base.Width / base.Height;
        this._renderCamera.orthographicSize = base.Height;
        this._renderCamera.cullingMask = ((int) 1) << this.workingLayer;
        this._renderCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
        this._renderCamera.targetTexture = _bufferTexture;
        this._renderCamera.clearFlags = CameraClearFlags.Nothing;
        this._renderCamera.enabled = false;
    }

    protected void InitMaterial()
    {
        this._renderer.materials = new Material[] { new Material(Shader.Find("Custom/FoWPostCircle")) };
        this._blurMaterial = new Material(Shader.Find("Custom/TextureBlur"));
    }

    protected void InitMesh()
    {
        this._quad = new Mesh();
        this._quad.hideFlags = HideFlags.HideAndDontSave;
        this._quad.vertices = new Vector3[] { new Vector3(-1f, -1f, 1f), new Vector3(1f, -1f, 1f), new Vector3(-1f, 1f, 1f), new Vector3(1f, 1f, 1f) };
        this._quad.uv = new Vector2[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) };
        this._quad.triangles = new int[] { 0, 2, 1, 1, 2, 3 };
        this._filter.mesh = this._quad;
    }

    protected void InitRenderTextures()
    {
        if (_bufferTexture != null)
        {
            _bufferTexture.Release();
            UnityEngine.Object.Destroy(_bufferTexture);
            _bufferTexture = null;
        }
        _bufferTexture = new RenderTexture(this.TexWidth, this.TexHeight, 0, this.fowTextureFormat, RenderTextureReadWrite.Default);
        _bufferTexture.name = "FOW texture buffer";
        _bufferTexture.useMipMap = false;
        _bufferTexture.hideFlags = HideFlags.HideAndDontSave;
        _bufferTexture.filterMode = FilterMode.Bilinear;
        _bufferTexture.Create();
        RenderTexture.active = _bufferTexture;
        GL.Viewport(new Rect(0f, 0f, (float) _bufferTexture.width, (float) _bufferTexture.height));
        GL.Clear(false, true, new Color(0f, 0f, 0f, 0f));
        if (_fowTexture != null)
        {
            _fowTexture.Release();
            UnityEngine.Object.Destroy(_fowTexture);
            _fowTexture = null;
        }
        _fowTexture = new RenderTexture(this.TexWidth, this.TexHeight, 0, this.fowTextureFormat, RenderTextureReadWrite.Default);
        _fowTexture.name = "FOW texture";
        _fowTexture.useMipMap = false;
        _fowTexture.hideFlags = HideFlags.HideAndDontSave;
        _fowTexture.filterMode = FilterMode.Bilinear;
        _fowTexture.Create();
        _fowTexture.SetGlobalShaderProperty("_FogTex");
        RenderTexture.active = _fowTexture;
        GL.Viewport(new Rect(0f, 0f, (float) _fowTexture.width, (float) _fowTexture.height));
        GL.Clear(false, true, new Color(0f, 0f, 0f, 0f));
        RenderTexture.active = null;
    }

    private void OnDestroy()
    {
        if (_fowTexture != null)
        {
            _fowTexture.Release();
            UnityEngine.Object.Destroy(_fowTexture);
            Debug.Log("Destroying _fowTexture");
            _fowTexture = null;
        }
        if (_bufferTexture != null)
        {
            _bufferTexture.Release();
            UnityEngine.Object.Destroy(_bufferTexture);
            Debug.Log("Destroying _bufferTexture");
            _bufferTexture = null;
        }
    }

    public override void PostCircle(Vector2 center, int radius)
    {
        Debug.Log("FogOfWarRT - PostCircle");
        base.PostCircle(center, radius);
        this.RenderMark(center, (float) radius);
    }

    public override void PostCircle(Vector2 center, float radius)
    {
        base.PostCircle(center, (int) radius);
        this.RenderMark(center, radius);
    }

    private void RenderMark(Vector2 center, float radius)
    {
        this._dotTransform.position = new Vector3(((center.x - 0.5f) * base.Width) * 2f, ((center.y - 0.5f) * base.Height) * 2f, 1f);
        float x = (radius * this.TextureScale) / 2f;
        this._dotTransform.localScale = new Vector3(x, x, x);
        this._renderCamera.Render();
        this.BlurRenderTexture(_bufferTexture, _fowTexture);
    }

    public override int TexHeight
    {
        get
        {
            return (base.Height * this.TextureScale);
        }
        set
        {
            base.Height = value / this.TextureScale;
        }
    }

    public override int TexWidth
    {
        get
        {
            return (base.Width * this.TextureScale);
        }
        set
        {
            base.Width = value / this.TextureScale;
        }
    }
}

