using UnityEngine;
using System.Collections.Generic;
public class BattleUIArmyInfo
{
    private string id;
    public string Id
    {
        get
        {
            return id;
        }
        set
        {
            id = value;
        }
    }
    private bool isMonster;
    public bool IsMonster
    {
        get
        {
            return isMonster;
        }
        set
        {
            isMonster = value;
        }
    }
    private bool isMeOrOther;
    public bool IsMeorOther
    {
        get
        {
            return isMeOrOther;
        }
        set
        {
            isMeOrOther = value;
        }
    }
}
public class BattleUIControl : MonoBehaviour
{
    private GameObject TopLeftParent;
    private GameObject TopRightParent;
    private GameObject TopLeft;
    private GameObject TopRight;

    private GameObject TopLeftEx;
    private GameObject TopRightEx;

    private GameObject CheTuiGameObject;//撤退
    private GameObject FangYuGameObject;//防御
    private GameObject ZiDongGameObject;//自动
    private UISprite ZiDongUISprite;    //自动按钮的sprite
    private UISprite mCameraManger;     //摄像机放大缩小
    private GameObject mCamera;

    private GameObject ArmyMoveOfCur;
    private GameObject ArmyMoveOfList;
    private Dictionary<int, GameObject> mDic = new Dictionary<int, GameObject>();
    private bool isUpdateAngry = false;
    private int angryNum = 0;
    private Transform mGameOverButton;
    private UISlider mHeroSkill;
    private Transform mOpenSkillChoose;
    private Transform mCountDown;
    private UISprite mFirst;
    private UISprite mSecound;
    private float mTimes = 0;
    private int mCountDownNum = 14;
    private bool bIsShowCount = false;
    private bool bIsDefense = true;       //是否防御

    private GameObject amryListPivot;//ArmyListAnthor/Pivot

    public enum FightType
    {
        ZiDong = 1,
        ShouDong = 2
    }
    private FightType fightType = FightType.ShouDong;

    public enum CameraType
    {
        One = 1,
        Two = 2
    }
    private CameraType cameraType = CameraType.One;

    // Use this for initialization
    void Start()
    {
        Initialization();
    }

    void Initialization()
    {
        Transform myTransform = this.transform;
        ArmyMoveOfCur = myTransform.Find("ArmyMoveOfCur").gameObject;
        ArmyMoveOfList = myTransform.Find("ArmyMoveList").gameObject;
        CheTuiGameObject = myTransform.Find("buttomRight/btns/CheTui").gameObject;
        FangYuGameObject = myTransform.Find("buttomRight/btns/FangYu").gameObject;
        ZiDongGameObject = myTransform.Find("buttomRight/btns/ZiDongZhanDou").gameObject;
        ZiDongUISprite = myTransform.Find("buttomRight/btns/ZiDongZhanDou").GetComponent<UISprite>();
        mHeroSkill = myTransform.Find("buttomRight/btns/HeroSkillBar").GetComponent<UISlider>();
        mOpenSkillChoose = myTransform.Find("buttomRight/btns/jinengBG");
        UIEventListener.Get(mOpenSkillChoose.gameObject).onClick += OpenSkillChoose;
        mCameraManger = myTransform.Find("buttomRight/btns/CameraManger").GetComponent<UISprite>();
        mCamera = GameObject.Find("Main Camera");
        mGameOverButton = myTransform.Find("buttomRight/GameOverButton");
        amryListPivot = myTransform.Find("ArmyListAnthor/Pivot").gameObject;
        UIEventListener.Get(mGameOverButton.gameObject).onClick += GameOverOfFight;
        BoolShowGameOver(false);
        //监听鼠标点击事件
        //ModelManager.GetModel<RoleModelManager>().MainRoleModel
        //倒计时
        mCountDown = myTransform.Find("countDown");
        mFirst = mCountDown.Find("first").GetComponent<UISprite>();
        mSecound = mCountDown.Find("secound").GetComponent<UISprite>();
        mCountDown.gameObject.SetActive(false);

        addEvent();
        updatePanel();
        SetAngryNum(XMLManager.baseInfo.GetBaseInfo().OnAngerValue);
        SetCurArmyMove();

        TopLeftParent = transform.Find("topLeft").gameObject;
        TopRightParent = transform.Find("topRight").gameObject;
        CameraMove();
    }

    /// <summary>
    /// 是否显示战斗结束
    /// </summary>
    /// <param name="isShow"></param>
    void BoolShowGameOver(bool isShow)
    {
        if (isShow)
        {
            if (XMLManager.VipCardInfo.GetVipCardById(RoleInfo.vipNo) != null)//RoleInfo.title >= XMLManager.baseInfo.GetBaseInfo().CityLevelOfGameOver && 
            {
                mGameOverButton.gameObject.SetActive(isShow);
            }
            else
            {
                mGameOverButton.gameObject.SetActive(false);
            }
        }
        else
        {
            mGameOverButton.gameObject.SetActive(isShow);
        }
    }

    /// <summary>
    /// 战斗结束
    /// </summary>
    /// <param name="go"></param>
    void GameOverOfFight(GameObject go)
    {
        SendMessageOfFight.Instance.SendFightQuickEndMessage(InitToFight.Instance.GetFightId);
        mGameOverButton.GetComponent<UIImageButton>().isEnabled = false;
    }

    /// <summary>
    /// 战斗中
    /// </summary>
    public void ShowPlayInfo(int leftPlayerHeadImage, string leftPlayerName, string leftPlayerGuideName, int rightPlayerHeadImage, string rightPlayerName, string rightPlayerGuideName, int rightHeroId)
    {
        string leftHero = "";
        string rightHero = "";
        //if (leftPlayerHeadImage == 0)
        //{
        //    leftHero = "photo_player_female";
        //    transform.FindChild("topLeft/topLeft/hero").GetComponent<UISprite>().spriteName = leftHero;
        //}
        //else
        //{
        //    leftHero = "photo_player_male";
        //    transform.FindChild("topLeft/topLeft/hero").GetComponent<UISprite>().spriteName = leftHero;
        //}
        UISprite myHeroIcon = transform.Find("topLeft/topLeft/hero").GetComponent<UISprite>();
        CreateHeroXMLInfo heroInfo = XMLManager.CreateHero.GetHeroInfo(RoleInfo.castleStyle, RoleInfo.roleSex);
        if (heroInfo != null)
        {
            myHeroIcon.gameObject.SetActive(true);
            myHeroIcon.spriteName = heroInfo.HeadImage;
        }
        else
        {
            myHeroIcon.gameObject.SetActive(false);
        }
        transform.Find("topLeft/topLeft/Name").GetComponent<UILabel>().preserveUserText = true;
        transform.Find("topLeft/topLeft/Name").GetComponent<UILabel>().MarkAsChanged();
        transform.Find("topLeft/topLeft/Name").GetComponent<UILabel>().text = leftPlayerName;
        transform.Find("topLeft/topLeft/GongHuiName").GetComponent<UILabel>().preserveUserText = true;
        transform.Find("topLeft/topLeft/GongHuiName").GetComponent<UILabel>().MarkAsChanged();
        transform.Find("topLeft/topLeft/GongHuiName").GetComponent<UILabel>().text = leftPlayerGuideName;

        //if (rightPlayerHeadImage == 0)
        //{
        //    rightHero = "photo_player_female";
        //    transform.FindChild("topRight/topRight/hero").GetComponent<UISprite>().spriteName = rightHero;
        //}
        //else
        //{
        //    rightHero = "photo_player_male";
        //    transform.FindChild("topRight/topRight/hero").GetComponent<UISprite>().spriteName = rightHero;
        //}
        HeroInfo rightHeroInfo = XMLManager.HeroInfo.GetHeroInfoByNo(rightHeroId);
        UISprite rightHeroIcon = transform.Find("topRight/topRight/hero").GetComponent<UISprite>();
        if (rightHeroInfo != null)
        {
            rightHeroIcon.gameObject.SetActive(true);
            rightHeroIcon.spriteName = rightHeroInfo.HeadImage;
        }
        else
        {
            rightHeroIcon.gameObject.SetActive(false);
        }
        transform.Find("topRight/topRight/Name").GetComponent<UILabel>().preserveUserText = true;
        transform.Find("topRight/topRight/Name").GetComponent<UILabel>().MarkAsChanged();
        transform.Find("topRight/topRight/Name").GetComponent<UILabel>().text = rightPlayerName;
        transform.Find("topRight/topRight/GongHuiName").GetComponent<UILabel>().preserveUserText = true;
        transform.Find("topRight/topRight/GongHuiName").GetComponent<UILabel>().MarkAsChanged();
        transform.Find("topRight/topRight/GongHuiName").GetComponent<UILabel>().text = rightPlayerGuideName;
    }

    private void CameraMove()
    {
        GameObject camera = GameObject.Find("Main Camera");

        Vector3 posTo = camera.transform.localPosition;
        Quaternion rotationTo = camera.transform.localRotation;

        camera.transform.localPosition = new Vector3(16, 4, 7);
        Vector3 cameraRotation = new Vector3(32, 300, 355);
        Quaternion rotation = Quaternion.identity;
        rotation.eulerAngles = cameraRotation;
        camera.transform.localRotation = rotation;
        UnityTimer.Start(this, 1f, delegate()
       {
           TweenPosition.Begin(camera, 3, posTo);
           TweenRotation.Begin(camera, 3, rotationTo);
           UnityTimer.Start(this, 3f, delegate()
           {
               StartCoroutine(InitToFight.Instance.ActionEffect("effect_zdks", this.gameObject));
           });
       });
    }
    /// <summary>
    /// 显示英雄头像
    /// </summary>
    /// <param name="leftHeroId"></param>
    /// <param name="rightHeroId"></param>
    public void ShowTopHero(int leftHeroId, int rightHeroId)
    {
        if (leftHeroId == 0)
        {
            TopLeftParent.SetActive(false);
        }
        else
        {
            TopLeftParent.SetActive(true);
        }

        if (rightHeroId == 0)
        {
            TopRightParent.SetActive(false);
        }
        else
        {
            TopRightParent.SetActive(true);
        }
    }

    /// <summary>
    /// 设置当前行动人的Icon
    /// </summary>
    private void SetCurArmyMove()
    {
        GameObject go = NGUITools.AddChild(amryListPivot, ArmyMoveOfCur);
        go.transform.localPosition = new Vector3(-410, -320, -1);
        go.AddComponent<ArmyMoveControl>();
        go.transform.name = "ArmyMoveOfCur";
        ArmyMoveOfCur = go;
    }

    /// <summary>
    /// 设置当前行动人的Icon
    /// </summary>
    /// <param name="groupId"></param>
    public void SetCurArmyIcon(int groupId)
    {
        StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(groupId);
        string spriteName = "";
        if (!res.getArmyType().ToString().StartsWith("5"))
        {
            spriteName = XMLManager.ArmyInfo.GetArmyById(res.getArmyType()).getFullImage();
            ArmyMoveOfCur.GetComponent<ArmyMoveControl>().SetArmyIcon(spriteName, false);
        }
        else
        {
            spriteName = XMLManager.TechBuildingInfos.GetInfoByNo(res.getArmyType()).ImgIcon; 
            ArmyMoveOfCur.GetComponent<ArmyMoveControl>().SetArmyIcon(spriteName, false);
        }
    }

    /// <summary>
    /// 设置移动顺序头像
    /// </summary>
    /// <param name="armyCount"></param>
    public void SetArmyMoveImage(int armyCount)
    {
        for (int i = 0; i < armyCount; i++)
        {
            GameObject go = NGUITools.AddChild(amryListPivot, ArmyMoveOfList);//this.gameObject
            go.transform.localPosition = new Vector3(-290 + i * 100, -320, 0);
            go.AddComponent<ArmyMoveControl>();
            if (!mDic.ContainsKey(i))
            {
                mDic.Add(i, go);
            }
        }
    }

    /// <summary>
    /// 设置兵种行动数值 
    /// </summary>
    /// <param name="list"></param>
    public void SetArmyMoveList(List<BattleUIArmyInfo> list)
    {
        int listCount = list.Count;
        for (int idx = 0; idx < listCount; idx++)
        {
            if (!mDic.ContainsKey(idx))
            {
                return;
            }
            BattleUIArmyInfo info = list[idx];
            string spriteName = "";
            if (!list[idx].Id.StartsWith("5"))
            {
                spriteName = XMLManager.ArmyInfo.GetArmyById(int.Parse(list[idx].Id)).getFullImage();
                ArmyMoveImage(idx).GetComponent<ArmyMoveControl>().SetArmyIcon(spriteName, info.IsMeorOther);
            }
            else
            {
                spriteName = XMLManager.TechBuildingInfos.GetInfoByNo(int.Parse(list[idx].Id)).ImgIcon;
                ArmyMoveImage(idx).GetComponent<ArmyMoveControl>().SetArmyIcon(spriteName, false);
            }
        }
    }

    public void ArmyIconMove()
    {
        for (int i = 0; i < mDic.Count; i++)
        {
            if (ArmyMoveImage(i) == null)
                continue;
            ArmyMoveImage(i).GetComponent<ArmyMoveControl>().SetArmyIconMove(mDic.Count);
        }
    }

    public void DeleteArmy(string actionList)
    {
        for (int i = 0; i < mDic.Count; i++)
        {
            if (ArmyMoveImage(i) == null)
            {
                continue;
            }
            Destroy(ArmyMoveImage(i));
        }
        mDic.Clear();
        InitToFight.Instance.GetActionList(actionList, 0);
    }
    /// <summary>
    /// 设置按钮
    /// </summary>
    /// <param name="idx"></param>
    /// <returns></returns>
    private GameObject ArmyMoveImage(int idx)
    {
        if (mDic.ContainsKey(idx))
        {
            return mDic[idx];
        }
        return null;
    }
    /// <summary>
    /// 自动/取消自动 战斗
    /// </summary>
    /// <param name="isAuto"></param>
    public void SetIsAutoFight(bool isAuto)
    {
        RegisterControl register = GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>();
        if (isAuto)
        {
            register.SetRegisterDate(UITextConfig.Instance.GetUIText("ZidongZhanDou"));
            fightType = FightType.ZiDong;
        }
        else
        {
            register.SetRegisterDate(UITextConfig.Instance.GetUIText("ShouDongZhanDou"));
            fightType = FightType.ShouDong;
        }
        updatePanel();
        BoolShowGameOver(isAuto);
    }

    /// <summary>
    /// 设置怒气值1-100
    /// </summary>
    /// <param name="num"></param>
    public void SetAngryNum(int num)
    {
        angryNum = num;
        isUpdateAngry = true;
    }


    /// <summary>
    /// 战斗按钮
    /// </summary>
    private void addEvent()
    {
        addEventOfChild(transform.Find("buttomRight/btns").gameObject);
        UIEventListener.Get(transform.Find("buttomLeft/liaotianBtn").gameObject).onClick += OnBtnsClick;

        TopLeft = transform.Find("topLeft/topLeft").gameObject;
        TopRight = transform.Find("topRight/topRight").gameObject;

        UIEventListener.Get(transform.Find("topLeft/topLeft/bg/bgleft").gameObject).onClick += OnHeroInfoPos;
        UIEventListener.Get(transform.Find("topRight/topRight/bg/bgright").gameObject).onClick += OnHeroInfoPos;

        TopLeftEx = transform.Find("topLeft/topLeftEx").gameObject;
        TopRightEx = transform.Find("topRight/topRightEx").gameObject;

        TopLeftEx.SetActive(false);
        TopRightEx.SetActive(false);

        UIEventListener.Get(transform.Find("topLeft/topLeftEx/AddLeft").gameObject).onClick += OnAddHeroInfo;
        UIEventListener.Get(transform.Find("topRight/topRightEx/AddRight").gameObject).onClick += OnAddHeroInfo;
    }

    /// <summary>
    /// 战斗按钮
    /// </summary>
    /// <param name="go"></param>
    private void addEventOfChild(GameObject go)
    {
        Transform goTransform = go.transform;
        for (int idx = 0; idx < goTransform.childCount; idx++)
        {
            UIEventListener.Get(goTransform.GetChild(idx).gameObject).onClick += OnBtnsClick;
        }
    }

    /// <summary>
    /// 右下方按钮
    /// </summary>
    /// <param name="go"></param>
    private void OnBtnsClick(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        switch (go.name)
        {
            case "CheTui"://撤退
                InitToFight.Instance.bUIShow = true;
                GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
                DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
                dbc.SetDialogBoxContent(Global.Text.GetText("CuiTuiIcon"));
                dbc.ShowButton(true);
                dbc.ShowNumControl(false);
                dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, OnSure);
                dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Cancel, OnCancel);
                break;
            case "FangYu"://防御
                if (bIsDefense)
                {
                    SendMessageOfFight.Instance.SendGroupDefenseMessage(InitToFight.Instance.GetFightId);
                    bIsDefense = false;
                    UnityTimer.Start(this, 0.25f, delegate()
                    {
                        bIsDefense = true;
                    });
                }
                break;
            case "ZiDongZhanDou"://自动
                SendMessageOfFight.Instance.SendRoleAutoChangeMessage(InitToFight.Instance.GetFightId);
                break;
            case "liaotianBtn"://聊天
                break;
            case "CameraManger":
                CameeraFov2();
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// 显示/隐藏 英雄头像
    /// </summary>
    /// <param name="go"></param>
    private void OnHeroInfoPos(GameObject go)
    {
        if (go.name == "bgleft")
        {
            if (TopLeft.GetComponent<TweenPosition>() == null)
            {
                TopLeft.AddComponent<TweenPosition>();
            }
            TweenPosition.Begin(TopLeft, 0.4f, new Vector3(-280, 65, 0));
            UnityTimer.Start(this, 0.4f, delegate()
            {
                TopLeftEx.SetActive(true);
            });
        }
        else
        {
            if (TopRight.GetComponent<TweenPosition>() == null)
            {
                TopRight.AddComponent<TweenPosition>();
            }
            TweenPosition.Begin(TopRight, 0.4f, new Vector3(280, 65, 0));
            UnityTimer.Start(this, 0.5f, delegate()
            {
                TopRightEx.SetActive(true);
            });
        }
    }

    /// <summary>
    /// 显示/隐藏 英雄头像
    /// </summary>
    /// <param name="go"></param>
    private void OnAddHeroInfo(GameObject go)
    {
        if (go.name == "AddLeft")
        {
            if (TopLeft.GetComponent<TweenPosition>() == null)
            {
                TopLeft.AddComponent<TweenPosition>();
            }
            TweenPosition.Begin(TopLeft, 0.4f, new Vector3(10, 65, 0));
            TopLeftEx.SetActive(false);
        }
        else
        {
            if (TopRight.GetComponent<TweenPosition>() == null)
            {
                TopRight.AddComponent<TweenPosition>();
            }
            TweenPosition.Begin(TopRight, 0.4f, new Vector3(-6, 65, 0));
            TopRightEx.SetActive(false);
        }
    }

    /// <summary>
    /// 自动/取消自动 战斗
    /// </summary>
    private void updatePanel()
    {
        ZiDongUISprite.spriteName = (fightType == FightType.ShouDong ? "hero_zhandoujiemian_16" : "hero_zhandoujiemian_19");
    }

    /// <summary>
    /// 相机是否放大缩小
    /// </summary>
    private void CameeraFov2()
    {
        if (cameraType == CameraType.One)
        {
            cameraType = CameraType.Two;
            mCamera.GetComponent<Camera>().fieldOfView = 28;
            RunToFight.Instance.AddComponentOfTBPan();
        }
        else
        {
            cameraType = CameraType.One;
            mCamera.GetComponent<Camera>().fieldOfView = 45;
            RunToFight.Instance.ReMoveComponentOfTBPan();
            RunToFight.Instance.ScenesBackToFirsthand();
        }
        mCameraManger.spriteName = (cameraType == CameraType.One ? "hero_zhandoujiemian_38" : "hero_zhandoujiemian_37");

    }

    /// <summary>
    /// 设置英雄的魔法值
    /// </summary>
    /// <param name="heroMp"></param>
    public void SetHeroSkillMP(int heroMp)
    {
        if (MagicOfHero.Instance.mHeroInittialMP != 0 && !Global.mIsUseSkill)
        {
            float nowHeroMo = (float)heroMp / MagicOfHero.Instance.mHeroInittialMP;
            TweenSlider.Begin(mHeroSkill.gameObject, 1f, nowHeroMo);
        }
    }

    /// <summary>
    /// 响应打开技能的操作
    /// </summary>
    /// <param name="go"></param>
    void OpenSkillChoose(GameObject go)
    {
        if (InitToFight.Instance.GetHeroSkillInfoByIndex(0) == null)
            return;
        if (Global.mIsMeAtion && Global.mYetUsedSkill)
        {
            if (!GUIManager.Instance.GetUIView(UIConfig.MagicBookPanel))
            {
                GUIManager.Instance.AddUIView(UIConfig.MagicBookPanel);
            }
            GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>().ShowOrHideArmyNum(false);
        }
    }
    /// <summary>
    /// 魔法按钮是否可点击
    /// </summary>
    /// <param name="isDisable"></param>
    public void BoolCanOnClickSkillChoose(bool isDisable)
    {
        mOpenSkillChoose.transform.GetComponent<UIImageButton>().isEnabled = false;
        if (InitToFight.Instance.GetHeroSkillInfoByIndex(0) != null && MagicOfHero.Instance.mCurMp != 0)
        {
            mOpenSkillChoose.transform.GetComponent<UIImageButton>().isEnabled = isDisable;
        }
    }

    /// <summary>
    /// 怒气值满了后显示特效
    /// </summary>
    /// <param name="isShow"></param>
    public void ShowSkillEffect(bool isShow)
    {
        transform.Find("buttomRight/SkillEffect").gameObject.SetActive(isShow);
    }


    private void OnSure(GameObject go)
    {
        InitToFight.Instance.bUIShow = false;
        SendMessageOfFight.Instance.SendGroupRunWayMessage(InitToFight.Instance.GetFightId);
    }

    private void OnCancel(GameObject go)
    {
        InitToFight.Instance.bUIShow = false;
        GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
    }

    /// <summary>
    /// 显示倒计时
    /// </summary>
    public void ShowCountDown(bool isShow)
    {
        bIsShowCount = isShow;
        if (!isShow)
        {
            mFirst.spriteName = "hero_zhandouhuihe_" + 1 + ".png";
            mSecound.spriteName = "hero_zhandouhuihe_" + 5 + ".png";
        }
        if (isShow)
        {
            mFirst.color = Color.white;
            mSecound.color = Color.white;
            mCountDownNum = 14;
        }
        mCountDown.gameObject.SetActive(isShow);
    }

    /// <summary>
    /// 设置倒计时
    /// </summary>
    /// <param name="seconds"></param>
    public void SetCountDown(int countDownNum)
    {
        if (countDownNum == 0)
            mCountDown.gameObject.SetActive(false);
        int firstNum = countDownNum / 10;
        mFirst.spriteName = "hero_zhandouhuihe_" + firstNum + ".png";
        int secound = countDownNum % 10;
        if (firstNum == 0 && secound <= 3)
        {
            mFirst.color = Color.red;
            mSecound.color = Color.red;
        }
        else
        {
            mFirst.color = Color.white;
            mSecound.color = Color.white;
        }
        mSecound.spriteName = "hero_zhandouhuihe_" + secound + ".png";
    }

    // Update is called once per frame
    void Update()
    {
        if (bIsShowCount)
        {
            mTimes += Time.deltaTime;
            if (mTimes > 1f)
            {
                mTimes = 0f;
                if (mCountDownNum < 0)
                {
                    return;
                }
                SetCountDown(mCountDownNum);
                mCountDownNum--;
            }
        }
    }
}