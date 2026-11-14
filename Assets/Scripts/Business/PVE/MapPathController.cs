using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MapPathController : MonoBehaviour {

    private float _overallLength;
    private float[] _lengths;
    private float _pathPosition;

    private float _dottedPathLength;
    private int _dotsLeft;
    private int _dotsNumber;

    private float _dotAlpha;
    private List<Vector3> _corners = new List<Vector3>();
    private Vector2[] _originalDotUVs;
    private Vector2[] _originalTargetUVs;
    private Mesh _dotMesh;
    private MeshFilter _meshFilter;

    private float dotStride = 30f; //步长
    private float dotRadius = 60;
    private float heroRadius = 30f;
    private float targetRadius = 50f;

    public Material material;
    public Mesh dotMeshReference;
    public Mesh targetMeshReference;

    private int _moveNeedAction = 0; //单次移动所需行动值


    private void Awake()
    {
        base.gameObject.AddComponent<MeshRenderer>().material = this.material;
        _meshFilter = base.gameObject.AddComponent<MeshFilter>();
        this._meshFilter.mesh = new Mesh();
        this._dotMesh = this._meshFilter.mesh;

        this._originalDotUVs = this.dotMeshReference.uv;
        this._originalTargetUVs = this.targetMeshReference.uv;
    }

    void Start()
    {
        BaseInfo baseInfo = XMLManager.baseInfo.GetBaseInfo();
        if (baseInfo != null)
        {
            this.heroRadius = baseInfo.MapPath_HeroRadius;
            this.dotRadius = baseInfo.MapPath_DotRadius;
            this.dotStride = baseInfo.MapPath_DotStride;
            this.targetRadius = baseInfo.MapPath_TargetRadius;
        }        
    }

    public void SetPath(List<Vector3> corners)
    {
        this._dotMesh.Clear();
        this._corners = corners;
        this._moveNeedAction = 0;
        this.BuildPath();
    }

    void OnEnable()
    {
        this._dotMesh.Clear();
    }

    void OnDisable()
    {
        this._lengths = null;
        this._corners.Clear();
    }

    private void BuildPath()
    {
        this._lengths = new float[this._corners.Count - 1];
        this._overallLength = 0f;

        for (int i = 0; i < _lengths.Length; i++)
        {
            float num7;
            Vector3 vector2 = this._corners[i + 1] - this._corners[i];
            this._lengths[i] = num7 = vector2.magnitude;
            this._overallLength += num7;
        }

        _dottedPathLength = (this._overallLength - this.heroRadius) - this.targetRadius; //路径总长度

        //if (this._dottedPathLength >= 0f)//>=
        //{
            this._dotsNumber = Mathf.FloorToInt(this._dottedPathLength / this.dotStride); //生成坐标点总数
            //只要移动了，即使不满一步步长也记作一步
            this._dotsNumber = this._dotsNumber <= 0 ? 1 : _dotsNumber;
            //
            this._moveNeedAction = this._dotsNumber * XMLManager.baseInfo.GetBaseInfo().ConsumeMove;//增加每个移动点消耗行动力点数
            this._dotsLeft = this._dotsNumber;
            Debug.Log("Initial this._dotsLeft = " + this._dotsLeft);
            float num2 = this._dottedPathLength - (this._dotsNumber * this.dotStride);
            float num3 = num2 / ((float)this._dotsNumber);
            float num4 = this.dotStride + num3;
            this._dotAlpha = this.dotStride / this._overallLength;
            float num5 = this.heroRadius + (num4 * 0.5f);
            Vector3[] vertices = new Vector3[(this._dotsNumber + 1) * 4];
            Vector2[] uvs = new Vector2[(this._dotsNumber + 1) * 4];
            int[] triangles = new int[(this._dotsNumber + 1) * 6];

            for (int j = 0; j < this._dotsNumber; j++)
            {
                Vector3 position = this.LerpPath((num5 + (j * num4)) / this._overallLength);
                this.AddDot(vertices, uvs, triangles, j, position, this._originalDotUVs, this.dotRadius);                
            }
            this.AddDot(vertices, uvs, triangles, this._dotsNumber, this.LerpPath(1f), this._originalTargetUVs, this.targetRadius);
            this._dotMesh.vertices = vertices;
            this._dotMesh.uv = uvs;
            this._dotMesh.triangles = triangles;
        //}
    }

    public Vector3 LerpPath(float lineCoord)
    {
        lineCoord = Mathf.Clamp01(lineCoord);
        float num = 0f;
        if ((this._lengths == null) || (this._lengths.Length == 0))
        {
            return Vector3.zero;
        }

        for (int i = 0; i < this._lengths.Length; i++)
        {

            float num3 = this._lengths[i] / this._overallLength;
            
            if ((num + num3) >= lineCoord)
            {
                float t = (lineCoord - num) / num3;
                return Vector3.Lerp(this._corners[i], this._corners[i + 1], t);
            }
            num += num3;
        }
        return this._corners[this._corners.Count - 1];
    }

    private void AddDot(Vector3[] vertices, Vector2[] uvs, int[] triangles, int dotIndex, Vector3 position, Vector2[] copyUVs, float size)
    {
        int startIndex = dotIndex * 4;
        int num2 = dotIndex * 6;
        this.AddQuad(vertices, startIndex, position, size);
        this.AddUVQuad(uvs, startIndex, copyUVs);
        this.AddTriangles(triangles, num2, startIndex);
    }

    private void AddQuad(Vector3[] vertices, int startIndex, Vector3 position, float size)
    {
        if (vertices.Length >= (startIndex + 4))
        {
            //透视相机
            //vertices[startIndex] = new Vector3(position.x - size, position.y, position.z - size);
            //vertices[startIndex + 1] = new Vector3(position.x - size, position.y, position.z + size);
            //vertices[startIndex + 2] = new Vector3(position.x + size, position.y, position.z - size);
            //vertices[startIndex + 3] = new Vector3(position.x + size, position.y, position.z + size);

            //正交相机
            vertices[startIndex] = new Vector3(position.x - size, position.y - size, position.z);
            vertices[startIndex + 1] = new Vector3(position.x - size, position.y + size, position.z);
            vertices[startIndex + 2] = new Vector3(position.x + size, position.y - size, position.z);
            vertices[startIndex + 3] = new Vector3(position.x + size, position.y + size, position.z);
        }
    }

    private void AddTriangles(int[] triangles, int startIndex, int startVertex)
    {
        if (triangles.Length >= (startIndex + 6))
        {
            //triangles[startIndex] = startVertex;
            //triangles[startIndex + 1] = startVertex + 1;
            //triangles[startIndex + 2] = startVertex + 2;
            //triangles[startIndex + 3] = startVertex + 2;
            //triangles[startIndex + 4] = startVertex + 1;
            //triangles[startIndex + 5] = startVertex + 3;

            triangles[startIndex] = startVertex;
            triangles[startIndex + 1] = startVertex + 1;
            triangles[startIndex + 2] = startVertex + 2;
            triangles[startIndex + 3] = startVertex + 2;
            triangles[startIndex + 4] = startVertex + 1;
            triangles[startIndex + 5] = startVertex + 3;
        }
    }

    private void AddUVQuad(Vector2[] uvs, int startIndex, Vector2[] originalUVs)
    {
        if ((originalUVs.Length >= 4) && (uvs.Length >= (startIndex + 4)))
        {
            //uvs[startIndex] = originalUVs[3];
            //uvs[startIndex + 1] = originalUVs[1];
            //uvs[startIndex + 2] = originalUVs[2];
            //uvs[startIndex + 3] = originalUVs[0];

            uvs[startIndex] = originalUVs[2];
            uvs[startIndex + 1] = originalUVs[0];
            uvs[startIndex + 2] = originalUVs[1];
            uvs[startIndex + 3] = originalUVs[3];
        }
    }

    public Vector3 UpdateHeroPositionOnPath(float pathPosition)
    {
        int num = Mathf.FloorToInt(pathPosition / this._dotAlpha);
        if ((num <= this._dotsNumber) && ((this._dotsNumber - num) < this._dotsLeft))
        {
            int[] triangles = this._dotMesh.triangles;
            for (int i = this._dotsNumber - this._dotsLeft; i < num; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    int index = (i * 6) + j;
                    if (index < triangles.Length)
                    {
                        triangles[index] = 0;
                    }
                }
            }
            this._dotMesh.triangles = triangles;
            this._dotsLeft = this._dotsNumber - num;
            //Debug.Log("喵~~~~~this._dotsLeft = " + this._dotsLeft + ", MoveNeedAction = " + MoveNeedAction + ", num = " + num);
        }
        return this.LerpPath(pathPosition);
    }

    /// <summary>
    /// 英雄移动行动值总消耗
    /// </summary>
    public int MoveNeedAction
    {
        get { return _moveNeedAction; }
    }

    /// <summary>
    /// 检查消耗行动力数值
    /// </summary>
    /// <param name="mapData"></param>
    /// <param name="from"></param>
    /// <param name="to"></param>
    /// <returns></returns>
    public int CheckMoveActionCost(LandMapData mapData, Step from, Step to)
    {
        List<Step> steps = PathUtils.FindPath(mapData.MapNo, from.getX(), from.getY(), to.getX(), to.getY());
        List<Vector3> pathPoints = new List<Vector3>();
        foreach (Step stp in steps)
        {
            pathPoints.Add(PathUtils.GridToWorld(stp.getX(), stp.getY()));
        }
        float _overallLength = 0f;

        for (int i = 0; i < pathPoints.Count - 1; i++)
        {
            float num;
            Vector3 vector2 = pathPoints[i + 1] - pathPoints[i];
            num = vector2.magnitude;
            _overallLength += num;
        }
        BaseInfo baseInfo = XMLManager.baseInfo.GetBaseInfo();
        float _dottedPathLength = (_overallLength - baseInfo.MapPath_HeroRadius) - baseInfo.MapPath_TargetRadius; //路径总长度

        int _dotsNumber = Mathf.FloorToInt(_dottedPathLength / baseInfo.MapPath_DotStride); //生成坐标点总数
        _dotsNumber = _dotsNumber <= 0 ? 1 : _dotsNumber;
        return _dotsNumber * baseInfo.ConsumeMove;
    }

    public int MoveHasCostAction
    {
        get
        {
            int raw = _moveNeedAction - _dotsLeft;
            return raw < 0 ? 0 : raw;
        }
    }
}
