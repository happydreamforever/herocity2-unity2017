using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class InitToSportField : MonoBehaviour
{
    public int mRankOfMe=0;         //我的排名
    public long mOverTimes=0;       //冷却时间
    public int mCostCd = 0;         //消除CD的消耗
    public List<RoleRankInfo>mRoleRankInfoList=new List<RoleRankInfo>();
    public Dictionary<int, RoleRankInfo> mRoleRankInfoDic = new Dictionary<int, RoleRankInfo>();

    static private InitToSportField mInstance;
    static public InitToSportField Instance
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
        SendGetSportFieldInfo();
    }


    /// <summary>
    /// 创建排名列表
    /// </summary>
    public void CreateSportField()
    {
        mRoleRankInfoDic.Clear();
        for (int i = 0; i < mRoleRankInfoList.Count; i++)
        {
            SportFieldPanel.Instance.CreateRankChild(i,mRoleRankInfoList[i]);
            if (!mRoleRankInfoDic.ContainsKey(i))
            {
                mRoleRankInfoDic.Add(i, mRoleRankInfoList[i]);
            }
        }
    }

    /// <summary>
    /// 通过索引获取角色信息
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public RoleRankInfo GetRoleInfoByIndex(int index)
    {
        if (mRoleRankInfoDic.ContainsKey(index))
        {
            return mRoleRankInfoDic[index];
        }
        return null;
    }

    /// <summary>
    /// 设置结束时间
    /// </summary>
    /// <param name="time"></param>
    //public void SetOverTime(long lastGymTime)
    //{
    //    SportFieldPanel.Instance.mOverTime.enabled = true;
    //    int over = (int)(lastGymTime * 0.001);
    //    CountDown countDown = SportFieldPanel.Instance.mOverTime.gameObject.AddComponent<CountDown>();
    //    SportFieldPanel.Instance.mOverTimerLabel.text = Global.Text.GetText("SportOfAward");
    //    countDown.StartCount(over);   
    //}

    /// <summary>
    /// 设置挑战次数
    /// </summary>
    /// <param name="count"></param>
    public void SetChallengeNum(string count)
    {
        SportFieldPanel.Instance.mChallenge.text = count;
        //SportFieldPanel.Instance.mOverTimerLabel.text = Global.Text.GetText("SportOfAward1");
        //SportFieldPanel.Instance.mOverTime.enabled = false;
    }

    #region send server message
    /// <summary>
    /// 发送获取竞技场信息（请求）
    /// </summary>
    public void SendGetSportFieldInfo()
    { 
        Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_RANK_REQ, null);
    }

    /// <summary>
    /// 挑战（请求）
    /// </summary>
    /// <param name="roleID"></param>
    public void SendDare(int roleID)
    {
        DareReq req = new DareReq();
        req.setRoleId(roleID);
        Utility.SendNetPacket(MSGID_C2S.C2S_DARE_REQ, req);
    }

    /// <summary>
    /// 发送购买挑战次数的请求
    /// </summary>
    public void SendBuyTimes()
    {
        BuyTimeReq req = new BuyTimeReq();
        req.setTimes(1);
        Utility.SendNetPacket(MSGID_C2S.C2S_BUY_CHALLENGETIMES_REQ,req);
    }

    /// <summary>
    /// 查询剩余购买次数请求
    /// </summary>
    public void QueryBuyTime()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_QUERYBUYTIME_REQ, null);
    }

     /// <summary>
    /// 清除CD时间
    /// </summary>
    public void ClearCd()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_CLEARCD_REQ, null);
    }
    
    #endregion
}
