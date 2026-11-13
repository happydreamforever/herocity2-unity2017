//using UnityEngine;
//using System.Collections;
//using System.Collections.Generic;

//public class InitToMagicTower : MonoBehaviour
//{
//    public Dictionary<int, string> mAllSkillID = new Dictionary<int, string>();

//    static private InitToMagicTower mInstance;
//    static public InitToMagicTower Instance
//    {
//        set
//        {
//            mInstance = value;
//        }
//        get
//        {
//            return mInstance;
//        }
//    }

//    // Use this for initialization
//    void Awake()
//    {
//        mInstance = this;
//    }

//    void Start()
//    {
//        SendMessageOfMagicTower.Instance.SendMessageOfGetAllSkill();
//    }


//    /// <summary>
//    /// 显示技能面板信息
//    /// </summary>
//    /// <param name="skillInfo"></param>
//    /// <param name="skillID"></param>
//    public void ShowSkillPanelInfo(string skillInfo, int skillID)
//    {
//        if (skillInfo == null)
//            return;
//        mAllSkillID.Clear();
//        string[] skillNum = skillInfo.Split(';');
//        int skillCount = skillNum.Length;
//        for (int i = 0; i < skillCount; i++)
//        {
//            MagicTowerControl.Instance.SetSkillBar(i, skillNum[i]);
//            if (!mAllSkillID.ContainsKey(i))
//            {
//                mAllSkillID.Add(i, skillNum[i]);
//            }
//        }

//        if (skillID == 0)
//        {
//            skillID = int.Parse(GetSkillInfoByIndex(0));
//        }
//        else
//        {
//            MagicTowerControl.Instance.SetEquipSkillIcon( skillID.ToString());
//        }

//        if (MagicTowerControl.Instance.mLevelUpSkillID > 0)
//        {
//            ShowLevelUpMsgBox(MagicTowerControl.Instance.mLevelUpSkillID.ToString());
//        }

//        MagicTowerControl.Instance.mLevelUpSkillID = skillID;
//        MagicTowerControl.Instance.ShowCurSkillDescribe(skillID.ToString());
//        MagicTowerControl.Instance.SetCurSkillIcon(skillID.ToString());
//        ShowLevelUpNeed(skillID.ToString());
//    }

//    /// <summary>
//    /// 显示技能面板信息
//    /// </summary>
//    /// <param name="skillID"></param>
//    public void ShowSkillPanelInfo(int skillID)
//    {
//        MagicTowerControl.Instance.ShowCurSkillDescribe(skillID.ToString());
//        MagicTowerControl.Instance.SetCurSkillIcon(skillID.ToString());
//        MagicTowerControl.Instance.mLevelUpSkillID = skillID;
//    }

//    /// <summary>
//    /// 显示技能升级需求
//    /// </summary>
//    /// <param name="skillID"></param>
//    public void ShowLevelUpNeed(string skillID)
//    {
//        SkillInfo skillInfo = XMLManager.Skill.GetSkillById(skillID);
//        MagicTowerControl.Instance.SetSkillLevelUpNeedLabel("WoodLabel", RoleInfo.woodCost + "/" + skillInfo.getWoodCost());
//        MagicTowerControl.Instance.SetSkillLevelUpNeedLabel("OreLabel", RoleInfo.rockCost + "/" + skillInfo.getRockCost());
//        MagicTowerControl.Instance.SetSkillLevelUpNeedLabel("GoldLabel", RoleInfo.goldCost + "/" + skillInfo.getGoldCost());
//        MagicTowerControl.Instance.SetSkillLevelUpNeedLabel("crystalLabel", RoleInfo.crystalCost + "/" + skillInfo.getCrystalCost());
//        MagicTowerControl.Instance.SetSkillLevelUpNeedLabel("TitleOfNobility", "[FFFFFF]" + Global.Text.GetText("TitleOfNobility")+"[-]"+XMLManager.Titles.GetTitleInfo(int.Parse(skillInfo.getDemandtitle())).Name);
//    }

//    /// <summary>
//    /// 技能升级提示
//    /// </summary>
//    /// <param name="skillID"></param>
//    private void ShowLevelUpMsgBox(string skillID)
//    {
//       // GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
//        SkillInfo skillInfo = XMLManager.Skill.GetSkillById(skillID);
//        SkillInfo skillInfoLevel = XMLManager.Skill.GetSkillById(skillInfo.getNextSkill());

//        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("Sure_LevelUp") + skillInfoLevel.getName() + Global.Text.GetText("Sure_LevelUp0") + "LV." + skillInfoLevel.getLevel());
//    }


//    /// <summary>
//    /// 通过索引获取技能ID
//    /// </summary>
//    /// <param name="index"></param>
//    /// <returns></returns>
//    public string GetSkillInfoByIndex(int index)
//    {
//        if (mAllSkillID.ContainsKey(index))
//        {
//            return mAllSkillID[index];
//        }
//        return null;
//    }
//}
