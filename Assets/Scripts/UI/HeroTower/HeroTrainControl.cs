using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class HeroTrainControl : MonoBehaviour {

    public enum AltarType
    {
        Low = 0,
        Mid = 1,
        High = 2,
        None = 3
    }

    public enum AltarState
    {
        ToTrain = 0,
        Trainning = 1,
        NotOpen = 2
    }

    public struct AltarCell
    {
        public BaseInfo.AltarInfo altarInfo;
        public UILabel desc;
        public GameObject button;
        public UILabel buttonStr;
        public UILabel consume;
        public UISprite consumeIcon;
        public UISprite background;
        public UISprite vipNotOpenBg;
        public UISprite vipNotOpenTextBg;
    }

    public struct TrainShow
    {
        public GameObject elementParent;
        public Vector3 originPosition;
        public UILabel trainning;
        public CountDown timeCount;
        public int exp;
        public UILabel expGain;
        public GameObject accelerateBtn;
        public GameObject interruptBtn;
    }

    public UILabel statistics;
    public GameObject addButton;
    public UILabel heroName;
    public UILabel heroLevel;
    public UILabel heroRace;
    public UILabel heroStatus;
    public TrainShow trainShow = new TrainShow();
    public const int altarCellWidth = 200;
    public AltarCell[] altarCells = new AltarCell[3];

    private HeroCurInfo selectedHero = null;

    public HeroCurInfo SelectedHero
    {
        get
        {
            return this.selectedHero;
        }
    }
    private int trainningNum = 0;
	// Use this for initialization
	void Start () {
        if (!statistics)
            statistics = transform.Find("StatisticsLabel").GetComponent<UILabel>();
        if (!addButton)
            addButton = transform.Find("AddButton").gameObject;
        if (!heroName)
            heroName = transform.Find("HeroInfo/NameLabel").GetComponent<UILabel>();
        if (!heroLevel)
            heroLevel = transform.Find("HeroInfo/LevelLabel").GetComponent<UILabel>();
        if (!heroRace)
            heroRace = transform.Find("HeroInfo/RaceLabel").GetComponent<UILabel>();
        if (!heroStatus)
            heroStatus = transform.Find("HeroInfo/StatusLabel").GetComponent<UILabel>();
        statistics.text = "0/" + RoleInfo.trainNum;
        altarCells[0].altarInfo = XMLManager.baseInfo.GetBaseInfo().LowAltar;
        altarCells[1].altarInfo = XMLManager.baseInfo.GetBaseInfo().MidAltar;
        altarCells[2].altarInfo = XMLManager.baseInfo.GetBaseInfo().HighAltar;

        for (int i = 0; i < 3; i++)
        {
            string typeStr = ((AltarType)i).ToString();
            altarCells[i].desc = transform.Find("Altar" + typeStr + "/Desc").GetComponent<UILabel>();
            altarCells[i].button = transform.Find("Altar" + typeStr + "/Button").gameObject;
            altarCells[i].buttonStr = transform.Find("Altar" + typeStr + "/Button").GetComponentInChildren<UILabel>();
            altarCells[i].consume = transform.Find("Altar" + typeStr + "/Consume").GetComponent<UILabel>();
            altarCells[i].consumeIcon = transform.Find("Altar" + typeStr + "/Icon").GetComponent<UISprite>();
            altarCells[i].background = transform.Find("Altar" + typeStr + "/Background").GetComponent<UISprite>();
            if (i != 0)
            {
                altarCells[i].vipNotOpenBg = transform.Find("Altar" + typeStr + "/NoVIPBg").GetComponent<UISprite>();
                //altarCells[i].vipNotOpenTextBg = transform.FindChild("Altar" + typeStr + "/VIPOpen").GetComponent<UISprite>();
            }
            altarCells[i].vipNotOpenTextBg = transform.Find("Altar" + typeStr + "/VIPOpen").GetComponent<UISprite>();
            string desc = UITextConfig.Instance.GetUIText(typeStr + "AltarDesc").Replace("{time}", altarCells[i].altarInfo.trainTime.ToString());
            altarCells[i].desc.text = desc;
            altarCells[i].consume.text = altarCells[i].altarInfo.trainConsume.ToString();
        }

        trainShow.elementParent = transform.Find("TrainShow").gameObject;
        trainShow.originPosition = trainShow.elementParent.transform.localPosition;
        trainShow.trainning = transform.Find("TrainShow/TrainningLabel").GetComponent<UILabel>();
        trainShow.timeCount = transform.Find("TrainShow/TimeCountLabel").GetComponent<CountDown>();
        trainShow.expGain = transform.Find("TrainShow/ExpGainLabel").GetComponent<UILabel>();
        trainShow.accelerateBtn = transform.Find("TrainShow/AccelerateBtn").gameObject;
        trainShow.interruptBtn = transform.Find("TrainShow/InterruptBtn").gameObject;
        trainShow.elementParent.SetActive(false);
        //注册事件
        UIEventListener.Get(addButton).onClick = (GameObject go) => ShowDialog(Global.Text.GetText("Question_AddSeat").Replace("{diamond}", XMLManager.baseInfo.GetBaseInfo().AddSeatConsume.ToString()), (GameObject goo) => AppendSeatReq());
	}

    /// <summary>
    /// 设置英雄基本属性显示，其中“状态”还会受接受消息影响
    /// </summary>
    /// <param name="hci"></param>
    public void SetHeroInfo(HeroCurInfo hci)
    {
        heroName.text = hci.ColoredName;
        heroLevel.text = hci.Level.ToString();
        heroRace.text = hci.Race;
        //保存当前显示英雄，以备后面请求时所用
        this.selectedHero = hci;
        if(hci.Status == 1)
            heroStatus.text = UITextConfig.Instance.GetUIText("DisTrainnable");
        else
            heroStatus.text = UITextConfig.Instance.GetUIText("Trainnable");
    }

    /// <summary>
    /// 设置祭坛基本显示（不包括倒计时和中断部分）
    /// </summary>
    /// <param name="altar">低级，中级，高级</param>
    /// <param name="state">正在训练，可用训练，未开启</param>
    /// <param name="isTrainning">当前英雄是否正在训练（可能在其他祭坛）</param>
    private void AltarBaseSet(AltarType altar,  AltarState state, bool isTrainning)
    {
        string typeStr = altar.ToString();
        switch (state)
        {
            case AltarState.ToTrain:
                string desc = UITextConfig.Instance.GetUIText(typeStr + "AltarDesc").Replace("{time}", altarCells[(int)altar].altarInfo.trainTime.ToString());
                altarCells[(int)altar].desc.text = desc;
                altarCells[(int)altar].button.SetActive(true);
                altarCells[(int)altar].button.GetComponent<UIImageButton>().isEnabled = !isTrainning;
                if (!isTrainning)
                {
                    //设置按钮代理事件：开始训练请求
                    UIEventListener.Get(altarCells[(int)altar].button).onClick = (GameObject go) =>{
                        BeginTrain(altar);
                    };
                }
                if (altarCells[(int)altar].consumeIcon.enabled == false)
                    altarCells[(int)altar].consumeIcon.enabled = true;
                if (altarCells[(int)altar].consume.enabled == false)
                    altarCells[(int)altar].consume.enabled = true;
                altarCells[(int)altar].background.color = Color.white;
                break;
            case AltarState.Trainning:
            case AltarState.NotOpen:
                
                altarCells[(int)altar].button.SetActive(false);
                if (altarCells[(int)altar].consumeIcon.enabled == true)
                    altarCells[(int)altar].consumeIcon.enabled = false;
                if (altarCells[(int)altar].consume.enabled == true)
                    altarCells[(int)altar].consume.enabled = false;
                if (state == AltarState.NotOpen)
                {
                    altarCells[(int)altar].desc.text = UITextConfig.Instance.GetUIText("AltarOpen");
                    altarCells[(int)altar].background.color = Color.black;
                }
                else
                {
                    altarCells[(int)altar].desc.text = "";
                    altarCells[(int)altar].background.color = Color.white;
                }
                break;
            default:
                break;
        }
        altarCells[(int)altar].vipNotOpenTextBg.enabled = (state != AltarState.Trainning);

        SetVIPOpenBackground(altar, state != AltarState.NotOpen);
    }

    private void SetVIPOpenBackground(AltarType altar, bool isVIP)
    {
        if (altar == AltarType.Low || altar == AltarType.None)
            return;
        altarCells[(int)altar].vipNotOpenBg.enabled = !isVIP;
        //altarCells[(int)altar].vipNotOpenTextBg.enabled = !isVIP;
    }

    /// <summary>
    /// 开始训练按钮不同情况下弹窗以及事件注册
    /// </summary>
    /// <param name="altar">选择的祭坛类型：低级，中级，高级</param>
    private void BeginTrain(AltarType altar)
    {
        //金币或钻石是否足够
        switch (altar)
        {
            case AltarType.Low:
                if (RoleInfo.goldCost < altarCells[0].altarInfo.trainConsume)
                {
                    ShowDialog(Global.Text.GetText("Prompt_CoinNotEnough"), null);
                    return;
                }
                break;
            case AltarType.Mid:
                if (RoleInfo.goldCost < altarCells[1].altarInfo.trainConsume)
                {
                    ShowDialog(Global.Text.GetText("Prompt_CoinNotEnough"), null);
                    return;
                }
                break;
            case AltarType.High:
                if (RoleInfo.diamondNum < altarCells[2].altarInfo.trainConsume)
                {
                    ShowDialog(Global.Text.GetText("Prompt_JewelNotEnough"), null);
                    return;
                }
                break;
            case AltarType.None:
                break;
            default:
                break;
        }
        //训练位已满 TODO总量从玩家信息获取
        if (trainningNum > 10)
        {
            ShowDialog(Global.Text.GetText("Question_AddSeat"), (GameObject go) => { AppendSeatReq(); });
            return;
        }
        //是否已出战
        if (selectedHero.Status == 1)
        {
            ShowDialog(Global.Text.GetText("Prompt_CanntTrain"), null);
            return;
        }
        ShowDialog(Global.Text.GetText("Question_EnsureTrain").Replace("{time}", altarCells[(int)altar].altarInfo.trainTime.ToString()), (GameObject go) => { BeginTrainReq(altar); });
    }


    public void SetStatusAndSeat(bool isTrainning, int seat)
    {
        if (isTrainning)
            heroStatus.text = UITextConfig.Instance.GetUIText("Trainning");
        else
        {
            if (selectedHero.Status == 1)
                heroStatus.text = UITextConfig.Instance.GetUIText("DisTrainnable");
            else
                heroStatus.text = UITextConfig.Instance.GetUIText("Trainnable");
        }
        trainningNum = seat;
        statistics.text = trainningNum + "/" + RoleInfo.trainNum;
    }

    public void UpdateSeat()
    {
        statistics.text = trainningNum + "/" + RoleInfo.trainNum;
    }
    /// <summary>
    /// 该函数设置了英雄祭坛的显示和定义了按钮的显示、委托事件等，以及倒计时、获得经验值的显示
    /// </summary>
    /// <param name="TrainningAltar">当前英雄训练所在祭坛</param>
    /// <param name="countTime">服务端传递过来的剩余倒计时时间</param>
    public void SetAltarCells(AltarType trainningAltar, int countTime)
    {
        //设置倒计时模块
        if (trainningAltar != AltarType.None && countTime > 0)
        {
            trainShow.elementParent.SetActive(true);
            trainShow.elementParent.transform.localPosition = trainShow.originPosition + new Vector3((int)trainningAltar * altarCellWidth, 0, 0);
            trainShow.exp = (altarCells[(int)trainningAltar].altarInfo.trainTime * 60 - Mathf.CeilToInt((float)countTime / 60)) * XMLManager.Titles.GetTitleInfo(RoleInfo.title).TitleNum5;
            trainShow.expGain.text = trainShow.exp.ToString();
            trainShow.timeCount.countFinished = new CountDown.CountFinished(CountComplete);
            trainShow.timeCount.periodCycleEvent = new CountDown.PeriodCycleEvent(LoopEvent);
            trainShow.timeCount.PeriodIntervalSecond = 60;
            trainShow.timeCount.StartCount(countTime);

            int i = 0;
            LoopTimer.Run(0.5f, trainShow.trainning, () =>
            {
                if (i > 3)
                    i = 0;
                trainShow.trainning.text = UITextConfig.Instance.GetUIText("Trainning") + new string('.', i++);
            });

            UIEventListener.Get(trainShow.interruptBtn).onClick = (GameObject go) =>
            {
                ShowDialog(Global.Text.GetText("Question_InterruptTrain"), (GameObject goo) => InterruptTrainReq(trainningAltar));
            };
            UIEventListener.Get(trainShow.accelerateBtn).onClick = (GameObject go) =>
            {
                ShowDialog(Global.Text.GetText("Question_QuickTrain").Replace("{diamond}", altarCells[(int)trainningAltar].altarInfo.quickConsume.ToString()), (GameObject goo) => QuickFinishReq(trainningAltar));
            };
        }
        else
        {
            trainShow.elementParent.SetActive(false);
        }
        //分别设置三个祭坛的基本显示
        List<int> indexArray = new List<int>(new int[]{0, 1, 2});
        bool isTrainning = false;
        switch (trainningAltar)
        {
            case AltarType.Low:
            case AltarType.Mid:
            case AltarType.High:
                AltarBaseSet(trainningAltar, AltarState.Trainning, true);
                indexArray.Remove((int)trainningAltar);
                isTrainning = true;
                break;
            default:
                break;
        }
        //VIP开启判断
        bool midNotOpen = false;
        if (midNotOpen)
        {
            AltarBaseSet(AltarType.Mid, AltarState.NotOpen, isTrainning);
            indexArray.Remove((int)AltarType.Mid);
        }
        bool highNotOpen = false;
        if (highNotOpen)
        {
            AltarBaseSet(AltarType.High, AltarState.NotOpen, isTrainning);
            indexArray.Remove((int)AltarType.High);
        }
        foreach (int i in indexArray)
            AltarBaseSet((AltarType)i, AltarState.ToTrain, isTrainning);

    }

    private void CountComplete()
    {
        //发送刷新请求
        TrainInfoReq(selectedHero.ID);
    }

    private void LoopEvent()
    {
        trainShow.exp += XMLManager.Titles.GetTitleInfo(RoleInfo.title).TitleNum5;
        trainShow.expGain.text = trainShow.exp.ToString();
    }

    private void ShowDialog(string content, UIEventListener.VoidDelegate ensureFunc)
    {
        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
        DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        dbc.SetDialogBoxContent(content);
        dbc.ShowButton(true);
        if(ensureFunc != null)
            dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, ensureFunc);
    }

    private void BeginTrainReq(AltarType altar)
    {
        if (selectedHero != null)
        {
            StartTrainReq request = new StartTrainReq();
            request.setAltar((int)altar + 1);
            request.setHeroId(selectedHero.ID);
            Utility.SendNetPacket(MSGID_C2S.C2S_HERO_STARTTRAIN_REQ, request);
        }
    }

    private void InterruptTrainReq(AltarType altar)
    {
        if (selectedHero != null)
        {
            InterruptTrainingReq request = new InterruptTrainingReq();
            request.setAltar((int)altar + 1);
            request.setHeroId(selectedHero.ID);
            Utility.SendNetPacket(MSGID_C2S.C2S_HERO_INTERRUPTTRAIN_REQ, request);
        }
    }

    private void QuickFinishReq(AltarType altar)
    {
        if (selectedHero != null)
        {
            ImmediatelyTrainFinishReq request = new ImmediatelyTrainFinishReq();
            request.setAltar((int)altar + 1);
            request.setHeroId(selectedHero.ID);
            Utility.SendNetPacket(MSGID_C2S.C2S_HERO_IMMEDIATETRAINFINISH_REQ, request);
        }
    }


    public void TrainInfoReq(int heroId)
    {
        HeroTrainingReq request = new HeroTrainingReq();
        request.setHeroId(heroId);
        Utility.SendNetPacket(MSGID_C2S.C2S_HERO_TRAININFO_REQ, request);
    }

    private void AppendSeatReq()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_HERO_ADDTRAINNUM_REQ, null);
    }
}
