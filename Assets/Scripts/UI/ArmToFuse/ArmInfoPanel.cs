using UnityEngine;
using System.Collections;

public class ArmInfoPanel : MonoBehaviour
{
    Transform myTransform = null;

    Transform mClose;
    //-------ArmyBaseInfo--------
    Transform mArmInfo;
    UISprite mArmyLevel;     //兵种等级
    UILabel mArmyName;       //兵种名字
    UISprite mArmyPhoto;     //兵种半身像
    UILabel mRace;           //种族
    UILabel mPlan;           //统御
    UILabel mAttackType;     //攻击类型
    UILabel mArmyLimit;      //可携带数

    //--------ArmyNature---------
    Transform mArmyNature;
    UILabel mHp;             //HP
    UILabel mAttack;         //攻击
    UILabel mDefense;        //防御
    UILabel mSpeed;          //速度
    UILabel mLuck;           //幸运
    UILabel mMove;           //移动范围

    //-------ArmySkill------------
    Transform mArmySkill;    //兵种技能
    UILabel mArmySkillName;  //技能名称
    UILabel mArmySkillSub;   //技能介绍

    //-------BreakSkill------------
    Transform mBreakSkill;    //兵种技能
    UILabel mBreakSkillName;  //技能名称
    UILabel mBreakSkillSub;   //技能介绍

    private GameObject mBuyArmyBtn;//买兵按钮
    private UIImageButton mBuyImageButton;

    static private ArmInfoPanel mInstance;
    static public ArmInfoPanel Instance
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
        Initialization();
        AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
    }


    private void OnButtonClick(GameObject go)
    {
        switch (go.name)
        {
            case "buyBtn":
                GUIManager.Instance.HideView(UIConfig.ArmInfoPanel);
                if (GUIManager.Instance.GetUIView(UIConfig.ArrangArmyNumPanel) != null)
                    GUIManager.Instance.RemoveUIView(UIConfig.ArrangArmyNumPanel);
                if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpRecruitPanel) != null)
                    GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpRecruitPanel);
                GUIManager.Instance.AddUIView(UIConfig.ArmySetUpRecruitPanel);
                GUIManager.Instance.GetUIView(UIConfig.ArmySetUpRecruitPanel).GetComponent<ArmySetUpRecruitControl>().SetRecruitNum(mCurrentNum, mArmyId);
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// initialization
    /// </summary>
    private void Initialization()
    {
        mInstance = this;
        myTransform = this.transform;
        mClose = myTransform.Find("Close");
        UIEventListener.Get(mClose.gameObject).onClick += OnClose;
        mArmInfo = myTransform.Find("ArmChooseItem");
        mArmyNature = myTransform.Find("ArmyNature");
        mArmySkill = myTransform.Find("ArmySkill");
        mBreakSkill = myTransform.Find("BreakSkill");

        mArmyLevel = mArmInfo.Find("ArmyLevel").GetComponent<UISprite>();
        mArmyName = mArmInfo.Find("ArmyName").GetComponent<UILabel>();
        mArmyPhoto = mArmInfo.Find("ArmyPhoto").GetComponent<UISprite>();
        mRace = myTransform.Find("RaceLabel").GetComponent<UILabel>();
        mPlan = myTransform.Find("PlanLabel").GetComponent<UILabel>();
        mAttackType = myTransform.Find("AttackTypeLabel").GetComponent<UILabel>();
        mArmyLimit = myTransform.Find("ArmyLimitLabel").GetComponent<UILabel>();

        mHp = mArmyNature.Find("HPNumLabel").GetComponent<UILabel>();
        mAttack = mArmyNature.Find("AttackNumLabel").GetComponent<UILabel>();
        mDefense = mArmyNature.Find("DefenseNumLabel").GetComponent<UILabel>();
        mSpeed = mArmyNature.Find("SpeedNumLabel").GetComponent<UILabel>();
        mLuck = mArmyNature.Find("LuckNumLabel").GetComponent<UILabel>();
        mMove = mArmyNature.Find("MoveNumLabel").GetComponent<UILabel>();

        mArmySkillName = mArmySkill.Find("SkillName").GetComponent<UILabel>();
        mArmySkillSub = mArmySkill.Find("SkillSub").GetComponent<UILabel>();

        mBreakSkillName = mBreakSkill.Find("SkillName").GetComponent<UILabel>();
        mBreakSkillSub = mBreakSkill.Find("SkillSub").GetComponent<UILabel>();

        mBuyArmyBtn = myTransform.Find("buyBtn").gameObject;
        mBuyImageButton = mBuyArmyBtn.GetComponent<UIImageButton>();
        SetMBuyArmyBtn(false);
        UIEventListener.Get(mBuyArmyBtn).onClick += OnButtonClick;
    }

    void OnClose(GameObject go)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.ArmInfoPanel) != null)
        {
            GUIManager.Instance.RemoveUIView(UIConfig.ArmInfoPanel);
            //GUIManager.Instance.HideView(UIConfig.ArmInfoPanel);
        }
    }

    private int mCurrentNum;
    private string mArmyId;

    /// <summary>
    /// 设置买兵信息
    /// </summary>
    /// <param name="currentNum"></param>
    /// <param name="maxNum"></param>
    /// <param name="armyId"></param>
    /// <param name="currentStringType"></param>
    /// <param name="armyIndex"></param>
    public void SetRecruitNum(int currentNum, string armyId)
    {
        SetMBuyArmyBtn(true);
        mCurrentNum = currentNum;
        mArmyId = armyId;
        mBuyImageButton.isEnabled = true;
    }
    public void SetMBuyArmyBtn(bool bl)
    {
        mBuyArmyBtn.SetActive(bl);
    }
    /// <summary>
    /// 设置部队信息
    /// </summary>
    /// <param name="no"></param>
    public void SetArmyInfo(ArmyInfo armyInfo, int star, int armyLimit)
    {
        mArmyLevel.spriteName = armyInfo.Rank;
        mArmyName.text = armyInfo.getName();
        mArmyPhoto.spriteName = armyInfo.getFullImage();
        mArmyPhoto.MakePixelPerfect();
        mArmyPhoto.transform.localPosition = new Vector3(8, 35, -0.1f);
        SetRace(armyInfo.Race);
        mPlan.text = armyInfo.LeaderNum.ToString();
        SetAttackType(int.Parse(armyInfo.AttackType));
        mArmyLimit.text = armyLimit.ToString();
        if (star > 0)
        {
            mHp.text = ((int)(armyInfo.Hp + armyInfo.Hp * star * 0.1)).ToString();
            mAttack.text = ((int)(armyInfo.getAttack() + armyInfo.getAttack() * 0.1 * star)).ToString();
            mDefense.text = ((int)(armyInfo.getDefense() + armyInfo.getDefense() * 0.1 * star)).ToString();
            for (int i = 1; i <= star; i++)
            {
                mArmInfo.transform.Find("star" + i).GetComponent<UISprite>().spriteName = "hero_bingzhong_21";
            }
        }
        else
        {
            mHp.text = armyInfo.Hp.ToString();
            mAttack.text = armyInfo.getAttack().ToString();
            mDefense.text = armyInfo.getDefense().ToString();
        }
        mSpeed.text = armyInfo.Speed.ToString();
        mLuck.text = armyInfo.Luck.ToString();
        mMove.text = armyInfo.getMoveRange().ToString();
        ArmySkillInfo armySkillInfo = XMLManager.ArmySkillInfo.GetArmySkillByNo(armyInfo.ArmySkill);
        mArmySkillName.text = armySkillInfo.Name;
        mArmySkillSub.text = armySkillInfo.SkillExplain;
        if (armyInfo.ArmySkill2 == 0)
        {
            mBreakSkillName.text = "";
            mBreakSkillSub.text = "";
        }
        else
        {
            ArmySkillInfo armyBreakSkillInfo = XMLManager.ArmySkillInfo.GetArmySkillByNo(armyInfo.ArmySkill2);
            mBreakSkillName.text = armyBreakSkillInfo.Name;
            mBreakSkillSub.text = armyBreakSkillInfo.SkillExplain;
        }
    }

    /// <summary>
    /// 设置种族
    /// </summary>
    /// <param name="race"></param>
    private void SetRace(int race)
    {
        switch (race)
        {
            case 1:
                mRace.text = Global.Text.GetText("human");
                break;
            case 2:
                mRace.text = Global.Text.GetText("spirit");
                break;
            case 3:
                mRace.text = Global.Text.GetText("ghost");
                break;
            case 4:
                mRace.text = Global.Text.GetText("brutal");
                break;
        }
    }

    /// <summary>
    /// 设置攻击类型
    /// </summary>
    /// <param name="attackType"></param>
    private void SetAttackType(int attackType)
    {
        switch (attackType)
        {
            case 1:
                mAttackType.text = Global.Text.GetText("near");
                break;
            case 2:
                mAttackType.text = Global.Text.GetText("far");
                break;
        }
    }
}
