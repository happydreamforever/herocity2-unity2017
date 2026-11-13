using UnityEngine;
using System.Collections;
using System.Collections.Generic;
//using System.Threading;

public class TerrainManager : MonoBehaviour, EventManager.EventProcessInterface
{


    private GameObject tile_up_gameObject;
    private GameObject tile_down_gameObejct;

    private MapPathController mapPathController;
    private FightLevelModel _model;
    private MoveConfirmPanelControl _moveConfirmUIControl;

    private FogOfWar fogOfWar;
    Step targetPoint;
    LandMapData mapData;
    Step beginPoint;

    void Awake()
    {
        this.tile_up_gameObject = transform.Find("TileMap/tile1").gameObject;
        this.tile_down_gameObejct = transform.Find("TileMap/tile2").gameObject;
    }

    void Start()
    {
        //if (GuideStatic.GuideNo.Equals("100001") && RoleInfo.title == 1)
        //{
        //    Camera.main.GetComponent<TBPan>().enabled = false;
        //}
        this._model = ModelManager.GetModel<FightLevelModel>();
        this._moveConfirmUIControl = GUIManager.Instance.AddAndGetUIView(UIConfig.MoveConfirmPanel).GetComponent<MoveConfirmPanelControl>();

        this.fogOfWar = Object.FindObjectOfType(typeof(FogOfWar)) as FogOfWar;

        EventManager.RegisterEvent(ObjectEvent.PVE_HERO_MOVE_BENGIN, this);
    }

    void OnDisable()
    {
        EventManager.UnRegisterEvent(ObjectEvent.PVE_HERO_MOVE_BENGIN, this);
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.PVE_HERO_MOVE_BENGIN:
                HeroMoveTo(param);
                break;

            default:
                break;
        }
    }

    void HeroMoveTo(EventManager.EventParamInterface param)
    {
        if (param == null) 
            return;

        //判断当前行动值是否可满足移动消耗
        ///战斗勋章&行动力
        if (RoleInfo.moveValue > 0)//(mapPathController.MoveNeedAction <= RoleInfo.moveValue)//RoleInfo.action)
        {
            if (this._moveConfirmUIControl != null)
                this._moveConfirmUIControl.HiddConfirmBtn();

            PVEAnimationController.GetInstance().Move(mapPathController, (param as HeroMoveParam).movePaths);
            return;
        }
        else
        {
            //移动失败
            ///增加行动力购买窗口
            UISocketControl.ShowBuyMFPointDialogBox(2);
            //ShowDialog(Global.Text.GetText("Prompt_ActionNotEnough"), null);
        }
    }

    public bool LoadTileMap(LandMapData mapData)
    {
        if (mapData == null)
            return false;

        if (BuildTile(this.tile_up_gameObject, mapData.TopTileName) && BuildTile(this.tile_down_gameObejct, mapData.BottomTileName))
        {
            if (mapData.TopTileRotation_Y > 0)
                this.tile_up_gameObject.transform.localEulerAngles = new Vector3(0, mapData.TopTileRotation_Y, 0);
            if (mapData.BottomTile_Y > 0)
                this.tile_down_gameObejct.transform.localEulerAngles = new Vector3(0, mapData.BottomTile_Y, 0);

            return true;
        }

        return false;
    }

    private bool BuildTile(GameObject tileGameObject, string rescorceName)
    {
        Object temp = InitGame.Instance.GetCurrentSceneAssetPrefabObjectType(rescorceName);//Resources.Load(UrlManager.GAME_PVE_TILE_MAP_ASSET_DIRECTORY + rescorceName, typeof(Texture2D));
        if (temp == null)
        {
            Debug.Log("TileMap asset not find! name:" + rescorceName);
            return false;
        }

        MeshRenderer meshRenderer = tileGameObject.GetComponent<MeshRenderer>();
        if(meshRenderer != null)
        {
            Material material = new Material(Shader.Find("SnailMobile/Transparent-Cutout-Unlit"));
            material.mainTexture = temp as Texture2D;
            material.color = Color.white;
            meshRenderer.material = material;
            
            return true;
        }

        return false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (UICamera.m_hoveredOnNGUI)
                return;

            Ray cameraScreenRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(cameraScreenRay, out hit)) //, 1000f, ((int)1) << LayerMask.NameToLayer("Terrain")
            {
                mapData = this._model.LandMapData;
                if (mapData == null)
                    return;

                //停止播放中动画
                CheckAndStopMove();

                //开始寻路
                beginPoint = PVEAnimationController.GetInstance().GetMyLocation();
                targetPoint = PathUtils.WorldToGrid(hit.point);
                Debug.Log("i hit at point : " + hit.point);

                //迷雾不能走
                //if (!fogOfWar.IsExplored(new Vector2(hit.point.x / 1024, Mathf.Abs(hit.point.y / 1536)), true))
                //    return;
                //method 0
                //List<Step> steps = PathUtils.FindPath(mapData.MapNo, beginPoint.getX(), beginPoint.getY(), targetPoint.getX(), targetPoint.getY());
                //转成线程处理或协同
                //method 1
                //AutoResetEvent autoEvent = new AutoResetEvent(false);
                //List<Step> steps = null;
                //ThreadPool.QueueUserWorkItem(
                //    (state) =>
                //    {
                //        PathUtils.FindPath(mapData.MapNo, beginPoint.getX(), beginPoint.getY(), targetPoint.getX(), targetPoint.getY(), out steps, autoEvent);
                //    });
                //autoEvent.WaitOne();
                
                ///转成整体的协同
                /**
                //method 2
                List<Step> steps = null;
                var pathFindingAction = new ThreadedAction(() => PathUtils.FindPath(mapData.MapNo, beginPoint.getX(), beginPoint.getY(), targetPoint.getX(), targetPoint.getY(), out steps));
                yield return StartCoroutine(pathFindingAction.WaitForComplete());
                
                //转换坐标为世界坐标
                List<Vector3> pathPoints = StepToVector3(steps);

                ///需求变动，暂时不需要确认按钮了
                //弹出确认框
                //if (this._moveConfirmUIControl != null)
                //   _moveConfirmUIControl.SetData(pathPoints);

                if (pathPoints == null) return;
                GameObject mapPathObject = (GameObject)Instantiate(InitGame.Instance.GetCurrentSceneAssetPrefabObjectType("MapPath"), new Vector3(0, 0, 98), Quaternion.identity);
                mapPathController = mapPathObject.GetComponent<MapPathController>();
                //mapPathController = ((GameObject)Instantiate(Resources.Load(UrlManager.GAME_PVE_MAP_SINGLE_PATH + "MapPath") as GameObject, new Vector3(0, 0, 98), Quaternion.identity)).GetComponent<MapPathController>();//(GameObjectCache.Instantiate(Resources.Load(UrlManager.GAME_PVE_MAP_SINGLE_PATH + "MapPath") as GameObject, new Vector3(0, 0, 98), Quaternion.identity)).GetComponent<MapPathController>();
                if (mapPathController != null)
                    mapPathController.SetPath(pathPoints);
                
                ///无确认按钮在这里自处理了
                EventManager.PostEvent(ObjectEvent.PVE_HERO_MOVE_BENGIN, new HeroMoveParam() { movePaths = pathPoints });
                 * */
                StartCoroutine(CaculatePathAndMove(mapData, beginPoint, targetPoint));
            }
        }
    }

    //void ReceivedMessage(bool isStart) 
    //{
    //    StartCoroutine(CaculatePathAndMove(mapData, beginPoint, targetPoint));
    //    Debug.Log("ReceivedMessage.............");
    //}

    void ReceivedMessage02(Step pos) 
    {
        //Debug.Log("..............." + pos.getX() + "-------" + pos.getY());
        StartCoroutine(CaculatePathAndMove(this._model.LandMapData, PVEAnimationController.GetInstance().GetMyLocation(), pos));
    }

    //解决跨图寻路（无路可走）时的卡顿问题
    private IEnumerator CaculatePathAndMove(LandMapData mapData, Step beginPoint, Step targetPoint)
    {
        Debug.Log("targetPoint, X :" + targetPoint.getX() + "Y :" + targetPoint.getY());
        List<Step> steps = null;
        var pathFindingAction = new ThreadedAction(() => PathUtils.FindPath(mapData.MapNo, beginPoint.getX(), beginPoint.getY(), targetPoint.getX(), targetPoint.getY(), out steps));
        yield return StartCoroutine(pathFindingAction.WaitForComplete());

        //转换坐标为世界坐标
        List<Vector3> pathPoints = StepToVector3(steps);

        ///需求变动，暂时不需要确认按钮了
        //弹出确认框
        //if (this._moveConfirmUIControl != null)
        //   _moveConfirmUIControl.SetData(pathPoints);

        if (pathPoints == null) yield break;
        GameObject mapPathObject = (GameObject)Instantiate(InitGame.Instance.GetCurrentSceneAssetPrefabObjectType("MapPath"), new Vector3(0, 0, 98), Quaternion.identity);
        mapPathController = mapPathObject.GetComponent<MapPathController>();
        //mapPathController = ((GameObject)Instantiate(Resources.Load(UrlManager.GAME_PVE_MAP_SINGLE_PATH + "MapPath") as GameObject, new Vector3(0, 0, 98), Quaternion.identity)).GetComponent<MapPathController>();//(GameObjectCache.Instantiate(Resources.Load(UrlManager.GAME_PVE_MAP_SINGLE_PATH + "MapPath") as GameObject, new Vector3(0, 0, 98), Quaternion.identity)).GetComponent<MapPathController>();
        if (mapPathController != null)
            mapPathController.SetPath(pathPoints);

        ///无确认按钮在这里自处理了
        EventManager.PostEvent(ObjectEvent.PVE_HERO_MOVE_BENGIN, new HeroMoveParam() { movePaths = pathPoints });
    }

    private void CheckAndStopMove()
    {
        PVEAnimationController.GetInstance().StopAnimPlay();
    }

    public List<Vector3> StepToVector3(List<Step> steps)
    {
        if (steps == null)
            return null;

        List<Vector3> pathPoints = new List<Vector3>();
        foreach (Step stp in steps)
        {
            pathPoints.Add(PathUtils.GridToWorld(stp.getX(), stp.getY()));
        }
        return pathPoints;
    }

    private void ShowDialog(string content, UIEventListener.VoidDelegate ensureFunc)
    {
        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
        DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        dbc.SetDialogBoxContent(content);
        dbc.ShowButton(true);
        if (ensureFunc != null)
            dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, ensureFunc);
    }
}

public class HeroMoveParam : EventManager.EventParamInterface
{
    public List<Vector3> movePaths;
}

