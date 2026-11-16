using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class HeroPanelControl : MonoBehaviour
{

    static int currentHeroIndex = -1;

    static private HeroPanelControl mInstance;

    static public HeroPanelControl GetInstance()
    {
        if (mInstance == null)
            mInstance = FindObjectOfType(typeof(HeroPanelControl)) as HeroPanelControl;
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
    UISprite heroImage;
    UILabel[] attributesLabel;
    GameObject[] specialtiesItem;
    UILabel[] specialtiesLabel;
    UILabel[] specialtiesStr;
    UISlider expProgress;
    UILabel expLabel;

    UIEquipment equipManager;

    void Start()
    {
        transform.localPosition = new Vector3(-208f,transform.localPosition.y, transform.localPosition.z);
        mInstance = this;
        nameLabel = transform.Find("AttributePart/Name").GetComponent<UILabel>();
        levelLabel = transform.Find("AttributePart/Level/Label").GetComponent<UILabel>();
        raceLabel = transform.Find("AttributePart/Race/Label").GetComponent<UILabel>();
        attributesLabel = new UILabel[3];
        attributesLabel[0] = transform.Find("AttributePart/BattleAttribute/AttackLabel").GetComponent<UILabel>();
        attributesLabel[1] = transform.Find("AttributePart/BattleAttribute/DefenseLabel").GetComponent<UILabel>();
        attributesLabel[2] = transform.Find("AttributePart/BattleAttribute/CommandLabel").GetComponent<UILabel>();
        string[] captionNames = { "StrAttack", "StrDefense", "StrCommand" };
        for (int i = 0; i < captionNames.Length; ++i)
        {
            UILabel caption = transform.Find("AttributePart/BattleAttribute/" + captionNames[i]).GetComponent<UILabel>();
            caption.pivot = UIWidget.Pivot.Left;
            EnglishUILayout.SetX(caption, -62f);
            EnglishUILayout.FitSingleLine(caption, 86f, 13f);
            attributesLabel[i].pivot = UIWidget.Pivot.Right;
            EnglishUILayout.SetX(attributesLabel[i], 62f);
        }
        UILabel attributeTitle = transform.Find("AttributePart/BattleAttribute/Title").GetComponent<UILabel>();
        EnglishUILayout.SetX(attributeTitle, 0f);
        EnglishUILayout.FitSingleLine(attributeTitle, 128f, 15f);
        specialtiesItem = new GameObject[3];
        specialtiesLabel = new UILabel[3];
        specialtiesStr = new UILabel[3];
        for (int i = 0; i < specialtiesItem.Length; i++)
        {
            specialtiesItem[i] = transform.Find("AttributePart/Specialty/Item" + i).gameObject;
            specialtiesLabel[i] = transform.Find("AttributePart/Specialty/Item" + i + "/Label").GetComponent<UILabel>();
            specialtiesStr[i] = transform.Find("AttributePart/Specialty/Item" + i + "/Str").GetComponent<UILabel>();
            specialtiesStr[i].pivot = UIWidget.Pivot.Left;
            EnglishUILayout.SetX(specialtiesStr[i], -88f);
            specialtiesLabel[i].pivot = UIWidget.Pivot.Right;
            EnglishUILayout.SetX(specialtiesLabel[i], 88f);
        }
        expProgress = transform.Find("ExpProgress").GetComponent<UISlider>();
        expLabel = transform.Find("ExpProgress/Label").GetComponent<UILabel>();
        heroImage = transform.Find("HeroPortrait/Icon").GetComponent<UISprite>();
        heroImage.alpha = 0;
        UIEventListener.Get(transform.Find("Buttons/CloseBtn").gameObject).onClick += OnClosePanel;
        UIEventListener.Get(transform.Find("Buttons/FireBtn").gameObject).onClick += OnFireHero;
        UIEventListener.Get(transform.Find("Backgroud").gameObject).onClick += OnBGClick;
        //转到SceneControl 第94行
        //Debug.Log("Start Send --MSGID_C2S.C2S_HERO_INFOLIST_REQ--");
        //Utility.SendNetPacket(MSGID_C2S.C2S_HERO_INFOLIST_REQ, null);
        //Debug.Log("End Send --MSGID_C2S.C2S_HERO_INFOLIST_REQ--");
        HeroListManager mHeroListManager = HeroListManager.GetInstance();
        if(mHeroListManager)
            mHeroListManager.RefreshShow();

    }

    /// <summary>
    /// 刷新面板属性数值UI
    /// </summary>
    /// <param name="index">英雄在HeroListManager中的index</param>

    public void RefreshAttribute(int index)
    {
        HeroCurInfo hero = HeroListManager.mHeroList[index];
        nameLabel.text = hero.ColoredName;
        levelLabel.text = hero.StrLevel;
        raceLabel.text = hero.Race;
        heroImage.alpha = 1;
        heroImage.spriteName = hero.HalfImage;
        heroImage.MakePixelPerfect();
        expProgress.sliderValue = hero.ExpPercent;
        expLabel.text = ((int)(hero.ExpPercent * 10000) * 0.01).ToString() + "%";
        for (int i = 0; i < attributesLabel.Length; i++)
        {
            attributesLabel[i].text = hero.Attributes[i];
            EnglishUILayout.FitSingleLine(attributesLabel[i], 32f, 14f);
        }
        if (hero.Specialities == null || hero.Specialities.Count == 0)
        {
            specialtiesItem[0].SetActive(true);
            specialtiesStr[0].text = UITextConfig.Instance.GetUIText("HeroNull");
            specialtiesLabel[0].text = "";
            specialtiesItem[1].SetActive(false);
            specialtiesItem[2].SetActive(false);
        }
        else
        {
            int count = 0;
            foreach (KeyValuePair<string, string> pair in hero.Specialities)
            {
                specialtiesItem[count].SetActive(true);
                specialtiesStr[count].text = pair.Key;
                specialtiesLabel[count].text = pair.Value;
                EnglishUILayout.FitSingleLine(specialtiesStr[count], 144f, 13f);
                EnglishUILayout.FitSingleLine(specialtiesLabel[count], 28f, 13f);
                count++;
            }
            for (int i = hero.Specialities.Count; i < specialtiesItem.Length; i++)
            {
                specialtiesItem[i].SetActive(false);
            }
        }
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
        GUIManager.Instance.RemoveUIView(UIConfig.HeroPanel);
        //if (GUISceneConfig.CURRENT_SCENE == UIConfig.GameCityScenes)
        //{
        //    CityControl cc = FindObjectOfType(typeof(CityControl)) as CityControl;
        //    cc.RemoveSubWin();
        //}
        //GUIManager.Instance.RemoveUIView(UIConfig.TipPanel);
    }

    private void OnFireHero(GameObject go)
    {
        if (currentHeroIndex >= 0 && currentHeroIndex < HeroListManager.mHeroList.Count)
        {
            //DismissalHeroReq dhr = new DismissalHeroReq();
            //dhr.setHeroId(HeroListManager.mHeroList[currentHeroIndex].ID);
            //Utility.SendNetPacket(MSGID_C2S.C2S_HERO_DISMISSAL_REQ, dhr);
            //Debug.Log("FuckHero  +++++++++++++++++++++" + HeroListManager.mHeroList[currentHeroIndex].ID);
            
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
        //Debug.Log("FuckHero  +++++++++++++++++++++" + HeroListManager.mHeroList[currentHeroIndex].ID);
    }

    private void OnBGClick(GameObject go)
    {
        GUIManager.Instance.SwapView(UIConfig.HeroPanel);
        //GUIManager.Instance.SwapView(UIConfig.TipPanel);
    }
}
