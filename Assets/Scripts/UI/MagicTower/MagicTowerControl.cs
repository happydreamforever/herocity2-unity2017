//using UnityEngine;
//using System.Collections;

//public class MagicTowerControl : MonoBehaviour
//{
//    private GameObject mPitchOn = null;
//    private GameObject mSkillLevelUpNeed = null;

//    public GameObject mSkillDescribe = null;
//    public GameObject mSkillBar = null;
//    public int mLevelUpSkillID = 0;

//    private Transform myTransform = null;
//    private Transform mCurSkillIcon = null;

//    private string mClickSkill = "";
//    static private MagicTowerControl mInstance;
//    static public MagicTowerControl Instance
//    {
//        set
//        {
//            mInstance = value;
//        }
//        get
//        {
//            return mInstance;
//        }
//    }

//    // Use this for initialization
//    void Awake()
//    {
//        mInstance = this;
//        myTransform = this.transform;
//        Initialization();
//    }

//    /// <summary>
//    /// 初始化
//    /// </summary>
//    private void Initialization()
//    {
//        mSkillLevelUpNeed = GameObject.Find("SkillLevelUpNeed");
//        mCurSkillIcon = GameObject.Find("CurSkillIcon").transform;
//        mPitchOn = GameObject.Find("PitchOn");

//        mSkillDescribe = Resources.Load("UI/Prefab/MagicTowerChild") as GameObject;
//        mSkillBar = Resources.Load("UI/Prefab/MagicTowerChildOne") as GameObject;

//        UIEventListener.Get(myTransform.FindChild("SkillLevelUp").gameObject).onClick += OnLevelUpButton;
//        UIEventListener.Get(myTransform.FindChild("CloseMagicPanel").gameObject).onClick += CloseMagicPanel;
//        UIEventListener.Get(mPitchOn).onDrop += DropEvent;
//    }

//    /// <summary>
//    /// 技能升级按钮
//    /// </summary>
//    /// <param name="go"></param>
//    void OnLevelUpButton(GameObject go)
//    {
//        SendMessageOfMagicTower.Instance.SendMessageOfSkillLevelUp(mLevelUpSkillID);
//    }

//    /// <summary>
//    /// 关闭技能面板
//    /// </summary>
//    /// <param name="go"></param>
//    void CloseMagicPanel(GameObject go)
//    {
//        GUIManager.Instance.RemoveUIView(UIConfig.MagicTowerPanelControl);
//    }

//    /// <summary>
//    /// 响应拖拽放下条件
//    /// </summary>
//    /// <param name="go"></param>
//    /// <param name="to"></param>
//    void DropEvent(GameObject go, GameObject to)
//    {
//        if (go != null && to != null)
//        {
//            if (GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel) == null)
//            {
//                GUIManager.Instance.AddUIView(UIConfig.ArmyItemCursorIconPanel);
//            }
//            else
//            {
//                GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).SetActive(true);
//            }
//            GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).GetComponent<ArmyItemCursorIconControl>().Set(null);

//            int SkillID = int.Parse(to.name.Substring(8));
//            int curSkillID = int.Parse(InitToMagicTower.Instance.GetSkillInfoByIndex(SkillID));
//            SetEquipSkillIcon(InitToMagicTower.Instance.GetSkillInfoByIndex(SkillID));

//            SendMessageOfMagicTower.Instance.SendMessageOfUseSkill(curSkillID);
//        }
//    }


//    /// <summary>
//    /// 升级需求
//    /// </summary>
//    /// <param name="levelUpName"></param>
//    /// <param name="levelUpNeed"></param>
//    public void SetSkillLevelUpNeedLabel(string levelUpName, string levelUpNeed)
//    {
//        if (mSkillLevelUpNeed != null)
//        {
//            Transform t = mSkillLevelUpNeed.transform;
//            t.FindChild(levelUpName).GetComponent<UILabel>().text = levelUpNeed;
//        }
//    }

//    /// <summary>
//    /// 设置当前选中的技能图标
//    /// </summary>
//    /// <param name="skillIconName"></param>
//    public void SetCurSkillIcon(string skillNo)
//    {
//        SkillInfo skillInfo = XMLManager.Skill.GetSkillById(skillNo);
//        mCurSkillIcon.GetComponent<UISprite>().spriteName = skillInfo.getEffectIcon();
//    }

//    /// <summary>
//    /// 显示技能介绍
//    /// </summary>
//    /// <param name="skillNo"></param>
//    public void ShowCurSkillDescribe(string skillNo)
//    {
//        GameObject CurSkillDescribe0 = GameObject.Find("CurSkillDescribe0");
//        GameObject CurSkillDescribe1 = GameObject.Find("CurSkillDescribe1");
//        int showTipCount = 0;
//        if (CurSkillDescribe0 != null)
//        {
//            Destroy(CurSkillDescribe0);
//        }

//        if (CurSkillDescribe1 != null)
//        {
//            Destroy(CurSkillDescribe1);
//        }
//        SkillInfo skillInfo = XMLManager.Skill.GetSkillById(skillNo);
//        if (skillInfo.getNextSkill() == "0")
//        {
//            showTipCount = 1;
//            myTransform.FindChild("Direction").GetComponent<UISprite>().enabled = false;
//        }
//        else
//        {
//            showTipCount = 2;
//            myTransform.FindChild("Direction").GetComponent<UISprite>().enabled = true;
//        }
//        for (int i = 0; i < showTipCount; i++)
//        {
//            GameObject go = NGUITools.AddChild(this.gameObject, mSkillDescribe);
//            Transform t = go.transform;
//            t.name = "CurSkillDescribe" + i;
//            t.localPosition = new Vector3(0 + i * 293, 16, 0);
//            go.AddComponent<SkillDescribeControl>();
//            if (i == 0)
//            {
//                SkillDescribeControl.Instance.SetCurSkillLvAndDes(skillInfo.getName(), skillInfo.getLevel(), skillInfo.getDescription());
//            }
//            else if (i == 1)
//            {
//                SkillInfo skillInfoOne = XMLManager.Skill.GetSkillById(skillInfo.getNextSkill());
//                SkillDescribeControl.Instance.SetCurSkillLvAndDes(skillInfoOne.getName(), skillInfoOne.getLevel(), skillInfoOne.getDescription());
//            }
//        }
//    }

//    /// <summary>
//    /// 技能栏
//    /// </summary>
//    /// <param name="i"></param>
//    /// <param name="skillLevel"></param>
//    /// <param name="skillIconName"></param>
//    public void SetSkillBar(int i, string skillLevel)
//    {
//        GameObject reLevelUp = GameObject.Find("SkillBar" + i);
//        if (reLevelUp != null)
//        {
//            Destroy(reLevelUp);
//        }
//        GameObject go = NGUITools.AddChild(this.gameObject, mSkillBar);
//        Transform t = go.transform;
//        t.name = "SkillBar" + i;
//        t.localPosition = new Vector3(-250 + i * 80, -175, 0);
//        go.AddComponent<SkillBarControl>();
//        go.AddComponent<UIDragPanelContents>();
//        NGUITools.AddWidgetCollider(go);
//        SkillInfo skillInfo = XMLManager.Skill.GetSkillById(skillLevel);

//        SkillBarControl.Instance.SetSkillBarInfo(skillInfo.getEffectIcon(), "LV." + skillInfo.getLevel());

//        UIEventListener.Get(go).onDrag += DragEvent;
//        UIEventListener.Get(go).onPress += PressEvent;
//        UIEventListener.Get(go).onClick += ClickEvent;
//    }

//    /// <summary>
//    /// 显示已经装备技能
//    /// </summary>
//    /// <param name="skillID"></param>
//    public void SetEquipSkillIcon(string skillID)
//    {
//        if (myTransform.Find("CurSkill") != null)
//        {
//            Destroy(myTransform.Find("CurSkill").gameObject);
//        }
//        Transform t = NGUITools.AddChild(this.gameObject, mSkillBar).transform;
//        t.localPosition = new Vector3(87, -180, 0);
//        t.name = "CurSkill";
//        t.gameObject.AddComponent<SkillBarControl>();
//        t.FindChild("Back").GetComponent<UISprite>().enabled=false;
//        t.FindChild("Level").GetComponent<UILabel>().enabled = false;
//        t.FindChild("Icon").localScale = new Vector3(70,70,1);
//        SkillInfo skillInfo = XMLManager.Skill.GetSkillById(skillID);
//        SkillBarControl.Instance.SetSkillBarInfo(skillInfo.getEffectIcon(), "LV." + skillInfo.getLevel());
//    }


//    /// <summary>
//    /// 拖拽的拖
//    /// </summary>
//    /// <param name="go"></param>
//    /// <param name="delta"></param>
//    void DragEvent(GameObject go, Vector2 delta)
//    {
//        if (GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel) == null)
//        {
//            GUIManager.Instance.AddUIView(UIConfig.ArmyItemCursorIconPanel);
//        }
//        else
//        {
//            GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).SetActive(true);
//        }
//        if (go != null)
//        {
//            GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).GetComponent<ArmyItemCursorIconControl>().Set(go);
//        }
//    }


//    /// <summary>
//    /// 鼠标选中的效果
//    /// </summary>
//    /// <param name="go"></param>
//    void ClickEvent(GameObject go)
//    {
//        int SkillID = int.Parse(go.name.Substring(8));
//        int curSkillID = int.Parse(InitToMagicTower.Instance.GetSkillInfoByIndex(SkillID));
//        mLevelUpSkillID = curSkillID;
//        ShowCurSkillDescribe(curSkillID.ToString());
//        SetCurSkillIcon(curSkillID.ToString());
//        InitToMagicTower.Instance.ShowLevelUpNeed(curSkillID.ToString());
//        if (mClickSkill != go.name)
//        {
//            go.transform.FindChild("Back").GetComponent<UISprite>().spriteName = "zhuangbeijinengkuang";
//            go.transform.FindChild("Back").localScale = new Vector3(76, 76, 1);
//            go.transform.FindChild("Icon").localScale = new Vector3(70, 70, 1);
//            go.transform.FindChild("Back").GetComponent<UISprite>().depth = 15;
//            if (mClickSkill != "")
//            {
//                myTransform.FindChild(mClickSkill).FindChild("Back").GetComponent<UISprite>().spriteName = "jinengkuang";
//                myTransform.FindChild(mClickSkill).FindChild("Back").localScale = new Vector3(69, 69, 1);
//                myTransform.FindChild(mClickSkill).FindChild("Icon").localScale = new Vector3(60, 60, 1);
//                myTransform.FindChild(mClickSkill).FindChild("Back").GetComponent<UISprite>().depth = 10;
//            }
//        }
//        mClickSkill = go.name;
//    }

//    /// <summary>
//    /// 拖拽放下
//    /// </summary>
//    /// <param name="go"></param>
//    /// <param name="isPress"></param>
//    void PressEvent(GameObject go, bool isPress)
//    {
//        if (!isPress)
//        {
//            if (GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel) == null)
//            {
//                GUIManager.Instance.AddUIView(UIConfig.ArmyItemCursorIconPanel);
//            }
//            else
//            {
//                GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).SetActive(true);
//            }
//            if (go != null)
//            {
//                GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).GetComponent<ArmyItemCursorIconControl>().Set(null);
//            }
//        }
//    }
//}
