using UnityEngine;
using System.Collections;

public class ArmySetUpRecruitControl : MonoBehaviour, EventManager.EventProcessInterface
{
    public static int SingleRecruitNum = 100;
    private UILabel armyNameLabel;//兵种名字
    private UILabel recruitNumLabel;//招募数量
    private UILabel crystalNumLabel;//消耗品
    private UILabel goldNumLabel;
    private UILabel rockNumLabel;
    private UILabel woodNumLabel;
    private UISlider slider;
    private GameObject resGameobject;

    private UILabel crystalLabel;
    private UILabel goldLabel;
    private UILabel rockLabel;
    private UILabel woodLabel;
	// Use this for initialization
	void Awake () {
        AddEventListener();
        armyNameLabel = transform.Find("Label").GetComponent<UILabel>();
        recruitNumLabel = transform.Find("recruitNum/Num").GetComponent<UILabel>();
        crystalNumLabel = transform.Find("res/crystalCost/Label").GetComponent<UILabel>();
        goldNumLabel = transform.Find("res/goldCost/Label").GetComponent<UILabel>();
        rockNumLabel = transform.Find("res/rockCost/Label").GetComponent<UILabel>();
        woodNumLabel = transform.Find("res/woodCost/Label").GetComponent<UILabel>();
        slider = transform.Find("Slider").GetComponent<UISlider>();
        slider.onValueChange += OnSliderValueChange;
        //GUIManager.Instance.GetUIView(UIConfig.CityPanel).GetComponent<CityUIControl>().ShowRoleResCost(true);
        //transform.FindChild("Slider").GetComponent<UISlider>().sliderValue = 0f;
        resGameobject = transform.Find("topRes/res").gameObject;
        TweenPosition.Begin(resGameobject, .5f, Vector3.zero);

        crystalLabel = resGameobject.transform.Find("crystalCost").GetComponent<UILabel>();
        goldLabel = resGameobject.transform.Find("goldCost").GetComponent<UILabel>();
        rockLabel = resGameobject.transform.Find("rockCost").GetComponent<UILabel>();
        woodLabel = resGameobject.transform.Find("woodCost").GetComponent<UILabel>();
        UIEventListener.Get(transform.Find("maxBtn").gameObject).onClick += OnButtonClick;
        UIEventListener.Get(transform.Find("minBtn").gameObject).onClick += OnButtonClick;

        crystalLabel.text = RoleInfo.crystalCost.ToString();
        goldLabel.text = RoleInfo.goldCost.ToString();
        rockLabel.text = RoleInfo.rockCost.ToString();
        woodLabel.text = RoleInfo.woodCost.ToString();
        AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
	}

    private void OnSliderValueChange(float val, GameObject go)
    {
        if (val > maxSliderNum)
        {
            slider.sliderValue = maxSliderNum;
            mCurrentButArmyNum = maxBuyArmyNum;
        }
        else
        {
            mCurrentButArmyNum = System.Convert.ToInt32(val * SingleRecruitNum);
        }
        UpdateRecruit();
    }

    void OnDestroy()
    {
       // GUIManager.Instance.GetUIView(UIConfig.CityPanel).GetComponent<CityUIControl>().ShowRoleResCost(false);
        EventManager.UnRegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }

    private void AddEventListener()
    {
        UIEventListener.Get(transform.Find("closeBtn").gameObject).onClick += OnButtonClick;
        UIEventListener.Get(transform.Find("okBtn").gameObject).onClick += OnButtonClick;
        UIEventListener.Get(transform.Find("closeBtn2").gameObject).onClick += OnButtonClick;
        transform.Find("Slider").GetComponent<UISlider>().onValueChange += OnSliderValueChange;
        EventManager.RegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.ROLE_RES_CHANGE:
                judgeArmyCostNum();
                UpdateRecruit();
                break;
            default:
                break;
        }
    }
    private void OnButtonClick(GameObject go)
    {
        if (go.name != "closeBtn2" || go.name != "closeBtn")
        {
            AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
        }
        switch (go.name)
        {
            case "closeBtn":
            case "closeBtn2":
                GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpRecruitPanel);
                break;
            case "okBtn":
                SendMessage();
                GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpRecruitPanel);
                break;
            case "maxBtn":
                slider.sliderValue = maxSliderNum;
                break;
            case "minBtn":
                slider.sliderValue = 0f;
                break;
            default:
                break;
        }
        
    }
    private void SendMessage()
    {
        //发送买兵事件
        if (mCurrentButArmyNum > 0)
        {
            BuySoldierReq req = new BuySoldierReq();
            req.setId(armyInfo.getNo());
            req.setNum(mCurrentButArmyNum);
            ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_BUY_SOLDIER_REQ, req);//发送请求事件
        }
    }
    private void judgeArmyCostNum()
    {
        maxBuyArmyNum = 100;

        if (int.Parse(armyInfo.CrystalCost) != 0 && maxBuyArmyNum > (int)RoleInfo.crystalCost / int.Parse(armyInfo.CrystalCost) && int.Parse(armyInfo.CrystalCost) > 0)
        {
            maxBuyArmyNum = (int)RoleInfo.crystalCost / int.Parse(armyInfo.CrystalCost);
        }
        if (int.Parse(armyInfo.GoldCost) != 0 && maxBuyArmyNum > (int)RoleInfo.goldCost / int.Parse(armyInfo.GoldCost) && int.Parse(armyInfo.GoldCost) > 0)
        {
            maxBuyArmyNum = (int)RoleInfo.goldCost / int.Parse(armyInfo.GoldCost);
        }
        if (int.Parse(armyInfo.RockCost) != 0 && maxBuyArmyNum > (int)RoleInfo.rockCost / int.Parse(armyInfo.RockCost) && int.Parse(armyInfo.RockCost) > 0)
        {
            maxBuyArmyNum = (int)RoleInfo.rockCost / int.Parse(armyInfo.RockCost);
        }
        if (int.Parse(armyInfo.WoodCost) != 0 && maxBuyArmyNum > (int)RoleInfo.woodCost / int.Parse(armyInfo.WoodCost) && int.Parse(armyInfo.WoodCost) > 0)
        {
            maxBuyArmyNum = (int)RoleInfo.woodCost / int.Parse(armyInfo.WoodCost);
        }
    }
    private int mCurrentButArmyNum = 0;
    private string mArmyId = "";
    private ArmyInfo armyInfo;
    private int maxBuyArmyNum = 0;
    private float maxSliderNum = 0;
    public void SetRecruitNum(int currentNum, string armyId)
    {
        transform.Find("currentNum/Num").GetComponent<UILabel>().text = currentNum.ToString();//当前数量 
        mArmyId = armyId;
        armyInfo = XMLManager.ArmyInfo.GetArmyById(int.Parse(armyId));
        if (armyInfo == null)
            GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpRecruitPanel);
        armyNameLabel.text = armyInfo.getName();
        judgeArmyCostNum();
        
        maxSliderNum = (float)((float)maxBuyArmyNum / SingleRecruitNum);
        if (maxBuyArmyNum >= 1)
        {
            mCurrentButArmyNum = 1;
            slider.sliderValue = (float)((float)mCurrentButArmyNum / SingleRecruitNum);
        }
        else
        {
            mCurrentButArmyNum = 0;
            slider.sliderValue = 0f;
        }
        Debug.Log(slider.sliderValue);
        UpdateRecruit();
    }

    private void UpdateRecruit()
    {
        recruitNumLabel.text = mCurrentButArmyNum.ToString();
        crystalNumLabel.text = (mCurrentButArmyNum * int.Parse(armyInfo.CrystalCost)).ToString();
        goldNumLabel.text = (mCurrentButArmyNum * int.Parse(armyInfo.GoldCost)).ToString();
        woodNumLabel.text = (mCurrentButArmyNum * int.Parse(armyInfo.WoodCost)).ToString();
        rockNumLabel.text = (mCurrentButArmyNum * int.Parse(armyInfo.RockCost)).ToString();
    }
}
