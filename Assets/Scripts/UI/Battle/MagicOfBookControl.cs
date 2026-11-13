using UnityEngine;
using System.Collections;

public class MagicOfBookControl : MonoBehaviour
{
    Transform myTransform = null;
    Transform mUI = null;
    Transform mClose = null;
    UISprite mSkillIcon = null;
    UILabel mSkillName = null;
    UILabel mSkillLevel = null;
    UILabel mSkillLoseMp = null;
    UILabel mMagicExplain = null;
    UILabel mMagicEffectExplain = null;
    UILabel mCostMp = null;
    UILabel mPageLabel = null;
    Transform mBook = null;
    Transform mLeftButton = null;
    Transform mRightButton = null;

    int skillIndex = 0;
    float animationLength = 0;
    // Use this for initialization
    void Start()
    {
        ReadyToFight.Instance.CloseAll();
        ReadyToFight.Instance.CanAttackOfTrends(Global.mGroupTurnResp.getAttackUnits());
        Initialization();
        ShowOrHideSkillInfo(false);
        Vector3 catapulaRotation = new Vector3(0, 90, -60);
        Quaternion rotation = Quaternion.identity;
        rotation.eulerAngles = catapulaRotation;
        TweenRotation.Begin(mBook.transform.gameObject, 0.9f, rotation);
        UnityTimer.Start(this, 1f, delegate()
        {
            ShowOrHideSkillInfo(true);
            ShowSKillInfo();
        });

    }

    /// <summary>
    /// 初始化各个控件
    /// </summary>
    void Initialization()
    {
        myTransform = this.transform;
        mBook = myTransform.Find("Book");
        mUI = myTransform.Find("Panel/UI");
        mClose = mUI.Find("CloseButton");
        UIEventListener.Get(mClose.gameObject).onClick += OnClick;
        mSkillIcon = mUI.Find("SkillIcon").GetComponent<UISprite>();
        UIEventListener.Get(mSkillIcon.gameObject).onClick += OnClick;
        mSkillName = mUI.Find("SkillName").GetComponent<UILabel>();
        mSkillLevel = mUI.Find("SkillLevel").GetComponent<UILabel>();
        mSkillLoseMp = mUI.Find("SkillLoseMp").GetComponent<UILabel>();
        mMagicExplain = mUI.Find("MagicExplain").GetComponent<UILabel>();
        mMagicEffectExplain = mUI.Find("MagicEffectExplain").GetComponent<UILabel>();
        mCostMp = mUI.Find("CostMp").GetComponent<UILabel>();
        mPageLabel = mUI.Find("PageLabel").GetComponent<UILabel>();
        mLeftButton = mUI.Find("LeftButton");
        UIEventListener.Get(mLeftButton.gameObject).onClick += OnClick;
        mRightButton = mUI.Find("RightButton");
        UIEventListener.Get(mRightButton.gameObject).onClick += OnClick;
    }

    /// <summary>
    /// 关闭按钮
    /// </summary>
    /// <param name="go"></param>
    void OnClick(GameObject go)
    {
        switch (go.name)
        {
            case "CloseButton":
                Global.mIsUseSkill = false;
                ClosePanel();
                break;
            case "SkillIcon":
                UsedSkill();
                break;
            case "LeftButton":
                OnLeftButton();
                break;
            case "RightButton":
                OnRightButton();
                break;
        }
    }

    /// <summary>
    /// 关闭窗口
    /// </summary>
    public void ClosePanel()
    {
        if (GUIManager.Instance.GetUIView(UIConfig.MagicBookPanel))
        {
            GUIManager.Instance.RemoveUIView(UIConfig.MagicBookPanel);
            GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>().ShowOrHideArmyNum(true);
        }
    }

    /// <summary>
    /// 使用技能
    /// </summary>
    private void UsedSkill()
    {
        Global.mIsUseSkill = true;
        InitToFight.Instance.mSkillId = InitToFight.Instance.GetHeroSkillInfoByIndex(skillIndex).skillId;
        HeroMagicInfo heroMagicInfo = XMLManager.HeroMagic.GetMagicByNo(InitToFight.Instance.mSkillId);
       // Debug.Log("***********************" + heroMagicInfo.ClickType+","+InitToFight.Instance.mSkillId);
        if (heroMagicInfo.ClickType == 0)
        {
            SendMessageOfFight.Instance.SendRoleSkillAttackMessage(InitToFight.Instance.GetFightId, InitToFight.Instance.mSkillId, 0, 0);
            ClosePanel();
        }
        else
        {
          
            MagicOfHero.Instance.IsUseSkill(Global.mIsUseSkill, heroMagicInfo);
            ClosePanel();
        }
    }

    /// <summary>
    /// 响应左边按钮事件
    /// </summary>
    private void OnLeftButton()
    {
        if (skillIndex > 0)
        {
            --skillIndex;
            ShowOrHideSkillInfo(false);
            mBook.gameObject.GetComponent<Animation>()["Take 001"].time = mBook.gameObject.GetComponent<Animation>()["Take 001"].clip.length;
            animationLength = mBook.gameObject.GetComponent<Animation>()["Take 001"].clip.length;
            mBook.gameObject.GetComponent<Animation>()["Take 001"].speed = -1;
            mBook.gameObject.GetComponent<Animation>().Play("Take 001");
            UnityTimer.Start(this, animationLength - 0.2f, delegate()
            {
                ShowOrHideSkillInfo(true);
                ShowSKillInfo();
            });
        }
        else
        {
            skillIndex = 0;
            return;
        }
    }

    /// <summary>
    /// 响应右边按钮事件
    /// </summary>
    private void OnRightButton()
    {
        if (skillIndex < Global.HeroMagicCount - 1)
        {
            ++skillIndex;
            ShowOrHideSkillInfo(false);
            animationLength = mBook.gameObject.GetComponent<Animation>()["Take 001"].clip.length;
            mBook.gameObject.GetComponent<Animation>()["Take 001"].speed = 1;
            mBook.gameObject.GetComponent<Animation>().Play("Take 001");
            UnityTimer.Start(this, animationLength - 0.2f, delegate()
            {
                ShowOrHideSkillInfo(true);
                ShowSKillInfo();
            });
        }
        else
        {
            skillIndex = Global.HeroMagicCount - 1;
            return;
        }
    }

    /// <summary>
    /// 显示技能信息
    /// </summary>
    /// <param name="no"></param>
    public void ShowSKillInfo()
    {
        InitToFight.Instance.mSkillId = InitToFight.Instance.GetHeroSkillInfoByIndex(skillIndex).skillId;

        HeroMagicInfo heroMagicInfo = XMLManager.HeroMagic.GetMagicByNo(InitToFight.Instance.mSkillId);
        HeroMagicInfo info = XMLManager.HeroMagic.GetMagicByNo(heroMagicInfo.No);

        SkillInfo skillLevelinfo = XMLManager.Skill.GetSkillById(InitToFight.Instance.GetHeroSkillInfoByIndex(skillIndex).skillLevelId.ToString());
        MagicOfHero.Instance.mCurUseSkillId = int.Parse(skillLevelinfo.No);
        mSkillName.text = info.Name;
        mSkillLevel.text = "Lv." + skillLevelinfo.Level;
        mSkillLoseMp.text = UITextConfig.Instance.GetUIText("MpCost") + skillLevelinfo.CostMp.ToString();
        mMagicExplain.text = info.MagicExplain;
        mMagicEffectExplain.text = skillLevelinfo.SkillDescribe;
        mSkillIcon.GetComponent<UISprite>().spriteName = info.MagicIcon;
        mCostMp.text = UITextConfig.Instance.GetUIText("MpCur") + MagicOfHero.Instance.mCurMp + "/" + MagicOfHero.Instance.mHeroInittialMP;
        mPageLabel.text = (skillIndex+1)+"/"+ Global.HeroMagicCount;
    }

    /// <summary>
    /// 显示/隐藏 UI
    /// </summary>
    /// <param name="showSkillInfo"></param>
    public void ShowOrHideSkillInfo(bool showSkillInfo)
    {
        mUI.gameObject.SetActive(showSkillInfo);
    }
}
