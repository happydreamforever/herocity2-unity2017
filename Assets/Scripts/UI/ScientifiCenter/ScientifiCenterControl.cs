using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ScientifiCenterControl : MonoBehaviour 
{
    private GameObject effect_hunshihecheng;

    private Transform closeButton;
    private Transform okButton;
    private Transform buttonAdd;
    private Transform buttonMax;
    private Transform buttonReduce;
    private Transform chipList;
    private Transform chip;
    private Transform stone;
    private Transform labelCount;
    private Transform requireArea;
    private Transform currentGameobject;

    private UILabel chipNumLabel;
    private UILabel goldCostLabel;
    private UILabel woodCostLabel;
    private UILabel rockCostLabel;
    private UILabel crystalCostLabel;

    private ChipInfo currentInfo = null;

    private int chipNum = 1;
    private int chipNumMax = 0;   //资源极限值。
    //private int oldchipNum = 0;

    void Awake() 
    {
        effect_hunshihecheng = transform.Find("Size/Content/ComposeArea/UpArea/Stone/BackGround/effect_hunshihecheng").gameObject;

        closeButton = transform.Find("Size/CloseButton");
        okButton = transform.Find("Size/OkButton");
        buttonAdd = transform.Find("Size/Content/ComposeArea/BottomArea/ButtonAdd");
        buttonReduce = transform.Find("Size/Content/ComposeArea/BottomArea/ButtonReduce");
        buttonMax = transform.Find("Size/Content/ComposeArea/BottomArea/SpriteMax");
        chipList = transform.Find("Size/Content/ChipArea/ChipList");
        chip = transform.Find("Size/Content/ComposeArea/UpArea/Chip");
        stone = transform.Find("Size/Content/ComposeArea/UpArea/Stone");
        labelCount = transform.Find("Size/Content/ComposeArea/BottomArea/LabelCount");
        requireArea = transform.Find("Size/Content/RequireArea/Content");

        chipNumLabel = labelCount.Find("Label").GetComponent<UILabel>();
        goldCostLabel = requireArea.Find("GoldCost/GoldCostLabel").GetComponent<UILabel>();
        woodCostLabel = requireArea.Find("WoodCost/WoodCostLabel").GetComponent<UILabel>();
        rockCostLabel = requireArea.Find("RockCost/RockCostLabel").GetComponent<UILabel>();
        crystalCostLabel = requireArea.Find("CrystalCost/SpriteCrystalCostLabel").GetComponent<UILabel>();
        //Debug.Log(chipNumLabel.text + "可以吗?");
        for (int i = 0; i < chipList.childCount; i++ )
        {
            NGUITools.SetActive(chipList.GetChild(i).gameObject, true);
            if(chipList.GetChild(i).Find("Chip").gameObject.activeSelf)
            {
                NGUITools.SetActive(chipList.GetChild(i).Find("Chip").gameObject, false);    
            }
            if (!chipList.GetChild(i).Find("Gray").gameObject.activeSelf)
            {
                NGUITools.SetActive(chipList.GetChild(i).Find("Gray").gameObject, true);
            }
        }
    }

	void Start ()
    {
        UIEventListener.Get(closeButton.gameObject).onClick += OnButtonClick;
        UIEventListener.Get(okButton.gameObject).onClick += OnButtonClick;
        UIEventListener.Get(buttonAdd.gameObject).onClick += OnButtonClick;
        UIEventListener.Get(buttonMax.gameObject).onClick += OnButtonClick;
        UIEventListener.Get(buttonReduce.gameObject).onClick += OnButtonClick;
        UIEventListener.Get(chip.gameObject).onClick += OnButtonClick;


        //chipList.localPosition = new Vector3(-280,150,-0.1F);
        //chipList.GetComponent<BoxCollider>().center = new Vector3(130,-60,-0.8F);

        InitChipList();
        LayoutFragmentLabels();
    }
    private void LayoutFragmentLabels()
    {
        for (int i = 0; i < chipList.childCount; ++i)
            EnglishUILayout.FitBox(chipList.GetChild(i).Find("UILabel").GetComponent<UILabel>(), 112f, 42f, 14f);
        LayoutRecipeLabel(chip);
        LayoutRecipeLabel(stone);
    }

    private void LayoutRecipeLabel(Transform item)
    {
        UILabel caption = item.Find("UILabel").GetComponent<UILabel>();
        Vector3 position = caption.transform.localPosition;
        position.y = -54f;
        caption.transform.localPosition = position;
        EnglishUILayout.FitBox(caption, 142f, 38f, 14f);
        Transform count = item.Find("ChipCount");
        position = count.localPosition;
        position.y = -92f;
        count.localPosition = position;
    }

    /// <summary>
    /// 计算当前能够合成碎片的数量最大值。
    /// </summary>
    /// <param name="currentMax"></param>
    /// <param name="currentinfo"></param>
    private void CalculateChipNumMax(int currentMax,ChipInfo currentinfo) 
    {
        int temp = 0;
        int[] tempMax = new int[4];

        if (currentInfo.GoldCost == 0)
        {
            tempMax[0] = (int)RoleInfo.goldCost;
        }
        else
        {
            tempMax[0] = (int)(RoleInfo.goldCost / currentInfo.GoldCost);
        }

        if (currentInfo.WoodCost == 0)
        {
            tempMax[1] = (int)RoleInfo.woodCost;
        }
        else
        {
            tempMax[1] = (int)(RoleInfo.woodCost / currentInfo.WoodCost);
        }if (currentInfo.RockCost == 0)
        {
            tempMax[2] = (int)RoleInfo.rockCost;
        }
        else
        {
            tempMax[2] = (int)(RoleInfo.rockCost / currentInfo.RockCost);
        }if (currentInfo.CrystalCost == 0)
        {
            tempMax[3] = (int)RoleInfo.crystalCost;
        }
        else
        {
            tempMax[3] = (int)(RoleInfo.crystalCost / currentInfo.CrystalCost);
            Debug.Log("RoleInfo.crystalCost:" + RoleInfo.crystalCost + "currentInfo.CrystalCost:" + currentInfo.CrystalCost);
        }
         //tempMax = { (int)(RoleInfo.goldCost / currentInfo.GoldCost), (int)(RoleInfo.woodCost / currentInfo.WoodCost), (int)(RoleInfo.rockCost / currentInfo.RockCost),(int)(RoleInfo.crystalCost / currentinfo.CrystalCost) };
       
        for (int i = 0; i < tempMax.Length - 1; i++) 
        {
            Debug.Log("tempMax:" + tempMax[i]);
            temp = MinNum(tempMax[i], tempMax[i + 1]);
        }
        chipNumMax = temp < currentMax / currentInfo.ChipNum ? temp : currentMax / currentInfo.ChipNum;
        //Debug.Log(" (temp < currentMax ? temp : currentMax) / currentInfo.ChipNum;" + temp + "currentMax :" + currentMax + "currentinfo.chipNum:" + currentInfo.ChipNum);
    }

    private int MinNum(int a, int b) 
    {
        return a < b ? a : b;
    }

    public void InitChipList() 
    {
        //Debug.Log("+++++++++++" + ReceiveMessageOfScientifiCenter.GetChipCountDic().Count + "+++++++++++++");
        Dictionary<string, string> mDic = ReceiveMessageOfScientifiCenter.GetChipCountDic();    //碎片id 和数量。
        List<ChipInfo> mList =  ScientifiCenterModel.Instance.MList;    // 碎片id和对应的信息。

        if (mList == null) return;
        if (mList.Count > 0)
        {
            for (int i = 0; i < mList.Count - 1; i++)
            {
                for (int j = 1; j < mList.Count; j++)
                {
                    if (mList[i].No > mList[j].No)
                    {
                        ChipInfo mInfo = mList[j];
                        mList[j] = mList[i];
                        mList[i] = mInfo;
                    }
                }
            }
        }
        else 
        {
            return;
        }
        
        InitChipUI(mDic, mList);
    }
    /// <summary>
    /// 初始化界面和界面数据
    /// </summary>
    /// <param name="mDic"></param>
    /// <param name="infoList"></param>
    public void InitChipUI(Dictionary<string,string> mDic, List<ChipInfo> infoList) 
    {
        chipNumLabel.text = "";//chipNum.ToString();

        goldCostLabel.text = "0";
        woodCostLabel.text = "0";
        rockCostLabel.text = "0";
        crystalCostLabel.text = "0";

        for (int i = 0; i < infoList.Count; i++ )
        {
            try
            {
                GameObject goo = chipList.GetChild(infoList[i].No - 1).gameObject;

                //NGUITools.SetActive(goo, true);
                if (!goo.transform.Find("Chip").gameObject.activeSelf)
                {
                    Debug.Log(goo + "--------");
                    NGUITools.SetActive(goo.transform.Find("Chip").gameObject, true);
                }
                if (goo.transform.Find("Gray").gameObject.activeSelf)
                {
                    NGUITools.SetActive(goo.transform.Find("Gray").gameObject, false);
                }

                goo.transform.Find("ChipCount").GetComponent<UILabel>().text = mDic[infoList[i].ChipId];
                //oldchipNum = int.Parse(mDic[infoList[i].ChipId]);
                goo.transform.Find("Chip").GetComponent<UISprite>().spriteName = XMLManager.Item.GetItemById(int.Parse(infoList[i].ChipId)).IconID;
                goo.transform.Find("Count").GetComponent<UILabel>().text = infoList[i].ChipId;
                goo.transform.Find("OldCount").GetComponent<UILabel>().text = mDic[infoList[i].ChipId];
                //goo.transform.localPosition = chipList.GetChild(i).transform.localPosition;
                //UpdatePosition();
                UIEventListener.Get(goo).onClick = OnChipClick;
            }
            catch
            {
                continue;
            }
        }
    }

    void UpdatePosition() 
    {
        List<Transform> mTrans = new List<Transform>();

        for (int i = 0; i < chipList.childCount; i++)
        {
            if (chipList.GetChild(i).gameObject.activeSelf)
            {
                mTrans.Add(chipList.GetChild(i)); 
            }
        }

        for (int i = 0; i < mTrans.Count; i++) 
        {
            mTrans[i].localPosition = new Vector3(131 * (i % 3), -120F * (i / 3), 0);
        }
    }

    void OnButtonClick(GameObject go) 
    {
        switch(go.name)
        {   
            case "CloseButton": //关闭界面
                Debug.Log("OnClickButton...");
                if(GUIManager.Instance.GetUIView(UIConfig.ScientificCenterPanel) != null)
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.ScientificCenterPanel);
                }
                break;
            case "OkButton":
                if (chip.Find("Count").GetComponent<UILabel>().text != "")
                {
                    Debug.Log("Event handled.");
                    if (chipNumMax > 0)
                        ReceiveMessageOfScientifiCenter.SendChipListReq(int.Parse(currentInfo.ChipId), chipNum);
                    else 
                    {
                        string str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LittleResource"));
                        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(str);

                        return;
                    }
                }
                break;
            case "ButtonAdd":
                if(chip.Find("Count").GetComponent<UILabel>().text != "")
                {
                    if(currentGameobject != null && chipNum < chipNumMax)
                    {
                        chipNum++;
                        FlushCurrentNum(currentGameobject.gameObject);
                        FlushCurrentUI(XMLManager.Chip.GetChiplnfoById(chip.Find("Count").GetComponent<UILabel>().text));
                    }
                }
                break;
            case "ButtonReduce":
                if (chip.Find("Count").GetComponent<UILabel>().text != "")
                {
                    if(chipNum > 1)
                    {
                        chipNum--;
                        FlushCurrentNum(currentGameobject.gameObject);
                        FlushCurrentUI(XMLManager.Chip.GetChiplnfoById(chip.Find("Count").GetComponent<UILabel>().text));
                    }
                }
                break;
            case "SpriteMax":
                Debug.Log("---------------------");
                if (chip.Find("Count").GetComponent<UILabel>().text != "")
                {
                    if(chipNumMax >= 1)
                    {
                        chipNum = chipNumMax;
                        FlushCurrentNum(currentGameobject.gameObject);
                        FlushCurrentUI(XMLManager.Chip.GetChiplnfoById(chip.Find("Count").GetComponent<UILabel>().text));
                    }
                }
                break;
            case "Chip":
                if(chip.Find("Count").GetComponent<UILabel>().text != "")
                {
                    Recover();    
                }
                break;
        }
    }

    public void ShowEffect() 
    {
        if(!effect_hunshihecheng.activeSelf)
        {
            effect_hunshihecheng.SetActive(true);
            StartCoroutine(RecoverEffect());
        }
    }

    public IEnumerator RecoverEffect() 
    {
        yield return new WaitForSeconds(2.0F);

        if(effect_hunshihecheng.activeSelf)
        {
            effect_hunshihecheng.SetActive(false);
        }
    }

    public void Recover() 
    {
        if (chipList.GetComponent<BoxCollider>().enabled)
        {
            chipList.GetComponent<BoxCollider>().enabled = false;
        }

        currentGameobject = null;
        InitChipList();
        LayoutFragmentLabels();

        if (NGUITools.GetActive(chip.Find("Chip").gameObject))
        {
            NGUITools.SetActive(chip.Find("Chip").gameObject, false);
        }
        chip.Find("ChipCount").GetComponent<UILabel>().text = "";
        chip.Find("UILabel").GetComponent<UILabel>().text = "";
        chip.Find("Count").GetComponent<UILabel>().text = "";

        if (NGUITools.GetActive(stone.Find("Chip").gameObject))
        {
            NGUITools.SetActive(stone.Find("Chip").gameObject, false);
        }
        stone.Find("ChipCount").GetComponent<UILabel>().text = "";
        stone.Find("UILabel").GetComponent<UILabel>().text = "";
        //stone.FindChild("Count").GetComponent<UILabel>().text = "";
        labelCount.Find("Label").GetComponent<UILabel>().text = "";
        chipNum = 1;

        //for (int i = 0; i < chipList.GetChildCount(); i++) 
        //{
        //    if (NGUITools.GetActive(chipList.GetChild(i).gameObject))
        //    {
        //        if(!NGUITools.GetActive(chipList.GetChild(i).FindChild("Chip").gameObject))
        //        {
        //            NGUITools.SetActive(chipList.GetChild(i).FindChild("Chip").gameObject,true);
        //        }
        //        if (NGUITools.GetActive(chipList.GetChild(i).FindChild("Gray").gameObject))
        //        {
        //            NGUITools.SetActive(chipList.GetChild(i).FindChild("Gray").gameObject, false);
        //        }
        //    }
        //}

        //for (int i = 0; i < chipList.childCount; i++)
        //{
        //    if (chipList.GetChild(i).gameObject.activeSelf)
        //    {
        //        //chipList.GetChild(i).GetChild(2).GetComponent<UILabel>().text = chipList.GetChild(i).GetChild(5).GetComponent<UILabel>().text;
        //        UIEventListener.Get(chipList.GetChild(i).gameObject).onClick = OnChipClick;
        //    }
        //}
    }

    void FlushCurrentUI(ChipInfo info) 
    {
        chip.Find("ChipCount").GetComponent<UILabel>().text = chipNum * info.ChipNum + "";
        stone.Find("ChipCount").GetComponent<UILabel>().text = chipNum + "";

        chipNumLabel.text = chipNum + "";

        goldCostLabel.text = info.GoldCost * chipNum + "";
        woodCostLabel.text = info.WoodCost * chipNum + "";
        rockCostLabel.text = info.RockCost * chipNum + "";
        crystalCostLabel.text = info.CrystalCost * chipNum + "";
    }

    void FlushCurrentNum(GameObject go) 
    {
        currentInfo = XMLManager.Chip.GetChiplnfoById(go.transform.Find("Count").GetComponent<UILabel>().text);
        CalculateChipNumMax(int.Parse(go.transform.Find("OldCount").GetComponent<UILabel>().text), currentInfo);//（ReceiveMessageOfScientifiCenter.GetChipCountDic()[go.transform.FindChild("Count").GetComponent<UILabel>().text]);
        Debug.Log("currentMaxNum:" + int.Parse(go.transform.Find("OldCount").GetComponent<UILabel>().text));
        //if(chipNum > 0)
        //{
        try
        {
            if (chipNumMax >= 1)
            {
                Debug.Log("111111111111111111111111" + chipNum);
                go.transform.Find("ChipCount").GetComponent<UILabel>().text = (int.Parse(go.transform.Find("OldCount").GetComponent<UILabel>().text) - chipNum * currentInfo.ChipNum).ToString();
            }
            else 
            {
                go.transform.Find("ChipCount").GetComponent<UILabel>().text = "0";
            }
        }
        catch
        {
            Debug.Log("22222222222222222222222222222");
            go.transform.Find("ChipCount").GetComponent<UILabel>().text = go.transform.Find("OldCount").GetComponent<UILabel>().text;// - currentInfo.ChipNum).ToString();
        }    
    }

    void OnChipClick(GameObject go) 
    {
        //Debug.Log(go.transform.FindChild("ChipCount").GetComponent<UILabel>().text);
        currentInfo = XMLManager.Chip.GetChiplnfoById(go.transform.Find("Count").GetComponent<UILabel>().text);
        if (currentInfo == null) return;
        currentGameobject = go.transform;
        Debug.Log("currentGameObject==" + currentGameobject);
        FlushCurrentNum(go);
        
        Debug.Log("chipNum:" + chipNum);
        
        //if(chipNumMax < 1)
        //{
        //    string str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LittleResource"));
        //    //StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LevelWipeRewardSummary"), wipeNum.ToString());
        //    GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(str);
        //    return;                                 
        //}
        
        //if (!chipList.GetComponent<BoxCollider>().enabled)
        //{
        //    chipList.GetComponent<BoxCollider>().enabled = true;
        //}

        labelCount.Find("Label").GetComponent<UILabel>().text = chipNum.ToString();
        ChangeActiveSelf(go, chip, stone, true);

        string iconID = "";
        string stoneName = "";
        try
        {
            ChipInfo mInfo = XMLManager.Chip.GetChiplnfoById(go.transform.Find("Count").GetComponent<UILabel>().text);
            string currentRockld = mInfo.RockID;
            BaseItem outputItem = XMLManager.Item.GetItemById(int.Parse(currentRockld));
            iconID = outputItem.IconID;
            stoneName = outputItem.Name;
        }
        catch 
        {

        }
        
        if(chipNumMax < 1)
        {
            chip.Find("ChipCount").GetComponent<UILabel>().text = "[FF0000]" + currentGameobject.Find("OldCount").GetComponent<UILabel>().text + "/" + chipNum * currentInfo.ChipNum + "[-]";
        }
        else
        {
            chip.Find("ChipCount").GetComponent<UILabel>().text = chipNum * currentInfo.ChipNum + "";
        }
        chip.Find("UILabel").GetComponent<UILabel>().text = go.transform.Find("UILabel").GetComponent<UILabel>().text;
        chip.Find("Count").GetComponent<UILabel>().text = go.transform.Find("Count").GetComponent<UILabel>().text;
        chip.Find("Chip").GetComponent<UISprite>().spriteName = go.transform.Find("Chip").GetComponent<UISprite>().spriteName;

        stone.Find("ChipCount").GetComponent<UILabel>().text = chipNum + "";
        stone.Find("UILabel").GetComponent<UILabel>().text = stoneName;
        LayoutRecipeLabel(chip);
        LayoutRecipeLabel(stone);
        stone.Find("Chip").GetComponent<UISprite>().spriteName = iconID;

        goldCostLabel.text = currentInfo.GoldCost * chipNum + "";
        woodCostLabel.text = currentInfo.WoodCost * chipNum + "";
        rockCostLabel.text = currentInfo.RockCost * chipNum + "";
        crystalCostLabel.text = currentInfo.CrystalCost * chipNum + "";

        RecoverOthers(go);
    }

    private void RecoverOthers(GameObject go) 
    {
        for (int i = 0; i < chipList.childCount; i++) 
        {
            if (chipList.GetChild(i).gameObject.activeSelf) 
            {
                if(go.name != chipList.GetChild(i).name)
                {
                    chipList.GetChild(i).Find("ChipCount").GetComponent<UILabel>().text = chipList.GetChild(i).Find("OldCount").GetComponent<UILabel>().text;

                    if (chipList.GetChild(i).Find("Count").GetComponent<UILabel>().text != "")
                    {
                        if (!chipList.GetChild(i).Find("Chip").gameObject.activeSelf)
                        {
                            NGUITools.SetActive(chipList.GetChild(i).Find("Chip").gameObject, true);
                        }
                        if (chipList.GetChild(i).Find("Gray").gameObject.activeSelf)
                        {
                            NGUITools.SetActive(chipList.GetChild(i).Find("Gray").gameObject, false);
                        }
                    }
                }    
            }
        }   
    }

    void ChangeActiveSelf(GameObject go, Transform chip, Transform stone, bool isOpen) 
    {
        //for (int i = 0; i < chipList.GetChildCount(); i++)
        //{
        //    if (NGUITools.GetActive(chipList.GetChild(i).gameObject))
        //    {
        //        if (!NGUITools.GetActive(chipList.GetChild(i).FindChild("Chip").gameObject))
        //        {
        //            NGUITools.SetActive(chipList.GetChild(i).FindChild("Chip").gameObject, true);
        //        }
        //        if (NGUITools.GetActive(chipList.GetChild(i).FindChild("Gray").gameObject))
        //        {
        //            NGUITools.SetActive(chipList.GetChild(i).FindChild("Gray").gameObject, false);
        //        }
        //    }
        //}
        if (isOpen)
        {
            if (NGUITools.GetActive(go.transform.Find("Chip").gameObject))
            {
                NGUITools.SetActive(go.transform.Find("Chip").gameObject, false);
            }
            if (!NGUITools.GetActive(go.transform.Find("Gray").gameObject))
            {
                NGUITools.SetActive(go.transform.Find("Gray").gameObject, true);
            }

            if (!NGUITools.GetActive(chip.gameObject))
            {
                NGUITools.SetActive(chip.gameObject, true);
            }

            if (!NGUITools.GetActive(chip.Find("Chip").gameObject))
            {
                //chip.FindChild("Chip").gameObject.SetActive(true);
                NGUITools.SetActive(chip.Find("Chip").gameObject, true);
            }
            if (!NGUITools.GetActive(chip.Find("ChipCount").gameObject))
            {
                NGUITools.SetActive(chip.Find("ChipCount").gameObject, true);
            }
            if (!NGUITools.GetActive(chip.Find("UILabel").gameObject))
            {
                NGUITools.SetActive(chip.Find("UILabel").gameObject, true);
            }

            if (!NGUITools.GetActive(chip.gameObject))
            {
                NGUITools.SetActive(chip.gameObject, true);
            }

            if (!NGUITools.GetActive(stone.Find("Chip").gameObject))
            {
                NGUITools.SetActive(stone.Find("Chip").gameObject, true);
            }
            if (!NGUITools.GetActive(stone.Find("ChipCount").gameObject))
            {
                NGUITools.SetActive(stone.Find("ChipCount").gameObject, true);
            }
            if (!NGUITools.GetActive(stone.Find("UILabel").gameObject))
            {
                NGUITools.SetActive(stone.Find("UILabel").gameObject, true);
            }
        }
        else
        {
            if (!NGUITools.GetActive(go.transform.Find("Chip").gameObject))
            {
                NGUITools.SetActive(go.transform.Find("Chip").gameObject, true);
            }
            if (NGUITools.GetActive(go.transform.Find("Gray").gameObject))
            {
                NGUITools.SetActive(go.transform.Find("Gray").gameObject, false);
            }

            if (NGUITools.GetActive(chip.gameObject))
            {
                NGUITools.SetActive(chip.gameObject, false);
            }

            if (NGUITools.GetActive(chip.Find("Chip").gameObject))
            {
                NGUITools.SetActive(chip.Find("Chip").gameObject, false);
            }
            if (NGUITools.GetActive(chip.Find("ChipCount").gameObject))
            {
                NGUITools.SetActive(chip.Find("ChipCount").gameObject, false);
            }
            if (NGUITools.GetActive(chip.Find("UILabel").gameObject))
            {
                NGUITools.SetActive(chip.Find("UILabel").gameObject, false);
            }

            if (NGUITools.GetActive(stone.Find("Chip").gameObject))
            {
                NGUITools.SetActive(stone.Find("Chip").gameObject, false);
            }
            if (NGUITools.GetActive(stone.Find("ChipCount").gameObject))
            {
                NGUITools.SetActive(stone.Find("ChipCount").gameObject, false);
            }
            if (NGUITools.GetActive(stone.Find("UILabel").gameObject))
            {
                NGUITools.SetActive(stone.Find("UILabel").gameObject, false);
            }
        }
    }

    void OnDestroy() 
    {
        UIEventListener.Get(closeButton.gameObject).onClick -= OnButtonClick;
        UIEventListener.Get(okButton.gameObject).onClick -= OnButtonClick;
        UIEventListener.Get(buttonAdd.gameObject).onClick -= OnButtonClick;
        UIEventListener.Get(buttonMax.gameObject).onClick -= OnButtonClick;
        UIEventListener.Get(buttonReduce.gameObject).onClick -= OnButtonClick;
        UIEventListener.Get(chip.gameObject).onClick -= OnButtonClick;
    }
}
