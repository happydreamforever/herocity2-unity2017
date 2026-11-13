using UnityEngine;
using System.Collections;
using System;

public class OccupyGoldBuildingPanelControl : MonoBehaviour {
    public Action CloseDelegate;
    private UILabel _rewardContent;
    private UISprite _rewardSprite;
    private GameObject _optionalTip;
    private string _eventPointNo;
    
    void Awake()
    {
        _rewardContent = transform.Find("Acquires/Contents/text").GetComponent<UILabel>();
        _rewardSprite = transform.Find("Acquires/Contents/armyPic").GetComponent<UISprite>();
        _optionalTip = transform.Find("Title/Text").gameObject;
    }

	void Start () 
    {
        //UIEventListener.Get(transform.FindChild("Buttons/CloseBtn").gameObject).onClick += OnClosePanel;
        //UIEventListener.Get(transform.FindChild("Buttons/ConfirmBtn").gameObject).onClick += OnClosePanel;
        UIEventListener.Get(transform.Find("Background").gameObject).onClick += OnClosePanel;
	}

    //IEnumerator Func() 
    //{
    //    yield return new WaitForSeconds(0);
        
    //    //GUIManager.Instance.RemoveUIView(UIConfig.OccupyGoldBuildingPanel);
    //    GameObject pvePanel = GUIManager.Instance.GetUIView(UIConfig.OccupyGoldBuildingPanel);
    //    if (pvePanel)
    //    {
    //        pvePanel.GetComponent<OccupyGoldBuildingPanelControl>().OnClosePanel(null);
    //        pvePanel = null;
    //    }
    //    pvePanel = GUIManager.Instance.GetUIView(UIConfig.OccupyArmyBuildingPanel);
    //    if (pvePanel)
    //    {
    //        pvePanel.GetComponent<OccupyArmyBuildingPanelControl>().OnCloseEventHandle(null);
    //        pvePanel = null;
    //    }
    //}

    public void SetData(MapGoodsInfo info, int state)
    {
        if (info == null || info.eventType != (int)EventPointType.Res_Building)
            return;
        
        ResourcesBuildXmlInfo xmlInfo = XMLManager.ResoutcesBuild.GetResourcesBuildInfo(info.eventDataNo);
        if (xmlInfo != null)
        {
            BaseItem item = XMLManager.Item.GetItemById(xmlInfo.OutPutNo);
            if (item != null)
            {
                string icon = item.IconID;
                string rewardMsg;
                if (state == 0)
                {
                    this._optionalTip.SetActive(true);
                    rewardMsg = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("Level_Occupy_Building_Tips"), (xmlInfo.OutNum * 60).ToString(), item.Name);
                }
                else
                {
                    this._optionalTip.SetActive(false);
                    rewardMsg = UITextConfig.Instance.GetUIText("Level_ResourceBuilding_Already_Occupied");
                }
                this._rewardSprite.spriteName = icon;
                this._rewardContent.text = rewardMsg;
                this._eventPointNo = info.no;
            }
            
        }
    }
    
    public void OnClosePanel(GameObject go)
    {
        //判断，如果该建筑物没被占领，则增加占领标示
        FightLevelModel model = ModelManager.GetModel<FightLevelModel>();
        if (model != null && !string.IsNullOrEmpty(_eventPointNo))
        {
            model.CheckAndOccupy(_eventPointNo);
        }
        GUIManager.Instance.RemoveUIView(UIConfig.OccupyGoldBuildingPanel);
        Debug.Log("OnRemove..................");
        if (CloseDelegate != null)
        {
            //if ((GuideStatic.GuideNo.Equals("100001") || GuideStatic.GuideNo.Equals("100002")) && RoleInfo.title == 1) { }
            //else
            //{
                CloseDelegate();
            //}
        }
        _eventPointNo = string.Empty;

        //if ((GuideStatic.GuideNo.Equals("100001") || GuideStatic.GuideNo.Equals("100002")) && RoleInfo.title == 1)
        //{
        //    Transform bgT = GameObject.Find("Guide").transform.FindChild("bg");
        //    bgT.gameObject.SetActive(true);
        //}
    }
}
