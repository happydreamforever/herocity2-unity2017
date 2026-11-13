using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Resource;

public class MagicOfHero : MonoBehaviour
{
    public Dictionary<int, GameObject> mHeroEffect = new Dictionary<int, GameObject>();

    public int mSkillPosX = 0;
    public int mSkillPosY = 0;

    public bool mIsClickArmy = false;
    public byte mClickArmyGroupId = 0;

    public int mCurUseSkillId = 0;
    public int mCurMp = 0;
    public int mHeroInittialMP = 0;
    public int mRoundCount = 0;
    private static MagicOfHero mInstance;
    public static MagicOfHero Instance
    {
        get
        {
            return mInstance;
        }
        set
        {
            mInstance = value;
        }
    }
    // Use this for initialization
    void Start()
    {
        mInstance = this;
    }

    /// <summary>
    /// 用于显示技能
    /// </summary>
    public void ShowHeroSkill(int skillId, List<SkillAttackInfo> skillAttackInfo, List<StartFightRes> StartFightResInfo)
    {
        StartCoroutine(DownLoadHeroSkill(skillId, skillAttackInfo, StartFightResInfo));
        LoseAndChangeBlood(skillAttackInfo);
        ChangeBlood(skillAttackInfo);
        PlayAttackedAndDeadAni(skillAttackInfo);
        if (!Global.mIsUseSkill)
        {
            SkillInfo skillLevelinfo = XMLManager.Skill.GetSkillById(mCurUseSkillId.ToString());
            mCurMp = mCurMp - skillLevelinfo.CostMp;
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().SetHeroSkillMP(mCurMp);
        }
    }

    /// <summary>
    /// 根据技能名称来加载技能
    /// </summary>
    /// <param name="heroSkillEffect"></param>
    /// <returns></returns>
    public IEnumerator DownLoadHeroSkill(int skillId, List<SkillAttackInfo> skillAttackInfo, List<StartFightRes> startFightResInfo)
    {
        HeroMagicInfo heroMagicInfo = XMLManager.HeroMagic.GetMagicByNo(skillId);
        GameObject skillEffect =InitGame.Instance.GetCurrentSceneAssetPrefab(heroMagicInfo.Effect);
  
        if (skillEffect)
        {
             if (skillAttackInfo.Count ==0)
             {
                 if (startFightResInfo.Count != 0)
                 {
                     CallOfMagic(startFightResInfo);
                 }
                 if (heroMagicInfo.MagicSort == 2)
                 {
                     if (mClickArmyGroupId != 0)
                     {
                         GameObject target = InitToFight.Instance.GetArmyByGroupId(mClickArmyGroupId);
                         Transform isYetHaveThisEffect = target.transform.Find(heroMagicInfo.Effect);
                         if (isYetHaveThisEffect != null)
                         {
                             Destroy(isYetHaveThisEffect.gameObject);
                         }
                         GameObject go = NGUITools.AddChild(target, skillEffect);
                         go.transform.name = heroMagicInfo.Effect;
                         go.transform.localRotation = target.transform.rotation;
                         go.transform.localPosition = new Vector3(0, 2, 0);

                         if (heroMagicInfo.EffectHold == 1)
                         {
                             if (mHeroEffect.ContainsKey(mRoundCount))
                                 mHeroEffect.Remove(mRoundCount);
                             if (go)
                             {
                                 mHeroEffect.Add(mRoundCount, go);
                             }
                         }
                     }
                     Global.mIsUseSkill = false;
                 }
                 else
                 {
                     if (!mIsClickArmy)
                     {
                         GameObject go = NGUITools.AddChild(this.gameObject, skillEffect);
                         go.transform.name = heroMagicInfo.Effect;
                         if (startFightResInfo.Count == 0)
                         {   
                             go.transform.position = InitToFight.Instance.AchieveGroupPos(mSkillPosX, mSkillPosY);
                         }
                         else
                         {
                             foreach (StartFightRes startFightres in startFightResInfo)
                                 go.transform.position = InitToFight.Instance.AchieveGroupPos(startFightres.getX(), startFightres.getY());
                         }
                         Global.mIsUseSkill = false;
                         if (heroMagicInfo.EffectHold == 1)
                         {
                             if (mHeroEffect.ContainsKey(mRoundCount))
                                 mHeroEffect.Remove(mRoundCount);
                             if (go)
                             {
                                 mHeroEffect.Add(mRoundCount, go);
                             }
                         }
                     }
                 }
                 RunToFight.Instance.CurAtionArmy(Global.mGroupTurnResp);
             }
             else
             {
                 foreach (SkillAttackInfo skillAttack in skillAttackInfo)
                 {
                     if (heroMagicInfo.No != 410001)
                     {
                         GameObject target = InitToFight.Instance.GetArmyByGroupId(skillAttack.getGroupId());
                       
                         GameObject go = NGUITools.AddChild(target, skillEffect);
                         go.transform.localRotation = target.transform.rotation;
                         go.transform.localPosition = new Vector3(0, 2, 0);
                         if (heroMagicInfo.EffectHold == 0)
                         {
                             go.AddComponent<DestoryThisTimed>();
                         }
                         Global.mIsUseSkill = false;
                     }
                     else
                     {
                         GameObject target = InitToFight.Instance.GetArmyByGroupId(skillAttack.getGroupId());
                         GameObject go = NGUITools.AddChild(this.gameObject, skillEffect);
                         go.transform.position = InitToFight.Instance.mMyHero.transform.position;

                         Vector3 movePath = (target.transform.position - InitToFight.Instance.mMyHero.transform.position).normalized;
                         TweenPosition.Begin(go, 0.3f, target.transform.position);
                         Destroy(go, 0.3f);
                         Global.mIsUseSkill = false;
                     }
                 }
             }
             AudioManagerControl.Instance.PlayAudio(heroMagicInfo.MagicMusic, 0);
        }
        if (heroMagicInfo.MagicShake == 1)
        {
            AttackToFight.Instance.CameraShock();
        }
        yield return true;
    }

    /// <summary>
    /// 处理角色掉血
    /// </summary>
    /// <param name="skillAttackInfo"></param>
    public void LoseAndChangeBlood(List<SkillAttackInfo> skillAttackInfo)
    {
        List<LoseBloodInfo> LoseBloodInfoList = new List<LoseBloodInfo>();
        foreach (SkillAttackInfo skillAttack in skillAttackInfo)
        {
            GameObject target = InitToFight.Instance.GetArmyByGroupId(skillAttack.getGroupId());
            LoseBloodInfo lostBloodInfo = new LoseBloodInfo();
            lostBloodInfo.Target = target;
            lostBloodInfo.LoseBloodNum = skillAttack.getCutMember();
            lostBloodInfo.LoseArmyNum = skillAttack.getCutHp();
            lostBloodInfo.Height = 1.3f;
            LoseBloodInfoList.Add(lostBloodInfo);
            if (GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>() != null)
            {
                GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>().ChangeArmyContent(target.transform.name, skillAttack.getRestNum().ToString());
            }
        }
        if (LoseBloodInfoList != null && LoseBloodInfoList.Count >= 0)
        {
            GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>().SetLoseBloodLabel(LoseBloodInfoList);
        }
    }

    /// <summary>
    ///显示剩余人数
    /// </summary>
    /// <param name="skillAttackInfo"></param>
    public void ChangeBlood(List<SkillAttackInfo> skillAttackInfo)
    {
        foreach (SkillAttackInfo skillAttack in skillAttackInfo)
        {
            GameObject target = InitToFight.Instance.GetArmyByGroupId(skillAttack.getGroupId());
            if (GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>() != null)
            {
                GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>().ChangeArmyContent(target.transform.name, skillAttack.getRestNum().ToString());
            }
        }
    }

    /// <summary>
    /// 播放受击/死亡动画
    /// </summary>
    /// <param name="skillAttackInfo"></param>
    public void PlayAttackedAndDeadAni(List<SkillAttackInfo> skillAttackInfo)
    {
        foreach (SkillAttackInfo skillAttack in skillAttackInfo)
        {
            GameObject target = InitToFight.Instance.GetArmyByGroupId(skillAttack.getGroupId());
            if (skillAttack.getRestNum() > 0)
            {
                float endAni = target.GetComponent<Animation>()["attacked"].length;
                if (target.GetComponent<AnimationControl>())
                {
                    target.GetComponent<AnimationControl>().PlayAnimation(AllAnimationState.attacked);
                }
                UnityTimer.Start(this, endAni, delegate()
                {
                    SendMessageOfFight.Instance.SendHeroMagicEndMessage(InitToFight.Instance.GetFightId);
                    RunToFight.Instance.CurAtionArmy(Global.mGroupTurnResp);
                });
            }
            else
            {
                if (target.GetComponent<AnimationControl>())
                {
                    float endAni = target.GetComponent<Animation>()["die"].length + 0.1f;
                    target.GetComponent<AnimationControl>().PlayAnimation(AllAnimationState.die);
                    Destroy(target, endAni);
                    GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>().OnDestoryArmycontent(target.name);
                    UnityTimer.Start(this, endAni, delegate()
                    {
                        SendMessageOfFight.Instance.SendHeroMagicEndMessage(InitToFight.Instance.GetFightId);
                        RunToFight.Instance.CurAtionArmy(Global.mGroupTurnResp);
                    });
                }
            }
        }
    }

    /// <summary>
    /// 召唤类魔法
    /// </summary>
    /// <param name="respList"></param>
    public void CallOfMagic(List<StartFightRes> respList)
    {
       
        foreach (StartFightRes responseList in respList)
        {
            Debug.Log(responseList.getArmyType() + "!!!!" + responseList.getX() +","+ responseList.getY() +","+ responseList.getPosition());
            if (!ReadyToFight.Instance.mStartFightResData.ContainsKey(responseList.getGroupId()))
            {
                ReadyToFight.Instance.mStartFightResData.Add(responseList.getGroupId(), responseList);
            }
            ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(responseList.getArmyType());
            if (armyInfo != null)
            {
                if (InitGame.Instance.GetCurrentSceneAssetPrefab(armyInfo.getModel()) != null)
                    InitToFight.Instance.CreateGroupOfArmy(InitToFight.Instance.gameObject, InitGame.Instance.GetCurrentSceneAssetPrefab(armyInfo.getModel()), responseList.getRoleId(), responseList.getGroupId(), responseList.getInitMembers(), responseList.getX(), responseList.getY(), responseList.getPosition());
            }
            else
            {
                Debug.Log("NIShit");
            }
        }
    }

    /// <summary>
    /// 是否选择了技能
    /// </summary>
    /// <param name="used"></param>
    public void IsUseSkill(bool used, HeroMagicInfo heroMagicInfo)
    {
        if (!used)
        {
            RunToFight.Instance.CurAtionArmy(Global.mGroupTurnResp);
        }
        else
        {
            for (int i = 1; i < 11; i++)
            {
                if (ReadyToFight.Instance.mStartFightResData.ContainsKey(i))
                {
                    int posX = -1;
                    int posY = -1;
                    if (ReadyToFight.Instance.GetStartFightResInfoByGroupId(i) != null)
                    {
                        GameObject army = InitToFight.Instance.GetArmyByGroupId(ReadyToFight.Instance.GetStartFightResInfoByGroupId(i).getGroupId());
                        if (army != null)
                        {
                            if (heroMagicInfo.MagicAim == 1)
                            {
                                if (ReadyToFight.Instance.GetStartFightResInfoByGroupId(i).getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId)
                                {
                                    posX = (int)((army.transform.position.x - 8.5f) / 1.49f + 0.5);
                                    posY = (int)((18.5f - army.transform.position.z + 0.5) / 1.49f);
                                    ReadyToFight.Instance.CanAttackPoint(posX, posY);
                                }
                            }
                            else
                            {
                                if (ReadyToFight.Instance.GetStartFightResInfoByGroupId(i).getRoleId() != ModelManager.GetModel<RoleModelManager>().MainRoleId)
                                {
                                    posX = (int)((army.transform.position.x - 8.5f) / 1.49f + 0.5);
                                    posY = (int)((18.5f - army.transform.position.z + 0.5) / 1.49f);
                                    ReadyToFight.Instance.CanAttackPoint(posX, posY);
                                }
                            }
                           
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// 消除Buff
    /// </summary>
    /// <param name="round"></param>
    public void RemoveBuff(int round)
    {
        if (GetSkillByNo(round) != null)
        {
            Destroy(GetSkillByNo(round));
        }
    }

    /// <summary>
    /// 根据GroupId获取Buff特效
    /// </summary>
    /// <param name="groupId"></param>
    /// <returns></returns>
    public GameObject GetSkillByNo(int groupId)
    {
        if(mHeroEffect.ContainsKey(groupId))
            return mHeroEffect[groupId];
        return null;
    }

    void OnDestory()
    {
        mHeroEffect = null;
    }
}
