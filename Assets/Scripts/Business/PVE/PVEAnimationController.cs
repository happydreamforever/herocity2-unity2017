using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PVEAnimationController : MonoBehaviour, EventManager.EventProcessInterface
{
    //战争迷雾
    FogOfWarBase fogOfWar;
    public float fogRadius = 25f;

    private static PVEAnimationController mInstance;
    public static PVEAnimationController GetInstance() { return mInstance; }

    public GameObject heroGameObject;
    public GameObject heroEffect;
    public GameObject heroSmoke;
    
    private UISpriteAnimation uiAnim = null;
    private UISprite uiSprite = null;

    private Dictionary<HeroDirection, string> directionPrefixs = new Dictionary<HeroDirection, string>();
    private HeroDirection currDirection;

    private bool isPlayerMove = false;
    private List<Vector3> movePaths = null;

    //玩家的移动速度
    public static float speed = 1f;

    private MapPathController mapPathControl = null;

    
    FightLevelModel model = null;
    private float _pathLength;
    private float _pathVelocity;
    private float _pathPosition;
    //限制两次射线检测时间
    private float lastHitTime;
    private float minInterval = 1f;
    void Awake()
    {
        fogOfWar = FindObjectOfType(typeof(FogOfWarBase)) as FogOfWarBase;

        mInstance = this;
        directionPrefixs.Add(HeroDirection.down, "walk_down");
        directionPrefixs.Add(HeroDirection.right, "walk_right");
        directionPrefixs.Add(HeroDirection.rightDown, "walk_rightdown");
        directionPrefixs.Add(HeroDirection.up, "walk_up");
        directionPrefixs.Add(HeroDirection.rightUp, "walk_rightup");
        directionPrefixs.Add(HeroDirection.left, "walk_right"); //y轴旋转180度
        directionPrefixs.Add(HeroDirection.leftDown, "walk_rightdown"); //y轴旋转180度
        directionPrefixs.Add(HeroDirection.leftUp, "walk_rightup"); //y轴旋转180度
    }

	void Start () {
        model = ModelManager.GetModel<FightLevelModel>();
        speed = RoleInfo.moveSpeed;
        uiSprite = heroGameObject.GetComponent<UISprite>();
        uiAnim = heroGameObject.AddComponent<UISpriteAnimation>();
        uiAnim.namePrefix = CombinePrefix(currDirection);
        uiAnim.framesPerSecond = 30;
        uiAnim.loop = true;
        uiAnim.enabled = false;

        uiSprite.MakePixelPerfect(); //强制改变gameobject缩放值为贴图实际大小
        CreatAudio();
	}

	void Update () 
    {
        if (isPlayerMove)
        {
            this._pathPosition += this._pathVelocity * Time.deltaTime;
            Vector3 position = this.mapPathControl.UpdateHeroPositionOnPath(this._pathPosition);
            
            ////11.12add
            //if (this.mapPathControl.MoveHasCostAction >= RoleInfo.moveValue)
            //{
            //    Debug.Log("this.mapPathControl.MoveHasCostAction  = " + this.mapPathControl.MoveHasCostAction);
            //    if (this.mapPathControl.CheckMoveActionCost(this.model.LandMapData, PathUtils.WorldToGrid(movePaths[0]), PathUtils.WorldToGrid(transform.position)) >= RoleInfo.moveValue)
            //    {
            //        StopAnimPlay();
            //        UISocketControl.ShowBuyMFPointDialogBox(2);
            //    }
            //}
            // Contact stops at the last valid position; committing this frame's
            // step after StopAnimPlay can move the hero into the event box.
            if (IsHasObstruct(position)) return;
            if (this._pathPosition >= 1f)
            {
                StopAnimPlay();
            }
            if (position != Vector3.zero)
            {
                currDirection = MathUtils.GetDirection(transform.position, position);
                uiAnim.namePrefix = CombinePrefix(currDirection);
                CheckRotation();
                ChangeSmokeDirec();
                //解决层级问题，将player 游戏物体的z坐标设为-1
                position.z = -1;
                this.transform.position = position;
                if (fogOfWar != null)//Time.frameCount % 5 == 0)
                {
                    Vector2 center = new Vector2(position.x / 1024f, -position.y / 1536f);
                    fogOfWar.PostCircle(center, fogRadius);
                }
            }
        }
	}

    public void Move(MapPathController mapPathControl, List<Vector3> movePaths)
    {
        if (movePaths == null || movePaths.Count == 0) return;
        if (movePaths.Count == 1)
        {
            // A click on the event occupied by the current grid cell still
            // needs the normal contact handler, even without a walking path.
            if (!IsHasObstruct(movePaths[0])) StopAnimPlay();
            return;
        }
        
        if (PVEAnimationController.GetInstance().IsHasObstruct(movePaths[1]))
        {
            return;
        }
        this._pathLength = 0;
        this.movePaths = movePaths;
        this.mapPathControl = mapPathControl;

        for (int i = 0; i < movePaths.Count - 1; i++)
        {
            Vector3 vector = this.movePaths[i + 1] - this.movePaths[i];
            this._pathLength += vector.magnitude;
        }
        if (this._pathLength < 0.0001f)
        {
            StopAnimPlay();
            return;
        }
        this._pathVelocity = (speed / this._pathLength) * 100f;
        this._pathPosition = 0f;

        isPlayerMove = true;

        currDirection = MathUtils.GetDirection(transform.position, this.movePaths[0]);
        CheckRotation();
        ChangeSmokeDirec();
        PlayAnim();
    }

    public void PlayAnim()
    {
        uiAnim.enabled = true;
        heroSmoke.SetActive(true);
        uiAnim.namePrefix = CombinePrefix(currDirection);
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_herowalk);
    }

    public void StopAnimPlay()
    {
        if (movePaths != null)
            movePaths.Clear();
        AudioManagerControl.Instance.DestoryAudio();
        if (isPlayerMove)
        {
            isPlayerMove = false;
            uiAnim.enabled = false;
            //heroSmoke.SetActive(false);
            StartCoroutine(BreakableCorutine(() => heroSmoke.SetActive(false), 0.5f));
            SetIdleSprite();
            SendMoveStopToServer();
        }

        Object obj = Object.FindObjectOfType(typeof(MapPathController));
        if (obj != null)
        {
            //GameObjectCache.Destroy((obj as MapPathController).gameObject);
            Destroy((obj as MapPathController).gameObject);
        }

        this.mapPathControl = null;

        //StartCoroutine(BreakableCorutine(() => heroSmoke.SetActive(false), 1f));
    }

    void SetIdleSprite()
    {
        if (uiSprite != null)
        {
            uiSprite.spriteName = uiAnim.spriteNames[0];
            uiSprite.MakePixelPerfect(); //强制改变gameobject缩放值为贴图实际大小
        }
    }

    public MapPathController MapPathControl
    {
        get { return mapPathControl; }
        set { mapPathControl = value; }
    }

    //设置玩家初始化坐标
    public void SetResetLocation(int x, int y, bool isShowEffect = true)
    {
        Vector3 targetPoint = PointExchange.Instance.DirectToWorld(new Step(x, y)); //传送点坐标
        Utility.GetMainCamera().SetidealPos(targetPoint); //相机跟随
        transform.localPosition = targetPoint; //角色转移

        if (isShowEffect)
            AddHeroShowEffect(transform); //增加传送特效

        //开启迷雾
        if (fogOfWar != null)//Time.frameCount % 5 == 0)
        {
            Vector2 center = new Vector2(targetPoint.x / 1024f, -targetPoint.y / 1536f);
            fogOfWar.PostCircle(center, fogRadius);
        }
    }

    /// <summary>
    /// 添加升级特效
    /// </summary>
    public void AddHeroShowEffect()
    {
        AddHeroShowEffect(transform);
    }

    public void AddHeroShowEffect(Transform parent)
    {
        Object effectRes = InitGame.Instance.GetCurrentSceneAssetPrefabObjectType("effect_chuansongdian 1"); //Resources.Load(UrlManager.GAME_PVE_HERO_TRANSPORT_EFFECT_PATH);
        if (effectRes == null)
        {
            Debug.LogError("==Hero Effects is null==");
            return;
        }
        GameObject effectObject = UnityEngine.GameObject.Instantiate(effectRes) as GameObject;
        effectObject.transform.parent = parent;
        effectObject.transform.localPosition = new Vector3(0f, -32f, 0f);
        AudioManagerControl.Instance.PlayAudio(AudioType.yinyue_guangquan);
        UnityTimer.Start(this, 2f, delegate()
        {
            Destroy(effectObject);
            Resources.UnloadUnusedAssets();
        });
    }


    /// <summary>
    /// 根据方向取序列帧名称，如:210009_walk_down_01
    /// </summary>
    /// <param name="direc">方向</param>
    /// <returns>完整名称</returns>
    private string CombinePrefix(HeroDirection direc)
    {
        return heroGameObject.name + "_" + directionPrefixs[direc] + "_";
    }

    public Step GetMyLocation()
    {
        return PointExchange.Instance.WorldToDirect(transform.position);
    }

    private void CheckRotation()
    {
        bool isRotation = false;
        switch (currDirection)
        {
            case HeroDirection.left:
            case HeroDirection.leftUp:
            case HeroDirection.leftDown:
                isRotation = true;
                break;

            default:
                isRotation = false;
                break;
        }

        if (isRotation)
        {
            if (transform.rotation.eulerAngles.y != 180)
                transform.rotation = Quaternion.Euler(new Vector3(0, 180, 0));
            if (heroEffect.transform.localPosition.z > 0)
            {
                Vector3 tmpV3 = heroEffect.transform.localPosition;
                tmpV3.z = -0.1f;
                heroEffect.transform.localPosition = tmpV3;
            }
                
        }
        else
        {
            if (transform.rotation.eulerAngles.y != 0)
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
            if (heroEffect.transform.localPosition.z < 0)
            {
                Vector3 tmpV3 = heroEffect.transform.localPosition;
                tmpV3.z = 0.1f;
                heroEffect.transform.localPosition = tmpV3;
            }
        }
    }

    private void ChangeSmokeDirec()
    {
        switch (currDirection)
        {
            case HeroDirection.down:
                heroSmoke.transform.localRotation = Quaternion.Euler(new Vector3(0, 180, 60));
                break;
            case HeroDirection.up:
                heroSmoke.transform.localRotation = Quaternion.Euler(new Vector3(0, 180, 280));
                break;
            case HeroDirection.right:
            case HeroDirection.left:
                heroSmoke.transform.localRotation = Quaternion.Euler(new Vector3(0, 180, 350));
                break;
            case HeroDirection.rightDown:
            case HeroDirection.leftDown:
                heroSmoke.transform.localRotation = Quaternion.Euler(new Vector3(0, 180, 25));
                break;
            case HeroDirection.rightUp:
            case HeroDirection.leftUp:
                heroSmoke.transform.localRotation = Quaternion.Euler(new Vector3(0, 180, 315));
                break;
            default:
                break;
        }
    }

    private IEnumerator BreakableCorutine(System.Action callback, float duration)
    {
        if(duration <= 0)
            yield break;
        int count = System.Convert.ToInt32(duration / Time.deltaTime);
        while (count > 0)
        {
            if (!isPlayerMove)
                yield return null;
            else
            {
                //if (callback != null)
                //    callback();
                yield break;
            }
            count--;
        }
        if (callback != null)
            callback();
    }

    private void SendMoveStopToServer()
    {
        Step step = GetMyLocation();
        CoordinateRecordReq req = new CoordinateRecordReq();
        req.setX(step.getX());
        req.setY(step.getY());

        Utility.SendNetPacket(MSGID_C2S.C2S_PVE_HERO_MOVE_END_REQ, req);
    }

    /// <summary>
    /// 检查阻挡信息
    /// </summary>
    /// <returns>true-阻挡  false-非阻挡</returns>
    public bool IsHasObstruct(Vector3 targetPos)
    {
        Vector3 direction = targetPos - transform.position;
        // Portal/reconnect coordinates can already be inside an event's box.
        // Unity rays do not hit a collider containing their origin.
        foreach (Collider overlap in Physics.OverlapSphere(transform.position, 0.001f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            // Occupied buildings keep their colliders. Let a hero already
            // inside one walk away instead of reopening that same event.
            if (overlap.bounds.Contains(transform.position) && model.IsMapEventCollider(overlap) &&
                (new Vector2(direction.x, direction.y).sqrMagnitude < 0.0001f ||
                 Vector2.Dot((Vector2)direction, (Vector2)(overlap.bounds.center - transform.position)) > 0f))
            {
                HandleObstruction(overlap);
                return true;
            }
        }
        RaycastHit hit;
        if (Physics.Raycast(transform.position, direction, out hit))
        {
            if (hit.distance <= heroGameObject.transform.localScale.x / 2)
            {
                HandleObstruction(hit.collider);
                //Debug.Log("==RaycastHit=22=" + transform.position + "|" + targetPos + "|" + hit.transform.position + "|" + hit.collider.transform.position + "|" + heroGameObject.transform.localScale.x + "|" + currDirection);
                return true;
            }
        }
        return false;
    }

    void HandleObstruction(Collider collider)
    {
        StopAnimPlay();
        if (Time.realtimeSinceStartup - lastHitTime > minInterval)
        {
            lastHitTime = Time.realtimeSinceStartup;
            model.HandleObstruct(collider);
        }
    }

    void CreatAudio()
    {
        UnityTimer.Start(this, 0.8f, delegate()
        {
            //GameObject go = Resources.Load("Music/AudioManager") as GameObject;
            //NGUITools.AddChild(this.gameObject, go);
            //go.transform.GetComponent<AudioManagerControl>().PlayAudio(AudioType.Field);
            AudioManagerControl.Instance.PlayAudio(AudioType.Field);

        });
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.HERO_LEVELUP:
                AddHeroShowEffect();
                break;
            default:
                break;
        }
    }


    void OnDestroy()
    {
        if (directionPrefixs.Count > 0)
            directionPrefixs.Clear();

        if (directionPrefixs != null)
            directionPrefixs = null;
    }
}

public enum HeroDirection
{
    down,
    rightDown,
    right,
    rightUp,
    up,
    leftUp,
    left,
    leftDown,
}
