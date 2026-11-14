using UnityEngine;
using System.Collections;
using Resource;
public class UITheSiegeOfBattle : MonoBehaviour
{
    Transform myTransform;

    UILabel mPlayerName;         //玩家名
    UILabel mChallengeTimes;     //剩余挑战次数
    UILabel mCityLevel;          //主城等级
    UILabel mHeroLevel;          //英雄等级
    UILabel mCombat;             //战斗力
    UILabel mRemainiinfTime;     //下次挑战剩余时间
    UILabel mRemainiinfChinse;

    UILabel mHonor;              //荣誉值
    UILabel mGold;               //金币
    UILabel mWood;               //木材
    UILabel mOre;                //矿石
    UILabel mCrystal;            //水晶
    UILabel mBook;              //书卷
    UILabel mDedcutionGlod;
    UISprite theMainCity;       //主城
    Transform mOutOfTowenButton;
    Transform mSiegeButton;
    Transform mForAButton;
    Transform mSigningShopButton;
    Transform mChangeChallengeButton;
    Transform mEneminsListButton;
    Transform mAnimation;
    GameObject cloud;
    int PriceNum = 0;//花费钻石数
   int  mPriceNum = 0;
    int mAddNum = 0;
    int mChangeTime = 0;
    int mDraeRoleId = 0;
    int mdareRoleCastle = 0;   //种族ID
    long mTime = 0;            //冷却时间判断
    bool FirstTime = true;
    int ForABButtonGlod = 0;
    //int changeTime = 0;
    int VipBuyTime = 0;//使用VIP增加的挑战次数
    float  animationLength = 0;
    void Awake()
    {
        Initialization();
       

      

    }

    void Initialization()
    {
       
        myTransform = this.transform;
        mPlayerName = myTransform.Find("Top/PlayerNameLabel").GetComponent<UILabel>();
        mChallengeTimes = myTransform.Find("Left/ChallengeTimesLabel").GetComponent<UILabel>();
        mCityLevel = myTransform.Find("Left/CityLevelLabel").GetComponent<UILabel>();
        mHeroLevel = myTransform.Find("Left/HeroLevelLabel").GetComponent<UILabel>();
        mCombat = myTransform.Find("Left/CombatLabel").GetComponent<UILabel>();
       // mRemainiinfChinse = myTransform.FindChild("RemainiinfChinseLabel").GetComponent<UILabel>();
       // mRemainiinfTime = myTransform.FindChild("RemainiinfTimeLabel").GetComponent<UILabel>();
        mHonor = myTransform.Find("Right/HonorLabel").GetComponent<UILabel>();
        mGold = myTransform.Find("Right/GoldLabel").GetComponent<UILabel>();
        mWood = myTransform.Find("Right/WoodLabel").GetComponent<UILabel>();
        mOre = myTransform.Find("Right/OreLabel").GetComponent<UILabel>();
        mCrystal = myTransform.Find("Right/CrystalLabel").GetComponent<UILabel>();
        mBook = myTransform.Find("Right/BookLabel").GetComponent<UILabel>();
        mDedcutionGlod = myTransform.Find("Right/DedcutionGoldLabel").GetComponent<UILabel>();
        theMainCity = myTransform.Find("TheMainCity").GetComponent<UISprite>();
        cloud = transform.Find("effect_yunwu").gameObject;
        cloud.SetActive(false);


         
        mOutOfTowenButton = myTransform.Find("OutOfTowenButton");
        UIEventListener.Get(mOutOfTowenButton.gameObject).onClick += OnClick;

        mSiegeButton = myTransform.Find("SiegeButton");
        UIEventListener.Get(mSiegeButton.gameObject).onClick += OnClick;

        mForAButton = myTransform.Find("Right/ForAButton");
        UIEventListener.Get(mForAButton.gameObject).onClick += OnClick;

        mSigningShopButton = myTransform.Find("Left/SigningShopButton");
        UIEventListener.Get(mSigningShopButton.gameObject).onClick += OnClick;

        mChangeChallengeButton = myTransform.Find("Left/ChangeChallengeButton");
        UIEventListener.Get(mChangeChallengeButton.gameObject).onClick += OnClick;


       // mEneminsListButton = myTransform.FindChild("Left/EneminsListButton");
       // UIEventListener.Get(mEneminsListButton.gameObject).onClick += OnClick;
      

    }
   
    /// <summary>
    /// 响应鼠标点击事件
    /// </summary>
    /// <param name="go"></param>
    void OnClick(GameObject go)
    {
        switch (go.name)
        {
            case "OutOfTowenButton":
                GUIManager.Instance.RemoveUIView(UIConfig.TheSiegeOfBattle);
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_huicheng);
                break;
            case "SiegeButton":
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
               SiegeBattle();
             
                
                break;
            case "ForAButton":
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
                Utility.SendNetPacket(MSGID_C2S.C2S_SIEGE_BATTLE_REQ, null);

                break;
            case "SigningShopButton":
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                GUIManager.Instance.AddUIView(UIConfig.ContractShopPanel);
                break;
            case "ChangeChallengeButton":
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
                ShowPrice();
                break;

        }
    }
    void EnsureFunc(GameObject go)
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_CASTLE_BUY_REQ, null);

    }
  
    void SiegeBattle()
    {
        CastleBattleReq req = new CastleBattleReq();
        req.setDareRoleId(mDraeRoleId);
        Utility.SendNetPacket(MSGID_C2S.C2S_SIEGE_START_REQ, req);
       

    }
    void ShowPrice()
    {
        DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        dbc.SetDialogBoxContent(Global.Text.GetText("IsSure") + mPriceNum + (Global.Text.GetText("GetOneTime")));
        dbc.ShowButton(true);
        dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, EnsureFunc);
    }

    public void ShowCastleBuy(CastleBuyResp castlebuy)
    {
        if (castlebuy.getResult() == 1)
        {
            mAddNum += 1;
            mChallengeTimes.text = mAddNum.ToString() + "/" + mChangeTime.ToString();
        }
        mPriceNum = castlebuy.getPrice();
    }

    
  /*
    void CloseFunc(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
    }
     void ShowTimes()
    {
        DialogBoxControl DBC = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        DBC.SetDialogBoxContent(Global.Text.GetText("还在冷却时间内，请不要着急哦"));
        DBC.ShowButton(true);
        DBC.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Close,CloseFunc);
    
    }*/
    
    /// <summary>
    /// 显示英雄信息
    /// </summary>
    /// <param name="queryCastleInfo"></param>
     public void ShowSiegeBattleInfo(OpenCastleBattleResp opCastleInfo)
    {
        cloud.SetActive(false);
        cloud.SetActive(true);
        if (RoleInfo.vipNo != 0)
        {
            VipBuyTime = XMLManager.VipCardInfo.GetVipCardById(RoleInfo.vipNo).AddAttack;
        }
        mPlayerName.preserveUserText = true;
        mPlayerName.MarkAsChanged();
        mPlayerName.text = "[ffa800]" + opCastleInfo.getUserName() + "[-]";
        mChangeTime = XMLManager.baseInfo.GetBaseInfo().DaySiginTime + VipBuyTime;
        mChallengeTimes.text = opCastleInfo.getResteDareTime().ToString() + "/" + mChangeTime.ToString();

        mPriceNum = opCastleInfo.getPrice();
        mAddNum = opCastleInfo.getResteDareTime();
       mCityLevel.text = UITextConfig.Instance.GetUIText("CityLevel") + " " + opCastleInfo.getCastleLevel().ToString();
        mHeroLevel.text = UITextConfig.Instance.GetUIText("HeroLevel1") + " " + opCastleInfo.getCastleLevel().ToString();
        mCombat.text = "[ffa800]" + opCastleInfo.getCapacity().ToString() + "[-]";
       // StartCoroutine(LostAsset(mCombat, opCastleInfo.getCapacity(),1f/30f));
       /* mRemainiinfTime.text = "[ff0000]" + opCastleInfo.getRemainTime().ToString() + "[-]";
        mRemainiinfChinse.text = UITextConfig.Instance.GetUIText("mRemainiinfChinse");
        mTime = opCastleInfo.getRemainTime();
        CountDown countDown = mRemainiinfTime.gameObject.AddComponent<CountDown>();
        countDown.StartCount((int)(opCastleInfo.getRemainTime() / 1000));
         */

       // StartCoroutine(LostAsset(mDedcutionGlod, opCastleInfo.getQueryPrice(), 1f / 30f));


        //GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("获得黄精1000000"));
        //StartCoroutine(DelayTime(1000f));
        //GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("0"));

        mDedcutionGlod.text = "-" + opCastleInfo.getQueryPrice().ToString();
        mdareRoleCastle = opCastleInfo.getDareRoleCastle();
        FightXMLInfo fightXmlInfo = null;

        switch (mdareRoleCastle)
        {
            case 0:
                theMainCity.GetComponent<UISprite>().spriteName = "hero_renlei_12";
                fightXmlInfo = XMLManager.FightInfo.GetFightInfo(720001);
                Global.FIGHT_MAP = fightXmlInfo.Map;
                Global.FIGHT_LIGHTMAP = fightXmlInfo.Lightmap;
                break;
            case 1:
                theMainCity.GetComponent<UISprite>().spriteName = "hero_jingling_11";
                fightXmlInfo = XMLManager.FightInfo.GetFightInfo(720003);
                Global.FIGHT_MAP = fightXmlInfo.Map;
                Global.FIGHT_LIGHTMAP = fightXmlInfo.Lightmap;
                break;
            case 2:
                theMainCity.GetComponent<UISprite>().spriteName = "hero_shouren_13";
                fightXmlInfo = XMLManager.FightInfo.GetFightInfo(720002);
                Global.FIGHT_MAP = fightXmlInfo.Map;
                Global.FIGHT_LIGHTMAP = fightXmlInfo.Lightmap;
                break;
            case 3:
                theMainCity.GetComponent<UISprite>().spriteName = "hero_wangling_14";
                fightXmlInfo = XMLManager.FightInfo.GetFightInfo(720004);
                Global.FIGHT_MAP = fightXmlInfo.Map;
                Global.FIGHT_LIGHTMAP = fightXmlInfo.Lightmap;
                break;

        }
        mHonor.text = XMLManager.baseInfo.GetBaseInfo().WinHonorNum.ToString();
        mBook.text = XMLManager.baseInfo.GetBaseInfo().SiginNum.ToString();
        string[] reward = opCastleInfo.getReward().Split(',');
        mGold.text = reward[0];
        mWood.text = reward[1];
        mOre.text = reward[2];
        mCrystal.text = reward[3];
        mDraeRoleId = opCastleInfo.getDareRoleId();
        //if (reward.Length == 4)
        //{
        //    UnityTimer.Start(this, .4f, delegate
        //    {
        //        StartCoroutine(LostAsset(mGold, int.Parse(reward[0]), 1f / 30f));
        //        StartCoroutine(LostAsset(mWood, int.Parse(reward[1]), 1f / 30f));
        //        StartCoroutine(LostAsset(mOre, int.Parse(reward[2]), 1f / 30f));
        //        StartCoroutine(LostAsset(mCrystal, int.Parse(reward[3]), 1f / 30f));
        //    });


        
        //}

      
    }


     //private IEnumerator LostAsset(UILabel ui, int  num, float time, int index = 0, int currentNum = 0)
     //{

     //    yield return new  WaitForSeconds(time);
     //    int temp = int.Parse(ui.text);
     //    if (temp >= num)
     //    {
     //        ui.text = num.ToString();
     //        TweenScale.Begin(ui.gameObject,.1f,new Vector3(16,16,1));
     //        yield return null;

     //    }
     //    else
     //    {
     //        TweenScale.Begin(ui.gameObject,.1f,new Vector3 (20,20,1));
     //        ui.text = (int.Parse(ui.text) + currentNum).ToString();
     //        index++;
     //        if (index > 10)
     //        {
     //            index = 0;
     //            currentNum = int.Parse(ui.text.ToString() + "1");
             
     //        }

     //        StartCoroutine(LostAsset(ui,  num,  time,  index ,currentNum));
     //    }
     
     
     
     //}


    /*
    private IEnumerator StartLoadAndCreateTexture()
    {
        UITexture bg = transform.FindChild("theMainCity").GetComponent<UITexture>();
 
        bg.shader = Shader.Find("Unlit/Transparent Colored");
        string str = "";
        switch (mdareRoleCastle)
        {
            case 0:
                str = ResourceManager.GetParamFullPathAtMD5("Texture", "hero_renlei_12");
                break;
            case 1:
                str = ResourceManager.GetParamFullPathAtMD5("Texture", "hero_jingling_11");
                break;
            case 2:
                str = ResourceManager.GetParamFullPathAtMD5("Texture", "hero_shouren_13");
                break;
            case 3:
                str = ResourceManager.GetParamFullPathAtMD5("Texture", "hero_wangling_14");
                break;
            default:
                break;

        }
        if (!str.Equals(""))
        {
            WWW wwwcity = new WWW(str);
            yield return wwwcity;
            if (wwwcity.error != null || wwwcity.assetBundle == null)
            {
                bg.gameObject.SetActive(false);
                wwwcity.assetBundle.Unload(true);
                wwwcity.Dispose();
                Resources.UnloadUnusedAssets();

            }
            else
            {
                Texture theCity = wwwcity.assetBundle.MainAsset() as Texture;
                bg.mainTexture = theCity;
                bg.transform.localScale = new Vector3(theCity.width, theCity.height, 0);
                bg.gameObject.SetActive(true);
                wwwcity.assetBundle.Unload(false);
                wwwcity.Dispose();
                Resources.UnloadUnusedAssets();

            }
        }
        else
        {
            bg.mainTexture = null;
            bg.gameObject.SetActive(false);
            Resources.UnloadUnusedAssets();
        }

    }*/
      
}
