using System;

public class SkillInfo
{
    private string no;                //技能ID
    public string No
    {
        get { return this.no; }
        set { this.no = value; }
    }

    private string name;              //技能名
    public string Name
    {
        get { return this.name; }
        set { this.name = value; }
    }

    private int level;             //魔法等级
    public int Level
    {
        get { return this.level; }
        set { this.level = value; }
    }

    private string lastskill;         //上一级魔法
    public string LaseSkill
    {
        get { return this.lastskill; }
        set { this.lastskill = value; }
    }

    private string nextskill;         //下一级魔法
    public string NextSkill
    {
        get { return this.nextskill; }
        set { this.nextskill = value; }
    }

    private string skillId;//关联魔法ID  作者:关联魔法属性表中的ID
    public string SkillId
    {
        get { return this.skillId; }
        set { this.skillId = value; }
    }
    
    private int line;//(魔法类型)  作者:1.破坏系2.光明系3.黑暗系4.召唤系
    public int Line
    {
        get { return this.line; }
        set { this.line = value; }
    }
    //研究所需资源道具限制
    private string studyProp;//(研究道具)
    public string StudyProp
    {
        get { return this.studyProp; }
        set { this.studyProp = value; }
    }
    private int propNum1;//(研究道具数量)
    public int PropNum1
    {
        get { return this.propNum1; }
        set { this.propNum1 = value; }
    }
    private int studyGold;//(研究消耗金币)
    public int StudyGold
    {
        get { return this.studyGold; }
        set { this.studyGold = value; }
    }
    private int studyWood;//(研究消耗木材)  
    public int StudyWood
    {
        get { return this.studyWood; }
        set { this.studyWood = value; }
    }
    private int studyRock;//(研究消耗矿石)  
    public int StudyRock
    {
        get { return this.studyRock; }
        set { this.studyRock = value; }
    }
    private int studyCrystal;//(研究消耗水晶)  
    public int StudyCrystal
    {
        get { return this.studyCrystal; }
        set { this.studyCrystal = value; }
    }
    private int studytitle;//(研究需求主城等级)  作者:研究需求主城等级
    public int StudyTitle
    {
        get { return this.studytitle; }
        set { this.studytitle = value; }
    }
    private long odds;//研究道具几率
    public long Odds
    {
        get { return this.odds; }
        set { this.odds = value; }
    }
    //升级所需资源道具限制
    private string lvProp;//(升级道具)
    public string LvProp
    {
        get { return this.lvProp; }
        set { this.lvProp = value; }
    }
    private int propNum2;// (道具数量)
    public int PropNum2
    {
        get { return this.propNum2; }
        set { this.propNum2 = value; }
    }
    private int goldCost;//(升级消耗金币)  
    public int GoldCost
    {
        get { return this.goldCost; }
        set { this.goldCost = value; }
    }
    private int woodCost;//(升级消耗木材)
    public int WoodCost
    {
        get { return this.woodCost; }
        set { this.woodCost = value; }
    }
    private int rockCost;//(升级消耗矿石)  
    public int RockCost
    {
        get { return this.rockCost; }
        set { this.rockCost = value; }
    }
    private int crystalCost;//(升级消耗水晶)  
    public int CrystalCost
    {
        get { return this.crystalCost; }
        set { this.crystalCost = value; }
    }
    //分解技能
    private string resolveProp;//分解道具
    public string ResolveProp
    {
        get { return this.resolveProp; }
        set { this.resolveProp = value; }
    }
    private int propNum3;//分解数量
    public int PropNum3
    {
        get { return this.propNum3; }
        set { this.propNum3 = value; }
    }
    private int goldGet;//获得金币
    public int GoldGet
    {
        get { return this.goldGet; }
        set { this.goldGet = value; }
    }
    private int woodGet;//获得木头
    public int WoodGet
    {
        get { return this.woodGet; }
        set { this.woodGet = value; }
    }
    private int rockGet;//获得石头
    public int Rockget
    {
        get { return this.rockGet; }
        set { this.rockGet = value; }
    }
    private int crystalGet;//获得水晶
    public int CrystalGet
    {
        get { return this.crystalGet; }
        set { this.crystalGet = value; }
    }

    //升级后增加的属性
    private int skillLevelTarget;//(升级增加属性)  作者:1.增加伤害2.增加N3.增加回合4.减少MP5.增加属性百分比
    public int SkillLevelTarget
    {
        get { return this.skillLevelTarget; }
        set { this.skillLevelTarget = value; }
    }
    private int skillLevelTargetNum;//(属性改变数值)  作者:对应SkillLevelTarget
    public int SkillLevelTargetNum
    {
        get { return this.skillLevelTargetNum; }
        set { this.skillLevelTargetNum = value; }
    }
    private string skillDescribe;//魔法描述
    public string SkillDescribe
    {
        get { return this.skillDescribe; }
        set { this.skillDescribe = value; }
    }
    private int skillOrder;//魔法等阶
    public int SkillOrder
    {
        get { return this.skillOrder; }
        set { this.skillOrder = value; }
    }
    private string skillImage;//魔法图标
    public string SkillImage
    {
        get { return this.skillImage; }
        set { this.skillImage = value; }
    }
    private int costNum; // 升级需要消耗的碎片。
    public int CostNum
    {
        get { return costNum; }
        set { costNum = value; }
    }

    private int costMp; //使用技能消耗的魔法值
    public int CostMp
    {
        get { return costMp; }
        set { costMp = value; }
    }
}
