using UnityEngine;
using System.Collections;
using Resource;

public class TowerOfTryInfoPanel : MonoBehaviour
{
    static private TowerOfTryInfoPanel mInstance;
    static public TowerOfTryInfoPanel Instance
    {
        set
        {
            mInstance = value;
        }
        get
        {
            return mInstance;
        }
    }

    Transform myTransform = null;
    UISprite mTitle = null;
    UISprite mTitleLeft = null;
    UISprite mTitleRight = null;

    //UISprite mBossPhoto = null;
    UITexture mBossPhoto = null;
    UILabel mBossName = null;
    UILabel mTryType = null;
    UILabel mBossDes = null;

    UILabel mArmyName = null;
    UISprite mArmyPhoto = null;
    UILabel mRenownLabel = null;

    Transform mClose = null;
    Transform mLeftButton = null;
    Transform mRightButton = null;
    Transform mChallenge = null;
    UILabel mChallengeLabel = null;

    Transform mAddChallengeNumButton = null;
    UILabel mChallengeNumTitle = null;
    UILabel mChallengeNumTitleLabel=null;

    private int mCustomType = 0;
    private bool bMopUp = false;
    private static int mTrialType = 0;
    private static int mCurNo = 0;
    private static int mNextNo = 0;
    private static int mLastNo = 0;
    public int mCurMaxNo=0;
    public int hasBuyTimes = 0; 
    // Use this for initialization
    void Awake()
    {
        Initialization();
        InitToTrialTower.Instance.SendIntoTrialTower();
        AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
    }

    /// <summary>
    /// 初始化
    /// </summary>
    private void Initialization()
    {
        mInstance = this;
        myTransform = this.transform;
        transform.Find("BackGround").gameObject.GetComponent<UITexture>().shader = Shader.Find("Unlit/Transparent Colored");
        mTitle = myTransform.Find("Title").GetComponent<UISprite>();
        mTitleLeft = myTransform.Find("TitleLeft").GetComponent<UISprite>();
        mTitleRight = myTransform.Find("TitleRight").GetComponent<UISprite>();

        mBossPhoto = myTransform.Find("Boss").GetComponent<UITexture>(); // GetComponent<UISprite>();
        mBossPhoto.shader = Shader.Find("Unlit/Transparent Colored");
        mBossName = myTransform.Find("BossNameLabel").GetComponent<UILabel>();
        mTryType = myTransform.Find("TryTypeLabel").GetComponent<UILabel>();
        mBossDes = myTransform.Find("TryIntroduceLabel").GetComponent<UILabel>();

        mArmyName = myTransform.Find("ArmyName").GetComponent<UILabel>();
        mArmyPhoto = myTransform.Find("ArmyPhoto").GetComponent<UISprite>();
        mRenownLabel = myTransform.Find("RenownLabel").GetComponent<UILabel>();

        mClose = myTransform.Find("CloseButton");
        mLeftButton = myTransform.Find("LeftButton");
        mRightButton = myTransform.Find("RightButton");
        mChallenge = myTransform.Find("Challenge");
        mChallengeLabel = myTransform.Find("ChallengeLabel").GetComponent<UILabel>();

        mAddChallengeNumButton = myTransform.Find("AddChallengeNumButton");
        mChallengeNumTitleLabel = myTransform.Find("ChallengeNumTitleLabel").GetComponent<UILabel>();

        UIEventListener.Get(mClose.gameObject).onClick += OnClose;
        UIEventListener.Get(mLeftButton.gameObject).onClick += OnLeft;
        UIEventListener.Get(mRightButton.gameObject).onClick += OnRight;
        UIEventListener.Get(mChallenge.gameObject).onClick += OnChallenge;

        UIEventListener.Get(mAddChallengeNumButton.gameObject).onClick += OnAddChallengeNumButton;
    }

    private IEnumerator LoadAndSetBossImage(string imageName)
    {
        WWW www = new WWW(ResourceManager.GetParamFullPathAtMD5("Texture", imageName));
        yield return www;
        AssetBundleRequest abRequest = www.assetBundle.LoadAssetAsync(imageName, typeof(Texture2D));
        yield return abRequest;
        Texture2D image = abRequest.asset as Texture2D;
        mBossPhoto.mainTexture = image;
        //heroImage.transform.localScale = new Vector3(image.width, image.height);
        www.assetBundle.Unload(false);
        Resources.UnloadUnusedAssets();
    }

    /// <summary>
    /// 关闭
    /// </summary>
    /// <param name="go"></param>
    void OnClose(GameObject go)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.TryOfTowerInfo))
        {
            GUIManager.Instance.RemoveUIView(UIConfig.TryOfTowerInfo);
        }
    }

    /// <summary>
    /// 左边
    /// </summary>
    /// <param name="go"></param>
    void OnLeft(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        if (--mCurNo > 0)
        {
            ShowTrialInfo(mCurNo);
        }
        else
        {
            mCurNo = 1;
        }
    }

    /// <summary>
    /// 右边
    /// </summary>
    /// <param name="go"></param>
    void OnRight(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        if (mNextNo <= 50)
        {
            ShowTrialInfo(mNextNo);
        }
        else
        {
            mNextNo = 50;
        }
    }

    /// <summary>
    /// 挑战
    /// </summary>
    /// <param name="go"></param>
    void OnChallenge(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        ///战斗勋章&行动力 更改
        if (RoleInfo.fightValue >= XMLManager.baseInfo.GetBaseInfo().ConsumeFight)
        {
            InitToTrialTower.Instance.SendChalleng(mCurNo);
            TrialTowerXMLInfo trialInfo = XMLManager.TrialTower.GetTrialTowerByNo(mCurNo);
            FightXMLInfo fightXmlInfo = XMLManager.FightInfo.GetFightInfo(trialInfo.FightNo);
            if (fightXmlInfo == null)
                return;
            Global.FIGHT_MAP = fightXmlInfo.Map;
            Global.FIGHT_LIGHTMAP = fightXmlInfo.Lightmap;
        }
        else
        {
            ///战斗勋章&行动力 更改 - 弹出购买战斗勋章窗口 - 待改
            UISocketControl.ShowBuyMFPointDialogBox(1);
        }
    }

    /// <summary>
    /// 增加挑战次数
    /// </summary>
    /// <param name="go"></param>
    void OnAddChallengeNumButton(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
        DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        int tmp = Mathf.RoundToInt(Mathf.Pow(hasBuyTimes + 1f, 1.9f)) * 10;
        dbc.SetDialogBoxContent(Global.Text.GetText("BuyChallengeNumTip") + "[00ff00]" + tmp + "[-]" + Global.Text.GetText("BuyChallengeNumTip1"));//XMLManager.baseInfo.GetBaseInfo().ChallengeNum 
        dbc.ShowButton(true);
        dbc.ShowNumControl(false);
        dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, OnSendBuyCount);
    }

    /// <summary>
    /// 发送购买次数的请求
    /// </summary>
    /// <param name="go"></param>
    void OnSendBuyCount(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        InitToTrialTower.Instance.SendBuyChallengeNum();
    }

    /// <summary>
    /// 设置挑战次数
    /// </summary>
    /// <param name="challengeCount"></param>
    public void SetChallengeCount(int challengeCount)
    {
        mChallengeNumTitleLabel.text = challengeCount.ToString();
    }


    /// <summary>
    /// 显示试炼信息
    /// </summary>
    /// <param name="no"></param>
    public void ShowTrialInfo(int no)
    {
        if (no < mCurMaxNo)
        {
            mRightButton.gameObject.SetActive(true);
        }
        else
        {
            mRightButton.gameObject.SetActive(false);
        }
        mCurNo = no;
        TrialTowerXMLInfo trialInfo = XMLManager.TrialTower.GetTrialTowerByNo(no);
        mTitle.spriteName = "hero_shilian_06";
        mTryType.text = Global.Text.GetText("Courage");

        if (trialInfo.NextFloor > 0)
        {
            mNextNo = trialInfo.NextFloor;
        }

        string[] trialLevel = trialInfo.Name.Split('-');
        mTitleLeft.spriteName = "shilian_"+trialLevel[0];
        mTitleRight.spriteName = "shilian_" + trialLevel[1];
        mTitleRight.MakePixelPerfect();

        Vector3 photoPosition = mBossPhoto.transform.localPosition;
        //mBossPhoto.spriteName = trialInfo.BossImg;
        //mBossPhoto.MakePixelPerfect();
        StartCoroutine(LoadAndSetBossImage(trialInfo.BossImg));
        mBossPhoto.transform.localPosition = photoPosition;
        mBossName.text = trialInfo.BossName;
        mBossDes.text = trialInfo.BossDes;
        mArmyName.text = trialInfo.TargetName;
        UITools.ChangeSprite(mArmyPhoto, trialInfo.TargetImg);
        mArmyPhoto.transform.localScale = new Vector3(mArmyPhoto.transform.localScale.x * 0.7f, mArmyPhoto.transform.localScale.y * 0.7f, 1);
        mRenownLabel.text = trialInfo.DropDes;
    }
}
