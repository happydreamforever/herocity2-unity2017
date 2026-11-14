using UnityEngine;
using System.Collections;
using System;

public class NewMagicTowerUpgradeMagicControl : MonoBehaviour {
    private static Color notEnoughColor = Color.red;
    private static Color enoughcolor = Color.white;
    private GameObject UpgradeBtn = null;//注入碎片按钮
    private GameObject AutoUpgradeBtn = null;//一键注入碎片按钮
    private GameObject MagicItem0 = null;//技能图标
    private GameObject magicltem0Exp = null; //技能升级百分比。
    private Transform newMogicTowerPanel = null;
    private Transform skillExpLabel;
    private Transform uplevelEffect;

    private int currentSkillId = -1;
    private int upgradeTimes = 0; //技能升级次数。
    private int currentSkillLevel = 0;
    private int skillComplexPatchNum01 = 0;
    private int newSkillld = -1;
    private int oldlv = -1;
    private int mFlag = -1;

    private float currentTime = 0;

    private bool isLast;

    //当前魔法登陆显示
    private UILabel currentLvLabel = null;
    private UILabel currentNameLabel = null;
    private UILabel currentBuffLabel = null;

    private UILabel nextLvLabel = null;
    private UILabel nextNameLabel = null;
    private UILabel nextBuffLabel = null;

    private GameObject IntoMagicPanel = null;
    private Transform Grid = null;
    private Vector3 currentBoxCollider = Vector3.zero;
    private NewMagicTowerIntoMaigc IntoMagicControl = null;
    private NewMagicTowerPoolControl newMagicTowerPoolControl = null;

    void Awake()
    {
        UpgradeBtn = transform.Find("pos/UpgradeBtn").gameObject;
        AutoUpgradeBtn = transform.Find("pos/AutoUpgradeBtn").gameObject;
        MagicItem0 = transform.Find("pos/MagicItem0").gameObject;
        magicltem0Exp = transform.Find("pos/MagicItem0/skillExp").gameObject;
        newMogicTowerPanel = GameObject.Find("NewMogicTowerPanel").transform;
        Grid = transform.parent.Find("MagicPool/Pos/mMagicPool/magicPanel/grid");
        skillExpLabel = transform.Find("pos/MagicItem0/skillExpLabel");
        skillExpLabel.gameObject.SetActive(false);
        uplevelEffect = transform.Find("pos/MagicItem0/skill/effect_shengjimofa");
        uplevelEffect.gameObject.SetActive(false);

        currentLvLabel = transform.Find("pos/tips/currentTips/skillLv").GetComponent<UILabel>();
        currentNameLabel = transform.Find("pos/tips/currentTips/skillName").GetComponent<UILabel>();
        currentBuffLabel = transform.Find("pos/tips/currentTips/buff").GetComponent<UILabel>();

        nextLvLabel = transform.Find("pos/tips/UpTips/skillLv").GetComponent<UILabel>();
        nextNameLabel = transform.Find("pos/tips/UpTips/skillName").GetComponent<UILabel>();
        nextBuffLabel = transform.Find("pos/tips/UpTips/buff").GetComponent<UILabel>();

        IntoMagicPanel = transform.parent.Find("IntoMagicPanel").gameObject;
        IntoMagicControl = IntoMagicPanel.AddComponent<NewMagicTowerIntoMaigc>();
        newMagicTowerPoolControl = transform.parent.Find("MagicPool").GetComponent<NewMagicTowerPoolControl>();
    }
	// Use this for initialization
	void Start () {
        UIEventListener.Get(MagicItem0).onClick += OnSkillClick;
        UIEventListener.Get(MagicItem0).onDrop += OnSkillDrop;
        UIEventListener.Get(UpgradeBtn).onClick += OnButtonClick;
        UIEventListener.Get(AutoUpgradeBtn).onClick += OnButtonClick;

        currentBoxCollider = transform.parent.GetComponent<BoxCollider>().center;
        FlushDelay();
	}

    /// <summary>
    /// 升级技能成功
    /// </summary>
    /// <param name="skillId"></param>
    public void LevelUpSkillComplete(int skillId)
    {
        SkillInfo info = XMLManager.Skill.GetSkillById(newSkillld + "");
        SkillInfo info02 = XMLManager.Skill.GetSkillById(currentSkillId + "");
        Debug.Log(info == null);
        if (info == null) return;
        if(!NGUITools.GetActive(magicltem0Exp))
        {
            magicltem0Exp.SetActive(true);
        }

        NGUITools.SetActive(UpgradeBtn.transform.Find("Background02").gameObject, true);
        NGUITools.SetActive(UpgradeBtn.transform.Find("Label02").gameObject, true);
        NGUITools.SetActive(UpgradeBtn.transform.Find("Background").gameObject, false );
        NGUITools.SetActive(UpgradeBtn.transform.Find("Label").gameObject, false );

        NGUITools.SetActive(AutoUpgradeBtn.transform.Find("Background02").gameObject, true);
        NGUITools.SetActive(AutoUpgradeBtn.transform.Find("Label02").gameObject, true);
        NGUITools.SetActive(AutoUpgradeBtn.transform.Find("Background").gameObject, false );
        NGUITools.SetActive(AutoUpgradeBtn.transform.Find("Label").gameObject, false);

        UIEventListener.Get(MagicItem0).onClick -= OnSkillClick;
        UIEventListener.Get(MagicItem0).onDrop -= OnSkillDrop;
        UIEventListener.Get(UpgradeBtn).onClick -= OnButtonClick;
        UIEventListener.Get(AutoUpgradeBtn).onClick -= OnButtonClick;

        if(!Grid.GetComponent<BoxCollider>().enabled)
        {
            Grid.GetComponent<BoxCollider>().enabled = true;
        }
        
        //transform.parent.Find("Public/topRight/ClostBtn").GetComponent<BoxCollider>().enabled = false;
        transform.parent.GetComponent<BoxCollider>().center = new Vector3(currentBoxCollider.x, currentBoxCollider.y, -3);

        //if (newMogicTowerPanel != null) newMogicTowerPanel.GetComponent<Collider>().enabled = true;

        try
        {
            if (mFlag == 1)
            {
                if (currentSkillId == newSkillld)
                {
                    //Debug.Log("前一次的碎片百分比： " + upgradeTimes * 1.0F +"=========="+ info.CostNum);
                    //Debug.Log(ReceiveMessageOfMagicTower.mDict[currentSkillId] * 1.0F / 10 + "=============" + upgradeTimes * 1.0F / 10);
                    StartCoroutine(ShowUpSkillEffect(ReceiveMessageOfMagicTower.mDict[currentSkillId] * 1.0F / info.CostNum, upgradeTimes * 1.0F / info.CostNum, 0.008f, 0.001f, magicltem0Exp.GetComponent<UISprite>()));
                    //Debug.Log("Bs:......." + ReceiveMessageOfMagicTower.mDict[currentSkillId] * 1.0F + "------" + info.CostNum);
                    NewMagicTowerControl control = GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).GetComponent<NewMagicTowerControl>();
                    control.RefushProts();//刷新道具数量
                }
                else
                {
                    currentTime = Time.time;
                    StartCoroutine(ShowUpSkillEffect(magicltem0Exp.GetComponent<UISprite>().fillAmount, 1, 0.008f, 0.001f, magicltem0Exp.GetComponent<UISprite>()));
                    //Debug.Log(currentTime + "jhc");
                }
            }
            else
            {
                //currentTime = Time.time;
                //Debug.Log(ReceiveMessageOfMagicTower.mDict[currentSkillId]+ "---------" + info.CostNum);
                StartCoroutine(ShowUpSkillEffect(ReceiveMessageOfMagicTower.mDict[currentSkillId] * 1.0F / info02.CostNum, 1, 0.008f, 0.001f, magicltem0Exp.GetComponent<UISprite>()));
                //Debug.Log("后一次的辈分比：" + ReceiveMessageOfMagicTower.mDict[currentSkillId] * 1.0F / info.CostNum);
            }    
        }
        catch
        {
            string str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LittleResource"));
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(str);
        }                         
        //oldlv = info.Level;
    }
       /// <summary>
       /// 延迟刷新界面。
       /// </summary>
       /// <returns></returns>
    private IEnumerator FlushDelay() 
    {
        currentSkillId = int.Parse(XMLManager.Skill.GetSkillById(currentSkillId.ToString()).NextSkill);
        yield return new WaitForSeconds(0.5F);

        //newMogicTowerPanel.GetComponent<Collider>().enabled = false;

        RefreshControl(false);
        NewMagicTowerControl control = GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).GetComponent<NewMagicTowerControl>();
        control.RefreshMagicPool(null);//刷新魔法池
        control.RefushProts();//刷新道具数量
       // magicltem0Exp.GetComponent<UISprite>().fillAmount = (upgradeTimes - 1) >= 0 ? (upgradeTimes - 1) * 1.0F / 10 : 0;
    }
    /// <summary>
    /// 展示魔法升级效果.
    /// </summary>
    /// <param name="perSent"></param>
    private IEnumerator ShowUpSkillEffect(float currentNum, float maxNum, float addNum, float time, UISprite ui) 
    {  
        if (currentNum + addNum <= maxNum)
        {
            if((int)(ui.fillAmount * 100) > 0)
            {
                if (!uplevelEffect.gameObject.activeSelf)
                {
                    uplevelEffect.position = new Vector3(uplevelEffect.position.x, uplevelEffect.position.y, -0.2F);
                    uplevelEffect.gameObject.SetActive(true);
                }
            }
            skillExpLabel.GetComponent<UILabel>().text = (int)(ui.fillAmount * 100) + "%";
            ui.fillAmount = currentNum + addNum;
            yield return new WaitForSeconds(time);
            StartCoroutine(ShowUpSkillEffect(currentNum + addNum, maxNum, addNum, time, ui));
        }
        else
        {
            skillExpLabel.GetComponent<UILabel>().text = (int)((ui.fillAmount * 100) + 1) + "%";

            if (uplevelEffect.gameObject.activeSelf)
            {
                uplevelEffect.gameObject.SetActive(false);
            }

            NGUITools.SetActive(UpgradeBtn.transform.Find("Background02").gameObject, currentSkillId == -1);
            NGUITools.SetActive(UpgradeBtn.transform.Find("Label02").gameObject, currentSkillId == -1);
            NGUITools.SetActive(UpgradeBtn.transform.Find("Background").gameObject, currentSkillId != -1);
            NGUITools.SetActive(UpgradeBtn.transform.Find("Label").gameObject, currentSkillId != -1);

            NGUITools.SetActive(AutoUpgradeBtn.transform.Find("Background02").gameObject, currentSkillId == -1);
            NGUITools.SetActive(AutoUpgradeBtn.transform.Find("Label02").gameObject, currentSkillId == -1);
            NGUITools.SetActive(AutoUpgradeBtn.transform.Find("Background").gameObject, currentSkillId != -1);
            NGUITools.SetActive(AutoUpgradeBtn.transform.Find("Label").gameObject, currentSkillId != -1);

            UIEventListener.Get(MagicItem0).onClick += OnSkillClick;
            UIEventListener.Get(MagicItem0).onDrop += OnSkillDrop;
            UIEventListener.Get(UpgradeBtn).onClick += OnButtonClick;
            UIEventListener.Get(AutoUpgradeBtn).onClick += OnButtonClick;

            //transform.parent.Find("Public/topRight/ClostBtn").GetComponent<BoxCollider>().enabled = true;

            if (Grid.GetComponent<BoxCollider>())
            {
                Grid.GetComponent<BoxCollider>().enabled = false;
            }

            if (currentSkillId != newSkillld)   StartCoroutine(FlushDelay());

            StartCoroutine(RecoverLayer());

            yield return null;
        }
    }

    private IEnumerator RecoverLayer() 
    {
        yield return new WaitForSeconds(0.5F);

        transform.parent.GetComponent<BoxCollider>().center = new Vector3(currentBoxCollider.x, currentBoxCollider.y, 0);
    }

    public void SetSkillldValue(int skillld) 
    {
        //Debug.Log(skillld);
        this.newSkillld = skillld;
    }

    private void ShowIntoMagic(int needGold, int needWood, int needRock, int needCrystal, int needProp, int lv, int skilId,int willNeedNum)
    {
        IntoMagicPanel.SetActive(true);
        IntoMagicControl.ShowIntoMagic(needGold, needWood, needRock, needCrystal, needProp, lv, skilId,willNeedNum);
    }

    private void OnButtonClick(GameObject go)
    {
        //SkillInfo info = XMLManager.Skill.GetSkillById(currentSkillid.ToString());
        //Debug.Log(go.name+"================");
        switch (go.name)
        {
            case "UpgradeBtn":
                if(currentSkillId != -1)
                {
                    mFlag = 1;
                    transform.parent.Find("IntoMagicPanel").GetComponent<NewMagicTowerIntoMaigc>().SetFlagValue(1); 
                    //NewMagicTowerModel.Instance.MagicPool;
                    SkillInfo skilllnfo = XMLManager.Skill.GetSkillById(currentSkillId + "");
                    //temp_Persent = 0.80F;
                    //ShowLevelUpAnima(temp_Persent, magicltem0Exp);
                    //NewMagicTowerModel.Instance.CollocateSkill;
                    //Debug.Log(skilllnfo.GoldCost + "============" + skilllnfo.WoodCost);
                    int temp;
                    try
                    {
                        temp = (skilllnfo.CostNum - ReceiveMessageOfMagicTower.mDict[currentSkillId]);
                    }
                    catch
                    {
                        temp = skilllnfo.CostNum;
                    }
                    if (skilllnfo.Level < 15)
                    {
                        ShowIntoMagic(skilllnfo.GoldCost * 1, skilllnfo.WoodCost * 1, skilllnfo.RockCost * 1, skilllnfo.CrystalCost * 1, NewMagicTowerModel.Instance.costNum, skilllnfo.Level + 1, currentSkillId, temp);
                    }
                    else 
                    {
                        string str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("TopTitle"));
                        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(str);
                    }
                }
                break;
            case "AutoUpgradeBtn":
                if (currentSkillId != -1)
                {
                    mFlag = 2;
                    transform.parent.Find("IntoMagicPanel").GetComponent<NewMagicTowerIntoMaigc>().SetFlagValue(2);
                    SkillInfo skilllnfo02 = XMLManager.Skill.GetSkillById(currentSkillId + "");
                    int temp;
                    try
                    {
                        temp = (skilllnfo02.CostNum - ReceiveMessageOfMagicTower.mDict[currentSkillId]);
                    }
                    catch 
                    {
                        temp = skilllnfo02.CostNum;
                    }
                    if (skilllnfo02.Level < 15)
                    {
                        ShowIntoMagic(skilllnfo02.GoldCost * temp, skilllnfo02.WoodCost * temp, skilllnfo02.RockCost * temp, skilllnfo02.CrystalCost * temp, temp, skilllnfo02.Level + 1, currentSkillId,0);
                    }
                    else 
                    {
                        string str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("TopTitle"));
                        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(str);
                    }
                }
                break;
            default:
                break;
        }
    }

    private void NeddProp(int currentSkillId)
    {
        QueryUpgradeCostReq req = new QueryUpgradeCostReq();
        req.setSkillId(currentSkillId);
        Utility.SendNetPacket(MSGID_C2S.C2S_ONLY_REQ, req);
    }

    public void GetSkillComplexPatchNum(int skillComplexPatchNum)
    {
        skillComplexPatchNum01 = skillComplexPatchNum;
    }

    public void GetUpgradeTimes(int upgradeTimes)
    {
        this.upgradeTimes = upgradeTimes;
    }

    private void OnSkillDrop(GameObject go, GameObject n_DropItem)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            NewMagicTowerControl.GameObjectIsDrag = false;
            CurosrIconControl control = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
            if (control.CurosrIconType == NewMagicTowerPoolControl.MagicTowerPoolType)
            {
                string n_dropItemName = n_DropItem.name;
                if (NewMagicTowerModel.Instance.CheckUpMagic(n_dropItemName))
                {
                    if (!currentSkillId.ToString().Equals(n_dropItemName))
                    {
                        
                        currentSkillId = Convert.ToInt32(n_dropItemName);
                        RefreshControl(false);
                    }
                }
            }
        }
    }

    /// <summary>
    /// 当卸下当前升级魔法时
    /// </summary>
    /// <param name="go"></param>
    private void OnSkillClick(GameObject go)
    {
        //newMagicTowerPoolControl.EquipSkillDarkShow(currentSkillId.ToString(), false);
        
        currentSkillId = -1;
        NGUITools.SetActive(magicltem0Exp, false);

        RefreshControl(true);
    }

    /// <summary>
    /// 设置当前技能信息
    /// </summary>
    /// <param name="info"></param>
    private void SetCurrentLabels(SkillInfo info)
    {
        //Debug.Log(info.Level);
        if (info == null)
        {
            magicltem0Exp.GetComponent<UISprite>().fillAmount = 0;

            currentLvLabel.text = "";
            currentNameLabel.text = "";
            currentBuffLabel.text = "";
            return;
        }

        else
        {
            if (!NGUITools.GetActive(magicltem0Exp))
            {
                NGUITools.SetActive(magicltem0Exp, true);
            }
            if (ReceiveMessageOfMagicTower.mDict.ContainsKey(currentSkillId))
            {
                magicltem0Exp.GetComponent<UISprite>().fillAmount = ReceiveMessageOfMagicTower.mDict[currentSkillId] * 1.0F / info.CostNum;  
            }
        }

        QueryUpgradeCostReq req = new QueryUpgradeCostReq();
        req.setSkillId(currentSkillId);
        Utility.SendNetPacket(MSGID_C2S.C2S_ONLY_REQ, req);
        isLast = info.Level < 15 ? false : true;
        //Debug.Log(info == null);
        currentLvLabel.text = "Lv." + info.Level.ToString();
        currentNameLabel.text = info.Name;
        currentBuffLabel.text = info.SkillDescribe;
        //newMagicTowerPoolControl.EquipSkillDarkShow(currentSkillId.ToString(), true);
        //Debug.Log(info.SkillDescribe);
    }
    /// <summary>
    /// 设置下一级技能信息
    /// </summary>
    /// <param name="info"></param>
    
    private void SetNextLabels(SkillInfo info,bool isNull)
    {

        if (info == null)
        {
            if(isNull)
            {
                Debug.Log("shit");
                nextLvLabel.text = "";
                nextNameLabel.text = "";
                nextBuffLabel.text = "";
                return;
            }
            else
            {
                magicltem0Exp.GetComponent<UISprite>().fillAmount = 0;
                skillExpLabel.GetComponent<UILabel>().text = "";
                nextLvLabel.text = "";
                nextNameLabel.text = "";
                nextBuffLabel.text = "This spell is already at maximum level.";
                return;
            }
        }

        if (!isLast)
        {
            nextLvLabel.text = "Lv." + info.Level.ToString();
            nextNameLabel.text = info.Name.ToString();
            nextBuffLabel.text = info.SkillDescribe;
        }
    }
    /// <summary>
    /// 设置研究当前魔法需求
    /// </summary>
    private void SetUpgradeCost(SkillInfo info)
    {
       
    }
   
    /// <summary>
    /// 设置当前魔法ICON
    /// </summary>
    /// <param name="info"></param>
    private void SetMagicIcon(SkillInfo info,bool isCloseIcon)
    {
        try
        {
            if (!isCloseIcon)
            {
                if(!NGUITools.GetActive(MagicItem0.transform.Find("skill").gameObject))
                {
                    NGUITools.SetActive(MagicItem0.transform.Find("skill").gameObject, true);
                }
                if(!NGUITools.GetActive(skillExpLabel.gameObject))
                {
                    NGUITools.SetActive(skillExpLabel.gameObject, true);
                }
                
                skillExpLabel.GetComponent<UILabel>().text = (int)(magicltem0Exp.GetComponent<UISprite>().fillAmount * 100) + "%";
                MagicItem0.transform.Find("skill/icon").GetComponent<UISprite>().spriteName = info.SkillImage;
                MagicItem0.transform.Find("skill/icon").GetComponent<UISprite>().MakePixelPerfect();
            }
            else
            {
                if (NGUITools.GetActive(MagicItem0.transform.Find("skill").gameObject))
                {
                    NGUITools.SetActive(MagicItem0.transform.Find("skill").gameObject, false);
                }
                if (NGUITools.GetActive(skillExpLabel.gameObject))
                {
                    NGUITools.SetActive(skillExpLabel.gameObject, false);
                }
            }
        }
        catch 
        {
        
        }
    }

    /// <summary>
    /// 刷新当前界面
    /// </summary>
    public void RefreshControl(bool isCloseIcon)
    {
        NGUITools.SetActive(UpgradeBtn.transform.Find("Background02").gameObject, currentSkillId == -1);
        NGUITools.SetActive(UpgradeBtn.transform.Find("Label02").gameObject, currentSkillId == -1);
        NGUITools.SetActive(UpgradeBtn.transform.Find("Background").gameObject, currentSkillId != -1);
        NGUITools.SetActive(UpgradeBtn.transform.Find("Label").gameObject, currentSkillId != -1);

        NGUITools.SetActive(AutoUpgradeBtn.transform.Find("Background02").gameObject, currentSkillId == -1);
        NGUITools.SetActive(AutoUpgradeBtn.transform.Find("Label02").gameObject, currentSkillId == -1);
        NGUITools.SetActive(AutoUpgradeBtn.transform.Find("Background").gameObject, currentSkillId != -1);
        NGUITools.SetActive(AutoUpgradeBtn.transform.Find("Label").gameObject, currentSkillId != -1);

        SkillInfo currentSkillinfo = XMLManager.Skill.GetSkillById(currentSkillId.ToString());
        SkillInfo nextSkillInfo = null;
        if(currentSkillinfo != null)
            nextSkillInfo = XMLManager.Skill.GetSkillById(currentSkillinfo.NextSkill);
       // ReceiveMessageOfMagicTower.mDict[currentSkillId] = 
        //ReceiveMessageOfMagicTower.UpdateDic(currentSkillId.ToString());
        SetCurrentLabels(currentSkillinfo);
        SetNextLabels(nextSkillInfo,currentSkillinfo == null);
        //SetUpgradeCost(currentSkillinfo);
        SetMagicIcon(currentSkillinfo,isCloseIcon);
    }
}
