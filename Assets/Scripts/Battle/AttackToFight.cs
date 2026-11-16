using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Resource;

public class AttackToFight : MonoBehaviour
{
    static private AttackToFight mInstance;
    static public AttackToFight Instance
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

    public bool bIsAttack = false;
    public bool bIsAuto = false;
    public bool bUseSkill = false;

    private Vector3 mMovePath;               //移动路线
    private Vector3 mEndMovePath;           //移动结束点

    private float mAttacklength = 0;
    private float mAttackedlength = 0;
    private float mDelayTime = 1.5f;

    private int mAttackGroupId = 0;
    private string mDestGroupId = "";
    public string DestGroupId
    {
        set
        {
            mDestGroupId = value;
        }
        get
        {
            return mDestGroupId;
        }
    }

    private string mActionList;
    public string ActionList
    {
        set
        {
            mActionList = value;
        }
        get
        {
            return mActionList;
        }
    }
    private string mSkillId = "";
    private GameObject mAttackEffect = null;
    private GameObject mAttackGroup = null;
    public GameObject GetAttackGroup
    {
        set
        {
            mAttackGroup = value;
        }
        get
        {
            return mAttackGroup;
        }
    }

    private GameObject mCameraShock;
    private GameObject mAttackedGroup;  //被攻击者
    private GameObject mAttacked;       //被攻击者

    GameObject mCamera = null;
    Vector3 mPosTo = Vector3.zero;
    Quaternion mRotationTo = Quaternion.identity;

    // Use this for initialization
    void Awake()
    {
        mInstance = this;
        UnityTimer.Start(this, 6f, delegate()
        {
            mCamera = GameObject.Find("Main Camera");
            mCameraShock = this.transform.Find("CameraShock").gameObject;
            mPosTo = mCamera.transform.localPosition;
            mRotationTo = mCamera.transform.localRotation;
            GameObject shieldCollider = GameObject.Find("UI/UICamera/ShieldCollider");

            if (shieldCollider != null)
            {
                shieldCollider.GetComponent<BoxCollider>().enabled = false;
            }
        });
    }


    /// <summary>
    /// 部队移动和攻击
    /// </summary>
    /// <param name="attackGroupId"></param>
    public void ArmyMoveAndAttack(int attackGroupId, string destGroupId, int startX, int startY, int endX, int endY, string skillId,string armyMovePath)
    {
        GetAttackGroup = InitToFight.Instance.GetArmyByGroupId(attackGroupId);
        if (GetAttackGroup != null)
        {
            if (ReadyToFight.Instance.bCloseAll)
            {
                ReadyToFight.Instance.CloseAll();
            }
            mAttackGroupId = attackGroupId;
            DestGroupId = destGroupId;
            mSkillId = skillId;
            AnimationControl.Instance.GetAnimationOfCurPlayer = GetAttackGroup;
            if (startX == endX && startY == endY)
            {
                AttackAndAttackedManage(mAttackGroupId, destGroupId, skillId);
            }
            else
            {
                ArmyMove(attackGroupId, destGroupId, startX, startY, endX, endY, skillId, armyMovePath);
            }
        }
        else
        {
            TheSiegeOfBattle.Instance.ReveObjectInfo(attackGroupId,destGroupId);
        }
     
    }

    /// <summary>
    /// 部队移动
    /// </summary>
    private void ArmyMove(int attackGroupId, string destGroupId, int startX, int startY, int endX, int endY, string skillId,string armyMovePath)
    {
        GameObject moveArmy = InitToFight.Instance.GetArmyByGroupId(attackGroupId);

        if (moveArmy == null)
        {
            Debug.LogError("This is Null");
            return;
        }    

        int range = 0;          //两点之间的距离
        if (armyMovePath == "")
            return;
        string[] moveOfPath = armyMovePath.Split(';');
        range = moveOfPath.Length;
        int starMove = 0;
        Vector3 endMovePath = InitToFight.Instance.AchieveGroupPos(endX, endY);
        UnityTimer.Start(this, 0.3f, delegate()
        {
            moveArmy.GetComponent<AnimationControl>().PlayAnimation(AllAnimationState.move);
        });
        for (int i = 0; i < range; i++)
        {
            UnityTimer.Start(this, 0.4f * i, delegate()
            {
                string[] getXAndY = moveOfPath[starMove].Split(',');

                Vector3 NextMovePath = InitToFight.Instance.AchieveGroupPos(int.Parse(getXAndY[0]), int.Parse(getXAndY[1]));
                mMovePath = (NextMovePath - moveArmy.transform.position).normalized;
                if (moveArmy == null)
                {
                    Debug.LogError("This is Null");
                    return;
                }
                if (mMovePath != Vector3.zero)
                {
                    Quaternion tranTemp = Quaternion.LookRotation(mMovePath);
                    TweenRotation.Begin(moveArmy, 0.3f, tranTemp);
                }       
                TweenPosition.Begin(moveArmy, 0.4f, NextMovePath);              
                ++starMove;
            });
        }

        ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(ReadyToFight.Instance.GetStartFightResInfoByGroupId(attackGroupId).getArmyType());
        
        AudioManagerControl.Instance.PlayAudio(armyInfo.MoveMusic, 0.4f * range);
        UnityTimer.Start(this, 0.4f * range, delegate()
        {
            AttackAndAttackedManage(mAttackGroupId, destGroupId, skillId);
        });
    }

    /// <summary>
    /// 处理攻击者的动作
    /// </summary>
    /// <param name="destAttackedInfo"></param>
    public void AttackAndAttackedManage(int attackGroupId, string destAttackedInfo, string skillId)
    {
        StartCoroutine(CreateAttackEffects(attackGroupId, destAttackedInfo, skillId));
        SendAniEndMes(attackGroupId, destAttackedInfo, skillId);
        if (ReadyToFight.Instance.bCloseAll)
        {
            ReadyToFight.Instance.CloseAll();
        }
        StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(attackGroupId);
        PlayAttackedAndDead(attackGroupId, destAttackedInfo, res.getAttackType());
        LoseBlood(destAttackedInfo);
    }

    /// <summary>
    /// 发送动画结束的消息
    /// </summary>
    private void SendAniEndMes(int attackGroupId, string destAttackedInfo, string skillId)
    {
        float animationEnd = 0;
        GameObject attack = InitToFight.Instance.GetArmyByGroupId(attackGroupId);
        animationEnd = attack.GetComponent<Animation>()["attack"].length * 0.8f + attack.GetComponent<Animation>()["attacked"].length;
        if (skillId != "")
        {
            string[] attackedInfos = skillId.Split(',');
            int index = attackedInfos.Length;
            animationEnd = animationEnd * index;
        }
        UnityTimer.Start(this, animationEnd, delegate()
        {
            SendMessageOfFight.Instance.SendActionEndMessage(InitToFight.Instance.GetFightId);
        });
    }

    /// <summary>
    /// 播放攻击和死亡的动画
    /// </summary>
    /// <param name="attackGroupId"></param>
    /// <param name="destAttackedInfo"></param>
    /// <param name="attackType"></param>
    private void PlayAttackedAndDead(int attackGroupId, string destAttackedInfo, int attackType)
    {
        List<GameObject> attackedList = new List<GameObject>();
        List<GameObject> deadList = new List<GameObject>();
        if (destAttackedInfo == "")
        {
            return;
        }
        else
        {
            string[] attackedInfos = destAttackedInfo.Split(',');
            for (int i = 0; i < attackedInfos.Length; i++)
            {
                string[] attackedOfMes = attackedInfos[i].Split(':');
                mAttackedGroup = InitToFight.Instance.GetArmyByGroupId(int.Parse(attackedOfMes[0]));
                mAttacked = InitToFight.Instance.GetArmyByGroupId(int.Parse(attackedOfMes[0]));
                if (int.Parse(attackedOfMes[2]) <= 0)
                {
                    deadList.Add(mAttackedGroup);
                    GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().DeleteArmy(ActionList);
                    //if (InitToFight.Instance.mGroupsOfArmy.ContainsKey(int.Parse(attackedOfMes[0])))
                    //{
                    //    InitToFight.Instance.mGroupsOfArmy.Remove(int.Parse(attackedOfMes[0]));
                    //}
                }
                else
                {
                    attackedList.Add(mAttackedGroup);
                }
            }

            if (attackType == 1)
            {
                NearAttack(attackGroupId, destAttackedInfo, attackedList, deadList);
            }
            else if (attackType == 2)
            {
                StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(attackGroupId);
                ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(res.getArmyType());
                NearAttack(attackGroupId, destAttackedInfo, attackedList, deadList);
            }
        }
    }

    /// <summary>
    /// 处理被技能攻击的消息
    /// </summary>
    /// <param name="destAttackedInfo"></param>
    public void PlayAttackedBySkill(string destAttackedInfo)
    {
        List<GameObject> attackedList = new List<GameObject>();
        List<GameObject> deadList = new List<GameObject>();
        if (destAttackedInfo == "")
        {
            return;
        }
        else
        {
            LoseBlood(destAttackedInfo);
            string[] attackedInfos = destAttackedInfo.Split(',');
            for (int i = 0; i < attackedInfos.Length; i++)
            {
                string[] attackedOfMes = attackedInfos[i].Split(':');
                GameObject attackedGroup = InitToFight.Instance.GetArmyByGroupId(int.Parse(attackedOfMes[0]));
                GameObject attacked = InitToFight.Instance.GetArmyByGroupId(int.Parse(attackedOfMes[0]));
                if (int.Parse(attackedOfMes[2]) <= 0)
                {
                    deadList.Add(attackedGroup);
                }
                else
                {
                    attackedList.Add(attackedGroup);
                }
            }
            AnimationControl.Instance.PlayAnimation(attackedList, AllAnimationState.attacked);
            AttackOfDeadManage(deadList);
        }
    }

    /// <summary>
    /// 近战攻击
    /// </summary>
    /// <param name="attackGroupId"></param>
    /// <param name="destAttackedInfo"></param>
    /// <param name="attackedList"></param>
    /// <param name="deadList"></param>
    private void NearAttack(int attackGroupId, string destAttackedInfo, List<GameObject> attackedList, List<GameObject> deadList)
    {
        int attackedCount = 1;
        if (attackGroupId != 0)
        {
            if (attackedList.Count == 2 && attackedList[0] == attackedList[1])
            {
                attackedCount = 2;
            }
            if (attackedList.Count == 3 && attackedList[0] == attackedList[1] == attackedList[2])
            {
                attackedCount = 3;
            }
        }
        if (!bUseSkill)
        {
            StartCoroutine(CreateAttackedEffects(attackGroupId, destAttackedInfo));
            mAttackGroup = InitToFight.Instance.GetArmyByGroupId(attackGroupId);
            if (mAttackGroup != null)
            {
                if (mAttackGroup == null)
                {
                    Debug.LogError("Attack Is Null");
                }
                mAttacklength = mAttackGroup.GetComponent<Animation>()["attack"].length;
                for (int i = 0; i < attackedCount; i++)
                {
                    UnityTimer.Start(this, mAttacklength * i, delegate()
                    {
                        if (mAttackGroup != null)
                        {
                            mAttackGroup.transform.GetComponent<AnimationControl>().PlayAnimation(AllAnimationState.attack);
                        }
                        UnityTimer.Start(this, mAttacklength, delegate()
                        {
                            if (mAttackGroup != null)
                            {
                                mAttackGroup.transform.GetComponent<AnimationControl>().PlayAnimation(AllAnimationState.stand);
                            }
                        });
                    });
                }
            }
        }
        AttackOfDeadManage(deadList);
        AttackOfAttacked(attackedList, mAttackedlength);
    }

    /// <summary>
    /// 播放受击动画
    /// </summary>
    /// <param name="attackedList"></param>
    private void AttackOfAttacked(List<GameObject> attackedList,float times)
    {
        int attackedCount = attackedList.Count;
        if (attackedCount >= 0)
        {
            if (attackedCount == 2 && attackedList[0] == attackedList[1])
            {
                for (int i = 0; i < attackedCount; i++)
                {
                    UnityTimer.Start(this, mAttacklength * i, delegate()
                    {
                        attackedList[0].transform.GetComponent<AnimationControl>().PlayAnimation(AllAnimationState.attacked);
                    });
                }
                return;
            }
            if (attackedCount == 3 && attackedList[0] == attackedList[1] == attackedList[2])
            {
                for (int i = 0; i < attackedCount; i++)
                {
                    UnityTimer.Start(this, mAttacklength * i, delegate()
                    {
                        attackedList[0].transform.GetComponent<AnimationControl>().PlayAnimation(AllAnimationState.attacked);
                    });
                }
                return;
            }

            UnityTimer.Start(this, times, delegate()
            {
                AudioManagerControl.Instance.PlayAudio(AudioType.Attacked);
                AnimationControl.Instance.PlayAnimation(attackedList, AllAnimationState.attacked);
                UnityTimer.Start(this, mDelayTime, delegate()
                {
                    AnimationControl.Instance.PlayAnimation(attackedList, AllAnimationState.stand);
                });
            });
        }
    }

    /// <summary>
    ///处理死亡的动作
    /// </summary>
    /// <param name="attackedList"></param>
    /// <param name="deadList"></param>
    private void AttackOfDeadManage(List<GameObject> deadList)
    {
        if (deadList != null && deadList.Count >= 0)
        {
            float deleteDeadTime = 2.0f;
            foreach (GameObject obj in deadList)
            {
                if (obj == null)
                    continue;
                deleteDeadTime = obj.GetComponent<Animation>()["die"].length;
            }

            UnityTimer.Start(this, mDelayTime, delegate()
            {
                AnimationControl.Instance.PlayAnimation(deadList, AllAnimationState.die);
                StartFightRes res = null;
                for (int i = 0; i < deadList.Count; i++)
                {
                    if (deadList[i] != null)
                    {
                        GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>().OnDestoryArmycontent(deadList[i].name);
                        res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(int.Parse(deadList[0].name.Substring(4)));
                    }
                }
                if (res != null)
                {
                    ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(res.getArmyType());
                    AudioManagerControl.Instance.PlayAudio(armyInfo.DeadMusic,0);
                }
                AnimationControl.Instance.DestoryDeadPlayer(deadList, deleteDeadTime);
            });
        }
    }

    /// <summary>
    /// 使用buff受击和死亡的动作的处理
    /// </summary>
    /// <param name="destAttackedInfo"></param>
    public void AttackEdAndDead(string destAttackedInfo)
    {
        if (destAttackedInfo == "")
        {
            return;
        }
        LoseBlood(destAttackedInfo);

        List<GameObject> attackedList = new List<GameObject>();
        List<GameObject> deadList = new List<GameObject>();
        string[] attackedInfos = destAttackedInfo.Split(',');
        for (int i = 0; i < attackedInfos.Length; i++)
        {
            string[] attackedOfMes = attackedInfos[i].Split(':');
            mAttackedGroup = InitToFight.Instance.GetArmyByGroupId(int.Parse(attackedOfMes[0]));
            mAttacked = InitToFight.Instance.GetArmyByGroupId(int.Parse(attackedOfMes[0]));
            if (int.Parse(attackedOfMes[2]) <= 0)
            {
                deadList.Add(mAttackedGroup);
            }
            else
            {
                attackedList.Add(mAttackedGroup);
            }
        }
        AttackOfDeadManage(deadList);
        AttackOfAttacked(attackedList,0.5f);
    }

    /// <summary>
    /// 处理掉血
    /// </summary>
    /// <param name="destAttackedInfo"></param>
    public void LoseBlood(string destAttackedInfo)
    {
        if (destAttackedInfo == "")
        {
            return;
        }
        string[] attackedInfos = destAttackedInfo.Split(',');
        for (int i = 0; i < attackedInfos.Length; i++)
        {
            if (attackedInfos[i] != "")
            {
                string[] attackedOfMes = attackedInfos[i].Split(':');
                mAttackedGroup = InitToFight.Instance.GetArmyByGroupId(int.Parse(attackedOfMes[0]));
                mAttacked = InitToFight.Instance.GetArmyByGroupId(int.Parse(attackedOfMes[0]));
                List<LoseBloodInfo> LoseBloodInfoList = new List<LoseBloodInfo>();
                LoseBloodInfo lostBloodInfo = new LoseBloodInfo();
                lostBloodInfo.Target = mAttackedGroup;
                lostBloodInfo.LoseBloodNum = int.Parse(attackedOfMes[3]);
                lostBloodInfo.LoseArmyNum = int.Parse(attackedOfMes[4]);
                lostBloodInfo.Height = 1.3f;
                LoseBloodInfoList.Add(lostBloodInfo);
                if (GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>() != null)
                {
                    if (attackedOfMes[2] != "" && mAttackedGroup != null)
                    {
                        GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>().ChangeArmyContent(mAttackedGroup.name, attackedOfMes[2]);
                    }
                }

                if (mAttackedGroup != null)
                {
                    if (mAttackGroup != null)
                    {
                        mAttackGroup.transform.LookAt(mAttackedGroup.transform.position);
                    }
                }

                if (LoseBloodInfoList != null && LoseBloodInfoList.Count >= 0)
                {
                    GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>().SetLoseBloodLabel(LoseBloodInfoList);
                }
            }
        }
    }

    /// <summary>
    /// 创建攻击技能特效
    /// </summary>
    /// <param name="attackGroupId"></param>
    /// <param name="attackedInfo"></param>
    /// <param name="skillId"></param>
    /// <returns></returns>
    public IEnumerator CreateAttackEffects(int attackGroupId, string attackedInfo, string skillId)
    {
        if (attackGroupId != 0)
        {
            string attackedId = "";
            if (skillId != "")
            {
                string[] attackedInfos = skillId.Split(',');
                for (int i = 0; i < attackedInfos.Length; i++)
                {
                    attackedId = attackedInfos[i].Split(':')[0];
                }
            }
            else
            {
                string[] attackedInfos = attackedInfo.Split(',');
                for (int i = 0; i < attackedInfos.Length; i++)
                {
                    attackedId = attackedInfos[i].Split(':')[0];
                }
            }

            StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(attackGroupId);
            if (skillId != "")
            {
                float animationEnd = 0;
                string[] attackedInfos = skillId.Split(',');
                for (int i = 0; i < attackedInfos.Length; i++)
                {
                    InitToFight fight = InitToFight.Instance;
                    GameObject attack = fight != null ? fight.GetArmyByGroupId(attackGroupId) : null;
                    Animation animation = attack != null ? attack.GetComponent<Animation>() : null;
                    AnimationState attackState = animation != null ? animation["attack"] : null;
                    if (attackState == null) continue;
                    float attackLength = attackState.length;
                    animationEnd = attackLength * 0.8f;
                    string[] skillinfo = attackedInfos[i].Split(':');
                    int skillGroupId = skillinfo[0] != "" ? int.Parse(skillinfo[0]) : 0;
                    GameObject skillAttack = fight.GetArmyByGroupId(skillGroupId);
                    UnityTimer.Start(this, i * animationEnd, delegate()
                    {
                        // Timers can outlive an actor or the battle they were scheduled for.
                        if (this == null || !isActiveAndEnabled || attack == null || fight == null ||
                            InitToFight.Instance != fight || fight.GetArmyByGroupId(attackGroupId) != attack) return;
                        if (skillinfo[0] != "" && skillinfo[1] != "")
                        {
                            // A reaction skill can belong to a different unit from the base action.
                            if (skillAttack == null || fight.GetArmyByGroupId(skillGroupId) != skillAttack) return;
                            ArmySkillInfo armySkillInfo = XMLManager.ArmySkillInfo.GetArmySkillByNo(int.Parse(skillinfo[1]));
                            mDelayTime = attackLength * 0.5f;
                            if (armySkillInfo != null)
                            {
                                //技能声音的播放
                                if (armySkillInfo.SkillMusic != "")
                                {
                                    UnityTimer.Start(this, attackLength * 0.2f, delegate()
                                    {
                                        if (this != null && isActiveAndEnabled && attack != null && fight != null &&
                                            InitToFight.Instance == fight && fight.GetArmyByGroupId(attackGroupId) == attack &&
                                            skillAttack != null && fight.GetArmyByGroupId(skillGroupId) == skillAttack &&
                                            AudioManagerControl.Instance != null)
                                            AudioManagerControl.Instance.PlayAudio(armySkillInfo.SkillMusic, 0);
                                    });
                                }

                                GameObject skillNameView = GUIManager.Instance != null
                                    ? GUIManager.Instance.GetUIView(UIConfig.ShowSkillName) : null;
                                ShowSkillName skillName = skillNameView != null ? skillNameView.GetComponent<ShowSkillName>() : null;
                                if (skillName != null)
                                    skillName.SetSkillName(skillAttack, armySkillInfo.Name);

                                if (armySkillInfo.Effect == "effect_gulong" || armySkillInfo.Effect=="effect_lvlong")
                                {
                                    if (armySkillInfo.Effect != "")
                                    {
                                        Transform effectTransform = skillAttack.transform.Find(armySkillInfo.Effect == "effect_gulong"
                                            ? "Bip01/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 Neck1/Bip01 Head/Bone10/huoyan"
                                            : "Bip01/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 Neck1/Bip01 Head/effect_LvLong");
                                        // Optional particles are attached to the skill owner, not the base action owner.
                                        if (effectTransform != null)
                                        {
                                            GameObject effect = effectTransform.gameObject;
                                            effect.SetActive(true);
                                            if (armySkillInfo.PullCamera == 1 && skillAttack != null)
                                            {
                                                CameraMove(skillAttack, effect);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (armySkillInfo.Effect != "")
                                    {
                                        GameObject skillEffect = null;
                                        if (InitGame.Instance.GetCurrentSceneAssetPrefab(armySkillInfo.Effect) != null)
                                            skillEffect = InitGame.Instance.GetCurrentSceneAssetPrefab(armySkillInfo.Effect);
                                        if (skillEffect == null)
                                            return;
                                        if (armySkillInfo.SkillType == 1)
                                        {
                                            if (skillAttack != null)
                                            {
                                                GameObject go = null;
                                                if (armySkillInfo.EffectTarger == 1)
                                                {
                                                    GameObject traget = InitToFight.Instance.GetArmyByGroupId(int.Parse(skillinfo[2]));
                                                    go = NGUITools.AddChild(traget, skillEffect);
                                                }
                                                else
                                                {
                                                    go = NGUITools.AddChild(skillAttack, skillEffect);
                                                }
                                                go.transform.rotation = skillAttack.transform.rotation;
                                                go.AddComponent<DestoryThisTimed>();
                                            }
                                        }
                                        else
                                        {
                                            if (skillinfo.Length < 3)
                                                return;
                                            if (InitToFight.Instance.GetArmyByGroupId(int.Parse(skillinfo[2])) != null)
                                            {
                                                GameObject traget = InitToFight.Instance.GetArmyByGroupId(int.Parse(skillinfo[2]));
                                                GameObject go = NGUITools.AddChild(traget, skillEffect);
                                                go.transform.rotation = traget.transform.rotation;
                                                go.AddComponent<DestoryThisTimed>();
                                            }
                                        }
                                    }
                                }
                                if (armySkillInfo.SkillShake == 1)           //增加震屏效果
                                {
                                    CameraShock();
                                }
                            }
                        }
                    });
                }
            }
            else
            {
                GameObject attack = InitToFight.Instance.GetArmyByGroupId(attackGroupId);
                GameObject attacked = InitToFight.Instance.GetArmyByGroupId(int.Parse(attackedId));
                if (attack != null && attacked != null)
                {
                    mAttackedlength = attacked.GetComponent<Animation>()["attacked"].length;
                    mDelayTime = attack.GetComponent<Animation>()["attack"].length * 0.5f;
                    Vector3 pos = attacked.transform.localPosition;
                    ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(res.getArmyType());
                    UnityTimer.Start(this, attack.GetComponent<Animation>()["attack"].length * 0.2f, delegate()
                    {
                        AudioManagerControl.Instance.PlayAudio(armyInfo.AttackMusic, 0);
                    });


                    //技能相关
                    if (armyInfo.getAttackEffect() != "")
                    {
                        GameObject skillEffect = null;
                        if (InitGame.Instance.GetCurrentSceneAssetPrefab(armyInfo.getAttackEffect()) != null)
                            skillEffect = InitGame.Instance.GetCurrentSceneAssetPrefab(armyInfo.getAttackEffect());
                        if (armyInfo.AttackType == "2")
                        {
                            GameObject go = NGUITools.AddChild(this.gameObject, skillEffect);
                            go.transform.localPosition = InitToFight.Instance.GetArmyByGroupId(attackGroupId).transform.localPosition;
                            TweenPosition.Begin(go, 0.3f, pos);
                            Destroy(go, 0.3f);
                        }
                        else
                        {
                            GameObject go = NGUITools.AddChild(attack, skillEffect);
                            go.AddComponent<DestoryThisTimed>();
                        }
                    }
                }
            }
        }
        yield return true;
    }

    /// <summary>
    /// 创建被攻击特效
    /// </summary>
    public IEnumerator CreateAttackedEffects(int attackGroupId, string attackedInfo)
    {
        string[] attackedInfos = attackedInfo.Split(',');
        string attackedId = "";
        for (int i = 0; i < attackedInfos.Length; i++)
        {
            string[] attackedOfMes = attackedInfos[i].Split(':');
            attackedId = attackedOfMes[0];
        }
        StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(attackGroupId);
        GameObject attackedEffect = null;
        ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(res.getArmyType());
        if (InitGame.Instance.GetCurrentSceneAssetPrefab(armyInfo.AttackedEffect) != null)
            attackedEffect = InitGame.Instance.GetCurrentSceneAssetPrefab(armyInfo.AttackedEffect);
        AddAttackedEffect(this.gameObject, attackedEffect, mAttacked);
        yield return true;
    }

    private GameObject AddAttackedEffect(GameObject parent, GameObject prefab, GameObject player)
    {
        GameObject go = null;
        if (player == null)
            return null;
        Vector3 attackedPos = new Vector3(player.transform.position.x, 1.3f, player.transform.position.z);
        if (parent != null && prefab != null)
        {
            go = GameObject.Instantiate(prefab) as GameObject;
            if (go != null)
            {
                Transform t = go.transform;
                t.parent = parent.transform;
                t.localPosition = attackedPos;
                t.localRotation = player.transform.localRotation;
                t.localScale = new Vector3(1, 1, 1);
                go.AddComponent<DestoryThisTimed>();
            }
        }
        return go;
    }

    /// <summary>
    /// 相机移动
    /// </summary>
    private void CameraMove(GameObject go, GameObject effect)
    {
        if (!mCameraShock.transform.GetComponent<TBPanOfFight>())
        {
            Quaternion rotationGo = Quaternion.identity;
            Vector3 cameraRotation = new Vector3(36, go.transform.localRotation.y - 30, go.transform.localRotation.z);
            rotationGo.eulerAngles = cameraRotation;
            Vector3 cameraPositionGo = new Vector3(go.transform.localPosition.x + 5, go.transform.localPosition.y + 8, go.transform.localPosition.z - 10);
            mCamera.transform.localPosition = cameraPositionGo;
            mCamera.transform.localRotation = rotationGo;
            UnityTimer.Start(this, 2f, delegate()
            {
                TweenPosition.Begin(mCamera, 1.0f, mPosTo);
                TweenRotation.Begin(mCamera, 1.0f, mRotationTo);
            });
        }
        UnityTimer.Start(this, 2f, delegate()
        {
            effect.SetActive(false);
        });
    }

    /// <summary>
    /// 相机抖动
    /// </summary>
    public void CameraShock()
    {
         if (!mCameraShock.transform.GetComponent<TBPanOfFight>())
        {
            GameObject cameraShock = this.transform.Find("CameraShock/CameraShockChild").gameObject;
            cameraShock.GetComponent<Animation>()["Take 001"].speed = 0.8f;
            cameraShock.GetComponent<Animation>().Play("Take 001");
            UnityTimer.Start(this, cameraShock.GetComponent<Animation>()["Take 001"].length + 0.5f, delegate()
            {
                if (cameraShock.transform.position != Vector3.zero)
                {
                    cameraShock.transform.position = Vector3.zero;
                    cameraShock.transform.rotation = Quaternion.identity;
                }
            });
        }
    }

    /// <summary>
    /// 游戏结束
    /// </summary>
    /// <param name="isWin"></param>
    /// <param name="myLostList"></param>
    /// <param name="otherLostList"></param>
    public void GameOver(int winnerId, ArrayList endList, int heroId, int targetHeroId, string dropItem, int heroIdExp, int repute, int ftype, string resource)
    {
        float endTime = 0;
        if (bUseSkill)
        {
            endTime = 1.0f;
        }
        UnityTimer.Start(this, endTime, delegate()
        {
            List<GroupVo2> myLostList = new List<GroupVo2>();
            List<GroupVo2> otherLostList = new List<GroupVo2>();
            bool isWin;
            if (winnerId == ModelManager.GetModel<RoleModelManager>().MainRoleId)
            {
                isWin = true;
            }
            else
            {
                isWin = false;
            }
            foreach (GroupVo2 vo2 in endList)
            {
                if (vo2.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId)
                {
                    myLostList.Add(vo2);
                }
                else
                {
                    otherLostList.Add(vo2);
                }
            }
            List<FightOverRewardItemInfo> info = new List<FightOverRewardItemInfo>();
            if (dropItem != null)
            {
                string[] dropItems = dropItem.Split(';');
                if (dropItems != null && dropItems.Length > 0)
                {
                    for (int idx = 0; idx < dropItems.Length; idx++)
                    {
                        if (dropItems[idx].Length <= 2)
                            continue;
                        FightOverRewardItemInfo item = new FightOverRewardItemInfo();
                        item.RewardId = int.Parse(dropItems[idx].Split(':')[0]);
                        item.RewardNum = int.Parse(dropItems[idx].Split(':')[1]);
                        info.Add(item);
                    }
                }
            }
            GUIManager.Instance.AddUIView(UIConfig.BattleOverPanel);
            GUIManager.Instance.GetUIView(UIConfig.BattleOverPanel).GetComponent<FightOverControl>().SetDate(isWin, myLostList, otherLostList, heroId, targetHeroId, info, heroIdExp, repute, ftype, resource);
        });
    }
}