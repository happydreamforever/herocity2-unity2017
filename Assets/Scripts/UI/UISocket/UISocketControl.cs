using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class UISocketControl : ControlBase, EventManager.EventProcessInterface
{
    public override void PostInit()
    {

    }

    public override void Update()
    {
        
    }
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {

    }
    public void OnCreateRoleError(MessageBody messageBody)
    {
        ResultResp resp = messageBody as ResultResp;
        RegisterControl control = GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>();
        control.SetRegisterDate(Global.Result.getErrorInfo(resp.getResult()));
    }
    /// <summary>
    /// GM命令
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnGMCommandResp(MessageBody messageBody)
    {
        GMCmdResp resp = messageBody as GMCmdResp;
        if (resp.getResult() == 1)
        {
            if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
                GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(resp.getCmd());
        }
    }
    /// <summary>
    /// 新手引导
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnGuideResp(MessageBody messageBody)
    {
        NewFishGuideResp resp = messageBody as NewFishGuideResp;
        //Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%             " + resp.getStep());
        if (resp.getStep() == -1)    //如果在该引导号下还没有进行过引导，则设置子引导号为1
            GuideStatic.GuideNo = "1";
        else
        {
            if (!GuideStatic.GuideNo.Equals(resp.getStep().ToString()))
                GUIManager.Instance.GetUIView(UIConfig.GuidePanel).GetComponent<GuideControl>().GuideIndex = 0;
            GuideStatic.GuideNo = resp.getStep().ToString();
        }
        if (GuideStatic.GuideNo != GuideStatic.GUIDE_COMPLETE)
        {
            GuideStatic.StartGuide();
        }
        Debug.Log("on guide resp:########################################################################################" + GuideStatic.GuideNo);
    }
    /// <summary>
    /// 购买体力返回
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnActionFullResp(MessageBody messageBody)
    {
        BuyActionResp resp = messageBody as BuyActionResp;
        if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
            GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("BuyActionContentRegist"));
        RoleInfo.action += resp.getBuyTimes() * XMLManager.baseInfo.GetBaseInfo().GetAction;
        RoleInfo.actionCount -= resp.getBuyTimes();

        EventManager.PostEvent(ObjectEvent.ROLE_RES_CHANGE, null);
    }

    /// <summary>
    /// 购买战斗勋章或行动力响应
    /// </summary>
    /// <param Name="messageBody"></param>
    public void BuyMFPointResp(MessageBody messageBody)
    {
        BuyMFPointResp response = messageBody as BuyMFPointResp;
        if (response != null)
        {
            if (response.getFlag() == 1)//fight
            {
                RoleInfo.fightValue = response.getAction();
                RoleInfo.fightCanBuyCount--;
                RoleInfo.diamondNum -= XMLManager.baseInfo.GetBaseInfo().BuyFightCostDiamond;
                EventManager.PostEvent(ObjectEvent.ROLE_RES_CHANGE, null);
                EventManager.PostEvent(ObjectEvent.FIGHTPOINT_RESUME, null);
            }
            else if (response.getFlag() == 2)
            {
                Debug.Log("BuyMFPointResp --- response.getFlag() = " + response.getFlag());
                RoleInfo.moveValue = response.getAction();
                RoleInfo.moveCanBuyCount--;
                RoleInfo.diamondNum -= XMLManager.baseInfo.GetBaseInfo().BuyMoveCostDiamond;
                EventManager.PostEvent(ObjectEvent.ROLE_RES_CHANGE, null);
                EventManager.PostEvent(ObjectEvent.MOVEPOINT_RESUME, null);

            }
        }
    }

    public void GetFightPointAwardResp(MessageBody messageBody)
    {
        VipCardInfo vipCard = XMLManager.VipCardInfo.GetVipCardById(RoleInfo.vipNo);
        if (vipCard != null)
        {
            RoleInfo.fightValue += vipCard.AddCombat;
        }
        RoleInfo.fightValue += XMLManager.baseInfo.GetBaseInfo().SpecialResumeFight;
        if (RoleInfo.fightValue > XMLManager.baseInfo.GetBaseInfo().MaxFightValue)
            RoleInfo.fightValue = XMLManager.baseInfo.GetBaseInfo().MaxFightValue;
        RoleInfo.FightFacadeState = 1;
        EventManager.PostEvent(ObjectEvent.FIGHTPOINT_RESUME, null);
    }

    /// <summary>
    /// 查询最新的战斗勋章和行动力点数
    /// </summary>
    /// <param Name="messageBody"></param>
    public void QueryMFPointResp(MessageBody messageBody)
    {
        QueryMFPointResp response = messageBody as QueryMFPointResp;
        if (response != null)
        {
            string[] splitStr = response.getAction().Split(':');//fightAction:moveAction
            Debug.Log("QueryMFPointResp, splitStr.length = " + splitStr.Length);
            int tmpValue;
            //if (splitStr.Length != 2)
            //    return;
            bool fightValueChange =false;
            if (int.TryParse(splitStr[0], out tmpValue))
            {
                
                fightValueChange = (RoleInfo.fightValue != tmpValue);
                Debug.Log("RoleInfo.fightValue = " + RoleInfo.fightValue + ",tmpValue = " + tmpValue + ",  fightValueChange = " + fightValueChange);
                RoleInfo.fightValue = tmpValue;
                EventManager.PostEvent(ObjectEvent.FIGHTPOINT_RESUME, null);
            }
            if (splitStr.Length >= 2)
            {
                if (int.TryParse(splitStr[1], out tmpValue))
                {
                    RoleInfo.moveValue = tmpValue;
                    EventManager.PostEvent(ObjectEvent.MOVEPOINT_RESUME, null);
                }
            }
            //设置战斗勋章事件状态
            //Debug.Log("~~~~~~~~~~~~~~@@@@@@@@@@@@@@@@@@@ response.getFlag() = " + response.getFlag());
            RoleInfo.FightFacadeState = response.getFlag() == 0 ? 2 : 1;
            //这里基本就是开启定时奖励可领取的闪烁提示
            //if (response.getFlag() == 0)
                EventManager.SendEvent(ObjectEvent.FIGHTPOINT_REAWARD, null);

            LoopTimerAttach[] attaches = GameObject.Find("GameInit").GetComponents<LoopTimerAttach>();
            //if (attaches.Length < 2)
            //    return;

            //if (!fightValueChange)
            //    return;
            RoleInfo.lastSynchroMF = Time.realtimeSinceStartup - response.getFightValueResumeElapseTime();
            //战斗勋章自动回复协同
            //Debug.Log("这里这么可能跑得到？！！");
            Debug.Log("response.getFightValueResumeElapseTime() = " + response.getFightValueResumeElapseTime());
            LoopTimer.ResetRun(XMLManager.baseInfo.GetBaseInfo().ResumeFight * 60, "FightValue", () =>
            {
                if (RoleInfo.fightValue < XMLManager.baseInfo.GetBaseInfo().MaxFightValue)
                {
                    RoleInfo.fightValue++;
                    EventManager.PostEvent(ObjectEvent.FIGHTPOINT_RESUME, null);
                }
            }, XMLManager.baseInfo.GetBaseInfo().ResumeFight * 60 - response.getFightValueResumeElapseTime());
            //11.19屏蔽
            ////行动力，每分钟回复指定的点数
            //LoopTimer.ResetRun(60, attaches[1], () =>
            //{
            //    RoleInfo.moveValue += XMLManager.baseInfo.GetBaseInfo().ResumeMove;
            //    if (RoleInfo.moveValue > XMLManager.baseInfo.GetBaseInfo().MaxMoveValue)
            //        RoleInfo.moveValue = XMLManager.baseInfo.GetBaseInfo().MaxMoveValue;
            //    EventManager.PostEvent(ObjectEvent.MOVEPOINT_RESUME, null);
            //});
        }
    }

    /// <summary>
    /// 接受排行榜消息
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnTopTenzResp(MessageBody messageBody)
    {
        ToptenzResp resp = messageBody as ToptenzResp;
        if (resp != null)
        {
            if (GUIManager.Instance.GetUIView(UIConfig.RankingPanel) == null)
                GUIManager.Instance.AddUIView(UIConfig.RankingPanel);
            AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
            int type = resp.getRankType();
            RankingInfo info = new RankingInfo();
            info.MyRank = resp.getMyRank();
            info.MyFight = resp.getMyFight();
            info.MyTendency = resp.getMyTendency();
            info.MyLeague = resp.getMyLeague();
            info.Count = resp.getCount();
            List<RoleTitleInfo> list = new List<RoleTitleInfo>();
            if (resp.getList() != null && resp.getList().Count > 0)
            {
                foreach (RoleTitleInfo title in resp.getList())
                {
                    list.Add(title);
                }
            }
            info.MyList = list;
            GUIManager.Instance.GetUIView(UIConfig.RankingPanel).GetComponent<NewRankingControl>().SetRankingData(type, info);
        }
    }

    public void BackpackFullAutoPush(MessageBody messageBody)
    {
        CityUIControl.IS_BACKPACK_FULL = true;
        if (GUIManager.Instance.GetUIView(UIConfig.CityPanel) != null)
        {
            GUIManager.Instance.GetUIView(UIConfig.CityPanel).GetComponent<CityUIControl>().UpdateBackpackIcon();
        }
    }

    public void OnMailNotifyResp(MessageBody messageBody)
    {
        EventNotifyResp resp = messageBody as EventNotifyResp;
        if (resp.getCategory() == 1)//有新邮件
        {
            CityUIControl.IS_HAS_NEW_MAIL = true;
        }
        else if (resp.getCategory() == 2)//重置体力值
        {
            RoleInfo.actionCount = XMLManager.baseInfo.GetBaseInfo().ActionTime;
            RoleInfo.fightCanBuyCount = XMLManager.baseInfo.GetBaseInfo().CanBuyFightCount;
            RoleInfo.moveCanBuyCount = XMLManager.baseInfo.GetBaseInfo().CanBuyMoveCount;
            if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) != null)
                GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("RoleActionReset"));
        }
        else if (resp.getCategory() == 3)//体力值已满
        {
            //if (GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) != null)
            //    GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
            //GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
            //GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>().SetDialogBoxContent(UITextConfig.Instance.GetUIText("RoleActionFull"));
            //UnityTimer.Start(GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>(), 3.0f, delegate
            //{
            //    if (GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) != null)
            //        GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
            //});
            /////将本地的战斗勋章设置为最大数值（xml表，后可能会成为变动值）
            //RoleInfo.fightValue = XMLManager.baseInfo.GetBaseInfo().MaxFightValue;
        }
        else if (resp.getCategory() == 4)//移动值已满
        {
            if (GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) != null)
                GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
            GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
            GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>().SetDialogBoxContent(UITextConfig.Instance.GetUIText("RoleActionFull"));
            UnityTimer.Start(GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>(), 3.0f, delegate
            {
                if (GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) != null)
                    GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
            });
            ///将本地的行动点数设置为最大数值（xml表，后可能会成为变动值）
            RoleInfo.moveValue = XMLManager.baseInfo.GetBaseInfo().MaxMoveValue;
        }
        if (GUIManager.Instance.GetUIView(UIConfig.CityPanel) != null)
        {
            GUIManager.Instance.GetUIView(UIConfig.CityPanel).GetComponent<CityUIControl>().UpdateMailIcon();
        }
    }
    public void OnMailNewResp(MessageBody messageBody)
    {
        MailTransferInfo resp = messageBody as MailTransferInfo;
        if (GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel) != null)
        {
            GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel).GetComponent<MailBoxControl>().AddMailData(resp);
        }
    }
    /// <summary>
    /// 初始化邮件
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnMailListResp(MessageBody messageBody)
    {
        Debug.Log("OnMailListResp=====");
        //if (GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel) != null)
        //    GUIManager.Instance.RemoveUIView(UIConfig.MailBoxPanel);
        //else
        //{
            if(GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel) == null)
                 GUIManager.Instance.AddUIView(UIConfig.MailBoxPanel);


            MailListResp resp = messageBody as MailListResp;
            int count = resp.getCount();
            if (count > 490)
            {
                if (GUIManager.Instance.GetUIView(UIConfig.NotificationPlanel) == null)
                    GUIManager.Instance.AddUIView(UIConfig.NotificationPlanel);
                GUIManager.Instance.GetUIView(UIConfig.NotificationPlanel).GetComponent<NotificationCanvas_Control>().setGMMsg(UITextConfig.Instance.GetUIText("MailBoxMailNotice"));
            }
            ArrayList list = resp.getList();
            Dictionary<int, MailBoxInfo> Maillist = new Dictionary<int, MailBoxInfo>();
            //list.Sort(CompareMailBoxInfo);
            List<MailTransferInfo> listMail = new List<MailTransferInfo>();
            if (list != null && list.Count > 0)
            {
                foreach (MailTransferInfo req in list)
                {
                    listMail.Add(req);
                }
                if (listMail.Count > 0)
                    listMail.Sort(CompareMailBoxInfo);

                foreach (MailTransferInfo req in listMail)
                {
                    MailBoxInfo info = new MailBoxInfo();
                    info.SeqId = req.getSeqId();
                    info.MailType = req.getMailType();
                    info.SendRoleName = req.getSendRoleName();
                    if (info.MailType == 2)//系统邮件
                    {
                        info.SendRoleName = UITextConfig.Instance.GetUIText("MailSystemContent");//邮件标题重新赋值
                        string tmp = req.getMailContext();//解析邮件内容
                        string mailKey = tmp.Split(':')[0];
                     
                        string mailContent = UITextConfig.Instance.GetUIText(mailKey);
                        if (!mailContent.Equals(""))
                        {
                            string mailValue = "";
                            if (mailKey.StartsWith("CASTLEBATTLE"))
                            {
                                mailValue = tmp.Substring(mailKey.Length + 1);
                            }
                            else
                            {
                                mailValue = tmp.Substring(mailKey.Length - 1);//截取key后的值
                            }

                            info.MailContext = StrUtil.FormatStringByIndex(mailContent, mailValue.Split(','));
                            Debug.Log(info.MailContext);
                       
                        }
                        else
                        {
                            info.MailContext = req.getMailContext();
                        }
                    }
                    else//玩家发的邮件
                    {
                        info.MailContext = req.getMailContext();
                    }
                    info.MailFlag = req.getMailFlag();
                    info.MailAtt = req.getMailAtt();
                    info.MailReserve = req.getMailReserve();
                    info.MailTime = req.getMailTime();
                    Maillist.Add(info.SeqId, info);
                }
            }
            MailBoxControl control = GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel).GetComponent<MailBoxControl>();
            if (control != null)
                control.InitMailData(count, Maillist);
        //}
    }

    private static int CompareMailBoxInfo(MailTransferInfo info1, MailTransferInfo info2)
    {
        if (info1 == null || info2 == null)
            return 0;
        if (info1.getMailFlag() == 1 && info2.getMailFlag() == 2)
            return 1;
        else if (info2.getMailFlag() == 1 && info1.getMailFlag() == 2)
            return -1;
        else
            return -1;
        return 0;
    }
    /// <summary>
    /// 读邮件
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnMailReadResp(MessageBody messageBody)
    {
        MailReadResp resp = messageBody as MailReadResp;
        if (resp.getResult() == 1)
        {
            if (GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel) != null)
                GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel).GetComponent<MailBoxControl>().SetMailFlag(4);
        }
        //暂时是读取成功就刷新界面
        //MailListReq req = new MailListReq();
        //ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_MAIL_LIST_REQ, req);//发送请求事件
    }
    /// <summary>
    /// 删除邮件
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnMailDeleteResp(MessageBody messageBody)
    {
        MailDeleteResp resp = messageBody as MailDeleteResp;
        if (resp.getResult() == 1)
        {
            if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
                GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("MailBoxWriteMailDeleteMailRegistor"));


            string mailId = resp.getSeqIds();
            if (GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel) != null)
            {
                GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel).GetComponent<MailBoxControl>().DeleteMailData(int.Parse(mailId));
            }
        }
        else
        {
            
        }
        //if (GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel) != null)
        //{
        //    MailListReq req = new MailListReq();
        //    ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_MAIL_LIST_REQ, req);//发送请求事件
        //}
    }
    /// <summary>
    /// 接取附件
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnMailAttachmentResp(MessageBody messageBody)
    {
        MailAttachmentGetResp resp = messageBody as MailAttachmentGetResp;
        if (resp.getResult() == 1)
        {
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_shouyoujian);
            if (GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel) != null)
            {
                GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel).GetComponent<MailBoxControl>().SetAssBtnActive(false);
                if (resp.getResult() == 1)
                {
                    if (GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel) != null)
                        GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel).GetComponent<MailBoxControl>().SetMailFlag(3);
                }
            } 
        }
    }

    /// <summary>
    /// 收获资源返回
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnRoleFreshResp(MessageBody messageBody)
    {
        HarvestInfoResp resp = messageBody as HarvestInfoResp;
        if (resp != null && GUIManager.Instance.GetUIView(UIConfig.KnightPanel) != null)
        { 
            KnightControl control = GUIManager.Instance.GetUIView(UIConfig.KnightPanel).GetComponent<KnightControl>();
            if (control != null)
                control.InitHarvestInfo(resp.getGold(), resp.getWood(), resp.getRock(), resp.getCrystal(), resp.getRestTime(), resp.getMaterails(), resp.getDiamond(), resp.getIsForce());
        }
    }
    /// <summary>
    /// 发送邮件
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnSendMailResp(MessageBody messageBody)
    {
        MailSendResp resp = messageBody as MailSendResp;
        if (resp.getResult() == 1)
        {
            if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
                GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("MailBoxWriteMailSendMailErrorRegistor"));
        }
    }
    /// <summary>
    /// 初始化爵位面板
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnTitleInfoResp(MessageBody messageBody)
    {
        Debug.Log("OnTitleInfoResp");
        GetTitleInfoResp resp = messageBody as GetTitleInfoResp;
        string viceName = resp.getViceName() == null ? "" : resp.getViceName();
        int viceHeroId = resp.getViceHeroId() == null ? 1 : resp.getViceHeroId();
        string prouducePerMin = resp.getProducePerMin() == null ? "" : resp.getProducePerMin();
        string produceResource = resp.getProduceResource() == null ? "" : resp.getProduceResource();
        long lastTime = resp.getLastTime() == null ? 1 : resp.getLastTime();
        int flag = resp.getFlag() == null ? 0 : resp.getFlag();
        int restExp = resp.getRestExp() == null ? 0 : resp.getRestExp();
        RoleInfo.knightLastTimer = lastTime;


        EventManager.PostEvent(ObjectEvent.KNIGHT_LAST_TIMER_RESOURCES, null);
        if (resp != null && GUIManager.Instance.GetUIView(UIConfig.KnightPanel) != null)
        {
            KnightControl control = GUIManager.Instance.GetUIView(UIConfig.KnightPanel).GetComponent<KnightControl>();  
            if (control != null)
                control.InitTitleInfo(viceName, viceHeroId, prouducePerMin, produceResource, lastTime, restExp, resp.getForceDiamondCost());
        }
    }
    /// <summary>
    /// 刷新动态资源的response(响应)
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnRefreshDynamicinfoResp(MessageBody messageBody)
    {
        Debug.Log("OnRefreshDynamicinfoResp");
        RefreshDynamicInfoResp resp = messageBody as RefreshDynamicInfoResp;
        if (resp != null && GUIManager.Instance.GetUIView(UIConfig.KnightPanel) != null)
        { 
            KnightControl control = GUIManager.Instance.GetUIView(UIConfig.KnightPanel).GetComponent<KnightControl>();
            if (control != null)
                control.InitRefreshDynamicInfo(resp.getProduceResource(), resp.getLastTime());
        }
    }
    /// <summary>
    /// 爵位升级响应
    /// </summary>
    /// <param Name="messageBody"></param>
    public void OnRoleUpGradeResp(MessageBody messageBody)
    {
        RoleUpgradeResp resp = messageBody as RoleUpgradeResp;
        if (RoleInfo.title == resp.getTitle())
            return;
        DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.Kinght;
        DelayTimeTipsData.KinghtUpLevel = resp.getTitle();
        RoleInfo.title = resp.getTitle();
        EventManager.PostEvent(ObjectEvent.ROLE_RES_CHANGE, null);
        Debug.Log("server to client grade role up:" + RoleInfo.title);
        if(GUIManager.Instance.GetUIView(UIConfig.DelayTimeTipsPanel) != null)
            GUIManager.Instance.GetUIView(UIConfig.DelayTimeTipsPanel).GetComponent<DelayTimeTipsControl>().SetPanel();
        MissionListManager.Update4LevelUp(RoleInfo.title, resp.getTitle());
        //增加礼包按钮显示
        if (string.Compare(Application.loadedLevelName, "3_GameCity") == 0 && (RoleInfo.title % 5 == 0))
        {
            GUIManager.Instance.GetUIView(UIConfig.CityPanel).GetComponent<CityUIControl>().UpdateGiftBtn();
        } 
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param Name="flag">1 - fightPoint, 2 - movePoint </param>
    public static void ShowBuyMFPointDialogBox(int flag)
    {
        bool canBuy = false;
        DialogBoxControl dialog = GUIManager.Instance.AddAndGetUIViewComponent<DialogBoxControl>(UIConfig.DialogBoxPanel);
        string content = "";
        string comment = "";
        BuyMFPointReq requset = new BuyMFPointReq();
        if(flag == 2)
        {
            requset.setFlag(2);
            content = StrUtil.FormatStringByIndex(Global.Text.GetText("Question_EnsureBuyMovePoint"), "[FFA800]" + XMLManager.baseInfo.GetBaseInfo().BuyMoveCostDiamond.ToString() + "[-]", "[FFA800]" + XMLManager.baseInfo.GetBaseInfo().BuyMoveGetNum.ToString() + "[-]", "[FFA800]" + RoleInfo.moveCanBuyCount.ToString()) + "[-]";
            //CountDown.Time time = new CountDown.Time((int)((XMLManager.baseInfo.GetBaseInfo().MaxMoveValue - RoleInfo.moveValue) / (float)XMLManager.baseInfo.GetBaseInfo().ResumeMove * 60));
            int time = Mathf.CeilToInt((XMLManager.baseInfo.GetBaseInfo().MaxMoveValue - RoleInfo.moveValue) / (float)XMLManager.baseInfo.GetBaseInfo().ResumeMove) * 60;
            time -= (int)(Time.realtimeSinceStartup - RoleInfo.lastSynchroMF) % 60;
            comment = StrUtil.FormatStringByIndex(Global.Text.GetText("Prompt_BuyMovePointTip"), "[FFA800]" + XMLManager.baseInfo.GetBaseInfo().ResumeMove.ToString() + "[-]", "<countTime>" + time + @"<\countTime>");//"[FFA800]" + time.PrintTime() + "[-]");
            if (RoleInfo.moveCanBuyCount > 0)
                canBuy = true;
        }
        else if (flag == 1)
        {
            requset.setFlag(1);
            content = StrUtil.FormatStringByIndex(Global.Text.GetText("Question_EnsureBuyFightPoint"), "[FFA800]" + XMLManager.baseInfo.GetBaseInfo().BuyFightCostDiamond.ToString() + "[-]", "[FFA800]" + XMLManager.baseInfo.GetBaseInfo().BuyFightGetNum.ToString() + "[-]", "[FFA800]" + RoleInfo.fightCanBuyCount.ToString()) + "[-]";
            //CountDown.Time time = new CountDown.Time((XMLManager.baseInfo.GetBaseInfo().MaxFightValue - RoleInfo.fightValue) * XMLManager.baseInfo.GetBaseInfo().ResumeFight * 60);
            int time = (XMLManager.baseInfo.GetBaseInfo().MaxFightValue - RoleInfo.fightValue) * XMLManager.baseInfo.GetBaseInfo().ResumeFight * 60;
            time -= (int)(Time.realtimeSinceStartup - RoleInfo.lastSynchroMF) % (XMLManager.baseInfo.GetBaseInfo().ResumeFight * 60);
            comment = StrUtil.FormatStringByIndex(Global.Text.GetText("Prompt_BuyFightPointTip"), "[FFA800]" + XMLManager.baseInfo.GetBaseInfo().ConsumeFight.ToString() + "[-]", "[FFA800]" + XMLManager.baseInfo.GetBaseInfo().ResumeFight.ToString() + "[-]", "<countTime>" + time + @"<\countTime>");//"[FFA800]" + time.PrintTime() + "[-]");
            if (RoleInfo.fightCanBuyCount > 0)
                canBuy = true;
        }
        //dialog.SetDialogBoxContentStyle(20, UILabel.Effect.Outline);
        dialog.SetDialogBoxContent(content);
        dialog.AddExtraContent(comment);
        dialog.ShowButton(true);
        if (canBuy)
            dialog.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, (GameObject go) => Utility.SendNetPacket(MSGID_C2S.C2S_BUY_MFPOINT_REQ, requset));
        else
            dialog.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, (GameObject go) =>
            {
                if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
                    GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
                GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("Prompt_NotEnoughBuyTime"));
            });
    }

    /// <summary>
    /// 显示行动力，战斗勋章奖励领取窗口
    /// </summary>
    /// <param Name="flag">1 - fightPoint, 2 - movePoint </param>
    public static void ShowMFPointAwardDialogBox(int flag = 1)
    {
        DialogBoxControl dialog = GUIManager.Instance.AddAndGetUIViewComponent<DialogBoxControl>(UIConfig.DialogBoxPanel);
        string content = "";
        int resumePoints = XMLManager.baseInfo.GetBaseInfo().SpecialResumeFight;
        if (XMLManager.VipCardInfo.GetVipCardById(RoleInfo.vipNo) != null)
            resumePoints += XMLManager.VipCardInfo.GetVipCardById(RoleInfo.vipNo).AddCombat;
        if (flag == 1)
        {
            content = StrUtil.FormatStringByIndex(Global.Text.GetText("Question_EnsureGetFightPointAward"), "[FFA800]" + resumePoints.ToString() + "[-]");
        }
        dialog.SetDialogBoxContent(content);
        dialog.AddExtraContent(StrUtil.FormatStringByIndex(Global.Text.GetText("Prompt_FightPointAwardTip"), "[FFA800]" + XMLManager.baseInfo.GetBaseInfo().SpecialRFTime0.ToString() + "[-]", "[FFA800]" + XMLManager.baseInfo.GetBaseInfo().SpecialRFTime1.ToString() + "[-]", "[FFA800]" + resumePoints.ToString() + "[-]"));
        dialog.ShowButton(true);
        dialog.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, (GameObject go) => Utility.SendNetPacket(MSGID_C2S.C2S_GET_FIGHTPOINT_AWARD_REQ, null));
        
    }
}
