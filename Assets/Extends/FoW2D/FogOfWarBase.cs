using System;
using UnityEngine;

public abstract class FogOfWarBase : MonoBehaviour
{
    //迷雾数据，二维数组（2D图） 0为未探测，1为已探测
    protected byte[,] _FOWData;
    //填充颜色
    public Color fillColor = new Color(0f, 0f, 0f, 1f);
    //填充尺寸
    public Vector4 fillDimentions = new Vector4(5f, 5f, 0f, 0f);
    //填充纹理
    public Texture2D fillTexture;
    //场景尺寸，这里一般考虑最大的场景大小
    public Vector4 fogSceneDimentions = new Vector4(200f, 200f, 0f, 0f);
    public int Height = 0x40;
    //地图边框注意这里应该和fogSceneDimentions对应,通过此来“移动”fogofwar的中心
    public Vector4 mapBounds = new Vector4(-200f, -200f, 200f, 200f);
    public Color maskColor = new Color(0f, 0f, 0f, 0f);
    //其实用来存储可选的半径
    public int[] maskSizes = new int[] { 8, 0x10 };
    public int Width = 0x40;

    protected FogOfWarBase()
    {
    }

    /// <summary>
    /// 根据给定空间点的位置算出在迷雾规范化坐标系中的二维位置（0,1），注:这里还是主观的认为平面为xz平面，y轴数值不变
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    protected Vector2 BoundPosition(Vector3 position)
    {
        return new Vector2 { x = (position.x - this.mapBounds.x) / (this.mapBounds.z - this.mapBounds.x), y = (position.z - this.mapBounds.y) / (this.mapBounds.w - this.mapBounds.y) };
    }

    public virtual void Deserialize(byte[] data)
    {
        if ((data != null) && (data.Length == ((this.Height * this.Width) / 8)))
        {
            for (int i = 0; i < this.Height; i++)
            {
                for (int j = 0; j < (this.Width / 8); j++)
                {
                    byte num3 = data[j + ((i * this.Width) / 8)];
                    this._FOWData[j * 8, i] = (byte) (num3 & 1);
                    this._FOWData[(j * 8) + 1, i] = (byte) ((num3 >> 1) & 1);
                    this._FOWData[(j * 8) + 2, i] = (byte) ((num3 >> 2) & 1);
                    this._FOWData[(j * 8) + 3, i] = (byte) ((num3 >> 3) & 1);
                    this._FOWData[(j * 8) + 4, i] = (byte) ((num3 >> 4) & 1);
                    this._FOWData[(j * 8) + 5, i] = (byte) ((num3 >> 5) & 1);
                    this._FOWData[(j * 8) + 6, i] = (byte) ((num3 >> 6) & 1);
                    this._FOWData[(j * 8) + 7, i] = (byte) ((num3 >> 7) & 1);
                }
            }
        }
            //为null则认为是全部探索完成
        else if (data == null)
        {
            for (int i = 0; i < this.Height; i++)
            {
                for (int j = 0; j < this.Width; j++)
                {
                    this._FOWData[j, i] = 1;
                }
            }
        }
    }

    //取在迷雾二维数组里的标记点的值(0 or 1)
    protected virtual int GetLogicPixel(int x, int y)
    {
        x = Mathf.Clamp(x, 0, this.Width - 1);
        y = Mathf.Clamp(y, 0, this.Height - 1);
        //if (this._FOWData[x, y] == 1)
        //{
        //    Debug.Log(x + "," + y + "is explored");
        //}
        return this._FOWData[x, y];
    }

    //根据数组中标记点的值决定该该处像素用mask颜色还是fill颜色，未探测对应0即遮罩颜色，已探测对应1即填充颜色
    protected virtual Color GetPixel(int x, int y)
    {
        return ((this.GetLogicPixel(x, y) != 1) ? this.maskColor : this.fillColor);
    }

    //同楼上，但相应的使用对周围像素取样从而做平滑
    protected virtual Color GetSmoothedPixel(int x, int y)
    {
        int num = this.GetLogicPixel(x, y) + this.GetLogicPixel(x - 1, y);
        num += this.GetLogicPixel(x - 1, y + 1);
        num += this.GetLogicPixel(x - 1, y - 1);
        num += this.GetLogicPixel(x, y + 1);
        num += this.GetLogicPixel(x, y - 1);
        num += this.GetLogicPixel(x + 1, y);
        num += this.GetLogicPixel(x + 1, y + 1);
        num += this.GetLogicPixel(x + 1, y - 1);
        return Color.Lerp(this.fillColor, this.maskColor, 1f - (((float) num) / 9f));
    }

    //同楼上，但相应的使用对周围像素取样从而做平滑
    protected virtual Color GetSmoothedPixel2(int x, int y)
    {
        int num = this.GetLogicPixel(x, y) + this.GetLogicPixel(x - 1, y);
        num += this.GetLogicPixel(x - 1, y + 1);
        num += this.GetLogicPixel(x - 1, y - 1);
        num += this.GetLogicPixel(x, y + 1);
        num += this.GetLogicPixel(x, y - 1);
        num += this.GetLogicPixel(x + 1, y);
        num += this.GetLogicPixel(x + 1, y + 1);
        num += this.GetLogicPixel(x + 1, y - 1);
        
        num += this.GetLogicPixel(x - 2, y);
        num += this.GetLogicPixel(x + 2, y);
        num += this.GetLogicPixel(x, y - 2);
        num += this.GetLogicPixel(x, y + 2);
        return Color.Lerp(this.fillColor, this.maskColor, 1f - (((float)num) / 13f));
    }

    //采样半径大小
    protected virtual Color GetSmoothedPixel(int x, int y, int samplingRate)
    {
        samplingRate -= 1;
        int num = 0;
        int count = 0;
        for (int i = -samplingRate; i <= samplingRate; i++)
        {
            for (int j = -samplingRate; j <= samplingRate; i++)
            {
                if (i * i + j * j - samplingRate * samplingRate <= 0)
                {
                    num += this.GetLogicPixel(x + i, y + j);
                    count++;
                }
            }
        }
        return Color.Lerp(this.fillColor, this.maskColor, 1f - (((float)num) / count));
    }

    //功能函数：检测点(x,y) 是否在以 c为圆心 r为半径的圆内
    protected bool InCircle(Vector2 c, float r, int x, int y)
    {
        float num = x - c.x;
        float num2 = y - c.y;
        float num3 = (num * num) + (num2 * num2);
        return (num3 <= (r * r));
    }
    //同楼上
    protected bool InCircle(int cX, int cY, int r, int x, int y)
    {
        int num = x - cX;
        int num2 = y - cY;
        int num3 = (num * num) + (num2 * num2);
        return (num3 <= (r * r));
    }
    //同楼上
    protected bool InCircle(float cX, float cY, float r, int x, int y)
    {
        float num = x - cX;
        float num2 = y - cY;
        float num3 = (num * num) + (num2 * num2);
        return (num3 <= (r * r));
    }
    //功能函数：钳制值到高度范围内，注（指二维平面上矩形的高宽）
    protected int InHeight(int value)
    {
        return Mathf.Clamp(value, 0, this.Height);
    }
    //初始化，将迷雾数据数组初始化为0，故filltexture显示为mask的叠加色
    protected virtual void Init()
    {
        this._FOWData = new byte[this.Width, this.Height];
        for (int i = 0; i < this.Height; i++)
        {
            for (int j = 0; j < this.Width; j++)
            {
                this._FOWData[j, i] = 0;
            }
        }
        Shader.SetGlobalVector("_FillParams", this.fillDimentions);
        Shader.SetGlobalTexture("_FogFillTex", this.fillTexture);
        Shader.SetGlobalVector("_FogParams", new Vector4(1f / this.fogSceneDimentions.x, 1f / this.fogSceneDimentions.y, this.fogSceneDimentions.z, this.fogSceneDimentions.w));
    }
    //功能函数：钳制值到宽度范围内，注（指二维平面上矩形的高宽）
    protected int InWidth(int value)
    {
        return Mathf.Clamp(value, 0, this.Width);
    }

    /// <summary>
    /// 给定一个center中心和半径，将中心映射到迷雾数据数组（通过做乘法，可见center分量的取值范围应该在0,1之间），然后遍历在该圆中的所有符合点将其设为1，表示已探测
    /// </summary>
    /// <param name="center">中心坐标，0，1之间</param>
    /// <param name="radius">圆半径，和高宽同一单位</param>
    public virtual void PostCircle(Vector2 center, int radius)
    {
        //Debug.Log("center = " + center + ",radius = " + radius);
        int cX = (int) (center.x * this.Width);
        int cY = (int) (center.y * this.Height);
        int num3 = this.InWidth(cX - radius);
        int num4 = this.InHeight(cY - radius);
        int num5 = this.InWidth(cX + radius);
        int num6 = this.InHeight(cY + radius);
        //Debug.Log("center = " + cX + "," + cY + ",radius = " + radius);
        for (int i = num4; i < num6; i++)
        {
            for (int j = num3; j < num5; j++)
            {
                //Debug.Log("PostCircle - xunhuan " + j + ", " + i);
                if (this.InCircle(cX, cY, radius, j, i))
                {
                    this._FOWData[j, i] = 1;
                    //Debug.Log("FogOfWarBase.PostCircle : " + "(" + j + "," + i +")");
                }
            }
        }
    }

    //同上
    public virtual void PostCircle(Vector2 center, float radius)
    {
        this.PostCircle(center, (int) radius);
    }

    public virtual void PostCircleBounded(Vector3 position, int radius)
    {
        this.PostCircle(this.BoundPosition(position), radius);
    }

    public virtual void PostCircleBounded(Vector3 position, float radius)
    {
        this.PostCircle(this.BoundPosition(position), radius);
    }

    public void PostMaskCircle(Vector2 center, int maskIndex)
    {
        int radius = this.maskSizes[Mathf.Clamp(maskIndex, 0, this.maskSizes.Length - 1)];
        this.PostCircle(center, radius);
    }

    public void PostMaskCircleBounded(Vector3 position, int maskIndex)
    {
        int radius = this.maskSizes[Mathf.Clamp(maskIndex, 0, this.maskSizes.Length - 1)];
        this.PostCircleBounded(position, radius);
    }

    public virtual byte[] Serialize()
    {
        byte[] buffer = new byte[(this.Width * this.Height) / 8];
        for (int i = 0; i < this.Height; i++)
        {
            for (int j = 0; j < (this.Width / 8); j++)
            {
                byte num3 = this._FOWData[j * 8, i];
                num3 = (byte) (num3 | ((byte) (this._FOWData[(j * 8) + 1, i] << 1)));
                num3 = (byte) (num3 | ((byte) (this._FOWData[(j * 8) + 2, i] << 2)));
                num3 = (byte) (num3 | ((byte) (this._FOWData[(j * 8) + 3, i] << 3)));
                num3 = (byte) (num3 | ((byte) (this._FOWData[(j * 8) + 4, i] << 4)));
                num3 = (byte) (num3 | ((byte) (this._FOWData[(j * 8) + 5, i] << 5)));
                num3 = (byte) (num3 | ((byte) (this._FOWData[(j * 8) + 6, i] << 6)));
                num3 = (byte) (num3 | ((byte) (this._FOWData[(j * 8) + 7, i] << 7)));
                buffer[j + ((i * this.Width) / 8)] = num3;
            }
        }
        return buffer;
    }

    protected virtual void Start()
    {
        this.Init();
    }

    public virtual int TexHeight
    {
        get
        {
            return this.Height;
        }
        set
        {
            this.Height = value;
        }
    }

    public virtual int TexWidth
    {
        get
        {
            return this.Width;
        }
        set
        {
            this.Width = value;
        }
    }
}

