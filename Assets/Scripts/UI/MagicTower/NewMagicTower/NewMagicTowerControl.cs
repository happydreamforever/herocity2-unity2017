using System.Collections;
using UnityEngine;

public class NewMagicTowerControl : MonoBehaviour {
    public static MagicTowerType NewMagicTowerType = MagicTowerType.None;
    public enum MagicTowerType
    { 
        None,
        CollocateMagic,
        StudyMagic,
        UpgradeMagic,
        ResolveMagic
    }
    public static bool IsDragStart = false;
    public static bool GameObjectIsDrag = false;
    private bool mFlag1 = false;
    private bool mFlag2 = false;

    private GameObject ClostBtn = null;
    private UICheckbox CollocateMagicCheckBox = null;//配置魔法
    private UICheckbox StudyMagicCheckBox = null;//研究魔法
    private UICheckbox UpgradeMagicCheckBox = null;//升级魔法
    //private UICheckbox ResolveMagicCheckBox = null;//分解魔法

    private GameObject CollocateMagic = null;
    private GameObject StudyMagic = null;
    private GameObject UpgradeMagic = null;
    //private GameObject ResolveMagic = null;
    private GameObject studyProp = null;
    private GameObject UpSkillProp = null;
    //魔法池
    private NewMagicTowerPoolControl MagicTowerPoolControl = null;
    private GameObject MagicPoolGameObject = null;
    private NewMagicTowerModel MagicPoolModel = null;
    private GameObject MagicItem = null;
    //private GameObject MagicPoolParent = null;
    //private GameObject MagicPoolPanel = null;
    //配置魔法
    public NewMagicTowerCollocateControl CollocateControl = null;//配置魔法控制
    public NewMagicTowerStudyMagicControl StudyMagicControl = null;//学习魔法控制
    public NewMagicTowerUpgradeMagicControl UpgradeControl = null;//升级魔法控制
    public NewMagicTowerResolveControl ResolveControl = null;//分解魔法控制

    private UILabel skillStudyPatchNum = null;
    private UILabel skillComplexPatchNum = null;
    void Awake()
    {
        CollocateMagicCheckBox = transform.Find("Public/CheckBoxs/CollocateMagic").gameObject.GetComponent<UICheckbox>();
        StudyMagicCheckBox = transform.Find("Public/CheckBoxs/StudyMagic").gameObject.GetComponent<UICheckbox>();
        UpgradeMagicCheckBox = transform.Find("Public/CheckBoxs/UpgradeMagic").gameObject.GetComponent<UICheckbox>();
        UICheckbox[] tabs = { CollocateMagicCheckBox, StudyMagicCheckBox, UpgradeMagicCheckBox };
        foreach (UICheckbox tab in tabs)
            EnglishUILayout.FitSingleLine(tab.GetComponentInChildren<UILabel>(), 92f, 18f);
        //ResolveMagicCheckBox = transform.Find("Public/CheckBoxs/ResolveMagic").gameObject.GetComponent<UICheckbox>();
        CollocateMagic = transform.Find("CollocateMagic").gameObject;
        CollocateControl = CollocateMagic.AddComponent<NewMagicTowerCollocateControl>();
        StudyMagic = transform.Find("StudyMagic").gameObject;
        StudyMagicControl = StudyMagic.AddComponent<NewMagicTowerStudyMagicControl>();
        UpgradeMagic = transform.Find("UpgradeMagic").gameObject;
        UpgradeControl = UpgradeMagic.AddComponent<NewMagicTowerUpgradeMagicControl>();
        // ResolveMagic = transform.Find("ResolveMagic").gameObject;
        // ResolveControl = ResolveMagic.AddComponent<NewMagicTowerResolveControl>();

        MagicItem = transform.Find("MagicItem").gameObject;
        MagicPoolGameObject = transform.Find("MagicPool").gameObject;
        MagicTowerPoolControl = MagicPoolGameObject.AddComponent<NewMagicTowerPoolControl>();
        ClostBtn = transform.Find("Public/topRight/ClostBtn").gameObject;
        studyProp = transform.Find("Public/topRight/studyProp").gameObject;
        UpSkillProp = transform.Find("Public/topRight/UpSkillProp").gameObject;

        CollocateMagic.SetActive(true);
        StudyMagic.SetActive(false);
        UpgradeMagic.SetActive(false);
        // ResolveMagic.SetActive(false);
        skillStudyPatchNum = transform.Find("Public/topRight/studyProp/Label").GetComponent<UILabel>();
        skillComplexPatchNum = transform.Find("Public/topRight/UpSkillProp/Label").GetComponent<UILabel>();
        //MagicPoolParent = transform.Find("MagicPool/magicPanel/grid").gameObject;
        //MagicPoolPanel = transform.Find("MagicPool/magicPanel").gameObject;
        //MagicPoolModel = new NewMagicTowerModel();
        Vector3 temPosition = transform.localPosition;

        //transform.localPosition = new Vector3(temPosition.x,temPosition.y,-5F);
        //RefreshMagicPool();//测试用
        UIEventListener.Get(studyProp).onClick = (go) =>
        {
            string[] str = new string[] { StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("FuWenCanPianTip")) + "\n",StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("FuWenCanPian"))};
            GUIManager.Instance.SwapView(UIConfig.TipPanel);
            UIItemTip.ShowTexts(str);
            //mFlag1 = !mFlag1;
            //UIPanel uip = studyProp.transform.FindChild("showWindowStudyProp").GetComponent<UIPanel>();
            //StartCoroutine(ChangAlph(uip,studyProp));
        };

        UIEventListener.Get(UpSkillProp).onClick = (go) =>
        {
            string[] str = new string[] { StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("YuanSuShiTip")) + "\n",StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("YuanSuShi"))};
            GUIManager.Instance.SwapView(UIConfig.TipPanel);
            UIItemTip.ShowTexts(str);

            //mFlag2 = !mFlag2;
            //UIPanel uip = UpSkillProp.transform.FindChild("showWindowStudyProp").GetComponent<UIPanel>();
            //StartCoroutine(ChangAlph(uip,UpSkillProp));
        };
    }

    public void SwichToStudyPanel()
    {
        UnityTimer.Start(this, 0.1f, ()=>StudyMagicCheckBox.isChecked = true);
    }

    private IEnumerator ChangAlph(UIPanel uip,GameObject obj) 
    {
        if (obj == studyProp)
        {
            if (mFlag1)
            {
                if (uip.alpha == 1) yield return null;
                else
                {
                    uip.alpha += 0.03F;
                    yield return new WaitForSeconds(0.01F);
                    StartCoroutine(ChangAlph(uip,obj));
                }
                yield return null;
            }
            else
            {
                if (uip.alpha == 0) yield return null;
                else
                {
                    uip.alpha -= 0.03F;
                    yield return new WaitForSeconds(0.01F);
                    StartCoroutine(ChangAlph(uip, obj));
                }
                yield return null;
            }
        }
        else if (obj == UpSkillProp)
        {
            if (mFlag2)
            {
                if (uip.alpha == 1) yield return null;
                else
                {
                    uip.alpha += 0.03F;
                    yield return new WaitForSeconds(0.01F);
                    StartCoroutine(ChangAlph(uip, obj));
                }
                yield return null;
            }
            else
            {
                if (uip.alpha == 0) yield return null;
                else
                {
                    uip.alpha -= 0.03F;
                    yield return new WaitForSeconds(0.01F);
                    StartCoroutine(ChangAlph(uip, obj));
                }
                yield return null;
            }
        }
    }

    public void RefushProts()   //刷新道具数量。
    {
        skillStudyPatchNum.text = NewMagicTowerModel.Instance.skillStudyPatchNum.ToString();
        skillComplexPatchNum.text = NewMagicTowerModel.Instance.skillComplexPatchNum.ToString();
    }
    public void LevelUpSkillComplete(int newSkillId)
    {
        if(NGUITools.GetActive(UpgradeControl.gameObject))
            UpgradeControl.LevelUpSkillComplete(newSkillId);
    }
    
    // Use this for initialization
    void Start()
    {
        //监听checkbox事件
        if (CollocateMagicCheckBox != null && StudyMagicCheckBox != null && UpgradeMagicCheckBox != null)// && ResolveMagicCheckBox != null)
        {
            CollocateMagicCheckBox.onStateChange += OnMagicStateChange;
            StudyMagicCheckBox.onStateChange += OnMagicStateChange;
            UpgradeMagicCheckBox.onStateChange += OnMagicStateChange;
            //ResolveMagicCheckBox.onStateChange += OnMagicStateChange;
        }
        else
        {
            ClosePanel();
        }
        //MagicTowerPoolControl.RefreshMagicPool();//刷新魔法池，测试用
        UIEventListener.Get(ClostBtn).onClick += OnButtonClick;
	}

    private void OnButtonClick(GameObject go)
    {
        switch (go.name)
        {
            case "ClostBtn":
                //GUIManager.Instance.RemoveUIView(UIConfig.NewMagicTower);
                ClosePanel();
                break;
        }
    }
    /// <summary>
    /// 关闭界面
    /// </summary>
    private void ClosePanel()
    {
        NewMagicTowerType = MagicTowerType.None;
        GUIManager.Instance.RemoveUIView(UIConfig.NewMagicTower);
    }

    void OnDestory()
    {
        NewMagicTowerType = MagicTowerType.None;
    }
    /// <summary>
    /// 初始化魔法配置界面
    /// </summary>
    public void InitMagicCollocate()
    {
        if (!NGUITools.GetActive(CollocateMagic))
        {
            CollocateMagic.SetActive(true);
            StudyMagic.SetActive(false);
            UpgradeMagic.SetActive(false);
            //ResolveMagic.SetActive(false);
        }
        MagicPoolGameObject.GetComponent<UIAnchor>().side = UIAnchor.Side.Bottom;
        MagicPoolGameObject.transform.Find("Pos").localPosition = new Vector3(-301.81f, 118.38f, 0f);
        MagicPoolGameObject.transform.Find("Pos/Label").gameObject.SetActive(true);
        MagicTowerPoolControl.RefreshMagicPool(null);
        CollocateControl.RefreshControl();

    }
    /// <summary>
    /// 刷新魔法池
    /// </summary>
    public void RefreshMagicPool(SkillInfo info)
    {
        MagicTowerPoolControl.RefreshMagicPool(info);
        StudyMagicControl.RefreshControl();//刷新学习界面
        //ResolveControl.RefreshControl();//刷新分解界面
        CollocateControl.RefreshControl();//刷新装配界面
    }

    /// <summary>
    /// 被装配的魔法在魔法池中呈现暗色显示
    /// </summary>
    /// <param name="skillNo">魔法no</param>
    /// <param name="equip">装上or脱下</param>
    public void EquipSkillDarkShow(string skillNo, bool equip = true)
    {
        MagicTowerPoolControl.EquipSkillDarkShow(skillNo, equip);
    }

    /// <summary>
    /// 模式选择
    /// </summary>
    /// <param name="isState"></param>
    private void OnMagicStateChange(bool isState)
    {
        MagicTowerPoolControl.ReleaseAllSelect();//释放所有选中的技能
        MagicTowerPoolControl.ChangeCheckBox();//切换页签后转成全部选中
        if (CollocateMagicCheckBox.isChecked)
        {
            NewMagicTowerType = MagicTowerType.CollocateMagic;
            InitMagicCollocate();
            return;
        }
        if (StudyMagicCheckBox.isChecked)
        {
            NewMagicTowerType = MagicTowerType.StudyMagic;
            if (!NGUITools.GetActive(StudyMagic))
            {
                StudyMagic.SetActive(true);
                CollocateMagic.SetActive(false);
                UpgradeMagic.SetActive(false);
                //ResolveMagic.SetActive(false);
            }
            MagicPoolGameObject.GetComponent<UIAnchor>().side = UIAnchor.Side.Bottom;
            MagicPoolGameObject.transform.Find("Pos").localPosition = new Vector3(-301.81f, 118.38f, 0f);
            MagicPoolGameObject.transform.Find("Pos/Label").gameObject.SetActive(true);
            return;
        }
        if (UpgradeMagicCheckBox.isChecked)
        {
            NewMagicTowerType = MagicTowerType.UpgradeMagic;
            if (!NGUITools.GetActive(UpgradeMagic))
            {
                UpgradeMagic.SetActive(true);
                CollocateMagic.SetActive(false);
                StudyMagic.SetActive(false);
               // ResolveMagic.SetActive(false);
            }
            MagicPoolGameObject.GetComponent<UIAnchor>().side = UIAnchor.Side.Bottom;
            MagicPoolGameObject.transform.Find("Pos").localPosition = new Vector3(-301.81f, 118.38f, 0f);
            MagicPoolGameObject.transform.Find("Pos/Label").gameObject.SetActive(true);
            return;
        }
        //if (ResolveMagicCheckBox.isChecked)
        //{
        //    NewMagicTowerType = MagicTowerType.ResolveMagic;
        //    if (!NGUITools.GetActive(ResolveMagic))
        //    {
        //        ResolveMagic.SetActive(true);
        //        CollocateMagic.SetActive(false);
        //        StudyMagic.SetActive(false);
        //        UpgradeMagic.SetActive(false);
        //    }
        //    MagicPoolGameObject.GetComponent<UIAnchor>().side = UIAnchor.Side.Top;
        //    MagicPoolGameObject.transform.Find("Pos").localPosition = new Vector3(-301.78f, -243.81f, 0f);
        //    MagicPoolGameObject.transform.Find("Pos/Label").gameObject.SetActive(false);
        //    return;
        //}
    }
}
