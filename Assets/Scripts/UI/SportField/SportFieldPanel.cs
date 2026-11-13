using UnityEngine;
using System.Collections;

public class SportFieldPanel : MonoBehaviour
{
    GameObject mRankChoose;
    GameObject mSportFieldOfChild;
    Transform myTransform;

    //public UILabel mOverTime;         //结束时间
    public UILabel mChallenge;        //挑战次数
    //public UILabel mOverTimerLabel;   //结束时间文字

    static private SportFieldPanel mInstance;
    static public SportFieldPanel Instance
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

    // Use this for initialization
    void Awake()
    {
        mInstance = this;
        myTransform = this.transform;
        Initialization();
    }

    private void Initialization()
    {
        //UIEventListener.Get(myTransform.FindChild("RewardButton").gameObject).onClick += RewardButton;
        UIEventListener.Get(myTransform.Find("AddButton").gameObject).onClick += AddNumButton;
        UIEventListener.Get(myTransform.Find("CloseButton").gameObject).onClick += ClosePanel;

        //mOverTime = myTransform.FindChild("TimeLabel").GetComponent<UILabel>();
        mChallenge = myTransform.Find("ChallengeNumLabel").GetComponent<UILabel>();
        //mOverTimerLabel = myTransform.FindChild("TimeLabel").GetComponent<UILabel>();

        mRankChoose = myTransform.Find("RankChoose").gameObject;
        mSportFieldOfChild = myTransform.Find("SportFieldOfChild").gameObject;
    }


    /// <summary>
    /// 挑战次数
    /// </summary>
    /// <param name="go"></param>
    private void AddNumButton(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        InitToSportField.Instance.QueryBuyTime();      
    }

    /// <summary>
    /// 关闭
    /// </summary>
    /// <param name="go"></param>
    private void ClosePanel(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.SportFieldPanel);
        Global.BATTLESTATE = Global.BattleState.None;
    }

    /// <summary>
    /// 清除子控件的个数
    /// </summary>
    public void ClearRankChooseChild()
    {
        int index = mRankChoose.transform.childCount;
        for (int i = 0; i < index; i++)
        {
            Destroy(mRankChoose.transform.GetChild(i).gameObject);
        }
    }

    /// <summary>
    /// 创建排行信息
    /// </summary>
    /// <param name="index"></param>
    /// <param name="roleRankInfo"></param>
    public void CreateRankChild(int index,RoleRankInfo roleRankInfo)
    {
        GameObject go = NGUITools.AddChild(mRankChoose, mSportFieldOfChild);
        go.transform.localPosition = new Vector3(0,30-index*160,0);
        go.transform.name = "SportFieldOfChild" + index;
        go.AddComponent<SportFieldOfChildPanel>();
        go.transform.GetComponent<SportFieldOfChildPanel>().SetRoleInfo(index,roleRankInfo);
    }
}
