using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ArrangArmyControl : MonoBehaviour, EventManager.EventProcessInterface
{
    public static bool IsDeadArmy = false;//是否损兵，默认是没有损失兵力
    public static bool IsDragStart = false;
    public static bool GameObjectIsDrag = false;
    public static string ArmyDragType = "ArmyDragType";
    public static string ArrangArmyDragType = "ArrangArmyDragType";

    private GameObject armyPrefab;//兵种的item
    private GameObject armyParent;

    private Dictionary<int, GameObject> arrangArmys;

    private UILabel heroDefense;//英雄防御力
    private UILabel heroLeadArmy;//英雄带兵数

    private bool AutoFlag = false;
    private Dictionary<string, GameObject> armysDic;


    private bool onIsPress = false;
    private bool isDragMove = false;

    private ArrangArmyInfo MyArmyInfo;

    private UICheckbox checkBox;
    private UIImageButton autoImageButton;
    // Use this for initialization
    void Awake()
    {
        //GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);

        MyArmyInfo = new ArrangArmyInfo();
        armyPrefab = transform.Find("SecondBottom/armys/ArmyItem").gameObject;
        armyParent = transform.Find("SecondBottom/armys/grid").gameObject;
        arrangArmys = new Dictionary<int, GameObject>();
        arrangArmys.Add(1, transform.Find("ArrangArmys/armys/army1").gameObject);
        arrangArmys.Add(2, transform.Find("ArrangArmys/armys/army2").gameObject);
        arrangArmys.Add(3, transform.Find("ArrangArmys/armys/army3").gameObject);
        arrangArmys.Add(4, transform.Find("ArrangArmys/armys/army4").gameObject);
        arrangArmys.Add(5, transform.Find("ArrangArmys/armys/army5").gameObject);

        UIEventListener.Get(transform.Find("btns/TopRight/closeBtn").gameObject).onClick += OnButtonClick;
        UIEventListener.Get(transform.Find("btns/Bottom/autoBtn").gameObject).onClick += OnButtonClick;
        autoImageButton = transform.Find("btns/Bottom/autoBtn").gameObject.GetComponent<UIImageButton>();
        UIEventListener.Get(transform.Find("btns/Bottom/savePlan").gameObject).onClick += OnButtonClick;
        UIEventListener.Get(transform.Find("btns/Bottom/selectPlan").gameObject).onClick += OnButtonClick;

        heroDefense = transform.Find("TopAnthor/labels/Defense/heroDefenseNum").GetComponent<UILabel>();
        heroLeadArmy = transform.Find("TopAnthor/labels/LeadArmy/HeroLeadNum").GetComponent<UILabel>();
        LayoutHeader(transform.Find("TopAnthor/labels/Defense/heroDefenseLabel").GetComponent<UILabel>(), heroDefense);
        LayoutHeader(transform.Find("TopAnthor/labels/LeadArmy/HeroLeadLabel").GetComponent<UILabel>(), heroLeadArmy);
        UILabel replenishCaption = transform.Find("btns/Bottom/Checkbox/Label").GetComponent<UILabel>();
        replenishCaption.pivot = UIWidget.Pivot.Left;
        EnglishUILayout.SetX(replenishCaption, 20f);
        EnglishUILayout.FitSingleLine(replenishCaption, 340f, 14f);

        checkBox = transform.Find("btns/Bottom/Checkbox").GetComponent<UICheckbox>();

        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) == null)
            GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);

        GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>().HideDragGameObject();

        foreach (GameObject go in arrangArmys.Values)
        {
            UIEventListener.Get(go).onPress += ArrangArmyPress;
            UIEventListener.Get(go).onDrag += ArrangArmyDrag;
            UIEventListener.Get(go).onClick += ArrangArmyClick;
            UIEventListener.Get(go).onDrop += ArrangArmyDrop;
        }

        EventManager.RegisterEvent(ObjectEvent.BUG_ARMY_COMPLETE, this);
        AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
    }
    private void LayoutHeader(UILabel caption, UILabel value)
    {
        caption.pivot = UIWidget.Pivot.Right;
        EnglishUILayout.SetX(caption, 0f);
        EnglishUILayout.FitSingleLine(caption, 220f, 18f);
        value.pivot = UIWidget.Pivot.Left;
        EnglishUILayout.SetX(value, 12f);
    }

    void Start()
    {
        GUIManager.Instance.SwapView(UIConfig.CurosrIconPanel);
    }
    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.BUG_ARMY_COMPLETE, this);
    }
    /// <summary>
    /// 移除阵上所有兵种
    /// </summary>
    public void RemovArrangArmy()
    {
        foreach (ArrangArmyArmyInfo info in MyArmyInfo.ArrangInfo.Values)
        {
            if (MyArmyInfo.Armys.ContainsKey(int.Parse(info.ArmyId)))
            {
                MyArmyInfo.Armys[int.Parse(info.ArmyId)].ArmyNum += info.ArmyNum;
            }
        }
        MyArmyInfo.ArrangInfo.Clear();
        UpdataArmysNum();
        UpdataArrangArmy();
    }
    /// <summary>
    /// 设置兵种配置信息
    /// </summary>
    public void SetPlanArmy(string planStr)
    {
        RemovArrangArmy();
        string[] planStrs = planStr.Split(';');
        if (planStrs != null && planStrs.Length > 0)
        {
            for (int idx = 0; idx < planStrs.Length; idx++)
            {
                if (!planStrs[idx].Equals(""))
                {
                    string[] armyInfo = planStrs[idx].Split(':');
                    if (armyInfo.Length == 3)
                    {
                        if (MyArmyInfo.Armys.ContainsKey(int.Parse(armyInfo[1])))
                        {
                            ArrangArmyArmyInfo info = new ArrangArmyArmyInfo();
                            info.ArmyIndex = int.Parse(armyInfo[0]);
                            info.ArmyId = armyInfo[1];
                            info.ArmyNum = 0;
                            info.ArmyIconName = XMLManager.ArmyInfo.GetArmyById(int.Parse(info.ArmyId)).getFullImage();
                            info.FirstArmyLimit = MyArmyInfo.Armys[int.Parse(info.ArmyId)].FirstArmyLimit;
                            info.LeaderNum = XMLManager.ArmyInfo.GetArmyById(int.Parse(info.ArmyId)).LeaderNum;
                            info.OwnFlag = MyArmyInfo.Armys[int.Parse(info.ArmyId)].OwnFlag;

                            MyArmyInfo.ArrangInfo.Add(int.Parse(armyInfo[0]), info);
                        }
                    }
                }
            }
        }

        UpdataArrangArmy();
    }
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.BUG_ARMY_COMPLETE:
                BuyArmyCompleteParam buy = (BuyArmyCompleteParam)param;
                if (param != null)
                {
                    MyArmyInfo.Armys[buy.ArmyId].ArmyNum += buy.ArmyNum;
                    UpdataArmysNum();
                }
                break;
            default:
                break;
        }
    }
    private void UpdataLabels()
    {
        if (MyArmyInfo.HeroInfo == null)
            return;
        int currentHeroCommandNum = 0;
        int currentHeroArmyNum = 0;
        if (MyArmyInfo.ArrangInfo == null || MyArmyInfo.HeroInfo == null)
            return;
        foreach (ArrangArmyArmyInfo info in MyArmyInfo.ArrangInfo.Values)
        {
            currentHeroCommandNum += info.ArmyNum * MyArmyInfo.Armys[int.Parse(info.ArmyId)].LeaderNum;
            currentHeroArmyNum += info.ArmyNum;
        }
        heroDefense.text = currentHeroCommandNum.ToString() + "/" + MyArmyInfo.HeroInfo.HeroArmyCommander.ToString();
        heroLeadArmy.text = currentHeroArmyNum.ToString() + "/" + MyArmyInfo.HeroInfo.HeroArmyLimit.ToString();
        EnglishUILayout.FitSingleLine(heroDefense, 145f, 18f);
        EnglishUILayout.FitSingleLine(heroLeadArmy, 145f, 18f);
    }
    /// <summary>
    /// 玩家自己配兵完成时
    /// </summary>
    /// <param name="armyId"></param>
    /// <param name="armyNum"></param>
    /// <param name="pos"></param>
    public void SetDragUpArmy(int armyId, int armyNum, int pos)
    {
        if (armyId != -1)
        {
            if (MyArmyInfo.ArrangInfo.ContainsKey(pos))
            {
                ArrangArmyArmyInfo arrangArmy = MyArmyInfo.ArrangInfo[pos];
                MyArmyInfo.Armys[int.Parse(arrangArmy.ArmyId)].ArmyNum += arrangArmy.ArmyNum;
                MyArmyInfo.ArrangInfo.Remove(pos);
            }
            ArrangArmyArmyInfo tmp = new ArrangArmyArmyInfo();
            tmp.ArmyId = armyId.ToString();
            tmp.ArmyIndex = pos;
            tmp.ArmyNum = armyNum;
            tmp.ArmyIconName = XMLManager.ArmyInfo.GetArmyById(armyId).getFullImage();
            tmp.FirstArmyLimit = MyArmyInfo.Armys[armyId].FirstArmyLimit;
            tmp.LeaderNum = MyArmyInfo.Armys[armyId].LeaderNum;
            tmp.OwnFlag = MyArmyInfo.Armys[armyId].OwnFlag;
            MyArmyInfo.ArrangInfo.Add(pos, tmp);

            MyArmyInfo.Armys[int.Parse(tmp.ArmyId)].ArmyNum -= tmp.ArmyNum;
        }
        //autoImageButton.isEnabled = false;
        IsDeadArmy = false;
        UpdataAutoBtn();
        UpdataArmysNum();
        UpdataArrangArmy();
    }

    private void ArrangArmyDrop(GameObject go, GameObject n_DropItem)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null && ArmySetUpControl.GameObjectIsDrag)
        {
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhuangbeibudui);
            ArrangArmyControl.GameObjectIsDrag = false;
            CurosrIconControl control = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
            if (control.CurosrIconType == ArrangArmyControl.ArmyDragType)
            {
                //移除兵种
                string n_DropItemName = n_DropItem.name;//拖拽兵种的ID
                int pos = 0;
                if (!int.TryParse(go.name.Substring(go.name.Length - 1), out pos))
                    return;
                if (!MyArmyInfo.Armys.ContainsKey(int.Parse(n_DropItemName)))
                    return;
                ArrangArmyArmyInfo info = MyArmyInfo.Armys[int.Parse(n_DropItemName)];
                //判断阵上是否有被拖的兵种，如果有，就把改兵种的位置改成这个位置，再进行计算
                int tmpPos = -1;
                foreach (ArrangArmyArmyInfo value in MyArmyInfo.ArrangInfo.Values)
                {
                    if (value.ArmyId.Equals(info.ArmyId) && value.ArmyIndex != pos)
                    {
                        tmpPos = value.ArmyIndex;
                    }
                }
                if (tmpPos != -1)//tmpPos不等于-1 就代表阵上有被拖的兵种，并且和被拖的位置不是同一个位置.这时候就先把这个兵种移到被拖的位置
                {
                    ArrangArmyArmyInfo tmp = MyArmyInfo.ArrangInfo[tmpPos];
                    tmp.ArmyIndex = pos;
                    MyArmyInfo.ArrangInfo.Remove(tmpPos);
                    if (MyArmyInfo.ArrangInfo.ContainsKey(pos))
                        MyArmyInfo.ArrangInfo.Remove(pos);
                    MyArmyInfo.ArrangInfo.Add(pos, tmp);
                    UpdataArrangArmy();
                }
                //判断是否是临时兵种，如果是并且临时兵种数量为0，则提示
                if (info.OwnFlag == 0 && info.ArmyNum <= 0 && tmpPos == -1)
                {
                    GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("ArmySetUpError"));
                    return;
                }
                //if (MyArmyInfo.ArrangInfo != null && MyArmyInfo.ArrangInfo.ContainsKey(pos))
                //{
                //    if (MyArmyInfo.ArrangInfo[pos].ArmyId.Equals(n_DropItemName))//如果当前ID和被拖拽的兵种ID一样，就清除当前兵种
                //    {
                //        ArrangArmyArmyInfo t = MyArmyInfo.ArrangInfo[pos];
                //        MyArmyInfo.ArrangInfo.Remove(pos);
                //        MyArmyInfo.Armys[int.Parse(t.ArmyId)].ArmyNum += t.ArmyNum;
                //    }
                //}
                //CalculateArmyInfo(int.Parse(info.ArmyId));
                int num = 0;//计算出可以招募多少个改兵种
                //int commandNum = MyArmyInfo.HeroInfo.HeroArmyCommander / info.LeaderNum;//英雄统御值
                int commandNum = 0;//英雄统御值
                int armyLimit = info.FirstArmyLimit;//兵种的带兵数
                int remainNum = MyArmyInfo.HeroInfo.HeroArmyLimit;//英雄带兵数
                int allCommandNum = 0;//除去当前位置，玩家总共所占的统御值
                int allArmyNum = 0;//除去当前位置，玩家总共的统兵数
                int prepareNum = info.ArmyNum;//剩余兵种数量
                int currentSelectArmyNum = 0;//当前位置是否有该兵种，如果有他的数量是多少

                foreach (ArrangArmyArmyInfo arrangInfo in MyArmyInfo.ArrangInfo.Values)
                {
                    if (arrangInfo.ArmyIndex != pos)//除去当前位置，计算所有的统御值和兵的数量
                    {
                        remainNum -= arrangInfo.ArmyNum;
                        allCommandNum += arrangInfo.LeaderNum * arrangInfo.ArmyNum;
                        allArmyNum += arrangInfo.ArmyNum;
                    }
                    else if (arrangInfo.ArmyId.Equals(info.ArmyId))
                    {
                        currentSelectArmyNum = arrangInfo.ArmyNum;
                    }
                }
                prepareNum += currentSelectArmyNum;
                commandNum = (MyArmyInfo.HeroInfo.HeroArmyCommander - allCommandNum) / info.LeaderNum;

                num = prepareNum;
                if (num > commandNum) num = commandNum;
                if (num > armyLimit) num = armyLimit;
                if (num > remainNum) num = remainNum;
                //if (num > prepareNum) num = prepareNum;
                if (GUIManager.Instance.GetUIView(UIConfig.ArrangArmyNumPanel) != null)
                    GUIManager.Instance.RemoveUIView(UIConfig.ArrangArmyNumPanel);
                GUIManager.Instance.AddUIView(UIConfig.ArrangArmyNumPanel);
                GUIManager.Instance.GetUIView(UIConfig.ArrangArmyNumPanel).GetComponent<ArrangArmyNumControl>().SetArmyNum(MyArmyInfo.HeroInfo, info, num, info.ArmyNum, currentSelectArmyNum, pos, allCommandNum, allArmyNum, MyArmyInfo);
            }
            else if (control.CurosrIconType == ArrangArmyControl.ArrangArmyDragType)//自己内部拖动
            {
                int goIndex = int.Parse(go.name.Substring(go.name.Length - 1));
                int dropIndex = int.Parse(n_DropItem.name.Substring(n_DropItem.name.Length - 1));

                ArrangArmyArmyInfo tmp = MyArmyInfo.ArrangInfo[dropIndex];//被拖动的兵
                if (MyArmyInfo.ArrangInfo.ContainsKey(goIndex))
                {
                    MyArmyInfo.ArrangInfo[dropIndex] = MyArmyInfo.ArrangInfo[goIndex];
                    MyArmyInfo.ArrangInfo[dropIndex].ArmyIndex = dropIndex;//修改位置
                    MyArmyInfo.ArrangInfo[goIndex] = tmp;
                    MyArmyInfo.ArrangInfo[goIndex].ArmyIndex = goIndex;//修改位置
                }
                else
                {
                    MyArmyInfo.ArrangInfo.Add(goIndex, tmp);
                    MyArmyInfo.ArrangInfo[goIndex].ArmyIndex = goIndex;//修改位置
                    MyArmyInfo.ArrangInfo.Remove(dropIndex);
                }
                UpdataArrangArmy();//更新阵上的兵种
                //autoImageButton.isEnabled = false;
                IsDeadArmy = false;
                UpdataAutoBtn();
            }
            control.CurosrIconType = "";
        }
    }
    /// <summary>
    /// 计算兵种信息，并且弹出配兵界面
    /// </summary>
    /// <param name="armyId"></param>
    private void CalculateArmyInfo(int armyId)
    {
        int name = armyId;
        if (!MyArmyInfo.ArrangInfo.ContainsKey(name))
            return;
        AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
        ArrangArmyArmyInfo arrangInfo = MyArmyInfo.ArrangInfo[name];
        if (arrangInfo != null)
        {
            ArrangArmyArmyInfo armyInfo = MyArmyInfo.Armys[int.Parse(arrangInfo.ArmyId)];

            int num = 0;//计算出可以招募多少个改兵种
            //int commandNum = MyArmyInfo.HeroInfo.HeroArmyCommander / info.LeaderNum;//英雄统御值
            int commandNum = 0;//英雄统御值
            int armyLimit = armyInfo.FirstArmyLimit;//兵种的带兵数
            int remainNum = MyArmyInfo.HeroInfo.HeroArmyLimit;//英雄带兵数
            int allCommandNum = 0;//除去当前位置，玩家总共所占的统御值
            int allArmyNum = 0;//除去当前位置，玩家总共的统兵数
            int prepareNum = armyInfo.ArmyNum;//剩余兵种数量
            int currentSelectArmyNum = 0;//当前位置是否有该兵种，如果有他的数量是多少

            foreach (ArrangArmyArmyInfo arrangItem in MyArmyInfo.ArrangInfo.Values)
            {
                if (arrangItem.ArmyIndex != name)//除去当前位置，计算所有的统御值和兵的数量
                {
                    remainNum -= arrangItem.ArmyNum;
                    allCommandNum += arrangItem.LeaderNum * arrangItem.ArmyNum;
                    allArmyNum += arrangItem.ArmyNum;
                }
                else
                {
                    currentSelectArmyNum = arrangItem.ArmyNum;
                }
            }
            prepareNum += currentSelectArmyNum;
            commandNum = (MyArmyInfo.HeroInfo.HeroArmyCommander - allCommandNum) / armyInfo.LeaderNum;

            num = prepareNum;
            if (num > commandNum) num = commandNum;
            if (num > armyLimit) num = armyLimit;
            if (num > remainNum) num = remainNum;

            if (GUIManager.Instance.GetUIView(UIConfig.ArrangArmyNumPanel) != null)
                GUIManager.Instance.RemoveUIView(UIConfig.ArrangArmyNumPanel);
            if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpRecruitPanel) != null)
                GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpRecruitPanel);
            GUIManager.Instance.AddUIView(UIConfig.ArrangArmyNumPanel);
            GUIManager.Instance.GetUIView(UIConfig.ArrangArmyNumPanel).GetComponent<ArrangArmyNumControl>().SetArmyNum(MyArmyInfo.HeroInfo, armyInfo, num, armyInfo.ArmyNum, arrangInfo.ArmyNum, name, allCommandNum, allArmyNum, MyArmyInfo, false);
        }
    }
    /// <summary>
    /// 配兵界面
    /// </summary>
    /// <param name="go"></param>
    private void ArrangArmyClick(GameObject go)
    {
        if (NGUITools.GetActive(go.transform.Find("Drag/quality").gameObject))
        {
            int name = int.Parse(go.name.Substring(go.name.Length - 1));
            CalculateArmyInfo(name);
        }
    }

    private void ArrangArmyDrag(GameObject go, Vector2 delta)
    {
        isDragMove = false;
    }
    private void ArrangArmyPress(GameObject go, bool isPress)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_xuanzebudui);
        onIsPress = isPress;
        if (isPress)
        {
            if (!NGUITools.GetActive(go.transform.Find("Drag/icon").gameObject))
                return;
            isDragMove = true;
            UnityTimer.Start(this, ArmySetUpControl.DragWaitTime, delegate
            {
                if (onIsPress && isDragMove)
                {
                    ArrangArmyControl.IsDragStart = true;
                    GameObject drag = go.transform.Find("Drag").gameObject;
                    OnSetDrag(drag, ArrangArmyDragType);
                    SetDragPanelEnable(armyParent, false);
                }
            });
        }
        else if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            ArrangArmyControl.IsDragStart = false;
            SetDragPanelEnable(armyParent, true);
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(false);
        }
    }
    private void UpdataAutoBtn()
    {
        if (AutoFlag || (!AutoFlag && !IsDeadArmy))//如果自动补兵选项就不给自动补兵，如果自动补兵按钮没有点选并且损失兵力，就不给自动补兵
            autoImageButton.isEnabled = false;
    }
    /// <summary>
    /// 用于一键补兵更新兵种信息
    /// </summary>
    /// <param name="heroList"></param>
    /// <param name="armyList"></param>
    /// <param name="flag"></param>
    public void UpdataArmyList(Dictionary<int, ArrangArmyArmyInfo> heroList, Dictionary<int, ArrangArmyArmyInfo> armyList, int flag)
    {
        MyArmyInfo.ArrangInfo = heroList;
        MyArmyInfo.Armys = armyList;
        if (flag == 1)
            AutoFlag = true;
        checkBox.isChecked = AutoFlag;
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        IsDeadArmy = false;
        UpdataAutoBtn();
        //autoImageButton.isEnabled = false;
        UpdataArrangArmy();
        UpdataArmysNum();
        //CreateArmys(armyList);
    }
    /// <summary>
    /// 初始化兵种信息
    /// </summary>
    /// <param name="heroList"></param>
    /// <param name="armyList"></param>
    /// <param name="flag"></param>
    public void SetArmyList(Dictionary<int, ArrangArmyArmyInfo> heroList, Dictionary<int, ArrangArmyArmyInfo> armyList, int flag)
    {
        MyArmyInfo.ArrangInfo = heroList;
        if (flag == 1)
            AutoFlag = true;
        checkBox.isChecked = AutoFlag;
        UpdataAutoBtn();
        //Debug.Log((!AutoFlag && !IsDeadArmy));
        //if (AutoFlag || (!AutoFlag && !IsDeadArmy))//如果自动补兵选项就不给自动补兵，如果自动补兵按钮没有点选并且损失兵力，就不给自动补兵
        //    autoImageButton.isEnabled = false;
        Dictionary<int, ArrangArmyArmyInfo> armyInfo = armyList;
        StartCoroutine(CreateArmys(armyInfo));//创建兵种
        //autoImageButton.isEnabled = true;
        MyArmyInfo.Armys = armyInfo;

        UpdataArrangArmy();
    }
    /// <summary>
    /// 设置兵种的品质
    /// </summary>
    /// <param name="go"></param>
    /// <param name="armyId"></param>
    private void SetQuality(GameObject go, string armyId, int flag)
    {
        go.SetActive(true);
        go.transform.Find("add").gameObject.SetActive(false);
        go.transform.Find("quality").gameObject.SetActive(true);
        if (!XMLManager.ArmyInfo.GetArmyById(int.Parse(armyId)).Rank.Equals(""))
            go.transform.Find("quality").gameObject.GetComponent<UISprite>().spriteName = XMLManager.ArmyInfo.GetArmyById(int.Parse(armyId)).Rank;
        else
            go.SetActive(false);
        //if (flag == 1)
        //    go.transform.FindChild("quality").gameObject.GetComponent<UISprite>().spriteName = XMLManager.ArmyInfo.GetArmyById(int.Parse(armyId)).Rank;
        //else
        //    go.transform.FindChild("quality").gameObject.GetComponent<UISprite>().spriteName = XMLManager.baseInfo.GetBaseInfo().ArmySetUpFlagIconName;
    }

    private IEnumerator CreateArmys(Dictionary<int, ArrangArmyArmyInfo> armys)
    {
        if (armys == null)
            yield return null;
        if (MyArmyInfo.Armys != null)//如果兵种跟缓存的兵种数量相等，就是没有新兵种加入，就不用重新创建兵种了。
        {
            if (MyArmyInfo.Armys.Count == armys.Count)
            {
                MyArmyInfo.Armys = armys;
                UpdataArmysNum();
                yield return null;
            }
        }
        //如果缓存的兵种数量跟传过来的兵种数量不等，就重新创建兵种
        while (armyParent.transform.childCount > 0)
        {
            NGUITools.Destroy(armyParent.transform.GetChild(0).gameObject);
        }
        armysDic = new Dictionary<string, GameObject>();
        int idx = 0;
        foreach (int key in armys.Keys)
        {
            GameObject child = NGUITools.AddChild(armyParent, armyPrefab);
            UISprite icon = child.transform.Find("Drag/icon").GetComponent<UISprite>();
            UILabel num = child.transform.Find("Num/NumLabe").GetComponent<UILabel>();
            icon.spriteName = armys[key].ArmyIconName;
            UITools.NomalizeSpriteSize(icon, 95, 0);
            num.text = armys[key].ArmyNum.ToString();
            SetQuality(child.transform.Find("Drag/quality").gameObject, armys[key].ArmyId, armys[key].OwnFlag);

            child.SetActive(true);
            child.transform.localPosition = new Vector3(idx * 150, 0f, 0f);
            child.name = armys[key].ArmyId;
            armysDic.Add(child.name, child);

            //监听事件
            UIEventListener.Get(child).onDrop += ArmyDropEvent;//鼠标在另外一个物体上提起的事件
            UIEventListener.Get(child).onClick += ArmyClickEvent;
            UIEventListener.Get(child).onPress += ArmyPressEvent;
            UIEventListener.Get(child).onDrag += ArmyDragEvent;
            idx++;
            yield return new WaitForSeconds(Global.AsyncLoadDelayTime);
        }
        yield return null;
    }
    /// <summary>
    /// 招募兵种
    /// </summary>
    /// <param name="go"></param>
    private void ArmyClickEvent(GameObject go)
    {
        if (go == null || !MyArmyInfo.Armys.ContainsKey(int.Parse(go.name)))
            return;
        ArrangArmyArmyInfo info = MyArmyInfo.Armys[int.Parse(go.name)];
        if (info != null)
        {
            if (GUIManager.Instance.GetUIView(UIConfig.ArmInfoPanel) == null)
                GUIManager.Instance.AddUIView(UIConfig.ArmInfoPanel);
            else
                GUIManager.Instance.ShowView(UIConfig.ArmInfoPanel);
            ArmInfoPanel control = GUIManager.Instance.GetUIView(UIConfig.ArmInfoPanel).GetComponent<ArmInfoPanel>();
            control.SetArmyInfo(XMLManager.ArmyInfo.GetArmyById(int.Parse(go.name)), info.Start, info.FirstArmyLimit);
            control.SetRecruitNum(info.ArmyNum, info.ArmyId);
            if (info.OwnFlag != 0)
                control.SetMBuyArmyBtn(true);
            else
                control.SetMBuyArmyBtn(false);
        }

        //if (info != null && info.OwnFlag != 0)
        //{
        //    if (GUIManager.Instance.GetUIView(UIConfig.ArrangArmyNumPanel) != null)
        //        GUIManager.Instance.RemoveUIView(UIConfig.ArrangArmyNumPanel);
        //    if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpRecruitPanel) != null)
        //        GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpRecruitPanel);
        //    GUIManager.Instance.AddUIView(UIConfig.ArmySetUpRecruitPanel);
        //    GUIManager.Instance.GetUIView(UIConfig.ArmySetUpRecruitPanel).GetComponent<ArmySetUpRecruitControl>().SetRecruitNum(info.ArmyNum, info.ArmyId);
        //}
        //else
        //{
        //    GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("ArrangBuyArmyPanelError"));
        //}
    }
    private void ArmyDropEvent(GameObject go, GameObject n_DropItem)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null && ArmySetUpControl.GameObjectIsDrag)
        {
            ArrangArmyControl.GameObjectIsDrag = false;
            CurosrIconControl control = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
            if (control.CurosrIconType == ArrangArmyControl.ArrangArmyDragType)
            {
                if (!n_DropItem.name.StartsWith("army"))
                    return;
                //移除兵种
                string n_DropItemName = n_DropItem.name.Substring(n_DropItem.name.Length - 1, 1);
                int id = int.Parse(n_DropItemName);
                Dictionary<int, ArrangArmyArmyInfo> dic = MyArmyInfo.ArrangInfo;
                if (dic == null) return;
                if (dic.ContainsKey(id))
                {
                    ArrangArmyArmyInfo info = dic[id];
                    MyArmyInfo.Armys[int.Parse(info.ArmyId)].ArmyNum += info.ArmyNum;
                    dic.Remove(id);
                }
                UpdataArmysNum();//更新兵种数量
                UpdataArrangArmy();//更新阵上的兵种
                IsDeadArmy = false;
                UpdataAutoBtn();
                //autoImageButton.isEnabled = false;
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhuangbeibudui);
            }
        }
    }
    /// <summary>
    /// 更新阵上的兵种
    /// </summary>
    private void UpdataArrangArmy()
    {
        if (arrangArmys == null || arrangArmys.Count <= 0)
            return;
        foreach (GameObject go in arrangArmys.Values)
        {
            go.transform.Find("Drag/icon").gameObject.SetActive(false);
            go.transform.Find("Num/NumLabe").gameObject.SetActive(false);
            go.transform.Find("Progress Bar").gameObject.SetActive(false);
            go.transform.Find("Drag/quality").gameObject.SetActive(false);
        }

        foreach (ArrangArmyArmyInfo info in MyArmyInfo.ArrangInfo.Values)
        {
            if (!arrangArmys.ContainsKey(info.ArmyIndex) || !MyArmyInfo.Armys.ContainsKey(int.Parse(info.ArmyId)))//如果兵种的位置是1-5  并且下面也有该兵种
                continue;
            GameObject child = arrangArmys[info.ArmyIndex];
            child.transform.Find("Drag/icon").gameObject.SetActive(true);
            child.transform.Find("Num/NumLabe").gameObject.SetActive(true);
            child.transform.Find("Progress Bar").gameObject.SetActive(true);

            UISprite ui = child.transform.Find("Drag/icon").gameObject.GetComponent<UISprite>();
            ui.spriteName = info.ArmyIconName;
            UITools.NomalizeSpriteSize(ui, 95, 0);
            UILabel num = child.transform.Find("Num/NumLabe").gameObject.GetComponent<UILabel>();
            num.text = info.ArmyNum.ToString();
            child.transform.Find("Progress Bar").GetComponent<UISlider>().sliderValue = (float)((float)info.ArmyNum / MyArmyInfo.Armys[int.Parse(info.ArmyId)].FirstArmyLimit);
            //设置等级

            GameObject quality = child.transform.Find("Drag/quality").gameObject;
            SetQuality(quality, info.ArmyId, info.OwnFlag);
            quality.SetActive(true);
        }

        UpdataLabels();//更新文本显示
    }
    /// <summary>
    /// 更新兵种数量
    /// </summary>
    private void UpdataArmysNum()
    {
        for (int idx = 0; idx < armyParent.transform.childCount; idx++)
        {
            ArrangArmyArmyInfo info = MyArmyInfo.Armys[int.Parse(armyParent.transform.GetChild(idx).name)];
            if (info != null)
                armyParent.transform.GetChild(idx).Find("Num/NumLabe").GetComponent<UILabel>().text = info.ArmyNum.ToString();
        }
    }
    private void ArmyDragEvent(GameObject go, Vector2 delta)
    {
        isDragMove = false;
    }
    private void ArmyPressEvent(GameObject go, bool isPress)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_xuanzebudui);
        onIsPress = isPress;
        //if (GUIManager.Instance.GetUIView(UIConfig.GuidePanel) != null)
        //{
        //    if (NGUITools.GetActive(GUIManager.Instance.GetUIView(UIConfig.GuidePanel).transform.FindChild("bg").gameObject))
        //    {
        //        SetDragPanelEnable(armyParent, false);
        //    }
        //}
        if (isPress)
        {
            isDragMove = true;
            UnityTimer.Start(this, ArmySetUpControl.DragWaitTime, delegate
            {
                if (onIsPress && isDragMove)
                {
                    ArrangArmyControl.IsDragStart = true;
                    GameObject child = go.transform.Find("Drag").gameObject;
                    OnSetDrag(child, ArmyDragType);
                    SetDragPanelEnable(armyParent, false);
                }
            });
        }
        else if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            ArrangArmyControl.IsDragStart = false;
            SetDragPanelEnable(armyParent, true);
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
        if (!ArrangArmyControl.IsDragStart)
            return;
        ArmySetUpControl.GameObjectIsDrag = true;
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
    public void SetAutoButtonEnable(bool b)
    {
        autoImageButton.isEnabled = b;
    }
    /// <summary>
    /// 关闭界面并且向服务器发送消息
    /// </summary>
    /// <param name="go"></param>
    private void OnButtonClick(GameObject go)
    {
        string armys = "";
        if (MyArmyInfo.ArrangInfo != null)
        {
            foreach (ArrangArmyArmyInfo info in MyArmyInfo.ArrangInfo.Values)
            {
                string index = info.ArmyIndex.ToString();
                string id = info.ArmyId;
                string num = info.ArmyNum.ToString();
                armys += index + ":" + id + ":" + num + ";";
            }
            if (!armys.Equals(""))
                armys = armys.Substring(0, armys.Length - 1);
        }

        GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>().HideDragGameObject();
        if (go.name != "closeBtn")
        {
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_caidan);
        }
        switch (go.name)
        {
            case "closeBtn":
                RoleAssignReq req = new RoleAssignReq();
                req.setHeroId(int.Parse(MyArmyInfo.HeroInfo.HeroId));
                req.setArmyInfo(armys);
                int flag = 1;
                if (!checkBox.isChecked)
                    flag = 0;
                req.setAutoFlag(flag);
                Utility.SendNetPacket(MSGID_C2S.C2S_EMBATTLE_ARMYLAYCOMP_REQ, req);//发送设置兵种消息
                GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpPanel);
                break;
            case "autoBtn":
                autoImageButton.isEnabled = false;
                FastAssignReq reqAuto = new FastAssignReq();
                reqAuto.setHeroId(int.Parse(MyArmyInfo.HeroInfo.HeroId));
                reqAuto.setArmyInfo(armys);
                Utility.SendNetPacket(MSGID_C2S.C2S_AUTO_BUY_SOLDIER_REQ, reqAuto);//发送自动补兵消息
                break;
            case "savePlan"://保存兵种
                if (GUIManager.Instance.GetUIView(UIConfig.ArrangArmyPlanPanel) != null)
                    GUIManager.Instance.RemoveUIView(UIConfig.ArrangArmyPlanPanel);
                GUIManager.Instance.AddUIView(UIConfig.ArrangArmyPlanPanel);
                GUIManager.Instance.GetUIView(UIConfig.ArrangArmyPlanPanel).GetComponent<ArrangArmyPlanControl>().SetData(2, armys, null);
                break;
            case "selectPlan":
                Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_ARMY_PLAN_REQ, null);//发送查询兵种配置消息
                break;
            default:
                GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpPanel);
                break;
        }
    }
    /// <summary>
    /// 设置英雄信息
    /// </summary>
    /// <param name="heroId">英雄ID</param>
    /// <param name="heroName">英雄名字</param>
    /// <param name="heroLv">英雄等级</param>
    /// <param name="heroIconName">英雄头像</param>
    /// <param name="heroArmyLimit">英雄带兵数</param>
    /// <param name="heroArmyCommander">英雄统御值</param>
    public void SetHeroInfo(int heroId, string heroName, int heroLv, string heroIconName, int heroArmyLimit, int heroArmyCommander)
    {
        ArrangArmyHeroInfo hero = new ArrangArmyHeroInfo();
        hero.HeroId = heroId.ToString();
        hero.HeroName = heroName;
        hero.HeroLv = heroLv.ToString();
        hero.HeroIconName = heroIconName;
        hero.HeroArmyLimit = heroArmyLimit;
        hero.HeroArmyCommander = heroArmyCommander;

        MyArmyInfo.HeroInfo = hero;
        UISprite headIcon = transform.Find("TopAnthor/Hero/icon").GetComponent<UISprite>();
        headIcon.spriteName = heroIconName;
        headIcon.transform.localPosition = new Vector3(headIcon.transform.localPosition.x, headIcon.transform.localPosition.y, -0.15f);
        //transform.FindChild("TopAnthor/Hero/name").GetComponent<UILabel>().text = heroName + " [ffa800]Lv." + heroLv + "[-]";
        transform.Find("TopAnthor/Hero/name").GetComponent<UILabel>().text = heroName;
        UpdataLabels();
    }
}
