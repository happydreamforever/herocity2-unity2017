using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ArmySetUpUnitControl : MonoBehaviour {
    public static int RecruitIndex = -1;
    public enum CurrentCheckType
    { 
        NEIZHENG,
        SHOUCHENG,
        ZHULI
    }
    private CurrentCheckType currentCheckType = CurrentCheckType.ZHULI;
    private string currentStringType = "";
    public string CurrentStringType
    {
        get
        {
            return currentStringType;
        }
        set
        {
            currentStringType = value;
        }
    }
    private GameObject checkGameObject;
    private GameObject heroGameObject;
    private Dictionary<int, GameObject> armyGameObjects;


	// Use this for initialization
	void Awake () {
        AddEventListener();
        init();
	}

    public void SetCheckOfArmy(CurrentCheckType type)
    {
        switch (type)
        { 
            case CurrentCheckType.NEIZHENG:
                transform.Find("Checks/neizhengbox").GetComponent<UICheckbox>().isChecked = true;
                transform.Find("Checks/shouchengbox").GetComponent<UICheckbox>().isChecked = false;
                transform.Find("Checks/zhuliBuDuibox").GetComponent<UICheckbox>().isChecked = false;
                break;
            case CurrentCheckType.SHOUCHENG:
                transform.Find("Checks/neizhengbox").GetComponent<UICheckbox>().isChecked = false;
                transform.Find("Checks/shouchengbox").GetComponent<UICheckbox>().isChecked = true;
                transform.Find("Checks/zhuliBuDuibox").GetComponent<UICheckbox>().isChecked = false;
                break;
            default:
                break;
        }
    }

    private void init()
    {
        if (armyGameObjects != null)
        {
            if (armyGameObjects != null || armyGameObjects.Count > 0)
            {
                foreach (GameObject armyChild in armyGameObjects.Values)
                {
                    UIEventListener.Get(armyChild).onClick -= OnArmyClick;
                    UIEventListener.Get(armyChild).onDrop -= ArmyDropEvent;
                    UIEventListener.Get(armyChild).onPress -= ArmyPressEvent;
                    UIEventListener.Get(armyChild).onDrag -= ArmyDragEvent;
                }
                armyGameObjects.Clear();
            }
        }
        armyGameObjects = new Dictionary<int,GameObject>();
        //英雄
        if (heroGameObject != null)
        {
            UIEventListener.Get(heroGameObject).onClick -= OnHeroClick;
            UIEventListener.Get(heroGameObject).onDrag -= OnHeroDrag;
            UIEventListener.Get(heroGameObject).onDrop -= OnHeroDrop;
            UIEventListener.Get(heroGameObject).onPress -= OnHeroPress;
        }

        heroGameObject = transform.Find("hero").gameObject;
        UIEventListener.Get(heroGameObject).onClick += OnHeroClick;
        UIEventListener.Get(heroGameObject).onDrag += OnHeroDrag;
        UIEventListener.Get(heroGameObject).onDrop += OnHeroDrop;
        UIEventListener.Get(heroGameObject).onPress += OnHeroPress;


        //兵种
        GameObject go = transform.Find("armys").gameObject;
        armyGameObjects[1] = go.transform.Find("army1").gameObject;
        armyGameObjects[2] = go.transform.Find("army2").gameObject;
        armyGameObjects[3] = go.transform.Find("army3").gameObject;
        armyGameObjects[4] = go.transform.Find("army4").gameObject;
        armyGameObjects[5] = go.transform.Find("army5").gameObject;
        foreach (GameObject armyChild in armyGameObjects.Values)
        {
            UIEventListener.Get(armyChild).onClick += OnArmyClick;
            UIEventListener.Get(armyChild).onDrop += ArmyDropEvent;
            UIEventListener.Get(armyChild).onPress += ArmyPressEvent;
            UIEventListener.Get(armyChild).onDrag += ArmyDragEvent;
        }
    }
    private bool OnHeroIsPress;
    private bool isDragMove = false;
    private void OnHeroPress(GameObject go, bool isPress)
    {
        OnHeroIsPress = isPress;
        if (isPress)
        {
            isDragMove = true;
            UnityTimer.Start(this, ArmySetUpControl.DragWaitTime, delegate { 
                ArmySetUpControl.IsDragStart = true;
                if (OnHeroIsPress && isDragMove)
                {
                    OnSetHeroDrag(go);
                    SetDragPanelEnable(false);
                }
                    
            });
        }
        else if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            SetDragPanelEnable(true);
            ArmySetUpControl.IsDragStart = false;
            //GUIManager.Instance.RemoveUIView(UIConfig.CurosrIconPanel);
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(false);
        }
    }
    private void SetDragPanelEnable(bool isDrag)
    {
        Transform t = transform.Find("armyPanel");
        if (t != null)
            t.GetComponent<UIDraggablePanel>().enabled = isDrag;
    }
    private void OnHeroDrop(GameObject go, GameObject n_DropItem)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null && ArmySetUpControl.GameObjectIsDrag)
        {
            ArmySetUpControl.GameObjectIsDrag = false;
            CurosrIconControl control = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
            if (control.CurosrIconType == ArmySetUpControl.HeroDragList)
            { 
                //交换英雄
                if (currentStringType.Equals(""))
                    return;
                Dictionary<string, ArmySetUpUnitHeroInfo> heroListInfo = ArmySetUpControl.Instance.HeroListInfo;
                ArmySetUpUnitHeroInfo unitHeroInfo = ArmySetUpControl.Instance.UnitInfo[currentStringType].HeroInfo;
                ArmySetUpUnitHeroInfo temp = new ArmySetUpUnitHeroInfo();
                if (unitHeroInfo != null)
                {
                    temp.HeroId = unitHeroInfo.HeroId;
                    temp.TotalFight = unitHeroInfo.TotalFight;
                    if (!heroListInfo.ContainsKey(temp.HeroId))
                    {
                        heroListInfo.Add(temp.HeroId, temp);
                    }
                }
                else
                {
                    temp = null;
                }
                if (heroListInfo.ContainsKey(n_DropItem.name))
                {
                    ArmySetUpControl.Instance.UnitInfo[currentStringType].HeroInfo= heroListInfo[n_DropItem.name];
                    heroListInfo.Remove(n_DropItem.name);
                }
            }
            control.CurosrIconType = "";
        }
        ArmySetUpControl.Instance.UpDatePanel();
    }
    private void OnHeroDrag(GameObject go, Vector2 delta)
    {
        //OnSetHeroDrag(go);
        isDragMove = false;
    }

    private void OnSetHeroDrag(GameObject go)
    {
        if (!go.transform.Find("drag/touxiang").gameObject.active)
            return;

        GameObject drag = go.transform.Find("drag").gameObject;
        if (!ArmySetUpControl.IsDragStart)
        {
            return;
        }
        ArmySetUpControl.GameObjectIsDrag = true;
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) == null)
        {
            GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);
        }
        else
        {
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(true);
        }
        CurosrIconControl icon = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
        icon.SetGameObject(drag);
        icon.CurosrIconType = ArmySetUpControl.HeroDragUnit;
    }
    private void OnHeroClick(GameObject go)
    { 
        
    }

    private void OnSetArmyDrag(GameObject go)
    {
        if (!go.transform.Find("drag/touxiang").gameObject.active)
            return;
        if (!ArmySetUpControl.IsDragStart)
        {
            return;
        }
        ArmySetUpControl.GameObjectIsDrag = true;
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) == null)
        {
            GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);
        }
        else
        {
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(true);
        }
        GameObject drag = go.transform.Find("drag").gameObject;
        CurosrIconControl icon = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
        icon.SetGameObject(drag);
        icon.CurosrIconType = ArmySetUpControl.ArmyDragUnit;
    }

    private void ArmyDragEvent(GameObject go, Vector2 delta)
    {
        //OnSetArmyDrag(go);
        isDragMove = false;
    }
    private bool OnIsArmyPress;
    private void ArmyPressEvent(GameObject go, bool isPress)
    {
        OnIsArmyPress = isPress;

        isDragMove = true;
        if (isPress)
        {
            if (isPress)
            {
                UnityTimer.Start(this, ArmySetUpControl.DragWaitTime, delegate { 
                    ArmySetUpControl.IsDragStart = true;
                    if (OnIsArmyPress && isDragMove)
                        OnSetArmyDrag(go);
                });
            }
        }
        else if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            //GUIManager.Instance.RemoveUIView(UIConfig.CurosrIconPanel);
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(false);
            ArmySetUpControl.IsDragStart = false;
        }
    }

    private void ArmyDropEvent(GameObject go, GameObject n_DropItem)
    {
        if (currentStringType.Equals(""))
            return;
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null && ArmySetUpControl.GameObjectIsDrag)
        {
            ArmySetUpControl.GameObjectIsDrag = false;
            if (ArmySetUpControl.Instance.UnitInfo == null)
            {
                ArmySetUpControl.Instance.UnitInfo = new Dictionary<string, ArmySetUpUnitInfo>();
            }
            CurosrIconControl control = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
            ArmySetUpUnitInfo info = ArmySetUpControl.Instance.UnitInfo[currentStringType];
            switch (control.CurosrIconType)
            { 
                case ArmySetUpControl.ArmyDragUnit://自己内部拖动 
                    string goName = go.name.Substring(go.name.Length - 1, 1);
                    string n_DropItemName = n_DropItem.name.Substring(n_DropItem.name.Length - 1, 1);
                    int goNameIdx = -1;
                    int n_DropItemNameIdx = -1;

                    string goNameArmyId = "";
                    int goNameArmyNum = -1;

                    string n_DropItemNameArmyId = "";
                    int n_DropItemNameArmyNum = -1;
                    for (int idx = 0; idx < info.ArmyList.Count; idx++)
                    {
                        ArmySetUpUnitArmyInfo armyInfo = info.ArmyList[idx];
                        if (goName == armyInfo.ArmyPos.ToString())
                        {
                            goNameArmyId = armyInfo.ArmyId;
                            goNameArmyNum = armyInfo.ArmyNum;
                            goNameIdx = idx;
                        }
                        if (n_DropItemName == armyInfo.ArmyPos.ToString())
                        {
                            n_DropItemNameArmyId = armyInfo.ArmyId;
                            n_DropItemNameArmyNum = armyInfo.ArmyNum;
                            n_DropItemNameIdx = idx;
                        }
                    }
                    if (goNameIdx != -1)
                    {
                        info.ArmyList.Remove(info.ArmyList[goNameIdx]);
                        if (goNameIdx < n_DropItemNameIdx)
                        {
                            n_DropItemNameIdx--;
                        }
                    }
                    if (n_DropItemNameIdx != -1)
                    {
                        info.ArmyList.Remove(info.ArmyList[n_DropItemNameIdx]);
                    }
                    if (!n_DropItemNameArmyId.Equals(""))
                    {
                        ArmySetUpUnitArmyInfo goNameInfo = new ArmySetUpUnitArmyInfo();
                        goNameInfo.ArmyId = n_DropItemNameArmyId;
                        goNameInfo.ArmyNum = n_DropItemNameArmyNum;
                        goNameInfo.ArmyPos = int.Parse(goName);
                        info.ArmyList.Add(goNameInfo);
                    }
                    if (!goNameArmyId.Equals(""))
                    {
                        ArmySetUpUnitArmyInfo nDropItemInfo = new ArmySetUpUnitArmyInfo();
                        nDropItemInfo.ArmyId = goNameArmyId;
                        nDropItemInfo.ArmyNum = goNameArmyNum;
                        nDropItemInfo.ArmyPos = int.Parse(n_DropItemName);
                        info.ArmyList.Add(nDropItemInfo);
                    }
                    break;
                case ArmySetUpControl.ArmyDragList://从下面兵种框里面拖过来的
                    Dictionary<string, ArmySetUpUnitArmyInfo> armyListInfo = ArmySetUpControl.Instance.ArmyListInfo;
                    string goName1 = go.name.Substring(go.name.Length - 1, 1);//计算拖动的是第几个
                    int tempArmy = 0;
                    if (!ArmySetUpControl.Instance.isDropArmy(n_DropItem.name))//判断兵种是否可以从下面拖动到上面来。(当赠送的兵种数量为0时，不能拖动)
                    {
                        if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
                            GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
                        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("ArmySetUpError"));
                        control.CurosrIconType = "";
                        return;
                    }
                    for (int i = 0; i < info.ArmyList.Count; i++)
                    {
                        ArmySetUpUnitArmyInfo army = info.ArmyList[i];
                        if ((army.ArmyId == n_DropItem.name) && (goName1 != army.ArmyPos.ToString()))//判断排兵界面上是否有该兵种，如果有并且不是一个格子，则移除掉
                        {
                            armyListInfo[army.ArmyId].ArmyNum += army.ArmyNum;
                            info.ArmyList.Remove(army);
                        }
                        if (goName1 != army.ArmyPos.ToString())
                        {
                            //tempArmy += army.ArmyNum;//计算除去被拖得兵其他的总数
                        }
                    }
                    bool tempBool = false;
                    for (int idx = 0; idx < info.ArmyList.Count; idx++)
                    {
                        //遍历布阵的兵种
                        ArmySetUpUnitArmyInfo armyInfo = info.ArmyList[idx];
                        if (goName1 == armyInfo.ArmyPos.ToString())//如果排兵上已经有兵种
                        {
                            //不管兵种是否相同，全部都是先把它移除，然后再添加
                            //if (armyListInfo[n_DropItem.name].ArmyId != armyInfo.ArmyId)//判断被覆盖的兵种是否和拖动的兵种相同，如果相同则不变，如果不同则把被拖动的兵种移除，然后添加拖动的兵种
                            //{
                                armyListInfo[armyInfo.ArmyId].ArmyNum += armyInfo.ArmyNum;
                                tempBool = true;
                                ArmySetUpUnitArmyInfo unitinfo = armyListInfo[n_DropItem.name];

                                armyInfo.ArmyId = armyListInfo[n_DropItem.name].ArmyId;
                                armyInfo.ArmyPos = int.Parse(goName1);
                                if ((unitinfo.ArmyNum * XMLManager.ArmyInfo.GetArmyById(int.Parse(unitinfo.ArmyId)).LeaderNum) + tempArmy > info.MaxCommandNum)
                                {
                                    armyInfo.ArmyNum = (int)(info.MaxCommandNum - tempArmy) / XMLManager.ArmyInfo.GetArmyById(int.Parse(unitinfo.ArmyId)).LeaderNum;
                                }
                                else
                                {
                                    armyInfo.ArmyNum = unitinfo.ArmyNum;
                                }
                                armyListInfo[n_DropItem.name].ArmyNum -= armyInfo.ArmyNum;//减去已经添加的兵种
                            //}
                            //else
                            //{ 
                                
                            //}
                        }
                    }
                    if (!tempBool)//如果拖动的格子没有兵种存在
                    {
                        ArmySetUpUnitArmyInfo unitinfo = armyListInfo[n_DropItem.name];
                        ArmySetUpUnitArmyInfo tempInfo = new ArmySetUpUnitArmyInfo();
                        tempInfo.ArmyId = armyListInfo[n_DropItem.name].ArmyId;
                        tempInfo.ArmyPos = int.Parse(goName1);
                        if (XMLManager.ArmyInfo.GetArmyById(int.Parse(unitinfo.ArmyId)) == null)
                            return;
                        if ((unitinfo.ArmyNum * XMLManager.ArmyInfo.GetArmyById(int.Parse(unitinfo.ArmyId)).LeaderNum) + tempArmy > info.MaxCommandNum)
                        {
                            tempInfo.ArmyNum = (int)(info.MaxCommandNum - tempArmy) / XMLManager.ArmyInfo.GetArmyById(int.Parse(unitinfo.ArmyId)).LeaderNum;
                        }
                        else
                        {
                            tempInfo.ArmyNum = unitinfo.ArmyNum;
                        }
                        ArmySetUpControl.Instance.UnitInfo[currentStringType].ArmyList.Add(tempInfo);

                        armyListInfo[n_DropItem.name].ArmyNum -= tempInfo.ArmyNum;//减去已经添加的兵种
                    }
                    break;
            }
            control.CurosrIconType = "";
        }
        ArmySetUpControl.Instance.UpDatePanel();
    }

    private void OnArmyClick(GameObject go)
    {
        ArmySetUpUnitInfo info = ArmySetUpControl.Instance.UnitInfo[currentStringType];
        string tempName = go.name.Substring(go.name.Length - 1, 1);
        bool tempBool = false;
        foreach (ArmySetUpUnitArmyInfo armyInfo in info.ArmyList)
        {
            if (int.Parse(tempName) == armyInfo.ArmyPos)
            {
                tempBool = true;
            }
        }
        if (info == null || !tempBool)
            return;
        //GUIManager.Instance.AddUIView(UIConfig.ArmySetUpRecruitPanel);
        //ArmySetUpRecruitControl recruit = GUIManager.Instance.GetUIView(UIConfig.ArmySetUpRecruitPanel).GetComponent<ArmySetUpRecruitControl>();
        if (info.ArmyList != null)
        {
            string goName = go.name.Substring(go.name.Length - 1, 1);
            ArmySetUpUnitArmyInfo goInfo = null;
            int temp = 0;
            foreach (ArmySetUpUnitArmyInfo armyInfo in info.ArmyList)
            {
                temp += armyInfo.ArmyNum;
                if (goName == armyInfo.ArmyPos.ToString())
                {
                    goInfo = armyInfo;
                }
            }
            if (goInfo != null)
            {
                GUIManager.Instance.AddUIView(UIConfig.ArmInfoPanel);
                if (XMLManager.ArmyInfo.GetArmyById(int.Parse(goInfo.ArmyId)) != null)
                {
                    bool tempBuy = ArmySetUpControl.Instance.isBuyArmy(goInfo.ArmyId);//判断是否是赠送兵种，赠送兵种不能购买
                    if (XMLManager.ArmyInfo.GetArmyById(int.Parse(goInfo.ArmyId)) == null)
                    {
                        return;
                    }
                    //GUIManager.Instance.GetUIView(UIConfig.ArmInfoPanel).GetComponent<ArmInfoPanel>().SetArmyInfo(XMLManager.ArmyInfo.GetArmyById(int.Parse(goInfo.ArmyId)),0);
                    //GUIManager.Instance.GetUIView(UIConfig.ArmInfoPanel).GetComponent<ArmInfoPanel>().SetRecruitNum(goInfo.ArmyNum, info.MaxCommandNum, goInfo.ArmyId, currentStringType, goInfo.ArmyPos, tempBuy);
                    //RecruitIndex = goInfo.ArmyPos;
                }
                else
                    GUIManager.Instance.RemoveUIView(UIConfig.ArmInfoPanel);
                //recruit.SetRecruitNum(temp, info.MaxCommandNum, goInfo.ArmyId, currentStringType, goInfo.ArmyPos);
                //recruit.SetRecruitNum(goInfo.ArmyNum, info.MaxCommandNum, goInfo.ArmyId, currentStringType, goInfo.ArmyPos);
            }
            else
            {
                Debug.LogError("this pane is not have army");
            }
        }
    }

    public void UpdateUnit()
    {
        if (ArmySetUpControl.Instance.UnitInfo == null || currentStringType.Equals(""))
            return;
        ArmySetUpUnitInfo info = ArmySetUpControl.Instance.UnitInfo[currentStringType];
        if (armyGameObjects == null || armyGameObjects.Count < 0 || armyGameObjects == null)
        {
            init();
        }
        heroGameObject.transform.Find("drag/touxiang").gameObject.SetActive(false);
        foreach (GameObject go in armyGameObjects.Values)
        {
            go.transform.Find("drag/touxiang").gameObject.SetActive(false);
            go.transform.Find("Progress Bar").gameObject.GetComponent<UISlider>().sliderValue = 0f;
        }
        //heroGameObject.transform.FindChild("heroLv").gameObject.SetActive(false);
        //heroGameObject.transform.FindChild("heroName").gameObject.SetActive(false);
        heroGameObject.transform.Find("HeroInfo").gameObject.SetActive(false);
        if (info != null)
        {
            if (info.HeroInfo != null)
            {
                //初始化英雄界面
                //heroGameObject.transform.FindChild("heroLv").gameObject.SetActive(true);
                //heroGameObject.transform.FindChild("heroName").gameObject.SetActive(true);
                heroGameObject.transform.Find("HeroInfo").gameObject.SetActive(true);
                heroGameObject.transform.Find("drag/touxiang").gameObject.SetActive(true);
                heroGameObject.transform.Find("drag/touxiang").GetComponent<UISprite>().spriteName = XMLManager.HeroInfo.GetHeroInfoByNo(int.Parse(info.HeroInfo.HeroId)).HeadImage;
                HeroCurInfo heroInfo = HeroListManager.GetHeroInfo(int.Parse(info.HeroInfo.HeroId));
                if (heroInfo != null)
                {
                    heroGameObject.transform.Find("HeroInfo").GetComponent<UILabel>().text = heroInfo.ColoredName + " Lv." + heroInfo.Level.ToString(); 
                    //heroGameObject.transform.FindChild("heroLv").GetComponent<UILabel>().text = "Lv." + heroInfo.Level.ToString();
                    //heroGameObject.transform.FindChild("heroName").GetComponent<UILabel>().text = heroInfo.ColoredName;
                }
                UITools.MoveGameObjectZ(heroGameObject.transform.Find("drag/touxiang").gameObject, -0.1f);
            }

            //初始化兵种界面
            
            if (info.ArmyList != null && info.ArmyList.Count > 0)
            {
                foreach (ArmySetUpUnitArmyInfo armyInfo in info.ArmyList)
                {
                    if (armyGameObjects[armyInfo.ArmyPos] != null)
                    {
                        ArmyInfo armyInfoXML = XMLManager.ArmyInfo.GetArmyById(int.Parse(armyInfo.ArmyId));
                        if (armyInfoXML == null)
                            return;
                        GameObject armyChild = armyGameObjects[armyInfo.ArmyPos];
                        armyChild.transform.Find("drag/touxiang").gameObject.SetActive(true);
                        UISprite armyIcon = armyChild.transform.Find("drag/touxiang").GetComponent<UISprite>();
                        armyIcon.spriteName = armyInfoXML.getFullImage();
                        UITools.NomalizeSpriteSize(armyIcon, 72, 0);
                        //armyChild.transform.FindChild("drag/touxiang").GetComponent<UISprite>().MakePixelPerfect();
                        armyChild.transform.Find("Progress Bar").gameObject.GetComponent<UISlider>().sliderValue = (float)armyInfo.ArmyNum / (float)(info.MaxCommandNum / (float)(armyInfoXML.LeaderNum));
                        //Transform t = armyChild.transform.FindChild("drag/touxiang");
                        //t.localPosition = new Vector3(t.localPosition.x, t.localPosition.y, -0.1f);
                    }
                }
            }
        }
    }
    private UICheckbox zhuliCheckBox;
    private UICheckbox shouchengCheckBox;
    private UICheckbox neizhengCheckBox;
    private void AddEventListener()
    {
        checkGameObject = transform.Find("Checks").gameObject;
        zhuliCheckBox = checkGameObject.transform.Find("zhuliBuDuibox").GetComponent<UICheckbox>();
        shouchengCheckBox = checkGameObject.transform.Find("shouchengbox").GetComponent<UICheckbox>();
        neizhengCheckBox = checkGameObject.transform.Find("neizhengbox").GetComponent<UICheckbox>();
        for (int idx = 0; idx < checkGameObject.transform.childCount; idx++)
        {
            UICheckbox box = checkGameObject.transform.GetChild(idx).gameObject.GetComponent<UICheckbox>();
            box.onStateChange += StateChange;
        }
    }
    private void StateChange(bool isActive)
    {
        if (checkGameObject == null)
            return;
        if(GUIManager.Instance.GetUIView(UIConfig.ArmySetUpRecruitPanel))
        {
            GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpRecruitPanel);
        }
        currentStringType = "";
        for (int idx = 0; idx < checkGameObject.transform.childCount; idx++)
        {
            GameObject child =  checkGameObject.transform.GetChild(idx).gameObject;
            UICheckbox box = child.GetComponent<UICheckbox>();
            if (box.isChecked)
            {
                currentStringType = child.name;
            }
            if (box.isChecked)
            {
                switch (child.name)
                {
                    case "neizhengbox":
                        currentCheckType = CurrentCheckType.NEIZHENG;
                        break;
                    case "shouchengbox"://屏蔽守城部队
                        switch (currentCheckType)
                        { 
                            case CurrentCheckType.NEIZHENG:
                                neizhengCheckBox.isChecked = true;
                                break;
                            case CurrentCheckType.ZHULI:
                                zhuliCheckBox.isChecked = true;
                                break;
                            default:
                                zhuliCheckBox.isChecked = true;
                                break;
                        }
                        if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
                            GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
                        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("ArmySetUpShouChengError"));
                        return;
                        //currentCheckType = CurrentCheckType.SHOUCHENG;
                        //break;
                    case "zhuliBuDuibox":
                        currentCheckType = CurrentCheckType.ZHULI;
                        break;
                    default:
                        Debug.LogError("army set up check is not find this type:" + child.name);
                        break;  
                }
            }
        }
        ArmySetUpControl.Instance.UpDatePanel();
    }
}


public class ArmySetUpUnitInfo
{
    private ArmySetUpUnitHeroInfo heroInfo;
    public ArmySetUpUnitHeroInfo HeroInfo
    {
        get
        {
            return heroInfo;
        }
        set
        {
            heroInfo = value;
        }
    }

    private List<ArmySetUpUnitArmyInfo> armyList;
    public List<ArmySetUpUnitArmyInfo> ArmyList
    {
        get
        {
            return armyList;
        }
        set
        {
            armyList = value;
        }
    }

    private int maxCommandNum;
    public int MaxCommandNum
    {
        get
        {
            return maxCommandNum;
        }
        set
        {
            maxCommandNum = value;
        }
    }
}

public class ArmySetUpUnitHeroInfo
{
    private string heroId;
    public string HeroId
    {
        get
        {
            return heroId;
        }
        set
        {
            heroId = value;
        }
    }

    private int totalFight;
    public int TotalFight
    {
        get
        {
            return totalFight;
        }
        set
        {
            totalFight = value;
        }
    }
}

public class ArmySetUpUnitArmyInfo
{
    //兵种ID
    private string armyId;
    public string ArmyId
    {
        get
        {
            return armyId;
        }
        set
        {
            armyId = value;
        }
    }

    //兵种位置
    private int armyPos;
    public int ArmyPos
    {
        get
        {
            return armyPos;
        }
        set
        {
            armyPos = value;
        }
    }

    //兵种数量
    private int armyNum;
    public int ArmyNum
    {
        get
        {
            return armyNum;
        }
        set
        {
            armyNum = value;
        }
    }

    private int armyType;//0--送的兵种   1--正常兵种
    public int ArmyType
    {
        get { return armyType; }
        set { armyType = value; }
    }
}