using UnityEngine;
using System.Collections;
using System;

public class OccupyArmyBuildingPanelControl : MonoBehaviour
{
    public Action CloseDelegate;
    private UILabel _desc;
    private UILabel _rewardContent;
    private UISprite _rewardSprite;
    private UILabel _rewardAmryName;

    private int _missionNo;
    private string _eventPointNo;
    
    void Awake()
    {
        _desc = transform.Find("Acquires/Desc").GetComponent<UILabel>();
        _rewardContent = transform.Find("Acquires/Contents/text").GetComponent<UILabel>();
        _rewardSprite = transform.Find("Acquires/Contents/armyPic").GetComponent<UISprite>();
        _rewardAmryName = transform.Find("Acquires/Contents/Name").GetComponent<UILabel>();
    }

	void Start () {
        //UIEventListener.Get(transform.FindChild("Buttons/CancelBtn").gameObject).onClick += OnCloseEventHandle;
        //UIEventListener.Get(transform.FindChild("Buttons/CloseBtn").gameObject).onClick += OnCloseEventHandle;
        //UIEventListener.Get(transform.FindChild("Buttons/ConfirmBtn").gameObject).onClick += OnSubmitEventHandle;
        UIEventListener.Get(transform.Find("Background").gameObject).onClick += OnCloseEventHandle;
	}

    public void SetData(int missionNo, MapGoodsInfo info, int state)
    {
        if (missionNo == 0 || info == null || (info.eventType != (int)EventPointType.Army_Building && info.eventType != 6))
            return;

        RecruitBuildXmlInfo xmlInfo = XMLManager.RecuritBuild.GetRecruitBuildInfo(info.eventDataNo);
        
        if (info.eventType == 6)
        {
            xmlInfo = XMLManager.RecuritBuild.GetRecruitBuildInfo(info.nextEventDataNo);
        }
        if (xmlInfo != null)
        {
            ArmyInfo item = XMLManager.ArmyInfo.GetArmyById(xmlInfo.OutPutNo);
            if (item != null)
            {
                string icon = item.getFullImage();
                string rewardMsg;
                string desc;
                if (state == 0)
                {
                    rewardMsg = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("Level_Occupy_Army_Join_Tips"), xmlInfo.OutNum.ToString(), item.getName());
                    desc = UITextConfig.Instance.GetUIText("Level_Occupy_Army_Text");
                }
                else
                {
                    rewardMsg = "";
                    desc = UITextConfig.Instance.GetUIText("Level_ArmyBuilding_Already_Occupied");
                }

                this._rewardSprite.spriteName = icon;
                UITools.NomalizeSpriteSize(this._rewardSprite, 1f);
                this._rewardContent.text = rewardMsg; //255 168 0    5个   改成配置s
                this._desc.text = "";
                this._desc.text = desc;
                this._rewardAmryName.text = item.getName();


                this._missionNo = missionNo;
                this._eventPointNo = info.no;
            }
        }
    }

    public void OnCloseEventHandle(GameObject go)
    {
        //判断，如果该建筑物没被占领，则增加占领标示
        ///10.08 占领图标改成领到兵种后才显示
        //FightLevelModel model = ModelManager.GetModel<FightLevelModel>();
        //if (model != null && !string.IsNullOrEmpty(_eventPointNo))
        //{
        //    model.CheckAndOccupy(_eventPointNo);
        //}
        GUIManager.Instance.RemoveUIView(UIConfig.OccupyArmyBuildingPanel);
        if (CloseDelegate != null)
        {
            CloseDelegate();
        }
        this._eventPointNo = string.Empty;
    }

    private void OnSubmitEventHandle(GameObject go)
    {
        if (SendRewardReqToServer())
        {
            OnCloseEventHandle(null);
        }
    }

    //发送
    private bool SendRewardReqToServer()
    {
        if (_missionNo < 1 || string.IsNullOrEmpty(_eventPointNo))
            return false;

        ArmyJoinReq req = new ArmyJoinReq();
        req.setMissionId(_missionNo);
        req.setEventId(int.Parse(_eventPointNo));

        Utility.SendNetPacket(MSGID_C2S.C2S_PVE_BUILDING_ARMY_JOIN_REQ, req);
        return true;
    }
}
