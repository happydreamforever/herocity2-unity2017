using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Resource;

public class InitToFight : MonoBehaviour, EventManager.EventProcessInterface
{
    public Dictionary<int, GameObject> mGroupsOfArmy = new Dictionary<int, GameObject>();               //缓存部队的角色模型
    public Dictionary<int, HeroSkillInfo> mHeroSkill = new Dictionary<int, HeroSkillInfo>();            //缓存英雄技能信息
    public Dictionary<int, StartFightRes> mSiegeInfo = new Dictionary<int, StartFightRes>();            //缓存攻城战城墙，箭塔，投石车的信息

    public List<int> mActionList = new List<int>();

    public int mHeroSkillCount = 0;
    public bool bUIShow = false;
    public int mNpcId = 0;                         //部队对应的角色Id     
    public bool bCreateArmy = false;             //是否开始创建部队
    public int mStartX = 0;                          //起始位置的X
    public int mStartY = 0;                          //起始位置的Y

    private int mFightId = 0;                      //战斗ID
    public int mSkillId = 0;

    public GameObject mMyHero;
    public GameObject mAction;         //当前行动人的特效
    GameObject mHeroEffectBlue = null;
    GameObject mHeroEffectRed = null;
    GameObject mCityWall = null;
    GameObject mCatapult = null;

    Shader roleShader = null;                         //用于获取人物的Shader
    static private InitToFight mInstance;
    static public InitToFight Instance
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

    /// <summary>
    /// 获取战斗ID
    /// </summary>
    public int GetFightId
    {
        set
        {
            mFightId = value;
        }
        get
        {
            return mFightId;
        }
    }

    // Use this for initialization
    void Awake()
    {
        mInstance = this;
        roleShader = Resources.Load("Shader/" + "Transparent-Cutout-Unlit", typeof(Shader)) as Shader;
        EventManager.RegisterEvent(ObjectEvent.SCENE_LOAD_COMP, this);
    }

    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.SCENE_LOAD_COMP, this);
    }

    /// <summary>
    /// 监听资源下载完成时间
    /// </summary>
    /// <param name="evt"></param>
    /// <param name="param"></param>
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.SCENE_LOAD_COMP:
                StartCoroutine(ActionEffect("effects_rolehalo_blue", null));
                StartCoroutine(ActionEffect("effects_rolehalo_red", null));
                CreateActionEffect();
                FightInfo(Global.resp);
                if (Global.BATTLESTATE == Global.BattleState.TheSiegeBattle || Global.BATTLESTATE == Global.BattleState.PveAndSiegeBattle)
                {
                    CreateCityWall();
                    CreateCatapult();
                }
                UnityTimer.Start(this, 2.5f, delegate()
                {
                    SendMessageOfFight.Instance.SendFightSceneReady(GetFightId);
                });
                break;
            default:
                break;
        }
    }

    // Use this for initialization
    void Start()
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Fight);
    }

    /// <summary>
    /// 获取战斗信息
    /// </summary>
    /// <param name="resp"></param>
    private void FightInfo(StartFightResponse resp)
    {
        GetFightId = resp.getFightId();
        ReadyToFight.Instance.CacheStartFightResInfo(resp.getList());
        int leftRoleId = 0;
        int rightRoleId = 0;
        int leftSex = 0;
        string leftName = "";
        string leftGuide = "";
        int rightSex = 0;
        string rightName = "";
        string rightGuide = "";
        int rightHeroNo = 0;
        int heroMp = 0;
        foreach (RoleRes roleRes in resp.getRoleList())
        {
            if (roleRes.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId)
            {
                heroMp = roleRes.getMp();
            }
            if (roleRes.getHeroId() != 0 && roleRes.getPosition() == 0)
            {
                Vector3 heroPosition = new Vector3(6.5f, 0.0f, 10.5f);
                Vector3 heroRotation = new Vector3(0, 90, 0);
                HeroInfo heroInfo = XMLManager.HeroInfo.GetHeroInfoByNo(roleRes.getHeroId());
                if (InitGame.Instance.GetCurrentSceneAssetPrefab(heroInfo.HeroModel) != null)
                    GreateHero(InitGame.Instance.GetCurrentSceneAssetPrefab(heroInfo.HeroModel), heroPosition, heroRotation, "LeftHero");
                if (roleRes.getRoleId() != 0)
                {
                    if (roleRes.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId)
                    {
                        leftRoleId = roleRes.getRoleId();
                    }
                    else
                    {
                        rightRoleId = roleRes.getRoleId();
                    }
                }
                leftSex = roleRes.getSex();
                leftName = roleRes.getName();
            }
            if (roleRes.getHeroId() != 0 && roleRes.getPosition() == 1)
            {
                Vector3 heroPosition = new Vector3(24, 0, 16);
                Vector3 heroRotation = new Vector3(0, 270, 0);
                HeroInfo heroInfo = XMLManager.HeroInfo.GetHeroInfoByNo(roleRes.getHeroId());
                if (InitGame.Instance.GetCurrentSceneAssetPrefab(heroInfo.HeroModel) != null)
                    GreateHero(InitGame.Instance.GetCurrentSceneAssetPrefab(heroInfo.HeroModel), heroPosition, heroRotation, "RightHero");
                if (roleRes.getRoleId() != 0)
                {
                    if (roleRes.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId)
                    {
                        leftRoleId = roleRes.getRoleId();
                        heroMp = roleRes.getMp();
                    }
                    else
                    {
                        rightRoleId = roleRes.getRoleId();
                    }
                }
                rightSex = roleRes.getSex();
                rightName = roleRes.getName();
                rightHeroNo = roleRes.getHeroId();
            }
            if (roleRes.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId && roleRes.getSkillInfos() != "")
            {
                string[] heroSkillInfo = roleRes.getSkillInfos().Split(',');
                mHeroSkillCount = heroSkillInfo.Length;
                Global.HeroMagicCount = heroSkillInfo.Length;
                for (int i = 0; i < mHeroSkillCount; i++)
                {
                    HeroSkillInfo heroSkill = new HeroSkillInfo();
                    heroSkill.skillId = int.Parse(heroSkillInfo[i].Split(':')[0]);
                    heroSkill.skillLevel = int.Parse(heroSkillInfo[i].Split(':')[1]);
                    heroSkill.skillLevelId = int.Parse(heroSkillInfo[i].Split(':')[2]);
                    if (!InitToFight.Instance.mHeroSkill.ContainsKey(i))
                        InitToFight.Instance.mHeroSkill.Add(i, heroSkill);
                }
            }
        }

        foreach (StartFightRes responseList in resp.getList())
        {
            ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(responseList.getArmyType());
            if (armyInfo == null)
            {
                if (mSiegeInfo.ContainsKey(responseList.getGroupId()))
                    mSiegeInfo.Remove(responseList.getGroupId());
                mSiegeInfo.Add(responseList.getGroupId(), responseList);
            }
            else
            {
                if (InitGame.Instance.GetCurrentSceneAssetPrefab(armyInfo.getModel()) != null)
                    CreateGroupOfArmy(this.gameObject, InitGame.Instance.GetCurrentSceneAssetPrefab(armyInfo.getModel()), responseList.getRoleId(), responseList.getGroupId(), responseList.getInitMembers(), responseList.getX(), responseList.getY(), responseList.getPosition());
            }
        }
        bCreateArmy = true;
        GetActionList(resp.getActionList(), 0);

        UnityTimer.Start(this, 0.3f, delegate()
        {
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().ShowTopHero(leftRoleId, rightRoleId);
        });
        UnityTimer.Start(this, 0.5f, delegate()
        {
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().ShowPlayInfo(leftSex, leftName, leftGuide, rightSex, rightName, rightGuide, rightHeroNo);
            MagicOfHero.Instance.mHeroInittialMP = heroMp;
            MagicOfHero.Instance.mCurMp = heroMp;
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().SetHeroSkillMP(heroMp);
            if (GetHeroSkillInfoByIndex(0) == null)
            {
                GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().BoolCanOnClickSkillChoose(false);
            }
        });
    }

    private void CreateActionEffect()
    {
        if (InitGame.Instance.GetCurrentSceneAssetPrefab("effects_action") != null)
        {
            mAction = NGUITools.AddChild(this.gameObject, InitGame.Instance.GetCurrentSceneAssetPrefab("effects_action"));
            mAction.transform.localScale = new Vector3(0.85f, 0.85f, 0.85f);
        }
    }

    /// <summary>
    /// 创建攻城战城墙
    /// </summary>
    private void CreateCityWall()
    {

        WallPointXMLInfo wallPointXmlInfo = XMLManager.WallPoint.GetWallInfoByNo(Global.SiegeRace);
        if (wallPointXmlInfo != null)
        {
            Debug.Log("SiegeRace:" + Global.SiegeRace + "," + wallPointXmlInfo.Name);
        }
        else
        {
            Debug.Log("SiegeRace:" + Global.SiegeRace);
        }
        if (InitGame.Instance.GetCurrentSceneAssetPrefab(wallPointXmlInfo.Name) != null)
            mCityWall = NGUITools.AddChild(this.gameObject, InitGame.Instance.GetCurrentSceneAssetPrefab(wallPointXmlInfo.Name));
        mCityWall.AddComponent<TheSiegeOfBattle>();
        mCityWall.transform.position = new Vector3(wallPointXmlInfo.PointX, wallPointXmlInfo.PointY, wallPointXmlInfo.PointZ);
        mCityWall.transform.localScale = new Vector3(1, 1, 0.9f);
        mCityWall.transform.name = "CityWall";
    }

    /// <summary>
    /// 创建投石车
    /// </summary>
    private void CreateCatapult()
    {
        if (InitGame.Instance.GetCurrentSceneAssetPrefab("catapult") != null)
            mCatapult = NGUITools.AddChild(this.gameObject, InitGame.Instance.GetCurrentSceneAssetPrefab("catapult"));
        mCatapult.transform.name = "Catapult";
        mCatapult.transform.position = new Vector3(6, 0, 14);
        mCatapult.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
        Vector3 catapulaRotation = new Vector3(0, 180, 0);
        Quaternion rotation = Quaternion.identity;
        rotation.eulerAngles = catapulaRotation;
        mCatapult.transform.rotation = rotation;
    }

    /// <summary>
    /// 加载当前行动人的特效
    /// </summary>
    /// <param name="effectName"></param>
    /// <returns></returns>
    public IEnumerator ActionEffect(string effectName, GameObject parent)
    {

        if (effectName == "effects_rolehalo_blue")
        {
            if (InitGame.Instance.GetCurrentSceneAssetPrefab("effects_rolehalo_blue") != null)
                mHeroEffectBlue = InitGame.Instance.GetCurrentSceneAssetPrefab("effects_rolehalo_blue");
        }
        else if (effectName == "effects_rolehalo_red")
        {
            if (InitGame.Instance.GetCurrentSceneAssetPrefab("effects_rolehalo_red") != null)
                mHeroEffectRed = InitGame.Instance.GetCurrentSceneAssetPrefab("effects_rolehalo_red");
        }
        else
        {
            if (InitGame.Instance.GetCurrentSceneAssetPrefab("effect_zdks") != null)
            {
                GameObject go = GameObject.Instantiate(InitGame.Instance.GetCurrentSceneAssetPrefab("effect_zdks")) as GameObject;
                go.transform.position = new Vector3(15, 5, 12);
                go.transform.localScale = new Vector3(0.25f, 0.25f, 1);
                Vector3 effectRotation = new Vector3(300, 180, 0);
                Quaternion rotation = Quaternion.identity;
                rotation.eulerAngles = effectRotation;
                go.transform.rotation = rotation;
                go.AddComponent<DestoryThisTimed>();
                go.transform.GetComponent<DestoryThisTimed>().DesTimes = 1f;
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhandoukaishi);

            }
        }
        yield return true;
    }

    /// <summary>
    /// 根据X，Y获取部队的坐标
    /// </summary>
    /// <param name="groupX"></param>
    /// <param name="groupY"></param>
    /// <returns></returns>
    public Vector3 AchieveGroupPos(int groupX, int groupY)
    {
        float groupPosX = (float)groupX * 1.49f + 8.5f;
        float groupPosY = 18.5f - (float)groupY * 1.49f;
        Vector3 groupPos = new Vector3(groupPosX, 0.1f, groupPosY);
        return groupPos;
    }

    /// <summary>
    /// 创建Hero
    /// </summary>
    /// <param name="preafb"></param>
    /// <returns></returns>
    public GameObject GreateHero(GameObject preafb, Vector3 heroPosition, Vector3 heroRotation, string heroName)
    {
        if (preafb == null)
            return null;
        GameObject go = GameObject.Instantiate(preafb) as GameObject;
        GameObject parent = this.gameObject;
        GameObject effectOfHero = null;
        if (heroName == "LeftHero")
        {
            effectOfHero = mHeroEffectBlue;
            mMyHero = go;
        }
        else
        {
            effectOfHero = mHeroEffectRed;
        }

        if (go != null && parent != null && effectOfHero != null)
        {
            Transform t = go.transform;
            t.parent = parent.transform;
            t.transform.position = heroPosition;
            Vector3 roleRotation = heroRotation;
            Quaternion rotation = Quaternion.identity;
            rotation.eulerAngles = roleRotation;
            t.transform.localRotation = rotation;
            t.transform.name = heroName;
            NGUITools.AddChild(go, effectOfHero).transform.localPosition = new Vector3(0, 0.1f, 0);
        }
        foreach (SkinnedMeshRenderer smr in go.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            smr.material.shader = roleShader;
        }
        go.AddComponent<AnimationControl>();

        return go;
    }

    /// <summary>
    /// 创建部队方阵
    /// </summary>
    /// <param name="parent">添加到父物体</param>
    /// <param name="preafb">被添加的子物体</param>
    /// <param name="roleId">角色ID</param>
    /// <param name="groupId">方阵ID</param>
    /// <param name="groupMembers">方阵数量</param>
    /// <param name="groupX">方阵的X坐标</param>
    /// <param name="groupY">方阵的Y坐标</param>
    /// <returns></returns>
    public GameObject CreateGroupOfArmy(GameObject parent, GameObject preafb, int roleId, int groupId, int groupMembers, int groupX, int groupY, int pos)
    {
        GameObject go = GameObject.Instantiate(preafb) as GameObject;
        parent = this.gameObject;
        if (GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel) == null)
        {
            GUIManager.Instance.AddUIView(UIConfig.BattleOtherPanel);
        }
        StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(groupId);
        int armyType = res.getArmyType();
        float radius = 0;

        ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(armyType);

        if (go != null && parent != null)
        {
            Transform t = go.transform;
            t.parent = parent.transform;
            t.transform.name = "army" + groupId.ToString();
            t.transform.position = AchieveGroupPos(groupX, groupY);
            if (armyInfo.getModel() == "230031")
            {
                t.transform.localScale = t.transform.localScale * 0.7f;
            }
            Vector3 roleRotation;
            if (pos == 1)
            {
                roleRotation = new Vector3(0.0f, 90.0f, 0.0f);
                Quaternion rotation = Quaternion.identity;
                rotation.eulerAngles = roleRotation;
                t.transform.localRotation = rotation;
                foreach (SkinnedMeshRenderer smr in go.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    smr.material.shader = roleShader;
                }
                GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>().AddArmyNum(t.transform.name, go, groupMembers.ToString(), 0.2f, Color.blue, false);
            }
            else
            {
                roleRotation = new Vector3(0.0f, 270.0f, 0.0f);
                Quaternion rotation = Quaternion.identity;
                rotation.eulerAngles = roleRotation;
                t.transform.localRotation = rotation;
                foreach (SkinnedMeshRenderer smr in go.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    smr.material.shader = roleShader;
                }
                GUIManager.Instance.GetUIView(UIConfig.BattleOtherPanel).GetComponent<BatlleOtherControl>().AddArmyNum(t.transform.name, go, groupMembers.ToString(), 0.2f, Color.red, true);
            }

            CharacterController characterCtrl = go.AddComponent<CharacterController>();
            characterCtrl.slopeLimit = 45f;
            characterCtrl.stepOffset = 0.3f;
            characterCtrl.center = new Vector3(0.0f, 1.3f, 0.0f);
            characterCtrl.radius = 0.8f;
            characterCtrl.height = 2.3f;
            go.AddComponent<PlayerControl>();
            go.AddComponent<AnimationControl>();
            go.layer = 9;        //9表示Player层
            if (mGroupsOfArmy.ContainsKey(groupId))
                mGroupsOfArmy.Remove(groupId);
            mGroupsOfArmy.Add(groupId, go);
        }
        return go;
    }

    /// <summary>
    /// 获取行动的列表
    /// </summary>
    /// <param name="actionList"></param>
    public void GetActionList(string actionList, float secound)
    {
        mActionList.Clear();
        if (actionList == "")
            return;
        string[] actionInfo = actionList.Split(';');
        int armyCount = actionInfo.Length;
        for (int i = 0; i < actionInfo.Length; i++)
        {
            mActionList.Add(int.Parse(actionInfo[i]));
        }
        UnityTimer.Start(this, secound, delegate()
        {
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().SetArmyMoveImage(armyCount);
            GetActionImage(mActionList);
        });
    }


    /// <summary>
    /// 设置行动顺序头像
    /// </summary>
    /// <param name="actionList"></param>
    public void GetActionImage(List<int> actionList)
    {
        bool isMonster = false;
        bool isMeOrOther = false;
        int armyType = 0;
        List<BattleUIArmyInfo> battleUiArmyInfo = new List<BattleUIArmyInfo>();
        int actionCount = actionList.Count;

        for (int i = 0; i < actionCount; i++)
        {
            StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(actionList[i]);
            if (res == null)
            {
                StartFightRes siegeInfo = InitToFight.Instance.GetSiegeInfoByGroupId(actionList[i]);
                armyType = siegeInfo.getArmyType();
                isMonster = false;
                if (siegeInfo.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId)
                {
                    isMeOrOther = true;
                }
                else
                {
                    isMeOrOther = false;
                }
            }
            else
            {
                armyType = res.getArmyType();
                if (res.getArmyType() >= 230001)
                {
                    isMonster = true;
                }
                else
                {
                    isMonster = false;
                }
                if (res.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId)
                {
                    isMeOrOther = true;
                }
                else
                {
                    isMeOrOther = false;
                }
            }
            BattleUIArmyInfo uiArmyInfo = new BattleUIArmyInfo();
            uiArmyInfo.Id = armyType.ToString();// ;
            uiArmyInfo.IsMonster = isMonster;
            uiArmyInfo.IsMeorOther = isMeOrOther;
            battleUiArmyInfo.Add(uiArmyInfo);
        }
        GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().SetCurArmyIcon(actionList[0]);
        GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().SetArmyMoveList(battleUiArmyInfo);
    }

    /// <summary>
    /// 根据GroupId获取部队
    /// </summary>
    /// <param name="groupId"></param>
    /// <returns></returns>
    public GameObject GetArmyByGroupId(int groupId)
    {
        if (mGroupsOfArmy.ContainsKey(groupId))
        {
            return mGroupsOfArmy[groupId];
        }
        return null;
    }

    /// <summary>
    /// 根据GrouipId获取城墙及箭塔信息
    /// </summary>
    /// <param name="groupId"></param>
    /// <returns></returns>
    public StartFightRes GetSiegeInfoByGroupId(int groupId)
    {
        if (mSiegeInfo.ContainsKey(groupId))
        {
            return mSiegeInfo[groupId];
        }
        return null;
    }
    /// <summary>
    /// 根据技能索引
    /// </summary>
    /// <param name="skillIndex"></param>
    /// <returns></returns>
    public HeroSkillInfo GetHeroSkillInfoByIndex(int skillIndex)
    {
        if (mHeroSkill.ContainsKey(skillIndex))
            return mHeroSkill[skillIndex];
        return null;
    }
}

public class HeroSkillInfo
{
    public int skillId;
    public int skillLevel;
    public int skillLevelId;
}