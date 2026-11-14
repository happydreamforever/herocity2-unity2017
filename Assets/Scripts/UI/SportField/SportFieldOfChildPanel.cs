using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SportFieldOfChildPanel : MonoBehaviour
{
    int mChooseType = 0;
    Transform myTransform;
    Transform mChoose;

    UILabel mPlayerName;       //玩家名字
    UILabel mNobilityName;     //爵位

    UILabel mRank;             //排名
    UILabel mRankNum;          //名次

    UISprite mHeroHeadImage;   //英雄头像
    UILabel mHeroLevel;        //英雄等级
    UILabel mHeroName;         //英雄名字

    UISprite mArmyNo1;         //兵种1
    UISprite mArmyNo2;         //兵种2
    UISprite mArmyNo3;         //兵种3

    UILabel mChooseLabel;      //按钮状态

    UISprite mBackGround6;   //特殊奖励背景
    UISprite mJewel;         //特殊奖励Icon
    UILabel mJewelNum;       //特殊奖励数量


    // Use this for initialization
    void Awake()
    {
        myTransform = this.transform;
        Initialization();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void Initialization()
    {
        mChoose = myTransform.Find("Choose");

        mPlayerName = myTransform.Find("PlayerName").GetComponent<UILabel>();
        mNobilityName = myTransform.Find("NobilityName").GetComponent<UILabel>();

        mRank = myTransform.Find("Rank").GetComponent<UILabel>();
        mRankNum = myTransform.Find("RankNum").GetComponent<UILabel>();

        mHeroHeadImage = myTransform.Find("HeroHeadImage").GetComponent<UISprite>();
        //mHeroLevel = myTransform.FindChild("HeroLevel").GetComponent<UILabel>();
        //mHeroName = myTransform.FindChild("HeroName").GetComponent<UILabel>();

        mArmyNo1 = myTransform.Find("Army1").GetComponent<UISprite>();
        mArmyNo2 = myTransform.Find("Army2").GetComponent<UISprite>();
        mArmyNo3 = myTransform.Find("Army3").GetComponent<UISprite>();

        mChooseLabel = myTransform.Find("ChooseLabel").GetComponent<UILabel>();
        UIEventListener.Get(mChoose.gameObject).onClick += Choose;

        mBackGround6 = myTransform.Find("BackGroud6").GetComponent<UISprite>();
        //mJewel = myTransform.FindChild("Jewel").GetComponent<UISprite>();
        //mJewelNum = myTransform.FindChild("JewelNum").GetComponent<UILabel>();
    }


    /// <summary>
    /// 设置玩家信息
    /// </summary>
    /// <param name="index"></param>
    /// <param name="roleRankInfo"></param>
    public void SetRoleInfo(int index, RoleRankInfo roleRankInfo)
    {
        mChooseType = roleRankInfo.getEnemy();
        mPlayerName.preserveUserText = true;
        mPlayerName.MarkAsChanged();
        mPlayerName.text = roleRankInfo.getRoleName();
        string[] raw = XMLManager.Titles.GetTitleInfo(roleRankInfo.getTitle()).Name.Split('.');
        mNobilityName.text = "[FFFFFF]" + raw[0] + ".[-]" + raw[1];//XMLManager.Titles.GetTitleInfo(roleRankInfo.getTitle()).Name;
        int rankNum = roleRankInfo.getRankNum();
        if (500 < rankNum && rankNum < 1000)
            rankNum = 500;
        if (1000 < rankNum)
            rankNum = 1000;
        ArenaAwardInfo arenaAwardInfo = XMLManager.arenaAward.GetArenaAwardInfoByNo(rankNum);
        if (arenaAwardInfo.JewelAward != 0)
        {
            BoolShowJewel(true);
            //mJewelNum.text = arenaAwardInfo.JewelAward.ToString();
        }
        else
        {
            BoolShowJewel(false);
        }
        if (roleRankInfo.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId)
        {
            InitToSportField.Instance.mRankOfMe = roleRankInfo.getRankNum();
            mRank.transform.localPosition = new Vector3(-343, 138, -0.1f);
            mRankNum.transform.localPosition = new Vector3(-264, 137, -0.1f);
            mRank.text = "[00ff00]" + Global.Text.GetText("MyRank") + "[-]";
            mChooseLabel.text = Global.Text.GetText("AdjustArmy");
            mChoose.name = "isMe";
        }
        else
        {
            mChoose.name = mChoose.name + index;
            if (roleRankInfo.getEnemy() == 0)
            {
                mChooseLabel.text = Global.Text.GetText("Challenge");
            }
            else
            {
                mChooseLabel.text = Global.Text.GetText("BeatBack");
            }
            if (InitToSportField.Instance.mOverTimes != 0)
            {
                int over = (int)(InitToSportField.Instance.mOverTimes * 0.001);
                CountDown countDown = mChooseLabel.gameObject.AddComponent<CountDown>();
                countDown.StartCount(over);
                countDown.countFinished += ShowChoose;
            }
        }

        mRankNum.text = roleRankInfo.getRankNum().ToString();
        if (roleRankInfo.getHeroId() != 0)
        {
            mHeroHeadImage.GetComponent<UISprite>().enabled = true;
            mHeroHeadImage.spriteName = XMLManager.HeroInfo.GetHeroInfoByNo(roleRankInfo.getHeroId()).HeadImage;
            //mHeroLevel.text = "Lv." + roleRankInfo.getLevel().ToString();
            //mHeroName.text = roleRankInfo.getHeroName();
        }
        else
        {
            mHeroHeadImage.GetComponent<UISprite>().enabled = false;
            //mHeroLevel.text = "";
            //mHeroName.text = "";
        }
        if (roleRankInfo.getArmyNo1() != 0)
        {
            mArmyNo1.GetComponent<UISprite>().enabled = true;
            mArmyNo1.spriteName = XMLManager.ArmyInfo.GetArmyById(roleRankInfo.getArmyNo1()).getFullImage();
            mArmyNo1.MakePixelPerfect();
            mArmyNo1.gameObject.transform.localPosition = new Vector3(mArmyNo1.gameObject.transform.localPosition.x, mArmyNo1.gameObject.transform.localPosition.y, -0.1f);
            mArmyNo1.gameObject.transform.localScale = new Vector3(mArmyNo1.gameObject.transform.localScale.x * 0.5f, mArmyNo1.gameObject.transform.localScale.y * 0.5f, mArmyNo1.gameObject.transform.localScale.z);
        }
        else
        {
            mArmyNo1.GetComponent<UISprite>().enabled = false;
        }
        if (roleRankInfo.getArmyNo2() != 0)
        {
            mArmyNo2.GetComponent<UISprite>().enabled = true;
            mArmyNo2.spriteName = XMLManager.ArmyInfo.GetArmyById(roleRankInfo.getArmyNo2()).getFullImage();
            mArmyNo2.MakePixelPerfect();
            mArmyNo2.gameObject.transform.localPosition = new Vector3(mArmyNo2.gameObject.transform.localPosition.x, mArmyNo2.gameObject.transform.localPosition.y, -0.1f);
            mArmyNo2.gameObject.transform.localScale = new Vector3(mArmyNo2.gameObject.transform.localScale.x * 0.5f, mArmyNo2.gameObject.transform.localScale.y * 0.5f, mArmyNo2.gameObject.transform.localScale.z);
        }
        else
        {
            mArmyNo2.GetComponent<UISprite>().enabled = false;
        }
        if (roleRankInfo.getArmyNo3() != 0)
        {
            mArmyNo3.GetComponent<UISprite>().enabled = true;
            mArmyNo3.spriteName = XMLManager.ArmyInfo.GetArmyById(roleRankInfo.getArmyNo3()).getFullImage();
            mArmyNo3.MakePixelPerfect();
            mArmyNo3.gameObject.transform.localPosition = new Vector3(mArmyNo3.gameObject.transform.localPosition.x, mArmyNo3.gameObject.transform.localPosition.y, -0.1f);
            mArmyNo3.gameObject.transform.localScale = new Vector3(mArmyNo3.gameObject.transform.localScale.x * 0.5f, mArmyNo3.gameObject.transform.localScale.y * 0.5f, mArmyNo3.gameObject.transform.localScale.z);
        }
        else
        {
            mArmyNo3.GetComponent<UISprite>().enabled = false;
        }

    }

    private void Choose(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        if (go.name == "isMe")
        {
            int fightHeroId = -1;
            for (int i = 0; i < HeroListManager.mHeroList.Count; i++)
            {
                if (HeroListManager.mHeroList[i].Status == 1)
                {
                    fightHeroId = i;
                    break;
                }
            }
            if (fightHeroId == -1)
                return;
            HeroCurInfo heroInfo = HeroListManager.mHeroList[fightHeroId];
            ArrangArmyReqParam req = new ArrangArmyReqParam();
            req.HeroId = heroInfo.ID;
            EventManager.SendEvent(ObjectEvent.ARRANG_ARMY_REQ_EVENT, req);
        }
        else
        {
            if (InitToSportField.Instance.mOverTimes != 0)
            {
                GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
                DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
                dbc.SetDialogBoxContent(Global.Text.GetText("BuyChallengeNumTip") + "[00ff00]" + InitToSportField.Instance.mCostCd + "[-]" + Global.Text.GetText("BuyChallengeNumTip3"));
                dbc.ShowButton(true);
                dbc.ShowNumControl(false);
                dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, OnSendClearCd);
                
            }
            else
            {
                int index = int.Parse(go.transform.name.Substring(6));
                InitToSportField.Instance.SendDare(InitToSportField.Instance.GetRoleInfoByIndex(index).getRoleId());
            }
        }
    }

    /// <summary>
    /// 购买清除CD时间
    /// </summary>
    /// <param name="go"></param>
    void OnSendClearCd(GameObject go)
    {
        InitToSportField.Instance.ClearCd();
    }

    /// <summary>
    /// 显示挑战还是CD时间
    /// </summary>
    void ShowChoose()
    {
        if (mChooseType == 0)
        {
            mChooseLabel.text = "";
            mChooseLabel.text = Global.Text.GetText("Challenge");
        }
        else
        {
            mChooseLabel.text = "";
            mChooseLabel.text = Global.Text.GetText("BeatBack");
        }
    }

    /// <summary>
    /// 是否显示奖励
    /// </summary>
    /// <param name="isShow"></param>
    private void BoolShowJewel(bool isShow)
    {
        mBackGround6.enabled = isShow;
        //mJewel.enabled = isShow;
        //mJewelNum.enabled = isShow;
    }
}
