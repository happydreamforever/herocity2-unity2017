using System;
using UnityEngine;
using System.IO;

public class FogOfWar : FogOfWarBase
{
    private Texture2D _fowTexture;
    public TextureFormat FOWTextureFormat = TextureFormat.Alpha8;
    public bool SmoothTexture = true;

    public override void Deserialize(byte[] data)
    {
        base.Deserialize(data);
        if (data == null)
        {
            bool tmp = SmoothTexture;
            SmoothTexture = false;
            this.UpdateTexture(0, 0, base.Width, base.Height);
            SmoothTexture = tmp;
        }
        else
        {
            this.UpdateTexture(0, 0, base.Width, base.Height);
        }
    }

    protected override void Init()
    {
        base.Init();
        bool tmp = SmoothTexture;
        SmoothTexture = false;
        this.UpdateTexture(0, 0, base.Width, base.Height);
        SmoothTexture = tmp;
    }

    public override void PostCircle(Vector2 center, int radius)
    {
        base.PostCircle(center, radius);
        //
        int beginX = base.InWidth((int)(center.x * this.Width) - radius);
        int beginY = base.InHeight((int)(center.y * this.Height) - radius);
        int num3 = radius * 2;
        this.UpdateTexture(beginX, beginY, ((beginX + num3) < base.Width) ? num3 : ((base.Width - beginX) - 1), ((beginY + num3) < base.Height) ? num3 : ((base.Height - beginY) - 1));
    }

    protected override void Start()
    {
        this._fowTexture = new Texture2D(base.Width, base.Height, this.FOWTextureFormat, false);
        this._fowTexture.filterMode = FilterMode.Bilinear;
        this._fowTexture.hideFlags = HideFlags.HideAndDontSave;
        Shader.SetGlobalTexture("_FogTex", this._fowTexture);
        //Shader.SetGlobalTexture("_MainTex", this._fowTexture);
        base.Start();
    }

    public void UpdateTexture(int beginX, int beginY, int width, int height)
    {
        //Debug.Log("beginX = " + beginX + ", beginY = " + beginY + ",width = " + width + ",height = " + height);
        if (this.SmoothTexture)
        {
            this.UpdateTextureSmooth(beginX, beginY, width, height);
        }
        else
        {
            Color[] colors = this._fowTexture.GetPixels(beginX, beginY, width, height);
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    colors[j + (i * width)] = (this.GetLogicPixel(beginX + j, beginY + i) != 1) ? base.maskColor : base.fillColor;//this.GetSmoothedPixel(beginX + j, beginY + i);//
                    //if(this.GetLogicPixel(beginX + j, beginY + i) == 1) 
                    //    Debug.Log("x:" + j + ", y:" + i);
                }
            }
            this._fowTexture.SetPixels(beginX, beginY, width, height, colors);
            this._fowTexture.Apply();
            //File.WriteAllBytes("Assets/texture.png", this._fowTexture.EncodeToPNG());
            //AssetDatabase.Refresh();
        }
    }

    public void UpdateTextureSmooth(int beginX, int beginY, int width, int height)
    {
        int x = (beginX <= 1) ? 1 : (beginX - 1);
        int blockWidth = Mathf.Clamp(width + 2, 0, (base.Width - x) - 2);
        int y = (beginY <= 1) ? 1 : (beginY - 1);
        int blockHeight = Mathf.Clamp(height + 2, 0, (base.Height - y) - 2);
        Color[] colors = this._fowTexture.GetPixels(x, y, blockWidth, blockHeight);
        for (int i = 0; i < blockHeight; i++)
        {
            for (int j = 0; j < blockWidth; j++)
            {
                colors[j + (i * blockWidth)] = this.GetSmoothedPixel2(x + j, y + i);//this.GetSmoothedPixel(x + j, y + i, 5);//this.GetSmoothedPixel2(x + j, y + i);
            }
        }
        this._fowTexture.SetPixels(x, y, blockWidth, blockHeight, colors);
        this._fowTexture.Apply();
        //File.WriteAllBytes("Assets/texture.png", this._fowTexture.EncodeToPNG());
        ///AssetDatabase.CreateAsset(this._fowTexture, "Assets/texture.png");
        //AssetDatabase.Refresh();
    }

    public Texture2D fogTexture
    {
        get
        {
            return this._fowTexture;
        }
        private set
        {
        }
    }

    /// <summary>
    /// 检测某点是否探测过
    /// </summary>
    /// <param name="point">归一到（0,1）区间的点</param>
    /// <returns></returns>
    public bool IsExplored(Vector2 point, bool smooth = false)
    {
        int x = base.InWidth((int)(point.x * this.Width));
        int y = base.InHeight((int)(point.y * this.Height));
        if (smooth)
            return IsExploredSmooth(x, y);
        else
            return IsExplored(x, y);
    }

    public bool IsExplored(int x, int y)
    {
        if (this._FOWData == null)
            return false;
        x = Mathf.Clamp(x, 0, this.Width - 1);
        y = Mathf.Clamp(y, 0, this.Height - 1);
        return this._FOWData[x, y] == 0 ? false : true;
    }

    public bool IsExploredSmooth(int x, int y)
    {
        if (this._FOWData == null)
            return false;
        x = Mathf.Clamp(x, 0, this.Width - 1);
        y = Mathf.Clamp(y, 0, this.Height - 1);
        int sum = 0;
        int tmpX = x;
        int tmpY = y;
        for (int i = -1; i < 2; i++)
        {
            for (int j = -1; j < 2; j++)
            {
                tmpX = Mathf.Clamp(x + i, 0, this.Width - 1);
                tmpY = Mathf.Clamp(y + j, 0, this.Height - 1);
                sum += this._FOWData[tmpX, tmpY];
            }
        }
        return sum == 0 ? false : true;
    }


    void OnApplicationQuit()
    {
        Debug.Log("FogOfWar - ApplicationQuit");
        StorageFoWData.Write(StorageFoWData.saveFileName + RoleInfo.roleId, this.Serialize());

    }
}

