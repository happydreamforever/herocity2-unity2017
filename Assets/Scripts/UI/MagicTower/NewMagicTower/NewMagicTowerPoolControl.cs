using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NewMagicTowerPoolControl : MonoBehaviour {
    public const string MagicTowerPoolType = "MagicTowerPoolType";

    private MagicPoolType currentType = MagicPoolType.All;
    enum MagicPoolType
    { 
        All,
        ZhaoHuan = 4,
        GuangMing = 2,
        HeiAn = 3,
        PoHuai = 1,
        Null = -1
    }

    private GameObject MagicItem = null;
    private GameObject MagicPoolParent = null;
    private GameObject pos;
    private GameObject guangquan = null;
    private GameObject studyEffect = null;
    private GameObject magicPanel;
    private GameObject newPic = null;
    private Transform UpSkillProp = null;

    private Vector3 currentBoxCollider = Vector3.zero;
    private BoxCollider modalCollider;
    private NewMagicTowerStudyMagicControl studyMagicControl;
    private Vector3 researchMovePosition;
    private bool researchEffectActive;
    private bool researchAnimationStarted;
    private bool researchColliderMoved;
    //处理魔法图标拖拽事件
    private bool onIsPress = false;
    private bool isDragMove = false;

    //处理魔法样式选择事件
    private UICheckbox AllCheckBox = null;
    private UICheckbox ZhaoHuanCheckBox = null;
    private UICheckbox GuangMingCheckBox = null;
    private UICheckbox HeiAnCheckBox = null;
    private UICheckbox PoHuaiCheckBox = null;
    private UISprite AllIconLabel = null;
    private UISprite ZhaoHuanIconLabel = null;
    private UISprite HeiAnIconLabel = null;
    private UISprite GuangMingIconLabel = null;
    private UISprite PoHuaiIconLabel = null;
	// Use this for initialization
	void Awake () {
        MagicItem = transform.parent.Find("MagicItem").gameObject;
        MagicPoolParent = transform.Find("Pos/mMagicPool/magicPanel/grid").gameObject;
        pos = transform.Find("Pos").gameObject;
        magicPanel = transform.Find("Pos/mMagicPool/magicPanel").gameObject;
        guangquan = transform.parent.Find("StudyMagic/pos/study/guangquan").gameObject;
        newPic = MagicItem.transform.Find("new").gameObject;
        UpSkillProp = transform.parent.Find("Public/topRight/UpSkillProp");
        newPic.SetActive(false);
        studyEffect = guangquan.transform.Find("yanjiumofa").gameObject;
        studyEffect.SetActive(true);
        studyEffect.transform.Find("effect_yanjiumofa").gameObject.SetActive(false);
        studyEffect.transform.Find("effect_yanjiumofa_02").gameObject.SetActive(false);

        AllCheckBox = transform.Find("Pos/CheckBoxs/AllMagic").gameObject.GetComponent<UICheckbox>();
        ZhaoHuanCheckBox = transform.Find("Pos/CheckBoxs/ZhaoHuanMagic").gameObject.GetComponent<UICheckbox>();
        GuangMingCheckBox = transform.Find("Pos/CheckBoxs/GuangMingMagic").gameObject.GetComponent<UICheckbox>();
        HeiAnCheckBox = transform.Find("Pos/CheckBoxs/HeiAnMagic").gameObject.GetComponent<UICheckbox>();
        PoHuaiCheckBox = transform.Find("Pos/CheckBoxs/PoHuaiMagic").gameObject.GetComponent<UICheckbox>();
        AllIconLabel = transform.Find("Pos/CheckBoxs/AllMagic/icon").gameObject.GetComponent<UISprite>();
        ZhaoHuanIconLabel = transform.Find("Pos/CheckBoxs/ZhaoHuanMagic/icon").gameObject.GetComponent<UISprite>();
        HeiAnIconLabel = transform.Find("Pos/CheckBoxs/HeiAnMagic/icon").gameObject.GetComponent<UISprite>();
        GuangMingIconLabel = transform.Find("Pos/CheckBoxs/GuangMingMagic/icon").gameObject.GetComponent<UISprite>();
        PoHuaiIconLabel = transform.Find("Pos/CheckBoxs/PoHuaiMagic/icon").gameObject.GetComponent<UISprite>();

        modalCollider = transform.parent.GetComponent<BoxCollider>();
        studyMagicControl = transform.parent.Find("StudyMagic").GetComponent<NewMagicTowerStudyMagicControl>();
    }

    void OnDisable()
    {
        CancelPoolWork();
    }

    void OnDestroy()
    {
        CancelPoolWork();
    }

    private void CancelPoolWork()
    {
        StopAllCoroutines();
        RestoreResearchEffect();
    }

    private void PrepareResearchEffect()
    {
        researchEffectActive = true;
        researchAnimationStarted = false;
        researchColliderMoved = false;
        if (modalCollider != null) currentBoxCollider = modalCollider.center;
        if (studyEffect != null)
        {
            Transform move = studyEffect.transform.Find("effect_yanjiumofa_move/move");
            if (move != null) researchMovePosition = move.localPosition;
        }
        // The success response already closed this gate; this owner releases it.
        if (studyMagicControl != null) studyMagicControl.isEnoughStudyMagic = false;
    }

    private bool CanShowResearchEffect()
    {
        return researchEffectActive && isActiveAndEnabled && studyEffect != null &&
            studyMagicControl != null && studyMagicControl.isActiveAndEnabled;
    }

    void Update()
    {
        CancelHiddenResearchEffect();
    }

    private void CancelHiddenResearchEffect()
    {
        // The shared pool remains active when the Research tab is hidden.
        // Release only owned visuals/gates; list construction and dragging continue.
        if (researchEffectActive && !CanShowResearchEffect()) RestoreResearchEffect();
    }

    private void RefreshResearchCounts()
    {
        NewMagicTowerControl control = transform.parent.GetComponent<NewMagicTowerControl>();
        if (control != null) control.RefushProts();
    }

    private void RestoreResearchEffect()
    {
        if (!researchEffectActive) return;
        researchEffectActive = false;
        researchAnimationStarted = false;
        if (researchColliderMoved && modalCollider != null) modalCollider.center = currentBoxCollider;
        researchColliderMoved = false;
        if (studyEffect != null)
        {
            foreach (string name in new[] { "effect_yanjiumofa", "effect_yanjiumofa_02", "effect_yanjiumofa_move" })
            {
                Transform effect = studyEffect.transform.Find(name);
                if (effect != null) effect.gameObject.SetActive(false);
            }
            Transform move = studyEffect.transform.Find("effect_yanjiumofa_move/move");
            if (move != null)
            {
                TweenPosition tween = move.GetComponent<TweenPosition>();
                if (tween != null) tween.enabled = false;
                move.localPosition = researchMovePosition;
            }
        }
        if (studyMagicControl != null) studyMagicControl.isEnoughStudyMagic = true;
    }

    private void FinishPoolRefresh(SkillInfo info)
    {
        // A selected filter may hide the new spell, so there is no visual to wait for.
        if (info != null && !researchAnimationStarted) RestoreResearchEffect();
    }

    void Start()
    {
        AllCheckBox.onStateChange += OnCheckBox;
        ZhaoHuanCheckBox.onStateChange += OnCheckBox;
        GuangMingCheckBox.onStateChange += OnCheckBox;
        HeiAnCheckBox.onStateChange += OnCheckBox;
        PoHuaiCheckBox.onStateChange += OnCheckBox;

        AllIconLabel.spriteName = "hero_quanbu_over_13";
        ZhaoHuanIconLabel.spriteName = "hero_zhaohuan_up_12";
        GuangMingIconLabel.spriteName = "hero_guangming_up_06";
        HeiAnIconLabel.spriteName = "hero_heian_up_08";
        PoHuaiIconLabel.spriteName = "hero_pohuai_up_10";
    }
    /// <summary>
    /// 切换标签页的时候，把标签页改成所有
    /// </summary>
    public void ChangeCheckBox()
    {
        AllCheckBox.isChecked = true;
    }

    private void OnCheckBox(bool isCheck)
    {
        if (!isCheck)
            return;
        //ReleaseAllSelect();
        //currentType = MagicPoolType.All;
        if (AllCheckBox.isChecked)//所有关卡
        {
            currentType = MagicPoolType.All;
        }
        else if (ZhaoHuanCheckBox.isChecked)
        {
            currentType = MagicPoolType.ZhaoHuan;
        }
        else if (GuangMingCheckBox.isChecked)
        {
            currentType = MagicPoolType.HeiAn;
        }
        else if (HeiAnCheckBox.isChecked)
        {
            currentType = MagicPoolType.GuangMing;
        }
        else if (PoHuaiCheckBox.isChecked)
        {
            currentType = MagicPoolType.PoHuai;
        }
        if(currentType != MagicPoolType.Null)
            RefreshMagicPool(null);
    }
    //void OnGUI()
    //{
    //    if (Input.GetKeyDown(KeyCode.Q))
    //    {
    //        SpringPanel.Begin(transform.Find("magicPanel").gameObject, Vector3.zero, 13f);
    //        RefreshMagicPool();
    //    }
    //}

    public void SpringMagicPoolPanel(bool isMove, Vector3 v)
    {
        Vector3 v2 = new Vector3(v.x, v.y, -1);
        SpringPanel.Begin(transform.Find("Pos/mMagicPool/magicPanel").gameObject, v2, 13f);
    }
    /// <summary>
    /// 刷新魔法池
    /// </summary>
    public void RefreshMagicPool(SkillInfo info)
    {
        CancelPoolWork();
        if (info != null) PrepareResearchEffect();
        if (!isActiveAndEnabled || MagicItem == null || MagicPoolParent == null)
        {
            RestoreResearchEffect();
            return;
        }
        //Debug.Log("2222222222222222");
        for (int itemIndex = 0; itemIndex < MagicPoolParent.transform.childCount; itemIndex++)
        {
            MagicPoolParent.transform.GetChild(itemIndex).gameObject.SetActive(false);
        }
        //Debug.Log("33333333######" + NewMagicTowerModel.Instance.MagicPool.Count);
        if (NewMagicTowerModel.Instance.MagicPool != null && NewMagicTowerModel.Instance.MagicPool.Count > 0)
        {
            SpringMagicPoolPanel(true, new Vector3(0f, 0f, -0.5f));  //设置缓动。
            //刷新魔法池
            StartCoroutine(InitMagicPool(info));
        }
        else RestoreResearchEffect();
    }

    private Vector3 GetPositionByName(GameObject go) 
    {
        return Vector3.zero;    
    }
    private bool CheckUpMagicType(int line)
    {
        if (currentType == MagicPoolType.All)
        { return true; }

        return (int)currentType == line;
    }
    private IEnumerator InitMagicPool(SkillInfo info)
    {
        //Debug.Log("hdsghhlg:      " + info.No);
        int magicIndex = 0;
        List<SkillInfo> mList = new List<SkillInfo>();
        
        foreach (SkillInfo skillInfo in NewMagicTowerModel.Instance.MagicPool)
        {
            if(info != null)
            {
                if (info.No != skillInfo.No)
                {
                    mList.Add(skillInfo);
                }
                else 
                {
                    mList.Insert(0, info);    
                }
            }
            else
            {
                mList.Add(skillInfo);
            }
        }

        foreach (SkillInfo skillInfo in mList)
        {
            if (!CheckUpMagicType(skillInfo.Line))
            {
                continue;
                //yield return null;
            }
            else
            {
                GameObject magicItem = null;
                if (MagicPoolParent.transform.childCount >= magicIndex + 1)
                {
                    magicItem = MagicPoolParent.transform.GetChild(magicIndex).gameObject;
                    UIEventListener.Get(magicItem).onDrop -= ArmyDropEvent;//鼠标在另外一个物体上提起的事件
                    UIEventListener.Get(magicItem).onClick -= ArmyClickEvent;
                    UIEventListener.Get(magicItem).onPress -= ArmyPressEvent;
                    UIEventListener.Get(magicItem).onDrag -= ArmyDragEvent;
                }
                else
                {
                    magicItem = NGUITools.AddChild(MagicPoolParent, MagicItem);
                }
                //初始化魔法item
                if (magicItem != null)
                {
                    magicItem.SetActive(true);
                    magicItem.transform.Find("new").gameObject.SetActive(false);
                    magicItem.transform.localScale = new Vector3(1f, 1f, 1f);
                    magicItem.transform.Find("select").gameObject.SetActive(false);
                    magicItem.name = skillInfo.No;
                    magicItem.transform.localPosition = new Vector3(magicIndex * 120, 0, 0);
                    
                    if (skillInfo.Level >= 10)
                    {
                        int temp_01 = skillInfo.Level / 10;
                        int temp_02 = skillInfo.Level % 10;
                        magicItem.transform.Find("lv1").gameObject.SetActive(true);
                        magicItem.transform.Find("lv1").GetComponent<UISprite>().spriteName = "hero_mainui_number_" + temp_01;
                        magicItem.transform.Find("lv2").GetComponent<UISprite>().spriteName = "hero_mainui_number_" + temp_02;
                    }
                    else 
                    {
                        magicItem.transform.Find("lv1").gameObject.SetActive(false);
                        magicItem.transform.Find("lv2").GetComponent<UISprite>().spriteName = "hero_mainui_number_" + skillInfo.Level;
                    }
                    magicItem.transform.Find("icon").gameObject.SetActive(true);
                    magicItem.transform.Find("icon").GetComponent<UISprite>().spriteName = skillInfo.SkillImage;
                    magicItem.transform.Find("icon").GetComponent<UISprite>().color = Color.white;
                   // Debug.Log("====================" + magicItem.transform.FindChild("icon").GetComponent<UISprite>().mainTexture.name + "====================");
                    magicItem.transform.Find("Label").GetComponent<UILabel>().text = skillInfo.Name;
                   // magicItem.transform.FindChild("bg").gameObject.SetActive(false);
                    //magicItem.transform.FindChild("bg").gameObject.SetActive(true);
                    //监听事件
                    UIEventListener.Get(magicItem).onDrop += ArmyDropEvent;//鼠标在另外一个物体上提起的事件
                    UIEventListener.Get(magicItem).onClick += ArmyClickEvent;
                    UIEventListener.Get(magicItem).onPress += ArmyPressEvent;
                    UIEventListener.Get(magicItem).onDrag += ArmyDragEvent;

                    if (info != null)
                    {
                        if (info.No == skillInfo.No)
                        {
                            Debug.Log(info.Name);
                            Debug.Log("Target this position.");
                            //Debug.Log(MagicPoolParent.transform.FindChild(info.No + "").gameObject);
                            GameObject temp = MagicPoolParent.transform.Find(info.No + "").gameObject;
                            temp.transform.Find("new").gameObject.SetActive(true);

                            if (CanShowResearchEffect())
                            {
                                researchAnimationStarted = true;
                                studyEffect.transform.Find("effect_yanjiumofa").gameObject.SetActive(true);
                                StartCoroutine(DelayEffect(temp));
                            }
                        }
                    }
                }
                magicIndex++;
                foreach (SkillInfo si in NewMagicTowerModel.Instance.CollocateSkill.Values)
                {
                    if (si != null && si.SkillId.Equals(skillInfo.SkillId))
                    {
                        EquipSkillDarkShow(skillInfo.No);
                        break;
                    }
                }
            }
            yield return new WaitForSeconds(Global.AsyncLoadDelayTime);
        }
        FinishPoolRefresh(info);
        //foreach (SkillInfo si in NewMagicTowerModel.Instance.CollocateSkill.Values)
        //{
        //    if (si != null)
        //        EquipSkillDarkShow(si.No);
        //}
        yield return null;
    }

    private IEnumerator DelayEffect(GameObject temp)
    {
        yield return new WaitForSeconds(2.0F);
        if (!CanShowResearchEffect() || temp == null)
        {
            RestoreResearchEffect();
            yield break;
        }

        if (!studyEffect.transform.Find("effect_yanjiumofa_move").gameObject.activeSelf)
        {
            studyEffect.transform.Find("effect_yanjiumofa_move").gameObject.SetActive(true);
        }

        studyEffect.transform.Find("effect_yanjiumofa_02").position = new Vector3(temp.transform.position.x, temp.transform.position.y, -0.1F);
        TweenPosition.Begin(studyEffect.transform.Find("effect_yanjiumofa_move/move").gameObject, 1.0F, PerfencePosition(studyEffect.transform.Find("effect_yanjiumofa_move/move"), temp.transform));// InvertPosition(studyEffect.transform.FindChild("effect_yanjiumofa_move/move"), temp.transform));
        //studyEffect.transform.FindChild("effect_yanjiumofa_move").Translate(direction * Time.deltaTime);
        StartCoroutine(InitEffect(false));
        //StartCoroutine(ChangePosition(magicPanel.transform,
    }

    private Vector3 PerfencePosition(Transform parent,Transform target) 
    {
        Vector3 tempPosition = new Vector3(target.position.x, target.position.y, -2);

        Debug.Log(parent.InverseTransformPoint(tempPosition));
        return parent.InverseTransformPoint(tempPosition);
    }

    /// <summary>
    /// 被装配的魔法在魔法池中呈现暗色显示
    /// </summary>
    /// <param name="skillNo">魔法no</param>
    /// <param name="equip">装上or脱下</param>
    public void EquipSkillDarkShow(string skillNo, bool equip = true)
    {
        Debug.Log("EquipSkillDarkShow -- " + (MagicPoolParent ==null));
        Transform tf =  MagicPoolParent.transform.Find(skillNo + "/icon");
        if (tf)
        {
            tf.GetComponent<UISprite>().color = equip ? new Color(0.3f, 0.3f, 0.3f) : Color.white;
        }
    }

    public void ShowEffect()
    {
        CancelPoolWork();
        PrepareResearchEffect();
        // Duplicate research returns authoritative token counts even without a visual.
        RefreshResearchCounts();
        if (!CanShowResearchEffect() || UpSkillProp == null)
        {
            RestoreResearchEffect();
            return;
        }
        researchAnimationStarted = true;
        if (!studyEffect.transform.Find("effect_yanjiumofa").gameObject.activeSelf)
        {
            studyEffect.transform.Find("effect_yanjiumofa").gameObject.SetActive(true);
        }
        StartCoroutine(DelayShowEffect());
    }

    private IEnumerator DelayShowEffect()
    {
        yield return new WaitForSeconds(2.0F);
        if (!CanShowResearchEffect() || UpSkillProp == null)
        {
            RestoreResearchEffect();
            yield break;
        }

        if (!studyEffect.transform.Find("effect_yanjiumofa_move").gameObject.activeSelf)
        {
            studyEffect.transform.Find("effect_yanjiumofa_move").gameObject.SetActive(true);
        }

        TweenPosition.Begin(studyEffect.transform.Find("effect_yanjiumofa_move/move").gameObject, 1.0F, PerfencePosition(studyEffect.transform.Find("effect_yanjiumofa_move/move"), UpSkillProp));

        StartCoroutine(InitEffect(true));
    }

    private IEnumerator InitEffect(bool flag)
    {
        if (!CanShowResearchEffect())
        {
            RestoreResearchEffect();
            yield break;
        }
        if (modalCollider != null)
        {
            Vector3 center = currentBoxCollider;
            center.z = -6.8f;
            modalCollider.center = center;
            researchColliderMoved = true;
        }

        yield return new WaitForSeconds(1.5F);
        if (!CanShowResearchEffect())
        {
            RestoreResearchEffect();
            yield break;
        }
        if (!flag) studyEffect.transform.Find("effect_yanjiumofa_02").gameObject.SetActive(true);
        yield return new WaitForSeconds(2.0F);
        if (!CanShowResearchEffect())
        {
            RestoreResearchEffect();
            yield break;
        }

        RestoreResearchEffect();
        if (studyMagicControl != null) studyMagicControl.RefreshControl();
    }

    private void ArmyDropEvent(GameObject go, GameObject n_DropItem)
    {

    }
    /// <summary>                                                                                                                  

    /// 获得所有选中的技能(分解技能时)
    /// </summary>
    /// <returns></returns>
    public string GetAllSelectSkill()
    {
        //string str = "";
        //if (NewMagicTowerControl.NewMagicTowerType == NewMagicTowerControl.MagicTowerType.ResolveMagic)
        //{
        //    for (int idx = 0; idx < MagicPoolParent.transform.childCount; idx++)
        //    {
        //        if(NGUITools.GetActive(MagicPoolParent.transform.GetChild(idx).Find("select").gameObject))
        //        {
        //            str += MagicPoolParent.transform.GetChild(idx).gameObject.name + ":";        
        //        }
        //    }
        //}
        //if (!"".Equals(str))
        //    str = str.Substring(0, str.Length - 1);
        //return str;
        return null;
    }
    /// <summary>
    /// 释放所有选中状态的技能
    /// </summary>
    public void ReleaseAllSelect()
    {
        for (int idx = 0; idx < MagicPoolParent.transform.childCount; idx++)
        {
            MagicPoolParent.transform.GetChild(idx).Find("select").gameObject.SetActive(false);
        }
    }
    private void ArmyClickEvent(GameObject go)
    {
        try
        {
            Debug.Log(go.name);
            SkillInfo mSkilllnfo = XMLManager.Skill.GetSkillById(go.name);
            int tempLevel = XMLManager.HeroMagic.GetMagicByNo(int.Parse(mSkilllnfo.SkillId)).MagicClass;
            if (mSkilllnfo != null)
            {
                string[] str = new string[] { "[00C7FF]" + mSkilllnfo.Name + "   Lv." + mSkilllnfo.Level + "[-]\n" + MagicCategory(mSkilllnfo.Line) + "\n" + tempLevel + StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("MagicClass")) + "\n" + StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("RequireMagicNum")) + mSkilllnfo.CostMp.ToString(), StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("MagicEffect")) + "\n" + mSkilllnfo.SkillDescribe };
                GUIManager.Instance.SwapView(UIConfig.TipPanel);
                UIItemTip.ShowTexts(str);
            }
        }
        catch 
        {
        
        }
    }
     /// <summary>
     /// 魔法类别
     /// </summary>
     /// <param name="i"></param>
     /// <returns></returns>
    private string MagicCategory(int i) 
    {
        string temp;
        switch (i) 
        {
            case 1:
                temp = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("Pohuaixi"));
                break;
            case 2:
                temp = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("Heianxi"));
                break;
            case 3:
                temp = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("Guangmingxi"));
                break;
            case 4:
                temp = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("Zhaohuanxi"));
                break;
            default:
                temp = "";
                break;
        }
        return temp;
    }

    //发送魔法选中的事件
    private void SendMagicSelectEvent(string skills)
    {
        NewMagicSelectParam param = new NewMagicSelectParam();
        param.Skills = skills;
        EventManager.PostEvent(ObjectEvent.NEW_MAGIC_SLECT, param);
    }
    private void ArmyPressEvent(GameObject go, bool isPress)
    {
        if (NewMagicTowerControl.NewMagicTowerType == NewMagicTowerControl.MagicTowerType.StudyMagic)
            return;
        onIsPress = isPress;

        if (isPress)
        {
            isDragMove = true;
            UnityTimer.Start(this, ArmySetUpControl.DragWaitTime, delegate
            {
                if (onIsPress && isDragMove)
                {
                    NewMagicTowerControl.IsDragStart = true;
                    //GameObject drag = go.transform.FindChild("Drag").gameObject;
                    OnSetDrag(go, MagicTowerPoolType);
                    SetDragPanelEnable(MagicPoolParent, false);
                }
            });
        }
        else if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            NewMagicTowerControl.IsDragStart = false;
            SetDragPanelEnable(MagicPoolParent, true);
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(false);
        }
    }

    private void SetDragPanelEnable(GameObject go, bool isDrag)
    {
        Transform t = go.transform;
        for (int idx = 0; idx < t.childCount; idx++)
        {
            UIDragPanelContents content = t.GetChild(idx).GetComponent<UIDragPanelContents>();
            if (content != null)
                content.draggablePanel.enabled = isDrag;
            //content.enabled = isDrag;
        }
    }

    private void OnSetDrag(GameObject go, string type)
    {
        if (!NewMagicTowerControl.IsDragStart)
            return;
        NewMagicTowerControl.GameObjectIsDrag = true;
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) == null)
        {
            GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);
        }
        else
        {
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(true);
            //GUIManager.Instance.ShowView(UIConfig.CurosrIconPanel);
        }
        //GUIManager.Instance.SwapView(UIConfig.CurosrIconPanel);
        CurosrIconControl icon = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
        icon.SetGameObject(go);
        icon.CurosrIconType = type;
    }


    private void ArmyDragEvent(GameObject go, Vector2 delta)
    {
        //Debug.Log("drag over");
        isDragMove = false;
    }
}
