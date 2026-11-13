using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Text;

public class AchieveTargetPanelControl : MonoBehaviour {
    public Action CloseDelegate;
    private ItemLoader itemLoader = null;

    //first window
    private GameObject passWin;
    private UILabel nextLevel;
    //second window
    private GameObject rewardWin;
    private UILabel rewardText;


    void Awake()
    {
        nextLevel = transform.Find("Anchor - Center/PassWindow/UIPanel/NextLevel").GetComponent<UILabel>();
        passWin = transform.Find("Anchor - Center/PassWindow").gameObject;
        rewardText = transform.Find("Anchor - Center/RewardWindow/UIPanel (Clipped View)/Label").GetComponent<UILabel>();
        rewardWin = transform.Find("Anchor - Center/RewardWindow").gameObject;
        AudioManagerControl.Instance.PlayAudio(AudioType.yinyue_huodejiangli);
    }

    void Start()
    {
        this.itemLoader = XMLManager.Item;
        //UIEventListener.Get(transform.FindChild("Anchor - Center/Window Root").gameObject).onClick += CloseBtnEvent;
        UIEventListener.Get(rewardWin).onClick += CloseBtnEvent;
    }

   /// <summary>
    /// 设置掉落列表
   /// </summary>
    /// <param name="missionId"></param>
   /// <param name="dropItems"></param>
    public void SetData(int missionId, List<DropItemEntity> dropItems)
    {
        MissionMapXMLInfo missionXmlInfo = XMLManager.MissionMap.GetMissionMapInfo(missionId);
        Debug.Log("missionId = " + missionId + "missionXmlInfo " + missionXmlInfo);
        missionXmlInfo = XMLManager.MissionMap.GetMissionMapInfo(missionXmlInfo.Next);
        if (missionXmlInfo != null)
            nextLevel.text = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("OpenLevel"), missionXmlInfo.Name);
        else
            nextLevel.text = "";
        if (dropItems != null)
        {
            StringBuilder sb = new StringBuilder();
            bool nextLine = false;
            foreach (DropItemEntity die in dropItems)
            {
                Debug.Log("die.DropItemNo = " + die.DropItemNo + "; die.DropItemNum = " + die.DropItemNum);
                sb.Append(XMLManager.Item.GetItemById(die.DropItemNo).Name + " + " + die.DropItemNum);
                if (nextLine)
                {
                    sb.Append("\n");
                    nextLine = false;
                }
                else
                {
                    sb.Append("     ");
                    nextLine = true;
                }
            }
            rewardText.text = sb.ToString();
            UIEventListener.Get(passWin).onClick += (GameObject go) => ShowRewardWin();
        }
        else
        {
            UIEventListener.Get(passWin).onClick += CloseBtnEvent;
        }

    }

    private void ShowRewardWin()
    {
        rewardWin.SetActive(true);
        TweenPosition.Begin(passWin, 0.8f, new Vector3(1280f, 0, 0));
        rewardWin.transform.localPosition = new Vector3(-1280f, 0, 0);
        TweenPosition.Begin(rewardWin, 0.8f, Vector3.zero);
    }

    //void OnItemClick(GameObject go)
    //{
    //    if(itemLoader != null)
    //    {
    //        BaseItem item = itemLoader.GetItemById(int.Parse(go.name));
            
    //        UIItemTip.ShowText(item.GetFullDesc());
    //    }
    //}

    void CloseBtnEvent(GameObject go)
    {
        Debug.Log("===CloseBtnEvent===");
        GUIManager.Instance.RemoveUIView(UIConfig.AchieveTargetPanel);
        if (CloseDelegate != null)
            CloseDelegate();
    }
}

