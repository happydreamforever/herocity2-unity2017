using UnityEngine;
using System.Collections;

public class NewMagicTowerIntoMaigc : MonoBehaviour {
    private int NeedGold = 0;
    private int NeedWood = 0;
    private int NeedRock = 0;
    private int NeedCrystal = 0;
    private int NeedProp = 0;
    private int WillNeedNum = 0;
    private int Lv = 0;
    private int CurrentSkillId = 0;

    private int flag = 0;   //作为区别碎片注入和一键注入的标记。
    //private int SkillComplexPatchNum = 0;

    private UILabel contentLabel = null;
    private UILabel goldLable = null;
    private UILabel woodLabel = null;
    private UILabel rockLabel = null;
    private UILabel crystalLabel = null;
    private UILabel contentLabel_01 = null;
    private UILabel contentLabel_02 = null;
    private UILabel label2 = null;

    private GameObject magicltem0Exp = null;
    private GameObject OkBtn = null;
    private GameObject closeBtn = null;

    void Awake()
    {
        contentLabel = transform.Find("bgLabels/content").GetComponent<UILabel>();
        goldLable = transform.Find("res/goldCost/Label").GetComponent<UILabel>();
        woodLabel = transform.Find("res/woodCost/Label").GetComponent<UILabel>();
        rockLabel = transform.Find("res/rockCost/Label").GetComponent<UILabel>();
        crystalLabel = transform.Find("res/crystalCost/Label").GetComponent<UILabel>();
        contentLabel_01 = transform.Find("bgLabels/content_01").GetComponent<UILabel>();
        contentLabel_02 = transform.Find("bgLabels/content_02").GetComponent<UILabel>();
        label2 = transform.Find("bgLabels/Label2").GetComponent<UILabel>();

        magicltem0Exp = transform.parent.Find("UpgradeMagic/pos/MagicItem0/skillExp").gameObject;
        OkBtn = transform.Find("OkBtn").gameObject;
        closeBtn = transform.Find("ClostBtn").gameObject;
    }
	// Use this for initialization
	void Start () {
        UIEventListener.Get(OkBtn).onClick += OnButtonClick;
        UIEventListener.Get(closeBtn).onClick += OnButtonClick;
	}

    private void OnButtonClick(GameObject go)
    {
        //Debug.Log("34543543646546545435" + go.name);
        switch (go.name)
        {
            case "OkBtn":
                if (!transform.parent.Find("Public/bgs").GetComponent<BoxCollider>().enabled)
                {
                    transform.parent.Find("Public/bgs").GetComponent<BoxCollider>().enabled = true;
                }
                transform.parent.Find("Public/bgs").GetComponent<BoxCollider>().center = new Vector3(transform.parent.Find("Public/bgs").GetComponent<BoxCollider>().center.x, transform.parent.Find("Public/bgs").GetComponent<BoxCollider>().center.y, -3);
                
                Invoke("DelayOpen",0.5F);

                if(flag == 1)
                {
                    ReceiveMessageOfMagicTower.SendSkillLevelUp(CurrentSkillId,1);
                }
                else if(flag == 2)
                {
                    ReceiveMessageOfMagicTower.SendSkillLevelUp(CurrentSkillId,0);
                }
                //NewMagicTowerModel.Instance.MagicPool;
                //SkillInfo skilllnfo = XMLManager.Skill.GetSkillById(currentSkillId + "");
                //float temp_Persent = 0.80F;
                //ShowLevelUpAnima(temp_Persent, magicltem0Exp);
                //NewMagicTowerModel.Instance.CollocateSkill;
                break;
            case "ClostBtn":
                break;
            default:
                break;
        }
        gameObject.SetActive(false);
    }

    private void DelayOpen() 
    {
        //yield return new WaitForSeconds(0.5F);   
        transform.parent.Find("Public/bgs").GetComponent<BoxCollider>().center = new Vector3(transform.parent.Find("Public/bgs").GetComponent<BoxCollider>().center.x, transform.parent.Find("Public/bgs").GetComponent<BoxCollider>().center.y, 0);
        
        if (transform.parent.Find("Public/bgs").GetComponent<BoxCollider>().enabled)
        {
            transform.parent.Find("Public/bgs").GetComponent<BoxCollider>().enabled = false;
        }
    }

    public void SetFlagValue(int flag) 
    {
        this.flag = flag;
    }

    public void ShowIntoMagic(int needGold, int needWood, int needRock, int needCrystal, int needProp, int lv, int currentSkillId,int willNeedNum)
    {
        NeedGold = needGold;
        NeedWood = needWood;
        NeedRock = needRock;
        NeedCrystal = needCrystal;
        NeedProp = needProp;
        WillNeedNum = willNeedNum;
        Lv = lv;
        CurrentSkillId = currentSkillId;
        //SkillComplexPatchNum = skillComplexPatchNum;
        //Debug.Log(CurrentSkillId);
        InitLabels();
    }

    private void InitLabels()
    {
        goldLable.text = NeedGold.ToString();
        woodLabel.text = NeedWood.ToString();
        rockLabel.text = NeedRock.ToString();
        crystalLabel.text = NeedCrystal.ToString();
        if(flag == 1)
        {
            //if(NeedProp >= 0 && NeedProp < 10)
            //{
            //    str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("ResolveMagicTips121"), "    " + NeedProp.ToString() + "   ");
            //}
            //else if (NeedProp >= 10 && NeedProp < 100)
            //{
            //    str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("ResolveMagicTips121"), "    " + NeedProp.ToString() + "   ");
            //}
            //else 
            //{                                                                                     
            //    str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("ResolveMagicTips121"), "   " + NeedProp.ToString());
            //}
            contentLabel_01.text = "[00ff00]" + NeedProp.ToString() + "[-]";
            contentLabel_02.text = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("AddConent"));
            label2.text = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("willNeedNum"),new string[]{WillNeedNum.ToString()});
        }
        else
        {
            //if (NeedProp >= 0 && NeedProp < 10)
            //{
            //    str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("ResolveMagicTips11"), "  " + NeedProp.ToString() + "  ", "Lv." + Lv.ToString());
            //}
            //else if (NeedProp >= 10 && NeedProp < 100)
            //{
            //    str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("ResolveMagicTips11"), " " + NeedProp.ToString() + "  ", "Lv." + Lv.ToString());
            //}
            //else
            //{
            //    str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("ResolveMagicTips11"), " " + NeedProp.ToString(), "Lv." + Lv.ToString());
            //}
            contentLabel_01.text = "[00ff00]" + NeedProp.ToString() + "[-]";
            contentLabel_02.text = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("AddTo")) + "[00ff00]" + "Lv " + Lv.ToString() + "[-]";
            label2.text = "";
        }
        
        //Debug.Log(NeedProp + "##################" + StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("ResolveMagicTips11"), NeedProp.ToString(), "Lv." + Lv.ToString()));
        //Debug.Log(contentLabel.text);
    }
}
