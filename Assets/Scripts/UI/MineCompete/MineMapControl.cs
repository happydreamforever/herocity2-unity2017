using UnityEngine;
using System.Collections;

public class MineMapControl : MonoBehaviour {
    public UIInput inputNum;
    public UILabel occupyChance;
    public UIDynamicLoadPage dynamicPage;
    private int pageMaxNum = 50;
    private int areaIndex;
    private MinePage selectedPage;
    private MinePageDataControl dataProvider;
	// Use this for initialization
	void Awake () {
        dataProvider = new MinePageDataControl();
        if (dynamicPage == null)
            dynamicPage = transform.Find("MineMap").GetComponent<UIDynamicLoadPage>();
        dataProvider.Init(dynamicPage, PageInfoReq);

        if (inputNum == null)
            inputNum = transform.Find("InputNum").GetComponent<UIInput>();
        inputNum.onSubmit += SubmitInput;
	}

    public void InitMap(int areaIndex, int pageIndex)
    {
        this.areaIndex = areaIndex;
        dynamicPage.centerIndex = pageIndex;
        PageInfoReq(pageIndex);
    }

    public void SetMapDyNamicData(ArrayList infoList)
    {
        selectedPage = dataProvider.HandlePageAndReqNext();
        selectedPage.SetOreClickDelegate(OreClickDelegate);
        selectedPage.Index = dynamicPage.CenterIndex;
        foreach(OreMsgObject oreMsg in infoList)
        {
            selectedPage.SetMinePoint(oreMsg.getPosition(), oreMsg.getRoleName(), (int)(oreMsg.getSurplusTime() * 0.001f));
        }

        selectedPage.StartProgress();
    }

    public int AreaIndex 
    {
        //set {
        //    if (value >= 0 && value < 5)
        //        this.areaIndex = value;
        //}
        get {
            return this.areaIndex;
        }
    }

    #region 通信请求
    private void PageInfoReq(int pageIndex)
    {
        OrePageInfoReq request = new OrePageInfoReq();
        request.setArea(this.areaIndex);
        request.setPage(pageIndex);
        //Utility.SendNetPacket
    }

    private void OreInfoReq(int pageIndex, int oreIndex)
    {
        OreDetailInfoReq request = new OreDetailInfoReq();
        request.setArea(this.areaIndex);
        request.setPage(pageIndex);
        request.setPosition(oreIndex);
        //Utility.SendNetPacket
    }
    #endregion

    #region 委托回调
    private void SubmitInput(string numValue)
    {
        int num = -1;
        int.TryParse(numValue, out num);
        if (num > pageMaxNum)
            num = pageMaxNum;
        else if (num == -1)
            num = dynamicPage.centerIndex;
        inputNum.text = num.ToString();
        PageInfoReq(num);

    }

    private void OreClickDelegate(int pageIndex, int oreIndex, int oreType)
    {
        OreInfo.Ore baseOre = XMLManager.Ore.GetOresByAreaId(areaIndex)[oreType];
        //mineinfocontrol 设置矿信息,以及区域，页数，矿点索引
        //发送占矿动态信息请求
        OreInfoReq(pageIndex, oreIndex);
    }
    #endregion
}
