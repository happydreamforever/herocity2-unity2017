using UnityEngine;
using System.Collections;

public class ArrangArmyNumControl : MonoBehaviour, EventManager.EventProcessInterface
{
    private UILabel heroCommand;//英雄统御值
    private UILabel heroArmyNum;//英雄带兵数
    private UILabel armyLead;//兵种所占的统御值
    private UILabel armyLimit;//本兵种带兵数
    private UILabel lostArmyNum;//剩余预备队数量
    private UISlider slider;

    private ArrangArmyHeroInfo mHeroInfo;
    private ArrangArmyArmyInfo mArmyInfo;
    private int mMaxNum;//可以招多少兵
    private int mCurrentArmyLostNum;//部队还剩下多少兵
    private int mCurrentSelectArmyNum;//阵上有多少兵（为了区分预备役兵种数量）
    private int mCurrentArmyNum;//当前招了多少个兵（为了区分预备役兵种数量）
    private int mPos;//位置
    private int mYetCommand;//已经占用的统御值 
    private int mYetArmyNum;//已经占用的带兵数

    private float mSliderMaxValue;
	// Use this for initialization
	void Awake () {
        Transform btns = transform.Find("btns");
        for (int idx = 0; idx < btns.childCount; idx++)
        {
            UIEventListener.Get(btns.GetChild(idx).gameObject).onClick += OnButtonClick;
        }

        heroCommand = transform.Find("labels/heroCommand/commandContent").GetComponent<UILabel>();
        heroArmyNum = transform.Find("labels/heroArmyNum/armyNumContent").GetComponent<UILabel>();
        armyLead = transform.Find("labels/armyLeadNum/armyLeadContent").GetComponent<UILabel>();
        armyLimit = transform.Find("labels/armyLimit/limitContent").GetComponent<UILabel>();
        lostArmyNum = transform.Find("labels/lostArmyNum/lostArmyContent").GetComponent<UILabel>();
        slider = transform.Find("Slider").GetComponent<UISlider>();

        // Keep translated captions in the gaps before the existing numeric boxes.
        FitEnglishCaption("labels/heroCommand/commandLabel", 92f);
        FitEnglishCaption("labels/heroArmyNum/armyNumLabel", 92f);
        FitEnglishCaption("labels/armyLeadNum/leadLabel", 140f);
        FitEnglishCaption("labels/armyLimit/limitLabel", 118f);
        FitEnglishCaption("labels/lostArmyNum/lostArmyLabel", 106f);

        //UIEventListener.Get(transform.FindChild("labels/maxLabel").gameObject).onClick += OnButtonClick;
        //UIEventListener.Get(transform.FindChild("labels/minLabel").gameObject).onClick += OnButtonClick;
        EventManager.RegisterEvent(ObjectEvent.BUG_ARMY_COMPLETE, this);


        slider.onValueChange += OnSliderValueChange;
        AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
	}
    private void FitEnglishCaption(string path, float width)
    {
        UILabel caption = transform.Find(path).GetComponent<UILabel>();
        EnglishUILayout.FitBox(caption, width, 36f, 16f);
    }

    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.BUG_ARMY_COMPLETE, this);
    }
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.BUG_ARMY_COMPLETE:
                BuyArmyCompleteParam buy = (BuyArmyCompleteParam)param;
                if (buy != null && buy.ArmyId == int.Parse(mArmyInfo.ArmyId))
                {
                    //mArmyInfo.ArmyNum += buy.ArmyNum;
                    mCurrentArmyLostNum = mArmyInfo.ArmyNum;
                    lostArmyNum.text = mArmyInfo.ArmyNum.ToString();
                    if ((mCurrentArmyLostNum - mCurrentArmyNum + mCurrentSelectArmyNum) <= 0)
                        lostArmyNum.color = redColor;
                    else
                        lostArmyNum.color = color;


                    //重新计算可以添加多少兵种
                    int num = 0;//计算出可以招募多少个改兵种
                    //int commandNum = MyArmyInfo.HeroInfo.HeroArmyCommander / info.LeaderNum;//英雄统御值
                    int commandNum = 0;//英雄统御值
                    int armyLimit = mArmyInfo.FirstArmyLimit;//兵种的带兵数
                    int remainNum = mHeroInfo.HeroArmyLimit;//英雄带兵数
                    int allCommandNum = 0;//除去当前位置，玩家总共所占的统御值
                    int allArmyNum = 0;//除去当前位置，玩家总共的统兵数
                    int prepareNum = mArmyInfo.ArmyNum;//剩余兵种数量
                    int currentSelectArmyNum = 0;//当前位置是否有该兵种，如果有他的数量是多少

                    foreach (ArrangArmyArmyInfo arrangInfo in MyArmyInfo.ArrangInfo.Values)
                    {
                        if (arrangInfo.ArmyIndex != mPos)//除去当前位置，计算所有的统御值和兵的数量
                        {
                            remainNum -= arrangInfo.ArmyNum;
                            allCommandNum += arrangInfo.LeaderNum * arrangInfo.ArmyNum;
                            allArmyNum += arrangInfo.ArmyNum;
                        }
                        else if (arrangInfo.ArmyId.Equals(mArmyInfo.ArmyId))
                        {
                            currentSelectArmyNum = arrangInfo.ArmyNum;
                        }
                    }
                    prepareNum += currentSelectArmyNum;
                    commandNum = (MyArmyInfo.HeroInfo.HeroArmyCommander - allCommandNum) / mArmyInfo.LeaderNum;

                    num = prepareNum;
                    if (num > commandNum) num = commandNum;
                    if (num > armyLimit) num = armyLimit;
                    if (num > remainNum) num = remainNum;
                    mMaxNum = num;
                    //MyArmyInfo.Armys[buy.ArmyId].ArmyNum += buy.ArmyNum;
                    //UpdataArmysNum();
                    SetArmyNum(mHeroInfo, mArmyInfo, mMaxNum, mCurrentArmyLostNum, mCurrentSelectArmyNum, mPos, mYetCommand, mYetArmyNum, MyArmyInfo, true);
                }
                break;
            default:
                break;
        }
    }
    private void OnSliderValueChange(float val, GameObject go)
    {
        if (mMaxNum == 0)
        {
            slider.sliderValue = 0;
        }
        if (val >= mSliderMaxValue)
        {
            slider.sliderValue = mSliderMaxValue;
            mCurrentArmyNum = mMaxNum;
        }
        else
        {
            mCurrentArmyNum = Mathf.CeilToInt((float)val * mArmyInfo.FirstArmyLimit);
        }
        UpdataLabels();
    }
    private Color color = new Color(1f, .65f, 0f, 1f);
    private Color redColor = Color.red;
    /// <summary>
    /// 更新显示信息
    /// </summary>
    private void UpdataLabels()
    {
        heroCommand.text = (mYetCommand + mCurrentArmyNum * mArmyInfo.LeaderNum).ToString() + "/" + mHeroInfo.HeroArmyCommander.ToString();//英雄统御值
        //if ((mYetCommand + mCurrentArmyNum * mArmyInfo.LeaderNum) >= mHeroInfo.HeroArmyCommander)
        if(mHeroInfo.HeroArmyCommander - (mYetCommand + (mCurrentArmyNum  + 1 )* mArmyInfo.LeaderNum) < 0)
            heroCommand.color = redColor;
        else
            heroCommand.color = color;
        heroArmyNum.text = (mYetArmyNum + mCurrentArmyNum).ToString() + "/" + mHeroInfo.HeroArmyLimit.ToString();//英雄带兵数
        if ((mYetArmyNum + mCurrentArmyNum) >= mHeroInfo.HeroArmyLimit)
            heroArmyNum.color = redColor;
        else
            heroArmyNum.color = color;
        armyLimit.text = mCurrentArmyNum.ToString() + "/" + mArmyInfo.FirstArmyLimit.ToString();//兵种带兵数
        if (mCurrentArmyNum >= mArmyInfo.FirstArmyLimit)
            armyLimit.color = redColor;
        else
            armyLimit.color = color;
        lostArmyNum.text = (mCurrentArmyLostNum - mCurrentArmyNum + mCurrentSelectArmyNum).ToString();//剩余预备队
        if ((mCurrentArmyLostNum - mCurrentArmyNum + mCurrentSelectArmyNum) <= 0)
            lostArmyNum.color = redColor;
        else
            lostArmyNum.color = color;

        EnglishUILayout.FitSingleLine(heroCommand, 117f, 16f);
        EnglishUILayout.FitSingleLine(heroArmyNum, 117f, 16f);
        EnglishUILayout.FitSingleLine(armyLimit, 92f, 16f);
        EnglishUILayout.FitSingleLine(lostArmyNum, 46f, 16f);
    }
    private ArrangArmyInfo MyArmyInfo;
    /// <summary>
    /// 设置兵种信息
    /// </summary>
    /// <param Name="heroInfo">英雄数据</param>
    /// <param Name="armyInfo">当前兵种数据</param>
    /// <param Name="maxNum">最大可招多少兵种</param>
    /// <param Name="currentArmyLostNum">部队还剩下多少兵种</param>
    /// <param Name="currentSelectArmyNum">当前阵上有多少兵种</param>
    public void SetArmyNum(ArrangArmyHeroInfo heroInfo, ArrangArmyArmyInfo armyInfo, int maxNum, int currentArmyLostNum, int currentSelectArmyNum, int pos, int yetCommand, int yetArmyNum, ArrangArmyInfo myArmyInfo, bool isToMaxSlider = true)
    {
        //slider.onValueChange = null;
        mCurrentSelectArmyNum = currentSelectArmyNum;
        mHeroInfo = heroInfo;
        mArmyInfo = armyInfo;
        mMaxNum = maxNum;
        mCurrentArmyLostNum = currentArmyLostNum;
        mCurrentArmyNum = mCurrentSelectArmyNum;
        mPos = pos;
        mYetArmyNum = yetArmyNum;
        mYetCommand = yetCommand;
        MyArmyInfo = myArmyInfo;
        mSliderMaxValue = (float)((float)maxNum/ (float)armyInfo.FirstArmyLimit);//计算滑动条的最大值
        if (mMaxNum <= 0)
        {
            slider.sliderValue = 0;
        }
        else
        {
            if (isToMaxSlider)
            {
                slider.sliderValue = mSliderMaxValue;
                mCurrentArmyNum = maxNum;
            }
            else
                slider.sliderValue = (float)mCurrentArmyNum / (float)armyInfo.FirstArmyLimit;//计算出当前滑动条的值
        }
        armyLead.text = armyInfo.LeaderNum.ToString();
        EnglishUILayout.FitSingleLine(armyLead, 46f, 16f);
    }

    private void OnButtonClick(GameObject go)
    {
        GameObject control = GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel);
        if (go.name != "closeBtn")
        {
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        }
        
        switch (go.name)
        {
            case "cancelBtn":
            case "closeBtn":
                if (control != null)
                {
                    control.GetComponent<ArrangArmyControl>().SetDragUpArmy(-1, -1, -1);//设置玩家配兵完成
                }
                GUIManager.Instance.RemoveUIView(UIConfig.ArrangArmyNumPanel);
                break;
            case "okBtn"://配兵完成
                if (control != null)
                {
                    control.GetComponent<ArrangArmyControl>().SetDragUpArmy(int.Parse(mArmyInfo.ArmyId), mCurrentArmyNum, mPos);//设置玩家配兵完成
                }
                GUIManager.Instance.RemoveUIView(UIConfig.ArrangArmyNumPanel);
                //GUIManager.Instance.RemoveUIView(UIConfig.ArrangArmyNumPanel);
                break;
            case "buyArmyBtn"://购买兵种
                if (mArmyInfo.OwnFlag == 0)
                {
                    GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("ArrangBuyArmyPanelError"));
                    break;
                }
                if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpRecruitPanel) != null)
                    GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpRecruitPanel);
                GUIManager.Instance.AddUIView(UIConfig.ArmySetUpRecruitPanel);
                GUIManager.Instance.GetUIView(UIConfig.ArmySetUpRecruitPanel).GetComponent<ArmySetUpRecruitControl>().SetRecruitNum(mArmyInfo.ArmyNum, mArmyInfo.ArmyId);
                //GUIManager.Instance.RemoveUIView(UIConfig.ArrangArmyNumPanel);
                break;
            case "maxBtn":
                slider.sliderValue = mSliderMaxValue;
                break;
            case "minBtn":
                slider.sliderValue = 0;
                break;
            default:
                break;
        }
    }
}
