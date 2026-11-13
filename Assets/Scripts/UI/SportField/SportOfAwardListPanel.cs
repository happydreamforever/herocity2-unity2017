using UnityEngine;
using System.Collections;

public class SportOfAwardListPanel : MonoBehaviour
{
    Transform myTransform;
    UILabel mRank;           //排名
    UILabel mRankNum;        //排名区间

    UILabel mAward1Name;     //道具名
    UILabel mAward1Num;      //道具数量

    UILabel mAward2Name;     //道具名
    UILabel mAward2Num;      //道具数量

    UISprite mAward3Icon;    //道具Icon
    UILabel mAward3Name;     //道具名
    UILabel mAward3Num;      //道具数量

    UISprite mAward4Icon;    //道具Icon
    UILabel mAward4Name;     //道具名
    UILabel mAward4Num;      //道具数量

    UISprite mBackGround6;   //特殊奖励背景
    UISprite mJewel;         //特殊奖励Icon
    UILabel mJewelNum;       //特殊奖励数量


    // Use this for initialization
    void Awake()
    {
        Initialization();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void Initialization()
    {
        myTransform = this.transform;
        mRank = myTransform.Find("Rank").GetComponent<UILabel>();
        mRankNum = myTransform.Find("RankNum").GetComponent<UILabel>();

        mAward1Name = myTransform.Find("Award1Name").GetComponent<UILabel>();
        mAward1Num = myTransform.Find("Award1Num").GetComponent<UILabel>();

        mAward2Name = myTransform.Find("Award2Name").GetComponent<UILabel>();
        mAward2Num = myTransform.Find("Award2Num").GetComponent<UILabel>();

        mAward3Icon = myTransform.Find("Award3").GetComponent<UISprite>();
        mAward3Name = myTransform.Find("Award3Name").GetComponent<UILabel>();
        mAward3Num = myTransform.Find("Award3Num").GetComponent<UILabel>();

        mAward4Icon = myTransform.Find("Award4").GetComponent<UISprite>();
        mAward4Name = myTransform.Find("Award4Name").GetComponent<UILabel>();
        mAward4Num = myTransform.Find("Award4Num").GetComponent<UILabel>();

        mBackGround6 = myTransform.Find("BackGroud6").GetComponent<UISprite>();
        mJewel = myTransform.Find("Jewel").GetComponent<UISprite>();
        mJewelNum = myTransform.Find("JewelNum").GetComponent<UILabel>();
    }

    public void SetAwardOfRank(string rank, bool isMe)
    {
        mRank.text = rank;
        if (isMe)
        {
            mRank.transform.localPosition = new Vector3(-32, 71, -0.1f);
        }
    }

    public void SetPropInfo(int no)
    {
        ArenaAwardInfo arenaAwardInfo = XMLManager.arenaAward.GetArenaAwardInfoByNo(no);
        mRankNum.text = arenaAwardInfo.Name;
        mAward1Name.text = XMLManager.Item.GetItemById(arenaAwardInfo.Award1).Name;
        mAward1Num.text = "X " + arenaAwardInfo.AwardNum1.ToString();

        mAward2Name.text = XMLManager.Item.GetItemById(arenaAwardInfo.Award2).Name;
        mAward2Num.text = "X " + arenaAwardInfo.AwardNum2.ToString();
        if (arenaAwardInfo.Award3 == 0)
        {
            mAward3Icon.enabled = false;
            mAward3Name.enabled = false;
            mAward3Num.enabled = false;
        }
        else
        {
            mAward3Icon.enabled = true;
            mAward3Name.enabled = true;
            mAward3Num.enabled = true;
            mAward3Icon.spriteName = XMLManager.Item.GetItemById(arenaAwardInfo.Award3).IconID;
            mAward3Icon.MakePixelPerfect();
            mAward3Icon.transform.localPosition = new Vector3(60, 4, -0.2f);
            mAward3Name.text = XMLManager.Item.GetItemById(arenaAwardInfo.Award3).Name;
            mAward3Num.text = "X " + arenaAwardInfo.AwardNum3.ToString();
        }

        if (arenaAwardInfo.Award3 == 0)
        {
            mAward4Icon.enabled = false;
            mAward4Name.enabled = false;
            mAward4Num.enabled = false;
        }
        else
        {
            mAward4Icon.enabled = true;
            mAward4Name.enabled = true;
            mAward4Num.enabled = true;
            mAward4Icon.spriteName = XMLManager.Item.GetItemById(arenaAwardInfo.Award4).IconID;
            mAward4Icon.MakePixelPerfect();
            mAward4Icon.transform.localPosition = new Vector3(232, 4, -0.2f);
            mAward4Name.text = XMLManager.Item.GetItemById(arenaAwardInfo.Award4).Name;
            mAward4Num.text = "X " + arenaAwardInfo.AwardNum4.ToString();
        }

        if (arenaAwardInfo.JewelAward == 0)
        {
            BoolShowJewel(false);
        }
        else
        {
            BoolShowJewel(true);
            mJewelNum.text = arenaAwardInfo.JewelAward.ToString();  
        }
    }

    /// <summary>
    /// 是否显示奖励
    /// </summary>
    /// <param name="isShow"></param>
    private void BoolShowJewel(bool isShow)
    {
        mBackGround6.enabled = isShow;
        mJewel.enabled = isShow;
        mJewelNum.enabled = isShow;
    }
}
