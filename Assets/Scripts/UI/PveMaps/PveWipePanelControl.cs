using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PveWipePanelControl : MonoBehaviour {

    private static PveWipePanelControl mInstance;
    public static PveWipePanelControl GetInstance() { return mInstance; }

    private UILabel wipeNumLable; //扫荡次数Lable
    private UILabel actionValueLable; //消耗行动力Lable
    private UILabel currWipeStateLable; //当前扫荡状态Lable
    private UILabel wipeResultExplainLable; //扫荡结果说明Lable

    private GameObject dropItemPrefab; //掉落prefab
    private GameObject dropItemParent; 

    private UITable dropItemTable;

    private int currLevelNo;

    private CountDownEx countDown;
    private GameObject wipeBtn;
    private BoxCollider shield;
    private UILabel stageTitleLabel;
    private UILabel goldLabel;
    private UILabel rockLabel;
    private UILabel woodLabel;
    private UILabel crystalLabel;

    void Awake()
    {
        wipeNumLable = transform.Find("RightBar/WipeNum/Value").GetComponent<UILabel>();
        actionValueLable = transform.Find("RightBar/Action/Label_Value").GetComponent<UILabel>();
        currWipeStateLable = transform.Find("LeftBar/State").GetComponent<UILabel>();
        wipeResultExplainLable = transform.Find("LeftBar/WipeTitle").GetComponent<UILabel>();
        dropItemPrefab = transform.Find("LeftBar/Rewards/Prefabs/DropItem").gameObject;
        dropItemParent = transform.Find("LeftBar/Rewards/SubPanel/Table").gameObject;

        stageTitleLabel = transform.Find("RightBar/StageTitle").GetComponent<UILabel>();
        countDown = transform.Find("RightBar/LeftTime").GetComponent<CountDownEx>();

        goldLabel = transform.Find("RightBar/Demand/Gold/Label").GetComponent<UILabel>();
        rockLabel = transform.Find("RightBar/Demand/Rock/Label").GetComponent<UILabel>();
        woodLabel = transform.Find("RightBar/Demand/Wood/Label").GetComponent<UILabel>();
        crystalLabel = transform.Find("RightBar/Demand/Crystal/Label").GetComponent<UILabel>();
        wipeBtn = transform.Find("RightBar/Buttons/Wipe").gameObject;
        countDown.countFinished = () => OnWipeBtn(null);
        if ((int.Parse(wipeNumLable.text) == 0))
            wipeBtn.GetComponent<UIImageButton>().isEnabled = false;
    }

	void Start () {
        UIEventListener.Get(transform.Find("RightBar/WipeNum/Add").gameObject).onClick += OnAddWipeSprite; //增加单击按钮事件
        //UIEventListener.Get(transform.FindChild("RightBar/WipeNum/Add").gameObject).onPress += OnAddWipePress; //增加长按事件

        UIEventListener.Get(transform.Find("RightBar/WipeNum/Decrease").gameObject).onClick += OnDecreaseWipeSprite; //减少按钮
        //UIEventListener.Get(transform.FindChild("RightBar/WipeNum/Decrease").gameObject).onPress += OnDecreaseWipePress; //增加长按事件

        //UIEventListener.Get(transform.FindChild("RightBar/WipeNum/Add").gameObject).onPress += OnAddWipePress; //增加按钮
        UIEventListener.Get(transform.Find("RightBar/Buttons/Max").gameObject).onClick += OnCanWipeMaxValue; //可扫荡最大数按钮

        UIEventListener.Get(transform.Find("RightBar/Buttons/Close").gameObject).onClick += OnClosePanel;
        shield = transform.Find("Background/Background1").GetComponent<BoxCollider>();
        //UIEventListener.Get(transform.FindChild("RightBar/Buttons/Wipe").gameObject).onClick += OnWipeBtn;
        //UIEventListener.Get(transform.FindChild("Background/Background1").gameObject).onClick += OnSwapPanel;
        //SetWipeBtnState(true);
        mInstance = this;
        RepositionNow();
	}

    private bool isAddPress = false;
    private bool isDecreasePress = false;

    private void OnAddWipePress(GameObject go, bool state)
    {
        this.isAddPress = state;
    }

    private void OnDecreaseWipePress(GameObject go, bool state)
    {
        this.isDecreasePress = state;
    }

    void Update()
    {
        if (isAddPress || isDecreasePress)
        {
            if (Time.frameCount % 15 == 0)
            {
                if (this.isAddPress)
                    ChangeWipeNum(1);
                else
                    ChangeWipeNum(-1);
            }
        }
    }


    public void SetPlanelData(int levelNo)
    {
        this.currLevelNo = levelNo;
        MissionMapXMLInfo mapInfo = XMLManager.MissionMap.GetMissionMapInfo(levelNo);
        stageTitleLabel.text = mapInfo.Name;
    }

    public void SetWipeTimes(int times)
    {
        ChangeWipeNum(times);
    }

    public void SetLeftTime(int time)
    {
        if (time >= 0)
        {
            countDown.gameObject.SetActive(true);
            countDown.StartCount(time, Time.realtimeSinceStartup);
        }
        else
        {
            countDown.gameObject.SetActive(false);
        }
    }

    public void SetWipeBtnState(bool toWipe)
    {
        Debug.Log("SetWipeBtnState = " + toWipe);
        if (!wipeBtn)
            wipeBtn = transform.Find("RightBar/Buttons/Wipe").gameObject;
        if(!shield)
            shield = transform.Find("Background/Background1").GetComponent<BoxCollider>();
        if (toWipe)
        {
            Debug.Log(toWipe + ", set wipeBtn");
            wipeBtn.transform.Find("Label").GetComponent<UILabel>().text = UITextConfig.Instance.GetUIText("LevelWipe_Start");
            UIEventListener.Get(wipeBtn).onClick = BeginWipe;
            shield.enabled = false;
        }
        else
        {
            Debug.Log(toWipe + ", set wipeBtn");
            wipeBtn.transform.Find("Label").GetComponent<UILabel>().text = UITextConfig.Instance.GetUIText("LevelWipe_Stop");
            UIEventListener.Get(wipeBtn).onClick = (go) => ShowDialog(Global.Text.GetText("WipeCancel_Content"));
            shield.enabled = true;
        }
    }

    public void SetWipeRewards(int wipeNum, List<DropItemEntity> rewards)
    {
        ClearAllChild();

        foreach (DropItemEntity wipeDrop in rewards)
        {
            GameObject dropItem = NGUITools.AddChild(dropItemParent, dropItemPrefab);
            dropItem.SetActive(true);
            UILabel item = dropItem.transform.Find("Label_Description").gameObject.GetComponent<UILabel>();
            item.text = CombineItemStr(wipeDrop);
        }

        RepositionNow();
        SetWipeState(false); //扫荡完成
        this.wipeResultExplainLable.text = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LevelWipeRewardSummary"), wipeNum.ToString());
        ///10.08 同时根据剩余战斗勋章重置当前扫荡次数
        UpdateViewVaule(AllowMaxWipeNum());
    }

    private string CombineItemStr(DropItemEntity wipeDrop)
    {
        BaseItem item = XMLManager.Item.GetItemById(wipeDrop.DropItemNo);

        if (item != null)
        {
            return StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LevelWipeRewardItem"), new string[] {item.Name, ""+wipeDrop.DropItemNum});
        }
        return string.Empty;
    }

    private void RepositionNow()
    {
        if (dropItemTable == null)
        {
            dropItemTable = transform.Find("LeftBar/Rewards/SubPanel/Table").GetComponent<UITable>();
        }
        dropItemTable.repositionNow = true;
    }

    private void OnSwapPanel(GameObject go)
    {
        GUIManager.Instance.SwapView(UIConfig.PveWipePanel);
    }

    private void OnCanWipeMaxValue(GameObject go)
    {
        UpdateViewVaule(AllowMaxWipeNum());
    }

    private void OnAddWipeSprite(GameObject go)
    {
        ChangeWipeNum(1);
    }

    private void OnDecreaseWipeSprite(GameObject go)
    {
        ChangeWipeNum(-1);
    }

    private void ChangeWipeNum(int changeNum)
    {
        if (wipeNumLable != null)
        {
            int newWipeNum = int.Parse(wipeNumLable.text) + changeNum;

            if (newWipeNum <= 0)
                newWipeNum = 0;
            else if (newWipeNum > Global.PVE_WIPE_MAX_VALUE)
                newWipeNum = Global.PVE_WIPE_MAX_VALUE;
            else if (newWipeNum > AllowMaxWipeNum())
                newWipeNum = AllowMaxWipeNum();

            UpdateViewVaule(newWipeNum);
        }
    }

    private void ClearAllChild()
    {
        while (dropItemParent.transform.childCount > 0)
        {
            NGUITools.Destroy(dropItemParent.transform.GetChild(0).gameObject);
        }
    }

    private void UpdateViewVaule(int wipeNum)
    {
        wipeNumLable.text = "" + wipeNum;
        actionValueLable.text = ""+(wipeNum * (CurrLevelNpcNum() * FightActionUse()));
        //增加加资源消耗 和 消耗时间显示
        MissionMapXMLInfo mapInfo = XMLManager.MissionMap.GetMissionMapInfo(currLevelNo);
        if (mapInfo != null)
        {
            if (currLevelNo == mapInfo.HardModelNo)
            {
                goldLabel.text = (mapInfo.GoldCostHard * wipeNum).ToString();
                woodLabel.text = (mapInfo.WoodCostHard * wipeNum).ToString();
                rockLabel.text = (mapInfo.RockCostHard * wipeNum).ToString();
                crystalLabel.text = (mapInfo.CrystalCostHard * wipeNum).ToString();
            }
            else if (currLevelNo == mapInfo.No)
            {
                goldLabel.text = (mapInfo.GoldCostNormal * wipeNum).ToString();
                woodLabel.text = (mapInfo.WoodCostNormal * wipeNum).ToString();
                rockLabel.text = (mapInfo.RockCostNormal * wipeNum).ToString();
                crystalLabel.text = (mapInfo.CrystalCostNormal * wipeNum).ToString();
            }
        }
        countDown.TimeLabel.text = new CountDown.Time(XMLManager.baseInfo.GetBaseInfo().ClearMonsterTime * 60 * wipeNum).PrintTime();
        wipeBtn.GetComponent<UIImageButton>().isEnabled = wipeNum != 0;
    }

    private void OnClosePanel(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.PveWipePanel);
    }

    private void OnWipeBtn(GameObject go)
    {
        int wipeNum = int.Parse(wipeNumLable.text);
        if (wipeNum <= 0)
            return;

        WipeData wipeData = new WipeData(){
            missionId = currLevelNo,
            count = wipeNum,
            actionValue = int.Parse(actionValueLable.text)
        };

        Debug.Log("Wipe Submit missionId:" + currLevelNo + ",count:" + wipeNumLable.text + "," + actionValueLable.text);

        EventManager.PostEvent(ObjectEvent.PVE_WIPE_BEGIN, wipeData);
        SetWipeState(true);
        ClearAllChild();
        this.wipeResultExplainLable.text = string.Empty;
    }

    void StopWipe(GameObject go)
    {
        CleanMonstersStateReq request = new CleanMonstersStateReq();
        request.setCommand(2);
        request.setMissionId(currLevelNo);
        Utility.SendNetPacket(MSGID_C2S.C2S_PVE_CLEAN_MONSTERS_STATE_REQ, request);
    }

    void BeginWipe(GameObject go)
    {
        Debug.Log("BeginWipe");
        int wipeNum = int.Parse(wipeNumLable.text);
        if (wipeNum <= 0)
            return;
        CleanMonstersStateReq request = new CleanMonstersStateReq();
        request.setCommand(1);
        request.setMissionId(currLevelNo);
        request.setCleanTimes(wipeNum);
        Utility.SendNetPacket(MSGID_C2S.C2S_PVE_CLEAN_MONSTERS_STATE_REQ, request);
    }

    /// <summary>
    /// 设置扫荡状态
    /// </summary>
    /// <param name="state">true-扫荡中  false-扫荡完成</param>
    private void SetWipeState(bool isWiping)
    {
        if (isWiping)
            this.currWipeStateLable.text = UITextConfig.Instance.GetUIText("LevelWipeing");
        else
            this.currWipeStateLable.text = UITextConfig.Instance.GetUIText("LevelWipeComplete");;
    }

    int AllowMaxWipeNum()
    {
        int action = RoleInfo.fightValue;//RoleInfo.action; //当前行动力
        if (action <= 0)
        {
            this.wipeNumLable.text = "" + 0;
        }
        int wipeLevelAction = CurrLevelNpcNum() * FightActionUse(); //当前关卡扫荡一次所需行动值(当前关卡NPC数 * 战斗一次消耗行动值)
        Debug.Log("===action===" + action + "," + CurrLevelNpcNum() + "," + FightActionUse());
        return action / wipeLevelAction;
    }

    //当前NPC数
    int CurrLevelNpcNum()
    {
        int npcNum = 0;
        FightLevelModel model = ModelManager.GetModel<FightLevelModel>();
        if (model != null)
        {
            List<MapGoodsInfo> list = model.GetMapGoodsByMissionNoAndType(this.currLevelNo, EventPointType.Fight);
            if (list != null)
                npcNum = list.Count;
        }

        return npcNum;
    }

    //单个NPC战斗消耗
    int FightActionUse()
    {
        return XMLManager.baseInfo.GetBaseInfo().ConsumeFight; //ActionUse; //单次战斗消耗
    }

    private void ShowDialog(string content)
    {
        DialogBoxControl dialogBox = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        dialogBox.SetDialogBoxContent(content);
        dialogBox.ShowButton(true);
        dialogBox.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, StopWipe);
    }
}

public class WipeData : EventManager.EventParamInterface
{
    public int missionId;
    public int count;
    public int actionValue;
}
