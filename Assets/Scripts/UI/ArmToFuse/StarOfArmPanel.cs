using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class StarOfArmPanel : MonoBehaviour
{
    static private StarOfArmPanel mInstance;
    static public StarOfArmPanel Instance
    {
        set
        {
            mInstance = value;
        }
        get
        {
            return mInstance;
        }
    }

    Transform myTransform = null;
    //=========Public=========
    Transform mPublic = null;
    GameObject mArmChild = null;
    Transform mArmList = null;
    Transform mClosePanel = null;

    //=========StarUp=========
    Transform mStarUp = null;
    Transform mItemList = null;
    UILabel mArmChooseTipLabel = null;
    Transform mArmAlreadyChoose = null;
    UILabel mGoldNum = null;
    UILabel mWoodNum = null;
    UILabel mOreNum = null;
    UILabel mCrystalNum = null;
    UILabel mItemListYetLabel = null;
    Transform mItemListYet = null;
    GameObject mSoulStoneItem = null;
    Transform mStarUpButton = null;
    Transform mStarUpExp = null;
    Transform mStarUpExp1 = null;
    UILabel mStarUpExp1Label = null;

    UILabel mSoulStoneNum = null;

    //=========Other==========
    Dictionary<int, int> mSoulDic = new Dictionary<int, int>();
    List<int> mYetEquipSoulNum = new List<int>();
    public ArmyStarUpInfo mStarUpInfoOfArmy = null;
    public int mBefore = 0;
    public int mArmyLimit = 0;
    int mMaxRowOfArm = 3;            //每行兵种的最大个数
    int mYetSoulCount = 0;           //已经使用魂石的个数
    int mMaxEquipSoulCount = 10;     //可以装备魂石的个数

    int mMaxRowOfSoul = 6;           //每行魂石的最大显示个数

    public int mNeedStarUpArmId = 0;
    public int mCurStar = 0;         //当前星级
    int mGold = 0;
    int mWood = 0;
    int mOre = 0;
    int mCrystal = 0;
    int mCanStarUpExp = 0;
    bool bEnterPress = false;

    // Use this for initialization
    void Awake()
    {
        GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);
        Initialization();
        SendMessageOfArmyFuse.Instance.SendArmyStarUpInfo();
        AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
    }

    /// <summary>
    /// 初始化
    /// </summary>
    private void Initialization()
    {
        mInstance = this;
        myTransform = this.transform;

        mPublic = myTransform.Find("Public");
        mArmList = mPublic.Find("ArmList");
        mArmChild = mPublic.Find("ArmChooseItem").gameObject;
        mClosePanel = mPublic.Find("CloseButton");
        UIEventListener.Get(mClosePanel.gameObject).onClick += OnClick;

        mStarUp = myTransform.Find("StarUp");
        mItemList = mStarUp.Find("ItemList");
        mArmChooseTipLabel = mStarUp.Find("ArmChooseTipLabel").GetComponent<UILabel>();
        mArmChooseTipLabel.text = Global.Text.GetText("ArmChooseTip");
        mArmChooseTipLabel.enabled = false;
        mArmAlreadyChoose = mStarUp.Find("ArmAlreadyChoose");
        UIEventListener.Get(mArmAlreadyChoose.gameObject).onDrop += OnDropYetChooseArm;
        UIEventListener.Get(mArmAlreadyChoose.gameObject).onClick += OnClickYetChooseArm;
        UIEventListener.Get(mArmAlreadyChoose.gameObject).onPress += OnClickYetChooseArm;
        mArmAlreadyChoose.Find("Label").GetComponent<UILabel>().text = Global.Text.GetText("ArmAlreadyChoose");

        mGoldNum = mStarUp.Find("GoldNum").Find("Label").GetComponent<UILabel>();
        mWoodNum = mStarUp.Find("WoodNum").Find("Label").GetComponent<UILabel>();
        mOreNum = mStarUp.Find("OreNum").Find("Label").GetComponent<UILabel>();
        mCrystalNum = mStarUp.Find("CrystalNum").Find("Label").GetComponent<UILabel>();
        mItemListYetLabel = mStarUp.Find("ItemListYetLabel").GetComponent<UILabel>();
        mItemListYet = mStarUp.Find("ItemListYet");
        mSoulStoneItem = mStarUp.Find("SoulStoneItem").gameObject;
        mStarUpButton = mStarUp.Find("StarUpButton");
        UIEventListener.Get(mStarUpButton.gameObject).onClick += OnClick;
        mStarUpButton.GetComponent<UIImageButton>().isEnabled = false;

        mStarUpExp = mStarUp.Find("StarUpExp");
        mStarUpExp1 = mStarUp.Find("StarUpExp1");
        mStarUpExp1Label = mStarUp.Find("StarUpExp1Label").GetComponent<UILabel>();

        mSoulStoneNum = mStarUp.Find("SoulStoneNum").GetComponent<UILabel>();

        ShowEquipSoulCount();
        ShowStarUpConsume();
        CreateEquipSoulFrame();
    }

    /// <summary>
    /// 鼠标点击事件
    /// </summary>
    /// <param name="go"></param>
    void OnClick(GameObject go)
    {
        switch (go.name)
        {
            case "CloseButton":
                if (GUIManager.Instance.GetUIView(UIConfig.StarOfArm))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.StarOfArm);
                }
                break;
            case "StarUpButton":
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
                OnClickOfStarUpButton();
                break;
        }
    }

    /// <summary>
    /// 拖拽到升星的地方
    /// </summary>
    /// <param name="go"></param>
    /// <param name="to"></param>
    void OnDropYetChooseArm(GameObject go, GameObject to)
    {
        if (mStarUpInfoOfArmy.getStar() >= 7)
            return;
        if (go != null && to != null && to.name.StartsWith("ArmInfo"))
        {
            mCanStarUpExp = 0;
            GameObject yetDropArm = NGUITools.AddChild(go, to);
            yetDropArm.transform.name = "yetDropArm";
            yetDropArm.transform.localPosition = new Vector3(0, 0, -0.09f);
            BoolShowArmChooseTip(go, false);
            ClearArmList();
            CreateSoulList(InItToCallAndStarUpOfArm.Instance.mSoulList);
            ShowCurExpInfo(mStarUpInfoOfArmy);
            mBefore = mStarUpInfoOfArmy.getStar();
            mArmyLimit = mStarUpInfoOfArmy.getArmyLimit();
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhuangbeibudui);
        }
    }

    /// <summary>
    /// 点击升星按钮响应的事件
    /// </summary>
    void OnClickOfStarUpButton()
    {
        if (!InItToCallAndStarUpOfArm.Instance.isStarUpReq)
        {
            InItToCallAndStarUpOfArm.Instance.isStarUpReq = true;
            string soulNumber = "";
            if (mYetEquipSoulNum.Count > 0)
            {
                int index = mYetEquipSoulNum.Count;
                for (int i = 0; i < index; i++)
                {
                    soulNumber = soulNumber + mYetEquipSoulNum[i].ToString() + ";";
                }
            }
            SendMessageOfArmyFuse.Instance.SendArmyStarUpReq(mNeedStarUpArmId, soulNumber);
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        }
    }

    /// <summary>
    /// 处理升星后的操作
    /// </summary>
    public void ReceiveStarUpAfter()
    {
        mYetSoulCount = 0;
        ShowEquipSoulCount();

        //设置可以升到的经验
        mCanStarUpExp = 0;
        ShowCurExpInfo(mStarUpInfoOfArmy);

        //使用魂石的消耗
        mGold = 0;
        mWood = 0;
        mOre = 0;
        mCrystal = 0;
        ShowStarUpConsume();

        CreateSoulList(InItToCallAndStarUpOfArm.Instance.mSoulList);
        ClearYetSoul();

        if (mArmAlreadyChoose.Find("yetDropArm") != null)
        {
            mCurStar = mStarUpInfoOfArmy.getStar();
            mArmAlreadyChoose.Find("yetDropArm").GetComponent<ArmChooseItem>().SetStarLevel(mCurStar);

        }
        UnityTimer.Start(this, 1f, delegate()
        {
            InItToCallAndStarUpOfArm.Instance.isStarUpReq = false;
        });
    }

    /// <summary>
    /// 重新选择兵种
    /// </summary>
    /// <param name="go"></param>
    void OnClickYetChooseArm(GameObject go)
    {
        if (go != null)
        {
            BoolShowArmChooseTip(go, true);
            if (go.transform.Find("yetDropArm") != null)
            {
                Destroy(go.transform.Find("yetDropArm").gameObject);
            }
            ClearSoulList();
            InItToCallAndStarUpOfArm.Instance.CreateStarUpArmList();
            ClearYetSoul();
            mYetSoulCount = 0;
            ShowEquipSoulCount();
            ShowCurExpInfo(null);
            //使用魂石的消耗
            mGold = 0;
            mWood = 0;
            mOre = 0;
            mCrystal = 0;
            ShowStarUpConsume();
            mItemList = null;
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_xuanzebudui);
        }
    }

    void OnClickYetChooseArm(GameObject go, bool isPress)
    {
        if (go != null)
        {
            BoolShowArmChooseTip(go, true);
            if (go.transform.Find("yetDropArm") != null)
            {
                Destroy(go.transform.Find("yetDropArm").gameObject);
            }
            ClearSoulList();
            InItToCallAndStarUpOfArm.Instance.CreateStarUpArmList();
            ClearYetSoul();
            mYetSoulCount = 0;
            ShowEquipSoulCount();
            ShowCurExpInfo(null);
            //使用魂石的消耗
            mGold = 0;
            mWood = 0;
            mOre = 0;
            mCrystal = 0;
            ShowStarUpConsume();
            mItemList = null;
        }
    }

    /// <summary>
    /// 是否显示提示
    /// </summary>
    /// <param name="go"></param>
    /// <param name="isShow"></param>
    private void BoolShowArmChooseTip(GameObject go, bool isShow)
    {
        go.transform.Find("CurFuseBack").GetComponent<UISprite>().enabled = isShow;
        go.transform.Find("Label").GetComponent<UILabel>().enabled = isShow;
        mArmChooseTipLabel.enabled = !isShow;
    }

    /// <summary>
    /// 创建兵种列表
    /// </summary>
    /// <param name="index"></param>
    public void CreateArmList(int index, ArmyStarUpInfo armStarUpInfo)
    {
        UnityTimer.Start(this, 0.05f * index, delegate()
        {
            GameObject go = NGUITools.AddChild(mArmList.gameObject, mArmChild);
            go.transform.name = "ArmInfo" + index;
            go.transform.localPosition = new Vector3(-180 + (int)(index % mMaxRowOfArm) * 176, 64 - (int)(index / mMaxRowOfArm) * 228, -0.09f);
            ArmChooseItem armInfo = go.transform.GetComponent<ArmChooseItem>();

            ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(armStarUpInfo.getArmyId());
            armInfo.SetArmName(armyInfo.getName());
            armInfo.SetArmPhoto(armyInfo.getFullImage(), false);
            armInfo.BoolIsNew(false);
            armInfo.BoolIsLock(true);
            armInfo.SetStarLevel(armStarUpInfo.getStar());
            armInfo.SetArmyStep(armyInfo.Rank);
            if (armStarUpInfo.getStar() >= 7)                  //7表示满星
                armInfo.BoolIsLock(false);
            UIEventListener.Get(go).onDrag += DragEvent;
            UIEventListener.Get(go).onPress += OnPress;
            UIEventListener.Get(go).onClick += OnShowArmyInfo;
        });
        ShowSoulStoneNum(InItToCallAndStarUpOfArm.Instance.mSoulList);
    }


    void DragEvent(GameObject go, Vector2 delta)
    {
        bEnterPress = false;
    }

    void OnShowArmyInfo(GameObject go)
    {
        if (!bEnterPress)
        {
            GUIManager.Instance.AddUIView(UIConfig.ArmInfoPanel);
            ArmyStarUpInfo info = InItToCallAndStarUpOfArm.Instance.GetArmIdByArmDic(int.Parse(go.name.Substring(7)));
            ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(info.getArmyId());
            ArmInfoPanel.Instance.SetArmyInfo(armyInfo, info.getStar(), info.getArmyLimit());
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        }
    }

    void OnPress(GameObject go, bool isPress)
    {
        if (isPress)
        {
            bEnterPress = true;
            if (go != null)
            {
                mStarUpInfoOfArmy = InItToCallAndStarUpOfArm.Instance.GetArmIdByArmDic(int.Parse(go.name.Substring(7)));
                mNeedStarUpArmId = mStarUpInfoOfArmy.getArmyId();
            }
            if (mStarUpInfoOfArmy.getStar() >= 7)
                return;
            UnityTimer.Start(this, 0.1f, delegate()
            {
                if (go != null && bEnterPress)
                {
                    if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) == null)
                    {
                        GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);
                        GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(true);
                    }
                    else
                    {
                        GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(true);
                    }
                    if (go != null)
                    {
                        CurosrIconControl icon = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
                        icon.SetGameObject(go);
                        bEnterPress = false;
                    }
                    mCurStar = mStarUpInfoOfArmy.getStar();
                    if (mCurStar >= 7)
                    {
                        mStarUpButton.GetComponent<UIImageButton>().isEnabled = false;
                    }
                    AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_xuanzebudui);
                }
            });
        }
        else
        {
            if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
            {
                GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(false);
                bEnterPress = false;
            }
        }
    }

    /// <summary>
    /// 清除兵种List
    /// </summary>
    public void ClearArmList()
    {
        int index = mArmList.childCount;
        for (int i = 0; i < index; i++)
        {
            Destroy(mArmList.GetChild(i).gameObject);
        }
    }

    /// <summary>
    /// 用于创建魂石列表
    /// </summary>
    public void CreateSoulList(List<SoulRockInfo> soulList)
    {
        mItemList = mStarUp.Find("ItemList");
        mSoulDic.Clear();
        ClearSoulList();
        int index = soulList.Count;
        int soulNum = 0;
        for (int i = 0; i < index; i++)
        {
            for (int j = soulNum; j < soulNum + soulList[i].getNum(); j++)
            {
                CreateSoul(j, soulList[i].getNo());
            }
            soulNum = soulNum + soulList[i].getNum();
        }
        ShowSoulStoneNum(soulList);
    }

    private void CreateSoul(int incex, int soulId)
    {
        if (mArmAlreadyChoose.Find("yetDropArm") == null)
        {
            ClearSoulList();
            return;
        }
        UnityTimer.Start(this, 0.05f * incex, delegate()
        {
            if (mItemList == null)
                return;
            GameObject go = NGUITools.AddChild(mItemList.gameObject, mSoulStoneItem);
            go.AddComponent<UIDragPanelContents>();
            go.transform.name = "SoulInfo" + incex;
            go.transform.localPosition = new Vector3(-220 + 86 * (int)(incex % mMaxRowOfSoul), 183 - 90 * (int)(incex / mMaxRowOfSoul), -0.3f);
            ArmyComposeInfo info = XMLManager.armyCompose.GetArmyComposeById(soulId);
            go.transform.GetComponent<SoulStoneItem>().SetIcon(info.Icon);
            go.transform.GetComponent<SoulStoneItem>().SetSoulName(info.Name);
            go.transform.GetComponent<SoulStoneItem>().IsShowUseBack(true);
            go.transform.GetComponent<SoulStoneItem>().IsShowUse(false);
            UIEventListener.Get(go).onClick += OnClickOfSoul;
            if (mSoulDic.ContainsKey(incex))
                mSoulDic.Remove(incex);
            mSoulDic.Add(incex, soulId);
        });
    }
    /// <summary>
    /// 获取魂石Id
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    private int GetSoulId(int index)
    {
        if (mSoulDic.ContainsKey(index))
            return mSoulDic[index];
        return 0;
    }

    /// <summary>
    /// 响应点击事件
    /// </summary>
    /// <param name="go"></param>
    void OnClickOfSoul(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_Daoju);
        if (!go.transform.GetComponent<SoulStoneItem>().mIsUse.enabled)
        {
            if (mYetSoulCount < mMaxEquipSoulCount && mCurStar < 7)
            {
                ShowYetSoul(int.Parse(go.name.Substring(8)));
                if (mYetSoulCount < mMaxEquipSoulCount)
                {
                    go.transform.GetComponent<SoulStoneItem>().IsShowUse(true);
                    ++mYetSoulCount;
                    ShowEquipSoulCount();
                }
            }
        }
        else
        {
            int soulNumber = int.Parse(go.transform.name.Substring(8));
            Transform yetChooseItem = mItemListYet.Find("YetSoul" + soulNumber);
            if (yetChooseItem != null)
            {
                yetChooseItem.GetComponent<SoulStoneItem>().SetIcon("");
                yetChooseItem.GetComponent<SoulStoneItem>().SetSoulName("");
                go.GetComponent<SoulStoneItem>().IsShowUse(false);
                yetChooseItem.transform.name = "YetSoul";
                if (mYetSoulCount > 0)
                {
                    --mYetSoulCount;
                    ShowEquipSoulCount();
                }

                ArmyComposeInfo info = XMLManager.armyCompose.GetArmyComposeById(GetSoulId(soulNumber));
                mYetEquipSoulNum.Remove(info.No);
                //设置可以升到的经验
                mCanStarUpExp = mCanStarUpExp - info.Exp;
                ShowCurExpInfo(mStarUpInfoOfArmy);

                //使用魂石的消耗
                mGold = mGold - info.GoldCost;
                mWood = mWood - info.WoodCost;
                mOre = mOre - info.RockCost;
                mCrystal = mCrystal - info.CrystalCost;
                ShowStarUpConsume();
            }
        }
    }

    /// <summary>
    /// 删除魂石列表
    /// </summary>
    private void ClearSoulList()
    {
        if (mItemList == null)
            return;
        int index = mItemList.childCount;
        for (int i = 0; i < index; i++)
        {
            Destroy(mItemList.GetChild(i).gameObject);
        }
    }

    /// <summary>
    /// 显示魂石数量
    /// </summary>
    /// <param name="soulRockNum"></param>
    public void ShowSoulStoneNum(List<SoulRockInfo> soulList)
    {
        int index = soulList.Count;
        int soulNum = 0;
        for (int i = 0; i < index; i++)
        {
            soulNum = soulNum + soulList[i].getNum();
        }
        if (soulNum >= 190)
        {
            mSoulStoneNum.text = Global.Text.GetText("SoulStoneNum") + "[ff0000]" + soulNum.ToString() + "/200" + "[-]";
        }
        else
        {
            mSoulStoneNum.text = Global.Text.GetText("SoulStoneNum") + "[00ff00]" + soulNum.ToString() + "/200" + "[-]";
        }
    }

    /// <summary>
    /// 显示升星的消耗
    /// </summary>
    private void ShowStarUpConsume()
    {
        if (mGold > RoleInfo.goldCost)
        {
            mGoldNum.color = Color.red;
        }
        else
        {
            mGoldNum.color = new Color(250, 185, 5);
        }
        mGoldNum.text = mGold.ToString();
        if (mWood > RoleInfo.woodCost)
        {
            mWoodNum.color = Color.red;
        }
        else
        {
            mWoodNum.color = new Color(250, 185, 5);
        }
        mWoodNum.text = mWood.ToString();
        if (mOre > RoleInfo.rockCost)
        {
            mOreNum.color = Color.red;
        }
        else
        {
            mOreNum.color = new Color(250, 185, 5);
        }
        mOreNum.text = mOre.ToString();
        if (mCrystal > RoleInfo.crystalCost)
        {
            mCrystalNum.color = Color.red;
        }
        else
        {
            mCrystalNum.color = new Color(250, 185, 5);
        }
        mCrystalNum.text = mCrystal.ToString();
    }

    /// <summary>
    /// 显示已经装备魂石的数量
    /// </summary>
    private void ShowEquipSoulCount()
    {
        mItemListYetLabel.text = mYetSoulCount + "/" + mMaxEquipSoulCount;
        if (mYetSoulCount > 0)
        {
            mStarUpButton.GetComponent<UIImageButton>().isEnabled = true;
        }
        else
        {
            mStarUpButton.GetComponent<UIImageButton>().isEnabled = false;
            mYetEquipSoulNum.Clear();
        }
    }

    /// <summary>
    /// 用于显示可装备魂石的背景框
    /// </summary>
    private void CreateEquipSoulFrame()
    {
        for (int i = 0; i < mMaxEquipSoulCount; i++)
        {
            GameObject go = NGUITools.AddChild(mItemListYet.gameObject, mSoulStoneItem);
            go.AddComponent<UIDragPanelContents>();
            go.transform.name = "YetSoul";
            go.transform.localPosition = new Vector3(-66 + 86 * i, -7.9f, 0);
            go.transform.GetComponent<SoulStoneItem>().SetIcon("");
            go.transform.GetComponent<SoulStoneItem>().SetSoulName("");
            go.transform.GetComponent<SoulStoneItem>().IsShowUseBack(false);
            go.transform.GetComponent<SoulStoneItem>().IsShowUse(false);
        }
    }


    /// <summary>
    /// 在装备栏显示魂石
    /// </summary>
    /// <param name="soulNumber"></param>
    private void ShowYetSoul(int soulNumber)
    {
        int soulId = GetSoulId(soulNumber);
        ArmyComposeInfo info = XMLManager.armyCompose.GetArmyComposeById(soulId);
        mYetEquipSoulNum.Add(soulId);
        //设置可以升到的经验
        mCanStarUpExp = mCanStarUpExp + info.Exp;
        ShowCurExpInfo(mStarUpInfoOfArmy);

        //使用魂石的消耗
        mGold = mGold + info.GoldCost;
        mWood = mWood + info.WoodCost;
        mOre = mOre + info.RockCost;
        mCrystal = mCrystal + info.CrystalCost;
        ShowStarUpConsume();
        for (int i = 0; i < mMaxEquipSoulCount; i++)
        {
            if (!mItemListYet.GetChild(i).GetComponent<SoulStoneItem>().mIcon.GetComponent<UISprite>().enabled)
            {
                mItemListYet.GetChild(i).name = "YetSoul" + soulNumber;
                mItemListYet.GetChild(i).GetComponent<SoulStoneItem>().SetIcon(info.Icon);
                mItemListYet.GetChild(i).GetComponent<SoulStoneItem>().SetSoulName(info.Name);
                return;
            }
        }
    }

    /// <summary>
    /// 清除魂石装备栏的Icon
    /// </summary>
    private void ClearYetSoul()
    {
        for (int i = 0; i < mMaxEquipSoulCount; i++)
        {
            mItemListYet.GetChild(i).GetComponent<SoulStoneItem>().SetIcon("");
            mItemListYet.GetChild(i).GetComponent<SoulStoneItem>().SetSoulName("");
        }
    }

    /// <summary>
    /// 显示当前经验的进度条和百分比
    /// </summary>
    /// <param name="armyStarUpInfo"></param>
    private void ShowCurExpInfo(ArmyStarUpInfo armyStarUpInfo)
    {
        float curExp = 0;
        float canGetExp = 0;
        if (armyStarUpInfo != null && armyStarUpInfo.getStar() != 7)
        {
            curExp = (float)armyStarUpInfo.getExp() / armyStarUpInfo.getNextExp();
            if (mStarUpExp.GetComponent<UISlider>().sliderValue <= curExp)
                TweenSlider.Begin(mStarUpExp1.gameObject, 1f, curExp);
            else if (mBefore < armyStarUpInfo.getStar())
            {
                float total = 1 - mStarUpExp1.GetComponent<UISlider>().sliderValue + curExp;
                TweenSlider ts = TweenSlider.Begin(mStarUpExp1.gameObject, (1 - mStarUpExp1.GetComponent<UISlider>().sliderValue) / total, 1);
                ts.onFinished = (UITweener tween) =>
                {
                    mStarUpExp1.GetComponent<UISlider>().sliderValue = 0;
                    TweenSlider.Begin(mStarUpExp1.gameObject, curExp / total, curExp);
                };
            }
            else
            {
                TweenSlider.Begin(mStarUpExp1.gameObject, 1f, curExp);
            }
            mStarUpExp1Label.text = (int)(curExp * 100) + "%";
            canGetExp = (float)(mCanStarUpExp + armyStarUpInfo.getExp()) / armyStarUpInfo.getNextExp();
            mStarUpExp.GetComponent<UISlider>().sliderValue = canGetExp;
        }
        else
        {
            mStarUpExp1Label.text = 0 + "%";
            mStarUpExp1.GetComponent<UISlider>().sliderValue = 0;
            mStarUpExp.GetComponent<UISlider>().sliderValue = 0;
        }
    }
}
