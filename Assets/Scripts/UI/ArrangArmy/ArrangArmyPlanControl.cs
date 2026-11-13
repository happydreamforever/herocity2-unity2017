using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ArrangArmyPlanControl : MonoBehaviour
{
    private int planType = 1;//选择哪个兵种
    private int ArrangType = 1;//1 是选择兵种  2是保存兵种
    private string ArrangContent = "";
    private List<PlanInfo> list;
    private UILabel title;
    void Awake()
    {
        Transform btn = transform.Find("ArmyRace");
        for (int idx = 0; idx < btn.childCount; idx++)
        {
            UIEventListener.Get(btn.GetChild(idx).gameObject).onClick += OnButtonClick;
        }
        UIEventListener.Get(transform.Find("ChooseClose").gameObject).onClick += OnButtonClick;
        title = transform.Find("Title/Label").GetComponent<UILabel>();
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="arrangType">是选择兵种还是保存兵种</param>
    /// <param name="content">如果是选择兵种content = 所有保存的兵种信息 如果是保存兵种就是保存阵上的兵种信息</param>
    public void SetData(int arrangType, string content, List<PlanInfo> planList)
    {
        if (arrangType == 2)
            title.LabelText = "ArrangArmySavePlanTitleSaveTo";
        //title.text = UITextConfig.Instance.GetUIText("ArrangArmySavePlanTitleSaveTo");
        ArrangType = arrangType;
        ArrangContent = content;
        list = planList;
    }

    private void OnButtonClick(GameObject go)
    {
        switch (go.name)
        {
            case "ChooseClose":
                GUIManager.Instance.RemoveUIView(UIConfig.ArrangArmyPlanPanel);
                return;
            case "PlanA":
                planType = 1;
                break;
            case "PlanB":
                planType = 2;
                break;
            case "PlanC":
                planType = 3;
                break;
            case "PlanD":
                planType = 4;
                break;
            default:
                break;
        }

        if (ArrangType == 1)//选择兵种
        {
            if (list != null && list.Count > 0)
            {
                PlanInfo plan = null;
                foreach (PlanInfo info in list)
                {
                    if (info.getPlanType() == planType)
                    {
                        plan = info;
                    }
                }

                if (plan != null)
                {
                    if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel) != null)
                    {
                        //GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel).GetComponent<ArrangArmyControl>().RemovArrangArmy();
                        GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel).GetComponent<ArrangArmyControl>().SetPlanArmy(plan.getPlanInfo());
                    }
                }
                else
                {
                    showError(UITextConfig.Instance.GetUIText("ArrangArmySelectPlanError"));
                }
            }
            else
            {
                showError(UITextConfig.Instance.GetUIText("ArrangArmySelectPlanError"));
            }
        }
        else if (ArrangType == 2)//保存兵种
        {
            ArmyPlanReq armyPlanReq = new ArmyPlanReq();//发送保存兵种消息
            armyPlanReq.setArmyInfo(ArrangContent);
            armyPlanReq.setPlanType(planType);
            Utility.SendNetPacket(MSGID_C2S.C2S_SAVE_ARMY_PLAN_REQ, armyPlanReq);
        }
        GUIManager.Instance.RemoveUIView(UIConfig.ArrangArmyPlanPanel);
    }


    private void showError(string error)
    {
        if (!error.Equals(""))
        {
            if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) != null)
                GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(error);
        }
    }


}
