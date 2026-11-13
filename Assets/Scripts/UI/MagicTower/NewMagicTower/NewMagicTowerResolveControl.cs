using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NewMagicTowerResolveControl : MonoBehaviour, EventManager.EventProcessInterface
{
    private GameObject resolveButton = null;//分解按钮

    private UILabel goldLabel = null;
    private UILabel rockLabel = null;
    private UILabel woodLabel = null;
    private UILabel crystalLabel = null;
    private UILabel propLabel = null;

    private string selectSkills = "";
    void Awake()
    {
        resolveButton = transform.Find("buttom/labels/ResolveBtn").gameObject;

        goldLabel = transform.Find("buttom/labels/UpgradeLabels/gold/Label").GetComponent<UILabel>();
        rockLabel = transform.Find("buttom/labels/UpgradeLabels/rock/Label").GetComponent<UILabel>();
        woodLabel = transform.Find("buttom/labels/UpgradeLabels/wood/Label").GetComponent<UILabel>();
        crystalLabel = transform.Find("buttom/labels/UpgradeLabels/crystal/Label").GetComponent<UILabel>();
        propLabel = transform.Find("buttom/labels/UpgradeLabels/prop/Label").GetComponent<UILabel>();
    }
	// Use this for initialization
	void Start () {
        UIEventListener.Get(resolveButton).onClick += OnButtonClick;
        EventManager.RegisterEvent(ObjectEvent.NEW_MAGIC_SLECT, this);
        RefreshControl();
	}

    private void OnButtonClick(GameObject go)
    {
        if ("".Equals(selectSkills))
        {
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("ResolveMagicTips4"));
            return;
        }
        string[] skillAry = selectSkills.Split(':');
        if (skillAry != null && skillAry.Length > 0)
        {
            for (int idx = 0; idx < skillAry.Length; idx++)
            {
                SkillInfo skillInfo = XMLManager.Skill.GetSkillById(skillAry[idx]);
                if (skillInfo.Level >= 2)
                {
                    DialogBoxControl control = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
                    control.SetDialogBoxContent(UITextConfig.Instance.GetUIText("ResolveMagicTips5"));
                    control.ShowButton(true);
                    control.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, delegate
                        {
                            SendMessage();
                        }
                    );
                    return;
                }
            }
            SendMessage();
        }
    }

    private void SendMessage()
    {
        if(!"".Equals(selectSkills))
        {
            string message = "";
            string[] selectSkillAry = selectSkills.Split(':');
            Dictionary<string, int> dic = new Dictionary<string, int>();
            for (int idx = 0; idx < selectSkillAry.Length; idx++)
            {
                if (!dic.ContainsKey(selectSkillAry[idx]))
                {
                    dic.Add(selectSkillAry[idx], 1);
                }
                else
                {
                    dic[selectSkillAry[idx]] += 1;
                }
            }
            foreach(string key in dic.Keys)
            {
                if (!"".Equals(key))
                { 
                    message += key + "-" + dic[key] + ":";
                }
            }
            message = message.Substring(0, message.Length - 1);
            //ReceiveMessageOfMagicTower.SendResolveSkill(message);  
        }
    }

    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.NEW_MAGIC_SLECT, this);
    }

    void OnEnable()
    {
        selectSkills = "";
        RefreshControl();
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.NEW_MAGIC_SLECT:
                selectSkills = ((NewMagicSelectParam)param).Skills;
                if(!"".Equals(selectSkills))
                    RefreshControl();
                break;
            default:
                break;
        }
    }
    private void initLabels(int gold, int rock, int wood, int crystal, int prop)
    {
        if (!NGUITools.GetActive(gameObject))
            return;
        goldLabel.text = gold.ToString();
        rockLabel.text = rock.ToString();
        woodLabel.text = wood.ToString();
        crystalLabel.text = crystal.ToString();
        propLabel.text = prop.ToString();
    }
    //刷新界面
    public void RefreshControl()
    {
        initLabels(0, 0, 0, 0, 0);
        if ("".Equals(selectSkills))
            return;

        string[] skillAry = selectSkills.Split(':');
        if (skillAry != null && skillAry.Length > 0)
        {
            int gold = 0;
            int wood = 0;
            int rock = 0;
            int crystal = 0;
            int prop = 0;
            Debug.Log(selectSkills);
            for(int idx = 0; idx < skillAry.Length; idx++)
            {
                SkillInfo skillInfo = XMLManager.Skill.GetSkillById(skillAry[idx]);
                if (skillInfo != null)
                {
                    gold += skillInfo.GoldGet;
                    wood += skillInfo.WoodGet;
                    rock += skillInfo.Rockget;
                    crystal += skillInfo.CrystalGet;
                    prop += skillInfo.PropNum3;
                }
            }
            initLabels(gold, rock, wood, crystal, prop);
        }
    }
}
