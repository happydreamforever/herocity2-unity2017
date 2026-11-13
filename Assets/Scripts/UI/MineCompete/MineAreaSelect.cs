using UnityEngine;
using System.Collections;

public class MineAreaSelect : MonoBehaviour {
    public UILabel occupyNum;
    public GameObject quickEnterBtn;
    public UILabel strNoOccupy;
    public UILabel strOccupyTime;
    public CountDown timeCount;


	// Use this for initialization
	void Start () {
        XMLManager.Create();
        occupyNum = transform.Find("OccupyNumLabel").GetComponent<UILabel>();
        quickEnterBtn = transform.Find("QuickEnter").gameObject;
        strNoOccupy = transform.Find("StrNoOccupy").GetComponent<UILabel>();
        strOccupyTime = transform.Find("StrTimeCount").GetComponent<UILabel>();
        timeCount = transform.Find("TimeCountLabel").GetComponent<CountDown>();
        UIEventListener.Get(transform.Find("AddOccupyBtn").gameObject).onClick = (GameObject go) => AddOccupyChance();

        SetMineArea();
        //SetInterface(false, 3600, 10, 1, 1);
	}

    public void SetInterface(bool occupied, int restTime, int restOccupyNum, int areaIndex, int pageIndex)
    {
        int maxNum = 10;
        occupyNum.text = restOccupyNum + "/" + maxNum;
        strNoOccupy.enabled = !occupied;
        strOccupyTime.enabled = occupied;
        timeCount.GetComponent<UILabel>().text = "";
        if (occupied) 
        { 
            timeCount.StartCount(restTime);
        }
        UIEventListener.Get(quickEnterBtn).onClick = (GameObject go) => {
            if (occupied)
                EnterMine(areaIndex, pageIndex);
            else
                QuickEnter(); 
        };
    }

    public void SetMineArea()
    {
        GameObject parent = transform.Find("SubPanel/Grid").gameObject;
        GameObject prefab = Resources.Load("UI/Prefab/MineAreaItem") as GameObject;
        foreach (OreInfo.Mine mine in XMLManager.Ore.GetAreas())
        {
            GameObject instance = NGUITools.AddChild(parent, prefab);
            instance.name = mine.area.ToString();
            Transform insTransform = instance.transform;
            //Debug.Log(XMLManager.Ore.GetOresByArea(mine).Count);
            OreInfo.Ore baseOre = XMLManager.Ore.GetOresByArea(mine)[0];
            insTransform.Find("Ore/Label").GetComponent<UILabel>().text = mine.name;
            insTransform.Find("Output/GoldLabel").GetComponent<UILabel>().text = baseOre.gold + UITextConfig.Instance.GetUIText("MinePerMinute");
            insTransform.Find("Output/WoodLabel").GetComponent<UILabel>().text = baseOre.wood + UITextConfig.Instance.GetUIText("MinePerMinute");
            insTransform.Find("Output/RockLabel").GetComponent<UILabel>().text = baseOre.rock + UITextConfig.Instance.GetUIText("MinePerMinute");
            insTransform.Find("Output/CrystalLabel").GetComponent<UILabel>().text = baseOre.crystal + UITextConfig.Instance.GetUIText("MinePerMinute");
            insTransform.Find("NeedLevel/StrNeedLevel").GetComponent<UILabel>().text = XMLManager.Titles.GetTitleInfo(XMLManager.baseInfo.GetBaseInfo().mineLvLimit[mine.area - 1 ]).Name;
            if (RoleInfo.title < XMLManager.baseInfo.GetBaseInfo().mineLvLimit[mine.area - 1])
                insTransform.Find("EnterButton").GetComponent<UIImageButton>().isEnabled = false;
            UIEventListener.Get(insTransform.Find("EnterButton").gameObject).onClick = (GameObject go) => EnterMine(mine.area, 1);
        }
        parent.GetComponent<UIGrid>().Reposition();
        parent.GetComponent<UIRegularPage>().enabled = true;
        //if (page.previousBtn)
        //    UIEventListener.Get(page.previousBtn.gameObject).onClick = (GameObject go) => page.TurnPage(false);
        //if (page.nextBtn)
        //    UIEventListener.Get(page.nextBtn.gameObject).onClick = (GameObject go) => page.TurnPage(true);
    }

    #region 通信函数

    //快速占领/我的矿区
    void QuickEnter()
    {

    }

    void AddOccupyChance()
    {

    }

    void EnterMine(int areaIndex, int pageIndex)
    {
        MineCompetePanelControl.GetInstance().SwitchToMap(areaIndex, pageIndex);
        //请求
    }

    #endregion

}
