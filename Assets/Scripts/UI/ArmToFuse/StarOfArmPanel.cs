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
    // Retain an unresolved mutation across view close/reopen, scoped to its player/server.
    private sealed class StarRequestSnapshot
    {
        public int version, roleId, armyId, star, exp;
        public string server, key;
        public readonly Dictionary<int, int> owned = new Dictionary<int, int>();
        public readonly Dictionary<int, int> selected = new Dictionary<int, int>();
    }
    private static readonly Dictionary<string, StarRequestSnapshot> unresolvedStarRequests = new Dictionary<string, StarRequestSnapshot>();
    private static readonly Dictionary<string, StarRequestSnapshot> confirmedStarGuideRequests = new Dictionary<string, StarRequestSnapshot>();
    private StarRequestSnapshot starRequestSnapshot;
    private const int MaxStarRecoveryQueries = 3;
    private const float StarRecoveryTimeout = 10f;
    private int starRecoveryAttempts;
    private int starRecoveryGeneration;
    private bool starRecoveryStarted;
    private bool starRequestOutcomeUncertain;
    private bool starPanelDestroyed;
    private static int nextStarRequestVersion;
    private int starRequestVersion;
    private bool starRequestPending;
    private bool starRecoveryQueryPending;
    public int NextStarRequestVersion { get { return nextStarRequestVersion + 1; } }
    public bool HasPendingStarRequest { get { return starRequestPending; } }
    public bool IsRecoveringStarRequest { get { return starRecoveryStarted; } }
    public bool IsStarRequestOutcomeUncertain { get { return starRequestOutcomeUncertain; } }
    public event System.Action<StarOfArmPanel, int> StarUpgradeSucceeded;
    public event System.Action<StarOfArmPanel, int> StarUpgradeRecovered;

    // Use this for initialization
    void Awake()
    {
        GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);
        Initialization();
        RestorePendingStarRequest();
        if (starRequestPending) RequestStarStateRecovery();
        else SendMessageOfArmyFuse.Instance.SendArmyStarUpInfo();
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
        mSoulStoneNum.pivot = UIWidget.Pivot.Left;
        EnglishUILayout.SetX(mSoulStoneNum, -430f);
        mArmChooseTipLabel.pivot = UIWidget.Pivot.Left;
        EnglishUILayout.SetX(mArmChooseTipLabel, 90f);
        EnglishUILayout.FitSingleLine(mArmChooseTipLabel, 330f, 14f);
        // Fit the displayed copy, not the prefab lookup ID that Start resolves later.
        UILabel starUpCaption = mStarUpButton.Find("StarUpLabel").GetComponent<UILabel>();
        starUpCaption.text = UITextConfig.Instance.GetUIText("IsStar");
        EnglishUILayout.FitSingleLine(starUpCaption, 128f, 18f);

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
    private bool TryGetArmyCard(GameObject card, out ArmyStarUpInfo info)
    {
        info = null;
        InItToCallAndStarUpOfArm owner = InItToCallAndStarUpOfArm.Instance;
        if (card == null || owner == null || string.IsNullOrEmpty(card.name) ||
            card.GetComponent<ArmChooseItem>() == null ||
            !card.name.StartsWith("ArmInfo", System.StringComparison.Ordinal))
            return false;
        int index;
        if (!int.TryParse(card.name.Substring(7), out index) || index < 0)
            return false;
        info = owner.GetArmIdByArmDic(index);
        return info != null && info.getArmyId() > 0 && info.getStar() >= 0;
    }

    void OnDropYetChooseArm(GameObject go, GameObject to)
    {
        ArmyStarUpInfo info;
        if (go == null || !TryGetArmyCard(to, out info) || info.getStar() >= 7)
            return;
        // A normal drop can arrive without a completed long-press callback.
        // Resolve the actual dropped card rather than a stale previous selection.
        mStarUpInfoOfArmy = info;
        mNeedStarUpArmId = info.getArmyId();
        mCurStar = info.getStar();
        mCanStarUpExp = 0;
        GameObject yetDropArm = NGUITools.AddChild(go, to);
        yetDropArm.transform.name = "yetDropArm";
        yetDropArm.transform.localPosition = new Vector3(0, 0, -0.09f);
        BoolShowArmChooseTip(go, false);
        ClearArmList();
        CreateSoulList(InItToCallAndStarUpOfArm.Instance.mSoulList);
        ShowCurExpInfo(info);
        mBefore = info.getStar();
        mArmyLimit = info.getArmyLimit();
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhuangbeibudui);
    }

    /// <summary>
    /// 点击升星按钮响应的事件
    /// </summary>
    void OnClickOfStarUpButton()
    {
        InItToCallAndStarUpOfArm owner = InItToCallAndStarUpOfArm.Instance;
        if (owner == null || owner.isStarUpReq || starRequestPending ||
            mStarUpInfoOfArmy == null || mNeedStarUpArmId != mStarUpInfoOfArmy.getArmyId() ||
            mStarUpInfoOfArmy.getStar() >= 7 || mYetEquipSoulNum.Count == 0)
            return;
        StarRequestSnapshot snapshot = new StarRequestSnapshot();
        snapshot.version = ++nextStarRequestVersion;
        snapshot.roleId = RoleInfo.roleId;
        snapshot.server = ServiceInfo.ip;
        snapshot.key = CurrentStarRequestKey();
        snapshot.armyId = mNeedStarUpArmId;
        snapshot.star = mStarUpInfoOfArmy.getStar();
        snapshot.exp = mStarUpInfoOfArmy.getExp();
        foreach (SoulRockInfo soul in owner.mSoulList)
        {
            int count;
            snapshot.owned.TryGetValue(soul.getNo(), out count);
            snapshot.owned[soul.getNo()] = count + soul.getNum();
        }
        string soulNumber = "";
        foreach (int soul in mYetEquipSoulNum)
        {
            int count;
            snapshot.selected.TryGetValue(soul, out count);
            snapshot.selected[soul] = count + 1;
            soulNumber += soul.ToString() + ";";
        }
        foreach (KeyValuePair<int, int> selection in snapshot.selected)
        {
            int owned;
            if (!snapshot.owned.TryGetValue(selection.Key, out owned) || owned < selection.Value)
                return;
        }
        confirmedStarGuideRequests.Remove(snapshot.key);
        unresolvedStarRequests[snapshot.key] = starRequestSnapshot = snapshot;
        starRequestVersion = snapshot.version;
        starRequestPending = true;
        starRecoveryQueryPending = starRecoveryStarted = starRequestOutcomeUncertain = false;
        starRecoveryAttempts = 0;
        ++starRecoveryGeneration;
        owner.isStarUpReq = true;
        int version = starRequestVersion;
        // Install recovery before sending: a throwing transport may already have queued data.
        UnityTimer.Start(this, StarRecoveryTimeout, delegate()
        {
            if (IsCurrentStarRequest(version)) RequestStarStateRecovery();
        });
        try
        {
            SendMessageOfArmyFuse.Instance.SendArmyStarUpReq(mNeedStarUpArmId, soulNumber);
        }
        catch
        {
            RequestStarStateRecovery();
            throw;
        }
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
    }

    public void RequestStarStateRecovery()
    {
        if (!IsCurrentStarRequest(starRequestVersion) || starRecoveryQueryPending ||
            starRecoveryAttempts >= MaxStarRecoveryQueries) return;
        starRecoveryStarted = starRecoveryQueryPending = true;
        ++starRecoveryAttempts;
        int version = starRequestVersion;
        int generation = ++starRecoveryGeneration;
        // Every attempt has a deadline even if send throws or no reply is delivered.
        UnityTimer.Start(this, StarRecoveryTimeout, delegate()
        {
            if (!IsCurrentStarRequest(version) || generation != starRecoveryGeneration) return;
            starRecoveryQueryPending = false;
            starRequestOutcomeUncertain = true;
            RequestStarStateRecovery();
        });
        SendMessageOfArmyFuse.Instance.SendArmyStarUpInfo();
    }

    public void ReceiveRecoveredStarState()
    {
        if (!IsCurrentStarRequest(starRequestVersion) || !starRecoveryStarted) return;
        starRecoveryQueryPending = false;
        ++starRecoveryGeneration;
        StarRequestSnapshot snapshot = starRequestSnapshot;
        InItToCallAndStarUpOfArm owner = InItToCallAndStarUpOfArm.Instance;
        bool sameArmy = owner != null && mStarUpInfoOfArmy != null &&
            mStarUpInfoOfArmy.getArmyId() == snapshot.armyId;
        bool sameProgress = sameArmy && mStarUpInfoOfArmy.getStar() == snapshot.star &&
            mStarUpInfoOfArmy.getExp() == snapshot.exp;
        bool advanced = sameArmy && (mStarUpInfoOfArmy.getStar() > snapshot.star ||
            (mStarUpInfoOfArmy.getStar() == snapshot.star && mStarUpInfoOfArmy.getExp() > snapshot.exp));
        Dictionary<int, int> current = new Dictionary<int, int>();
        if (owner != null)
            foreach (SoulRockInfo soul in owner.mSoulList)
            {
                int count;
                current.TryGetValue(soul.getNo(), out count);
                current[soul.getNo()] = count + soul.getNum();
            }
        bool unchangedSouls = owner != null;
        bool consumedSouls = owner != null;
        foreach (KeyValuePair<int, int> selection in snapshot.selected)
        {
            int before, now;
            snapshot.owned.TryGetValue(selection.Key, out before);
            current.TryGetValue(selection.Key, out now);
            unchangedSouls &= now == before;
            consumedSouls &= now == before - selection.Value;
        }
        if (advanced && consumedSouls)
        {
            // A lost result must not invite a second spend after confirmed completion.
            ReceiveStarUpAfter();
            CompleteStarRequest(true);
            return;
        }
        if (sameProgress && unchangedSouls)
        {
            // Only this exact unchanged result permits a new user-initiated attempt.
            ShowCurExpInfo(mStarUpInfoOfArmy);
            CompleteStarRequest(false);
            return;
        }
        // Partial/missing state cannot safely establish completion or permit a retry.
        // Retry reads a bounded number of times; closing/reopening can query again.
        starRequestOutcomeUncertain = true;
        if (!SelectedSoulsStillOwned())
        {
            ClearYetSoul();
            mYetEquipSoulNum.Clear();
            mYetSoulCount = 0;
            mCanStarUpExp = mGold = mWood = mOre = mCrystal = 0;
            ShowEquipSoulCount();
            ShowStarUpConsume();
        }
        ShowCurExpInfo(mStarUpInfoOfArmy);
        int version = starRequestVersion;
        int generation = starRecoveryGeneration;
        UnityTimer.Start(this, StarRecoveryTimeout, delegate()
        {
            if (IsCurrentStarRequest(version) && generation == starRecoveryGeneration)
                RequestStarStateRecovery();
        });
    }

    private bool IsCurrentStarRequest(int version)
    {
        return this != null && !starPanelDestroyed && mInstance == this && starRequestPending &&
            starRequestVersion == version && starRequestSnapshot != null &&
            starRequestSnapshot.key == CurrentStarRequestKey();
    }

    private static string CurrentStarRequestKey()
    {
        return ServiceInfo.ip + "\n" + ServiceInfo.port.ToString() + "\n" +
            ServiceInfo.serverId.ToString() + "\n" + RoleInfo.roleId.ToString();
    }

    private void CompleteStarRequest(bool succeeded)
    {
        int version = starRequestVersion;
        if (succeeded) confirmedStarGuideRequests[starRequestSnapshot.key] = starRequestSnapshot;
        starRequestPending = starRecoveryQueryPending = starRecoveryStarted = starRequestOutcomeUncertain = false;
        ++starRecoveryGeneration;
        StarRequestSnapshot stored;
        if (unresolvedStarRequests.TryGetValue(starRequestSnapshot.key, out stored) &&
            object.ReferenceEquals(stored, starRequestSnapshot))
            unresolvedStarRequests.Remove(starRequestSnapshot.key);
        starRequestSnapshot = null;
        InItToCallAndStarUpOfArm owner = InItToCallAndStarUpOfArm.Instance;
        if (owner != null) owner.isStarUpReq = false;
        RebuildUnselectedStarPresentation();
        if (succeeded)
        {
            if (StarUpgradeSucceeded != null) StarUpgradeSucceeded(this, version);
        }
        else if (StarUpgradeRecovered != null) StarUpgradeRecovered(this, version);
    }

    public bool ConsumeConfirmedStarGuideCompletion()
    {
        StarRequestSnapshot snapshot;
        string key = CurrentStarRequestKey();
        if (!confirmedStarGuideRequests.TryGetValue(key, out snapshot))
            return false;
        confirmedStarGuideRequests.Remove(key);
        return true;
    }

    private void RebuildUnselectedStarPresentation()
    {
        InItToCallAndStarUpOfArm owner = InItToCallAndStarUpOfArm.Instance;
        if (owner == null || mArmAlreadyChoose.Find("yetDropArm") != null) return;
        // Reopened views have request metadata but no selected card or soul clones.
        // Restore the same selectable presentation as an ordinary initial query.
        mStarUpInfoOfArmy = null;
        mNeedStarUpArmId = mCurStar = mYetSoulCount = 0;
        mCanStarUpExp = mGold = mWood = mOre = mCrystal = 0;
        mYetEquipSoulNum.Clear();
        ClearYetSoul();
        ClearSoulList();
        BoolShowArmChooseTip(mArmAlreadyChoose.gameObject, true);
        ShowEquipSoulCount();
        ShowStarUpConsume();
        ShowCurExpInfo(null);
        owner.CreateStarUpArmList();
        ShowSoulStoneNum(owner.mSoulList);
    }

    private void RestorePendingStarRequest()
    {
        StarRequestSnapshot snapshot;
        if (!unresolvedStarRequests.TryGetValue(CurrentStarRequestKey(), out snapshot)) return;
        starRequestSnapshot = snapshot;
        starRequestVersion = snapshot.version;
        starRequestPending = starRecoveryStarted = true;
        starRecoveryQueryPending = false;
        starRecoveryAttempts = 0;
        ++starRecoveryGeneration;
        mNeedStarUpArmId = snapshot.armyId;
        mBefore = snapshot.star;
        InItToCallAndStarUpOfArm owner = InItToCallAndStarUpOfArm.Instance;
        if (owner != null) owner.isStarUpReq = true;
    }

    private bool SelectedSoulsStillOwned()
    {
        InItToCallAndStarUpOfArm owner = InItToCallAndStarUpOfArm.Instance;
        if (owner == null) return false;
        Dictionary<int, int> available = new Dictionary<int, int>();
        foreach (SoulRockInfo soul in owner.mSoulList)
        {
            int count;
            available.TryGetValue(soul.getNo(), out count);
            available[soul.getNo()] = count + soul.getNum();
        }
        foreach (int soul in mYetEquipSoulNum)
        {
            int count;
            if (!available.TryGetValue(soul, out count) || count <= 0) return false;
            available[soul] = count - 1;
        }
        return true;
    }

    public bool ReceiveStarUpgradeResult(int result)
    {
        if (!IsCurrentStarRequest(starRequestVersion)) return false;
        if (result != 1)
        {
            RequestStarStateRecovery();
            return false;
        }
        CompleteStarRequest(true);
        return true;
    }

    void OnDestroy()
    {
        starPanelDestroyed = true;
        starRequestPending = starRecoveryQueryPending = false;
        ++starRecoveryGeneration;
        StarUpgradeSucceeded = null;
        StarUpgradeRecovered = null;
        if (mInstance == this) mInstance = null;
        // Keep unresolvedStarRequests until an authoritative query or result resolves it.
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
        int version = starRequestVersion;
        UnityTimer.Start(this, 1f, delegate()
        {
            if (this != null && !starPanelDestroyed && mInstance == this && !starRequestPending &&
                starRequestVersion == version && InItToCallAndStarUpOfArm.Instance != null)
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
        ArmyStarUpInfo info;
        if (bEnterPress || !TryGetArmyCard(go, out info))
            return;
        ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(info.getArmyId());
        if (armyInfo == null)
            return;
        GUIManager.Instance.AddUIView(UIConfig.ArmInfoPanel);
        ArmInfoPanel.Instance.SetArmyInfo(armyInfo, info.getStar(), info.getArmyLimit());
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
    }

    void OnPress(GameObject go, bool isPress)
    {
        if (isPress)
        {
            ArmyStarUpInfo info;
            if (!TryGetArmyCard(go, out info) || info.getStar() >= 7)
            {
                bEnterPress = false;
                return;
            }
            bEnterPress = true;
            mStarUpInfoOfArmy = info;
            mNeedStarUpArmId = info.getArmyId();
            UnityTimer.Start(this, 0.1f, delegate()
            {
                ArmyStarUpInfo currentInfo;
                // The server list or the dragged object may change during the delay.
                if (!bEnterPress || !TryGetArmyCard(go, out currentInfo) || currentInfo.getStar() >= 7)
                    return;
                mStarUpInfoOfArmy = currentInfo;
                mNeedStarUpArmId = currentInfo.getArmyId();
                if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) == null)
                    GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);
                GameObject cursor = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel);
                cursor.SetActive(true);
                CurosrIconControl icon = cursor.GetComponent<CurosrIconControl>();
                icon.SetGameObject(go);
                bEnterPress = false;
                mCurStar = currentInfo.getStar();
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_xuanzebudui);
            });
        }
        else
        {
            bEnterPress = false;
            GameObject cursor = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel);
            if (cursor != null)
                cursor.SetActive(false);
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
            go.transform.localPosition = new Vector3(-220 + 86 * (int)(incex % mMaxRowOfSoul), 183 - 108 * (int)(incex / mMaxRowOfSoul), -0.3f);
            ArmyComposeInfo info = XMLManager.armyCompose.GetArmyComposeById(soulId);
            go.transform.GetComponent<SoulStoneItem>().SetIcon(info.Icon);
            go.transform.GetComponent<SoulStoneItem>().SetSoulName(info.Name);
            LayoutSoulCaption(go);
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
        EnglishUILayout.FitSingleLine(mSoulStoneNum, 300f, 16f);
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
                LayoutSoulCaption(mItemListYet.GetChild(i).gameObject);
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
        UISlider current = mStarUpExp1.GetComponent<UISlider>();
        UISlider preview = mStarUpExp.GetComponent<UISlider>();
        if (armyStarUpInfo == null || armyStarUpInfo.getStar() >= 7 || armyStarUpInfo.getNextExp() <= 0)
        {
            // Uninitialized server records have no next-star threshold yet.
            // Do not divide by zero or feed NaN/Infinity into text and tweens.
            mStarUpExp1Label.text = "0%";
            current.sliderValue = 0f;
            preview.sliderValue = 0f;
            return;
        }
        double exp = System.Math.Max(0, armyStarUpInfo.getExp());
        double nextExp = armyStarUpInfo.getNextExp();
        float curExp = Mathf.Clamp01((float)(exp / nextExp));
        float canGetExp = Mathf.Clamp01((float)((exp + System.Math.Max(0, mCanStarUpExp)) / nextExp));
        if (preview.sliderValue <= curExp)
            TweenSlider.Begin(mStarUpExp1.gameObject, 1f, curExp);
        else if (mBefore < armyStarUpInfo.getStar())
        {
            float previous = current.sliderValue;
            if (float.IsNaN(previous) || float.IsInfinity(previous))
                previous = 0f;
            float remaining = 1f - Mathf.Clamp01(previous);
            float total = remaining + curExp;
            if (remaining > 0f && total > 0f)
            {
                TweenSlider ts = TweenSlider.Begin(mStarUpExp1.gameObject, remaining / total, 1f);
                ts.onFinished = (UITweener tween) =>
                {
                    current.sliderValue = 0f;
                    TweenSlider.Begin(mStarUpExp1.gameObject, curExp / total, curExp);
                };
            }
            else
            {
                current.sliderValue = 0f;
                TweenSlider.Begin(mStarUpExp1.gameObject, 1f, curExp);
            }
        }
        else
            TweenSlider.Begin(mStarUpExp1.gameObject, 1f, curExp);
        // Use integer server progress at exact boundaries instead of rounded floats.
        long labelExp = System.Math.Max(0L, (long)armyStarUpInfo.getExp());
        long percentage = System.Math.Min(100L, labelExp * 100L / armyStarUpInfo.getNextExp());
        mStarUpExp1Label.text = percentage + "%";
        preview.sliderValue = canGetExp;
    }

    private void LayoutSoulCaption(GameObject item)
    {
        UILabel caption = item.GetComponent<SoulStoneItem>().mSoulName;
        caption.pivot = UIWidget.Pivot.Top;
        Vector3 position = caption.transform.localPosition;
        position.y = -38f;
        caption.transform.localPosition = position;
        EnglishUILayout.FitBox(caption, 76f, 22f, 11f);
    }
}
