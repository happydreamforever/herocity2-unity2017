using UnityEngine;
using System.Collections;
using Resource;

public class CallOfArmPanel : MonoBehaviour
{
    static private CallOfArmPanel mInstance;
    static public CallOfArmPanel Instance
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

    GameObject mEffectOfCall=null;

    Transform myTransform;
    Transform mPublic;            //公共
    Transform mCall;              //召唤

    //=========Public=========
    Transform mArmList;
    Transform mClosePanel;
    UILabel mTitleLabel;

    GameObject mArmChooseItem;
    
    //=========Call=========
    Transform mSoulStoneItem; 
    Transform mCallButton;

    Transform mAltar;         //祭坛
    UILabel mAltarLabel;
    UILabel mAltarReferralLabel;
    Transform mClassChooseButton;
    Transform mSoulList;
    GameObject mSoulItem;

    Transform mConsume;       //召唤
    UILabel mMayBeArmLabel;
    UILabel mChooseSoulLabel;
    UILabel mGoldLabel;
    UILabel mWoodLabel;
    UILabel mOreLabel;
    UILabel mCrystalLabel;

    UILabel mSoulStoneNum;

    //=========Other=========
    int mSoulRowCount = 6;
    int mArmRowCount = 3;
    int mCurSoulId = 0;      //当前使用的魂石

    // Use this for initialization
    void Awake()
    {
        mInstance = this;
        InitializationOfPublic();
        InitializationOfCall();
    }

    // Update is called once per frame
    void Start()
    {
        SendMessageOfArmyFuse.Instance.SendGetSoulInfo();
        AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
    }

    /// <summary>
    /// 初始化Public
    /// </summary>
    void InitializationOfPublic()
    {
        myTransform = this.transform;
        mPublic = myTransform.Find("Public");
        mArmList = mPublic.Find("ArmList");
        mClosePanel = mPublic.Find("CloseButton");
        mTitleLabel = mPublic.Find("TitleLabel").GetComponent<UILabel>();
        UIEventListener.Get(mClosePanel.gameObject).onClick += OnClick;
        mArmChooseItem = mPublic.Find("ArmChooseItem").gameObject;
        //mEffectOfCall
    }

    /// <summary>
    /// 初始化召唤
    /// </summary>
    void InitializationOfCall()
    {
        mCall = myTransform.Find("Call");

        mSoulStoneItem = mCall.Find("SoulStoneItem");
        mSoulStoneItem.GetComponent<SoulStoneItem>().SetIcon("");
        mSoulStoneItem.GetComponent<SoulStoneItem>().SetSoulName("");
        UIEventListener.Get(mSoulStoneItem.gameObject).onClick += OnClick;

        mCallButton = mCall.Find("CallButton");
        UIEventListener.Get(mCallButton.gameObject).onClick += OnClick;
        mCallButton.GetComponent<UIImageButton>().isEnabled = false;
        
        mAltar = mCall.Find("Altar");
        mAltarLabel = mAltar.Find("AltarLabel").GetComponent<UILabel>();
        mAltarReferralLabel = mAltar.Find("AltarReferralLabel").GetComponent<UILabel>();
        mClassChooseButton = mAltar.Find("ClassChooseButton");
        UIEventListener.Get(mClassChooseButton.gameObject).onClick += OnClick;
        mSoulList = mAltar.Find("SoulList");
        mSoulItem = mSoulList.Find("SoulStoneItem").gameObject;

        mConsume = mCall.Find("Consume");
        mMayBeArmLabel = mConsume.Find("MayBeArmLabel").GetComponent<UILabel>();
        mChooseSoulLabel = mConsume.Find("ChooseSoulLabel").GetComponent<UILabel>();
        mGoldLabel = mConsume.Find("GoldLabel").GetComponent<UILabel>();
        mWoodLabel = mConsume.Find("WoodLabel").GetComponent<UILabel>();
        mOreLabel = mConsume.Find("OreLabel").GetComponent<UILabel>();
        mCrystalLabel = mConsume.Find("CrystalLabel").GetComponent<UILabel>();
        mSoulStoneNum = mCall.Find("SoulStoneNum").GetComponent<UILabel>();
        ShowSoulStoneNum(0);
        BoolIsShowAltar(true);
    }

    /// <summary>
    /// 响应按钮点击事件
    /// </summary>
    /// <param name="go"></param>
    void OnClick(GameObject go)
    {
        if (go.name != "CloseButton")
        {
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        }
        switch (go.name)
        {
            case "CloseButton":
                if (GUIManager.Instance.GetUIView(UIConfig.CallOfArm))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.CallOfArm);
                }
                break;
            case "ClassChooseButton":
                break;
            case "SoulStoneItem":
                OnSoulStoneClick();
                break;
            case "CallButton":
                SendMessageOfArmyFuse.Instance.SendYetCallArm(mCurSoulId);
                mCallButton.GetComponent<UIImageButton>().isEnabled = false;
                break;
        }
    }

    public void OnSoulStoneClick()
    {
        mGoldLabel.text = "";
        mWoodLabel.text = "";
        mOreLabel.text = "";
        mCrystalLabel.text = "";
        ClearArmList();
        BoolIsShowAltar(true);
        mSoulStoneItem.GetComponent<SoulStoneItem>().SetIcon("");
        mSoulStoneItem.GetComponent<SoulStoneItem>().SetSoulName("");
        mCallButton.GetComponent<UIImageButton>().isEnabled = false;
        SendMessageOfArmyFuse.Instance.SendGetSoulInfo();
    }


    /// <summary>
    /// 设置当前的标题（召唤Or升星）
    /// </summary>
    /// <param name="title"></param>
    public void SetTitleLabel(string title)
    {
        mTitleLabel.text = title;
    }

    /// <summary>
    /// 设置召唤需要的条件
    /// </summary>
    public void SetConsumeTerm()
    {

    }

    /// <summary>
    /// 显示魂石列表
    /// </summary>
    /// <param name="index"></param>
    public void ShowSoulItem(int index,int soulId)
    {
        if (mSoulList.gameObject != null)
        {
            UnityTimer.Start(this, 0.05f * index, delegate()
            {
                if (mSoulList.gameObject == null)
                    return;
                GameObject go = NGUITools.AddChild(mSoulList.gameObject, mSoulItem);
                go.transform.name = "SoulItem" + index;
                go.transform.localPosition = new Vector3(-220 + index % mSoulRowCount * 86, 174 - (index / mSoulRowCount) * 90, -0.15f);
                ArmyComposeInfo info = XMLManager.armyCompose.GetArmyComposeById(soulId);

                if (go.transform.GetComponent<SoulStoneItem>() != null)
                {
                    go.transform.GetComponent<SoulStoneItem>().SetIcon(info.Icon);
                    go.transform.GetComponent<SoulStoneItem>().SetSoulName(info.Name);
                    UIEventListener.Get(go).onClick += OnGetSoulItem;
                }
            });      
        }
    }

    /// <summary>
    /// 显示魂石数量
    /// </summary>
    /// <param name="soulRockNum"></param>
    public void ShowEmptySoulList()
    {
        ClearSoulList();
        ClearArmList();
        mCurSoulId = 0;
        mCallButton.GetComponent<UIImageButton>().isEnabled = false;
        mSoulStoneItem.GetComponent<SoulStoneItem>().SetIcon("");
        mSoulStoneItem.GetComponent<SoulStoneItem>().SetSoulName("");
        BoolIsShowAltar(true);
    }

    public void ShowSoulStoneNum(int soulRockNum)
    {
        if (soulRockNum >= 190)
        {
            mSoulStoneNum.text = Global.Text.GetText("SoulStoneNum") + "[ff0000]" + soulRockNum.ToString() + "/200" + "[-]";
        }
        else
        {
            mSoulStoneNum.text = Global.Text.GetText("SoulStoneNum") + "[00ff00]" + soulRockNum.ToString() + "/200" + "[-]";
        }
        EnglishUILayout.FitSingleLine(mSoulStoneNum, 300f, 16f);
    }

    /// <summary>
    /// 选中召唤的魂石
    /// </summary>
    /// <param name="go"></param>
    void OnGetSoulItem(GameObject go)
    {
        int soulId=InItToCallAndStarUpOfArm.Instance.GetSoulByKey(int.Parse(go.name.Substring(8)));
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_Daoju);
        if (soulId != 0)
        {
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
            ArmyComposeInfo info = XMLManager.armyCompose.GetArmyComposeById(soulId);
            mSoulStoneItem.GetComponent<SoulStoneItem>().SetIcon(info.Icon);
            mSoulStoneItem.GetComponent<SoulStoneItem>().SetSoulName(info.Name);
            mCallButton.GetComponent<UIImageButton>().isEnabled = true;
            SendMessageOfArmyFuse.Instance.SendGetCanShowArm(soulId);
            mCurSoulId = soulId;
        }
    }

    /// <summary>
    /// 是否显示祭坛or召唤
    /// </summary>
    /// <param name="show"></param>
    public void BoolIsShowAltar(bool show)
    {
        mAltar.gameObject.SetActive(show);
        mConsume.gameObject.SetActive(!show);
    }

    /// <summary>
    /// 清除魂石列表
    /// </summary>
    public void ClearSoulList()
    {
        int index = mSoulList.childCount;
        for (int i = 0; i < index;i++)
        {
            if (mSoulList.GetChild(i).name.StartsWith("SoulItem"))
            {
                Destroy(mSoulList.GetChild(i).gameObject);
            }
        }
    }

    /// <summary>
    /// 显示魂石召唤的消耗
    /// </summary>
    public void ShowCallConsume()
    {
        ArmyComposeInfo info = XMLManager.armyCompose.GetArmyComposeById(mCurSoulId);
        mGoldLabel.text = info.ComposeGold.ToString();
        mWoodLabel.text = info.ComposeWood.ToString();
        mOreLabel.text = info.ComposeRock.ToString();
        mCrystalLabel.text = info.ComposeCrystal.ToString();
        if (info.ComposeGold > RoleInfo.goldCost)
        {
            mGoldLabel.color = Color.red;
        }
        else
        {
            mGoldLabel.color = new Color(250, 185, 5);
        }
        if (info.ComposeWood > RoleInfo.woodCost)
        {
            mWoodLabel.color = Color.red;
        }
        else
        {
            mWoodLabel.color = new Color(250, 185, 5);
        }
        if (info.ComposeRock > RoleInfo.rockCost)
        {
            mOreLabel.color = Color.red;
        }
        else
        {
            mOreLabel.color = new Color(250, 185, 5);
        }
        if (info.ComposeCrystal > RoleInfo.crystalCost)
        {
            mCrystalLabel.color = Color.red;
        }
        else
        {
            mCrystalLabel.color = new Color(250, 185, 5);
        }
    }

    /// <summary>
    /// 显示可能出现的兵种
    /// </summary>
    /// <param name="index"></param>
    /// <param name="armId"></param>
    /// <param name="unLock"></param>
    public void ShowArmInfo(int index, int armId, bool unLock,int star)
    {
        if (XMLManager.armyCompose.GetArmyComposeById(mCurSoulId).ArmyId == 0)
        {
            GameObject go = NGUITools.AddChild(mArmList.gameObject, mArmChooseItem);
            go.transform.name = "ArmInfo" + index;
            go.transform.localPosition = new Vector3(-180 + (int)(index % mArmRowCount) * 176, 60 - (int)(index / mArmRowCount) * 222, -0.09f);
            ArmChooseItem armInfo = go.transform.GetComponent<ArmChooseItem>();

            ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(armId);
            armInfo.SetArmName(armyInfo.getName());
            armInfo.SetArmPhoto(armyInfo.getFullImage(), unLock);
            armInfo.BoolIsNew(false);
            armInfo.BoolIsLock(unLock);
            armInfo.SetStarLevel(star);
            armInfo.SetArmyStep(armyInfo.Rank);
            UIEventListener.Get(go).onClick += OnShowArmyInfo;
        }
        else
        {
            if (XMLManager.armyCompose.GetArmyComposeById(mCurSoulId).ArmyId == armId)
            {
                int indexEx = 0;
                GameObject go = NGUITools.AddChild(mArmList.gameObject, mArmChooseItem);
                go.transform.name = "ArmInfo" + indexEx;
                go.transform.localPosition = new Vector3(-180 + (int)(indexEx % mArmRowCount) * 176, 60 - (int)(indexEx / mArmRowCount) * 222, -0.09f);
                ArmChooseItem armInfo = go.transform.GetComponent<ArmChooseItem>();

                ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(armId);
                armInfo.SetArmName(armyInfo.getName());
                armInfo.SetArmPhoto(armyInfo.getFullImage(), unLock);
                armInfo.BoolIsNew(false);
                armInfo.BoolIsLock(unLock);
                armInfo.SetStarLevel(star);
                armInfo.SetArmyStep(armyInfo.Rank);
                UIEventListener.Get(go).onClick += OnShowArmyInfo;
            }
        }
    }

    /// <summary>
    /// 显示兵种信息
    /// </summary>
    /// <param name="go"></param>
    void OnShowArmyInfo(GameObject go)
    {
        GUIManager.Instance.AddUIView(UIConfig.ArmInfoPanel);
        string info = InItToCallAndStarUpOfArm.Instance.GetCallOfArmyInfo(int.Parse(go.name.Substring(7)));
        string[] callOnArmyInfo = info.Split(',');
        ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(callOnArmyInfo[0]);
        ArmInfoPanel.Instance.SetArmyInfo(armyInfo, int.Parse(callOnArmyInfo[1]), armyInfo.FirstArmyLimit);
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_xuanzebudui);
    }

    /// <summary>
    /// 清除魂石列表
    /// </summary>
    public void ClearArmList()
    {
        int index = mArmList.childCount;
        for (int i = 0; i < index; i++)
        {
            Destroy(mArmList.GetChild(i).gameObject);
        }
    }
}
