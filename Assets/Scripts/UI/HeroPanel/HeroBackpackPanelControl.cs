using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Resource;

public class HeroBackpackPanelControl : MonoBehaviour {
    //点击事件时间间隔控制
    private float deltaTime = 1f;
    private float lastClickTime;

    static int currentHeroIndex = -1;

    static private HeroBackpackPanelControl mInstance;

    static public HeroBackpackPanelControl GetInstance()
    {
        if (mInstance == null)
            mInstance = FindObjectOfType(typeof(HeroBackpackPanelControl)) as HeroBackpackPanelControl;
        return mInstance;
    }

    void Awake()
    {
        mInstance = this;
    }

    void OnDestroy() { mInstance = null; }

    UILabel nameLabel;
    UILabel levelLabel;
    UILabel raceLabel;
    //UISprite heroImage;
    UITexture heroImage;
    UILabel[] attributesLabel;
    //取代专长
    UILabel taletLabel;
    GameObject[] specialtiesItem;
    UILabel[] specialtiesLabel;
    UILabel[] specialtiesStr;
    UISlider expProgress;
    UILabel expLabel;

    UILabel setFightBtnLabel;

    UIEquipment equipManager;

    void Start()
    {
        nameLabel = transform.Find("Hero/AttributePart/Name").GetComponent<UILabel>();
        levelLabel = transform.Find("Hero/AttributePart/Level/Label").GetComponent<UILabel>();
        raceLabel = transform.Find("Hero/AttributePart/Race/Label").GetComponent<UILabel>();
        taletLabel = transform.Find("Hero/AttributePart/Specialty/Label").GetComponent<UILabel>();
        attributesLabel = new UILabel[3];
        attributesLabel[0] = transform.Find("Hero/AttributePart/BattleAttribute/AttackLabel").GetComponent<UILabel>();
        attributesLabel[1] = transform.Find("Hero/AttributePart/BattleAttribute/DefenseLabel").GetComponent<UILabel>();
        attributesLabel[2] = transform.Find("Hero/AttributePart/BattleAttribute/CommandLabel").GetComponent<UILabel>();
        string[] captionNames = { "StrAttack", "StrDefense", "StrCommand" };
        for (int i = 0; i < captionNames.Length; ++i)
        {
            UILabel caption = transform.Find("Hero/AttributePart/BattleAttribute/" + captionNames[i]).GetComponent<UILabel>();
            caption.pivot = UIWidget.Pivot.Left;
            EnglishUILayout.SetX(caption, -62f);
            EnglishUILayout.FitSingleLine(caption, 86f, 13f);
            attributesLabel[i].pivot = UIWidget.Pivot.Right;
            EnglishUILayout.SetX(attributesLabel[i], 62f);
        }
        UILabel attributeTitle = transform.Find("Hero/AttributePart/BattleAttribute/Title").GetComponent<UILabel>();
        EnglishUILayout.SetX(attributeTitle, 0f);
        EnglishUILayout.FitSingleLine(attributeTitle, 128f, 15f);
        specialtiesItem = new GameObject[3];
        specialtiesLabel = new UILabel[3];
        specialtiesStr = new UILabel[3];
        for (int i = 0; i < specialtiesItem.Length; i++)
        {
            specialtiesItem[i] = transform.Find("Hero/AttributePart/Specialty/Item" + i).gameObject;
            specialtiesLabel[i] = transform.Find("Hero/AttributePart/Specialty/Item" + i + "/Label").GetComponent<UILabel>();
            specialtiesStr[i] = transform.Find("Hero/AttributePart/Specialty/Item" + i + "/Str").GetComponent<UILabel>();
        }
        expProgress = transform.Find("Hero/ExpProgress").GetComponent<UISlider>();
        expLabel = transform.Find("Hero/ExpProgress/Label").GetComponent<UILabel>();
	expProgress.sliderValue = 0;
        expLabel.text = "0.00%";
        heroImage = transform.Find("Hero/HeroPortrait/Icon").GetComponent<UITexture>();//GetComponent<UISprite>();
        heroImage.shader = Shader.Find("Unlit/Transparent Colored");
        heroImage.alpha = 0;

        //add variable setFight button label
        //setFightBtnLabel = transform.FindChild("Hero/Buttons/SetFightBtn/Label").GetComponent<UILabel>();

        //UIEventListener.Get(transform.FindChild("Hero/Buttons/FireBtn").gameObject).onClick += OnFireHero;
        //UIEventListener.Get(transform.FindChild("Hero/Buttons/SetFightBtn").gameObject).onClick += OnSetToFight;
        UIEventListener.Get(transform.Find("Hero/Buttons/ArrangeArmyBtn").gameObject).onClick += ArrangeArmy;
        UIEventListener.Get(transform.Find("Hero/Buttons/SetMagicBtn").gameObject).onClick += SetMagic;

        ///背包
        UIEventListener.Get(transform.Find("Backpack/ClearButton").gameObject).onClick += OnClearClick;
        ///公共部分
        UIEventListener.Get(transform.Find("CloseButton").gameObject).onClick += OnClosePanel;
        //UIEventListener.Get(transform.FindChild("Backgroud").gameObject).onClick += OnBGClick;

        HeroListManager mHeroListManager = HeroListManager.GetInstance();
        if (mHeroListManager)
        {
            if (HeroListManager.mHeroList.Count == 0) {
                Utility.SendNetPacket(MSGID_C2S.C2S_HERO_INFOLIST_REQ, null);
                transform.Find("Hero/Buttons/ArrangeArmyBtn").gameObject.SetActive(false);
                }
            //每次打开时重排英雄列表 - 09.18 PM
            HeroListManager.mHeroList.Sort(HeroCurInfo.SimpleSort);
            mHeroListManager.RefreshShow();
        }

        //背包信息请求，每次打开英雄X背包界面时请求一下（可改成服务端主动，减少通信次数）
        Utility.SendNetPacket(MSGID_C2S.C2S_GET_BACKPACK_REQ, null);

    }

    /// <summary>
    /// 刷新面板属性数值UI
    /// </summary>
    /// <param name="index">英雄在HeroListManager中的index</param>

    public void RefreshAttribute(int index)
    {
        if (HeroListManager.mHeroList.Count <= index)
            return;
        HeroCurInfo hero = HeroListManager.mHeroList[index];
        nameLabel.text = hero.ColoredName;
        levelLabel.text = hero.StrLevel;
        raceLabel.text = hero.Race;
        heroImage.alpha = 1;
        StartCoroutine(LoadAndSetHeroImage(hero.HalfImage));
        //heroImage.spriteName = hero.HalfImage;
        heroImage.MakePixelPerfect();
        heroImage.transform.localPosition = Vector3.back * 0.05f;
        expProgress.sliderValue = hero.ExpPercent;
        expLabel.text = ((int)(hero.ExpPercent * 10000) * 0.01).ToString() + "%";
        for (int i = 0; i < attributesLabel.Length; i++)
        {
            attributesLabel[i].text = hero.Attributes[i];
            EnglishUILayout.FitSingleLine(attributesLabel[i], 32f, 14f);
        }
        taletLabel.text = XMLManager.TaletInfo.GetInfoByRace(RoleInfo.castleStyle).Desc;
        EnglishUILayout.FitBox(taletLabel, 176f, 72f, 14f);
        ///暂不开放专长
        //if (hero.Specialities == null || hero.Specialities.Count == 0)
        //{
            //specialtiesItem[0].SetActive(true);
            //specialtiesStr[0].text = UITextConfig.Instance.GetUIText("HeroLackSpecialty");//GetUIText("HeroNull");
            //specialtiesLabel[0].text = "";
            specialtiesItem[0].SetActive(false);
            specialtiesItem[1].SetActive(false);
            specialtiesItem[2].SetActive(false);
        //}
        //else
        //{
        //    int count = 0;
        //    foreach (KeyValuePair<string, string> pair in hero.Specialities)
        //    {
        //        specialtiesItem[count].SetActive(true);
        //        specialtiesStr[count].text = pair.Key;
        //        specialtiesLabel[count].text = pair.Value;
        //        count++;
        //    }
        //    for (int i = hero.Specialities.Count; i < specialtiesItem.Length; i++)
        //    {
        //        specialtiesItem[i].SetActive(false);
        //    }
        //}
        //出战和未出战的
        //setFightBtnLabel.text = hero.Status == 0 ? UITextConfig.Instance.GetUIText("HeroSetFight") : UITextConfig.Instance.GetUIText("HeroFightting");
            transform.Find("Hero/Buttons/ArrangeArmyBtn").gameObject.SetActive(true);
    }

    private IEnumerator LoadAndSetHeroImage(string imageName)
    {
        WWW www = new WWW(ResourceManager.GetParamFullPathAtMD5("Texture", imageName));
        yield return www;
        AssetBundleRequest abRequest = www.assetBundle.LoadAssetAsync(imageName, typeof(Texture2D));
        yield return abRequest;
        Texture2D image = abRequest.asset as Texture2D;
        heroImage.mainTexture = image;
        //heroImage.transform.localScale = new Vector3(image.width, image.height);
        www.assetBundle.Unload(false);
        Resources.UnloadUnusedAssets();
    }

    public static void SetCurrentHeroIndex(int index)
    {
        currentHeroIndex = index;
    }
    public static int GetCurrentHeroIndex()
    {
        return currentHeroIndex;
    }

    /// <summary>
    /// 关闭按钮
    /// </summary>
    /// <param name="go"></param>
    private void OnClosePanel(GameObject go)
    {
        HeroLinkPackage.GetInstance().CurrentHeroIndex = 0;
        currentHeroIndex = 0;
        GUIManager.Instance.RemoveUIView(UIConfig.HeroBackpackPanel);

        bool isFull = BackpackCache.ActiveNum == BackpackCache.OccupyNum;
        CityUIControl.IS_BACKPACK_FULL = isFull;
        if (GUIManager.Instance.GetUIView(UIConfig.CityPanel) != null)
        {
            GUIManager.Instance.GetUIView(UIConfig.CityPanel).GetComponent<CityUIControl>().UpdateBackpackIcon();
        }
    }

    private void OnFireHero(GameObject go)
    {
        if (currentHeroIndex >= 0 && currentHeroIndex < HeroListManager.mHeroList.Count)
        {
            //准备弹窗内容
            GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
            DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
            string content;
            dbc.ShowButton(true);
            dbc.ShowNumControl(false);

            HeroCurInfo hci = HeroListManager.mHeroList[currentHeroIndex];

            if (HeroListManager.mHeroList.Count == 1)
            {
                //只有一个英雄
                content = Global.Text.GetText("Prompt_HeroLastOne");
            }
            else if (hci.Status != 0)
            {
                //当前英雄正在忙碌
                content = Global.Text.GetText("Prompt_HeroIsBusy");
            }
            else if (hci.EquipmentsInfo != null && hci.EquipmentsInfo.Count >= 1)
            {
                //还有未卸下的装备
                content = Global.Text.GetText("Prompt_HeroEquipSomething");
            }
            else
            {
                //询问是否真的要解雇
                content = Global.Text.GetText("Question_HeroDismissal0") + nameLabel.text + Global.Text.GetText("Question_HeroDismissal1");
                dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, OnFireHeroEnsure);
            }

            dbc.SetDialogBoxContent(content);


        }
        //Debug.Log("FuckHero ");


    }

    public void OnFireHeroEnsure(GameObject go)
    {
        DismissalHeroReq dhr = new DismissalHeroReq();
        dhr.setHeroId(HeroListManager.mHeroList[currentHeroIndex].ID);
        Utility.SendNetPacket(MSGID_C2S.C2S_HERO_DISMISSAL_REQ, dhr);
    }

    /// <summary>
    /// 设置出战英雄
    /// </summary>
    /// <param name="go"></param>
    private void OnSetToFight(GameObject go)
    {
        if (currentHeroIndex >= 0 && currentHeroIndex < HeroListManager.mHeroList.Count)
        {
            GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
            DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
            string content;
            dbc.ShowButton(true);
            dbc.ShowNumControl(false);
            HeroCurInfo hci = HeroListManager.mHeroList[currentHeroIndex];
            if (hci.Status != 0)
            {
                dbc.SetDialogBoxType(DialogBoxControl.Type.Prompt);
                content = Global.Text.GetText("Prompt_HeroStatusFight");
            }
            else
            {

                content = StrUtil.FormatStringByIndex(Global.Text.GetText("Question_EnsureHeroSetToFight"), hci.ColoredName);
                dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, OnSetToFightEnsure);
            }
            dbc.SetDialogBoxContent(content);
        }
    }

    /// <summary>
    /// 设为出战英雄，弹窗确定事件
    /// </summary>
    /// <param name="go"></param>
    public void OnSetToFightEnsure(GameObject go)
    {
        HeroSetToFightReq request = new HeroSetToFightReq();
        request.setHeroId(HeroListManager.mHeroList[currentHeroIndex].ID);
        Utility.SendNetPacket(MSGID_C2S.C2S_HERO_SETFIGHT_REQ, request);
    }

    private void SetMagic(GameObject go)
    {
        ReceiveMessageOfMagicTower.SendGetAllSkillInfo();
    }

    /// <summary>
    /// 配置部队
    /// </summary>
    /// <param name="go"></param>
    private void ArrangeArmy(GameObject go)
    {
        if (currentHeroIndex == -1)
            return;
        HeroCurInfo heroInfo = HeroListManager.mHeroList[currentHeroIndex];
        ////打开配兵面板并初始化
        //if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel) != null)
        //    GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpPanel);
        //GUIManager.Instance.AddUIView(UIConfig.ArmySetUpPanel);
        //GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel).GetComponent<ArrangArmyControl>().SetHeroInfo(heroInfo.ID, heroInfo.ColoredName, heroInfo.Level, heroInfo.HeadImage, heroInfo.ArmyLimit, heroInfo.Command);
        
        //ListArmyReq req = new ListArmyReq();
        //req.setHeroId(heroInfo.ID);
        //Utility.SendNetPacket(MSGID_C2S.C2S_EMBATTLE_ARMYLAY_REQ, req);
        ArrangArmyReqParam req = new ArrangArmyReqParam();
        req.HeroId = heroInfo.ID;
        EventManager.SendEvent(ObjectEvent.ARRANG_ARMY_REQ_EVENT, req);
    }

    private void OnBGClick(GameObject go)
    {
        GUIManager.Instance.SwapView(UIConfig.HeroBackpackPanel);
        //GUIManager.Instance.SwapView(UIConfig.TipPanel);
    }

    #region 背包部分
    void OnClearClick(GameObject go)
    {
        if (Time.time - lastClickTime > deltaTime)
        {
            Debug.Log("Start SendNetPacket - MSGID_C2S.C2S_SORT_BACKPACK_REQ");
            Utility.SendNetPacket(MSGID_C2S.C2S_SORT_BACKPACK_REQ, null);
            Debug.Log("End SendNetPacket - MSGID_C2S.C2S_SORT_BACKPACK_REQ");
            lastClickTime = Time.time;
        }
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_beibaozhengli);
    }

    #endregion

}
