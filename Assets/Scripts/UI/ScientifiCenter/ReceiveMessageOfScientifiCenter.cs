using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ReceiveMessageOfScientifiCenter : ControlBase, EventManager.EventProcessInterface
{
    private static Dictionary<string, string> mDic = new Dictionary<string, string>();
    #region override method
    public ReceiveMessageOfScientifiCenter():base()
    {
    
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {

    }
    #endregion
    #region receive server message

    /// <summary>
    /// 返回碎片列表信息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnReceiveMessageChipList(MessageBody messageBody) 
    {
        if (messageBody != null)
        {
            if (!GUIManager.Instance.GetUIView(UIConfig.ScientificCenterPanel))
            {
                GUIManager.Instance.AddUIView(UIConfig.ScientificCenterPanel);
            }

            mDic.Clear();
            //List<ChipInfo> mList = new List<ChipInfo>();
            QueryChipResp resp = (QueryChipResp)messageBody;
            //NewMagicTowerModel.Instance.MagicPool = AnalysisSkills(resp.getSkills());
            //ScientifiCenterModel.Instance.MList = 

            string str = resp.GetChipList();
            Debug.Log(str);
            if (str == null || str == "")
            {
                return;
                //AnalyseData(str);           
            }
            ScientifiCenterModel.Instance.MList = AnalyseData(str);
            //List<ChipInfo> mList = AnalyseData(str);

            //for (int i = 0; i < mList.Count; i++)
            //{
            //    Debug.Log(mList[i].ChipId + "jhcjhc");
            //}
            if (GUIManager.Instance.GetUIView(UIConfig.ScientificCenterPanel))
            {
                Debug.Log("-=-=-=--====================-----------");
                ScientifiCenterControl contrl = GUIManager.Instance.GetUIView(UIConfig.ScientificCenterPanel).GetComponent<ScientifiCenterControl>();
                contrl.InitChipList();
                contrl.Recover();
            }
        }
        else 
        {
            string str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("Openloss"));
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(str);
        }
    }

    /// <summary>
    /// 返回碎片合成成功消息
    /// </summary>
    public void OnReceiveMessageComposeChip(MessageBody messageBody)
    {
        Debug.Log(".........................");
        SendChipListReq();

        string str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("ComposeSucc"));
        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(str);
        //if(true)
        //{
        //    mDic.Clear();
        //    //List<ChipInfo> mList = new List<ChipInfo>();
        //    QueryChipResp resp = (QueryChipResp)messageBody;
        //    string str = resp.GetChipList();
        //    Debug.Log(str);
        //    if (str == null)
        //    {
        //        return;
        //    }
        //    ScientifiCenterModel.Instance.MList = AnalyseData(str);

        //    Debug.Log("-=-=-=--====================-----------");
        
        //    ScientifiCenterControl contrl = GUIManager.Instance.GetUIView(UIConfig.ScientificCenterPanel).GetComponent<ScientifiCenterControl>();
        //    contrl.InitChipList();
        //}
        Debug.Log("Magic started.");
        GameObject.Find("ScientificCenterPanel").SendMessage("ShowEffect", SendMessageOptions.DontRequireReceiver);
    }

    /// <summary>
    /// 解析碎片列表字符串
    /// </summary>
    /// <param name="mstr"></param>
    /// <returns></returns>
    private List<ChipInfo> AnalyseData(string mstr) 
    {
        List<ChipInfo> mList = new List<ChipInfo>();
        //320015-4;320017-30;320016-10      340013-1000
        string[] str = mstr.Split(';');
        
        foreach (string temp in str) 
        {
            Debug.Log("key:" + temp.Split('-')[0]);
            if(!mDic.ContainsKey(temp.Split('-')[0]))
            {
                if(XMLManager.Chip.GetChiplnfoById(temp.Split('-')[0]) != null)
                {
                    mList.Add(XMLManager.Chip.GetChiplnfoById(temp.Split('-')[0]));
                    mDic.Add(temp.Split('-')[0], temp.Split('-')[1]);
                }          
            }
        }

        foreach (ChipInfo info in mList) Debug.Log(info.ChipId);
        return mList;
    }

    public static Dictionary<string, string> GetChipCountDic() 
    {
        return mDic;   
    }
    /// <summary>
    ///发送获得碎片列表信息（请求） 
    /// </summary>
    public static void SendChipListReq() 
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_CHIPLIST_REQ, null);
    }
    /// <summary>
    /// 发送合成碎片的消息（请求）
    /// </summary>
    /// <param name="chipid"></param>
    /// <param name="composeNum"></param>
    public static void SendChipListReq(int chipid, int composeNum) 
    {
        ComposeChipReq req = new ComposeChipReq();
        req.setChipId(chipid);
        req.setComposeNum(composeNum);
        Debug.Log("chipid:" + chipid + "num:" + composeNum);
        Utility.SendNetPacket(MSGID_C2S.C2S_COMPOSECHIP_REQ, req);
    }

    #endregion
}
