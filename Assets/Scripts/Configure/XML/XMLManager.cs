using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Reflection;
using UnityEngine;

/// <summary>
/// XML配置管理器
/// author: tianyt
/// </summary>
public class XMLManager
{
    // XML管理器状态定义
	public const int STATUS_DESTROY = 0;		// 已销毁
	public const int STATUS_CREATED = 1;		// 已创建
    
    private static List<XMLBaseProcessor> group = new List<XMLBaseProcessor>(); // XML对象组
    private static int s_status = 0;				// XML管理器状态

    private static Dictionary<string, TextAsset> xmlFileIndex;// XML文件索引


    /// <summary>
    /// 实例化XML对象
    /// </summary>
    /// <param Name="className">serviceClass XML类</param>
    /// <returns>XML对象</returns>
    public static XMLBaseProcessor Instantiate(string className)
    {
        XMLBaseProcessor obj = Activator.CreateInstance(Type.GetType(className, true)) as XMLBaseProcessor;
        group.Add(obj);
        return group[group.Count -1];
    }

    public static void Create(object[] xmls)
    {
        xmlFileIndex = new Dictionary<string, TextAsset>();
        // 从XML包中获取XML文件内容，并建立XML文件索引
        for (int i = 0; i < xmls.Length; i++)
        {
            TextAsset textAsset = xmls[i] as TextAsset;
            if (!xmlFileIndex.ContainsKey(textAsset.name))
            {
                xmlFileIndex.Add(textAsset.name, textAsset);
            }
        }

        // 从XML包中获取XML文件内容，并建立XML文件索引
        int groupCount = group.Count;
        for (int i = 0; i < groupCount; i++)
        {
            group[i].Open();
        }

        // 清空所有XML文件索引
        if (xmlFileIndex != null && xmlFileIndex.Count > 0)
            xmlFileIndex.Clear();

        xmlFileIndex = null;
        s_status = STATUS_CREATED;
    }

    /// <summary>
    /// 创建XML管理器
    /// </summary>
    /// <returns></returns>
	public static void Create()
	{
        xmlFileIndex = new Dictionary<string, TextAsset>();
        // 从XML包中获取XML文件内容，并建立XML文件索引
        object[] xmls = Resources.LoadAll(UrlManager.GAME_DATA_XML_DIRECTORY, typeof(TextAsset));
        for (int i = 0; i < xmls.Length; i++)
        {
            TextAsset textAsset = xmls[i] as TextAsset;
            if (!xmlFileIndex.ContainsKey(textAsset.name))
            {
                xmlFileIndex.Add(textAsset.name, textAsset);
            }
        }

        // 从XML包中获取XML文件内容，并建立XML文件索引
        int groupCount = group.Count;
        for (int i = 0; i < groupCount; i++)
        {
            group[i].Open();
        }

        // 清空所有XML文件索引
        if (xmlFileIndex != null && xmlFileIndex.Count > 0)
            xmlFileIndex.Clear();

        xmlFileIndex = null;
		s_status = STATUS_CREATED;
	}

    /// <summary>
    /// 根据XML文件名获取XML内容
    /// </summary>
    /// <param Name="?"></param>
    /// <returns></returns>
    public static XmlDocument GetXMLContent(string fileName)
    {
        if (xmlFileIndex != null && xmlFileIndex.ContainsKey(fileName))
        {
            TextAsset textAsset = HeroCityEnglishConfig.Select(xmlFileIndex[fileName], "Config/Games/" + fileName);
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(textAsset.text);

            return xmlDoc;
        }
            return null;
    }

    /// <summary>
    /// 销毁XML管理器
    /// </summary>
    public static void Destroy()
	{
		if (s_status == STATUS_CREATED)
		{
			// 关闭所有注册的XML对象
			int groupCount = group.Count;
			for (int i = 0; i < groupCount; ++i)
			{
				group[i].Close();
			}
		}

		s_status = STATUS_DESTROY;
	}


    /// <summary>
    /// 获取XML管理器状态
    /// </summary>
    /// <returns></returns>
    public static int getStatus()
    {
        return s_status;
    }

    //生成所有xml对象
    //public static ErrorCodeLoader ErrorCode = Instantiate("ErrorCodeLoader") as ErrorCodeLoader;
    public static AttackNpcLoader AttackNpc = Instantiate("AttackNpcLoader") as AttackNpcLoader;
    public static ItemLoader Item = Instantiate("ItemLoader") as ItemLoader;
    public static EquipFragmentLoader EquipFragment = Instantiate("EquipFragmentLoader") as EquipFragmentLoader;
    //public static EquipSuitLoader EquipSuit = Instantiate("EquipSuitLoader") as EquipSuitLoader;
    public static EquipSuitSkillVerLoader EquipSuit = Instantiate("EquipSuitSkillVerLoader") as EquipSuitSkillVerLoader;
    public static BaseInfoLoader baseInfo = Instantiate("BaseInfoLoader") as BaseInfoLoader;
    public static PropLoader Prop = Instantiate("PropLoader") as PropLoader;
    public static SkillLoader Skill = Instantiate("SkillLoader") as SkillLoader;
    public static ChipLoader Chip = Instantiate("ChipLoader") as ChipLoader; 
    public static SysInfoLoader SysInfo = Instantiate("SysInfoLoader") as SysInfoLoader;
    public static ArmyInfoLoader ArmyInfo = Instantiate("ArmyInfoLoader") as ArmyInfoLoader;
    public static ArmySkillInfoLoader ArmySkillInfo = Instantiate("ArmySkillInfoLoader") as ArmySkillInfoLoader;
    public static HeroSpecialityLoader HeroSpeciality = Instantiate("HeroSpecialityLoader") as HeroSpecialityLoader;
    public static HeroInfoLoader HeroInfo = Instantiate("HeroInfoLoader") as HeroInfoLoader;
    public static CityBoxColliderSizeLoader CityBoxCollider = Instantiate("CityBoxColliderSizeLoader") as CityBoxColliderSizeLoader;
    public static MonsterLoader Monster = Instantiate("MonsterLoader") as MonsterLoader;
    public static EventPointXMLLoader EventPoint = Instantiate("EventPointXMLLoader") as EventPointXMLLoader;
    public static FightInfoXMLLoader FightInfo = Instantiate("FightInfoXMLLoader") as FightInfoXMLLoader;
    public static RandomNameLoader RandomPlayerName = Instantiate("RandomNameLoader") as RandomNameLoader;
    public static InformationXMLLoader Information = Instantiate("InformationXMLLoader") as InformationXMLLoader;
    public static ChatXMLLoader Chat = Instantiate("ChatXMLLoader") as ChatXMLLoader;
    public static TrialTowerLoader TrialTower = Instantiate("TrialTowerLoader") as TrialTowerLoader;
   
    /// <summary>
    /// 区域(二级)地图XML数据
    /// </summary>
    public static PlaceAreaXMLLoader PlaceArea = Instantiate("PlaceAreaXMLLoader") as PlaceAreaXMLLoader;
    /// <summary>
    /// 城市(三级)地图XML数据
    /// </summary>
    public static AreaMapsXMLLoader AreaMap = Instantiate("AreaMapsXMLLoader") as AreaMapsXMLLoader;
    /// <summary>
    /// 关卡地图XML数据
    /// </summary>
    public static MissionMapXMLLoader MissionMap = Instantiate("MissionMapXMLLoader") as MissionMapXMLLoader;
    public static MissionLoader Mission = Instantiate("MissionLoader") as MissionLoader;

    public static TitlesLoader Titles = Instantiate("TitlesLoader") as TitlesLoader;

    public static ExpLoader Exp = Instantiate("ExpLoader") as ExpLoader;
    public static MonsterTalkLoader monsterTalk = Instantiate("MonsterTalkLoader") as MonsterTalkLoader;

    public static ArenaAwardInfoLoader arenaAward = Instantiate("ArenaAwardInfoLoader") as ArenaAwardInfoLoader;
    public static ArmyComposeInfoLoader armyCompose = Instantiate("ArmyComposeInfoLoader") as ArmyComposeInfoLoader;
    public static ResourcesBuildLoader ResoutcesBuild = Instantiate("ResourcesBuildLoader") as ResourcesBuildLoader;
    public static RecruitBuildXmlLoader RecuritBuild = Instantiate("RecruitBuildXmlLoader") as RecruitBuildXmlLoader;

    public static GuideInfoInfoLoader Guide = Instantiate("GuideInfoInfoLoader") as GuideInfoInfoLoader;

    public static OreLoader Ore = Instantiate("OreLoader") as OreLoader;
    public static OreMapLoader OreMap = Instantiate("OreMapLoader") as OreMapLoader;

    public static EnhanceLoader Enhance = Instantiate("EnhanceLoader") as EnhanceLoader;
    public static EnhanceConsumeLoader EnhanceConsume = Instantiate("EnhanceConsumeLoader") as EnhanceConsumeLoader;
    public static EnhanceQualityLoader EnhanceQuality = Instantiate("EnhanceQualityLoader") as EnhanceQualityLoader;
    public static LoadingXMLLoader Loading = Instantiate("LoadingXMLLoader") as LoadingXMLLoader;
    public static DailyGiftLoader DailyGift = Instantiate("DailyGiftLoader") as DailyGiftLoader;
    public static LevelGiftLoader LevelGift = Instantiate("LevelGiftLoader") as LevelGiftLoader;
    public static MonsterHeroXMLLoader MonsterHero = Instantiate("MonsterHeroXMLLoader") as MonsterHeroXMLLoader;
    public static CreateHeroLoader CreateHero = Instantiate("CreateHeroLoader") as CreateHeroLoader;
    public static PveTalkLoader PVETalk = Instantiate("PveTalkLoader") as PveTalkLoader;
    public static ShopInfoLoader ShopInfo = Instantiate("ShopInfoLoader") as ShopInfoLoader;
    public static GiveArmyLoader GiveArmy = Instantiate("GiveArmyLoader") as GiveArmyLoader;
    public static StageClearConditionLoader StageClearCondition = Instantiate("StageClearConditionLoader") as StageClearConditionLoader;
    public static DropLoader DropItemLoad = Instantiate("DropLoader") as DropLoader;
    public static FightOverTextLoader FightOverTextLoad = Instantiate("FightOverTextLoader") as FightOverTextLoader;
    public static WebAdressLoader WebAdressLoad = Instantiate("WebAdressLoader") as WebAdressLoader;
    public static PlatformInfoLoader PlatformInfo = Instantiate("PlatformInfoLoader") as PlatformInfoLoader;
    public static HeroMagicLoader HeroMagic = Instantiate("HeroMagicLoader") as HeroMagicLoader;
    public static AppStorePIdLoader AppStorePIds = Instantiate("AppStorePIdLoader") as AppStorePIdLoader;
    public static TechBuildingLoader TechBuildingInfos = Instantiate("TechBuildingLoader") as TechBuildingLoader;
    public static WallXmlLoader WallOfSiege = Instantiate("WallXmlLoader") as WallXmlLoader;
    public static MonsterInvasionLoader MonsterInvasionInfo = Instantiate("MonsterInvasionLoader") as MonsterInvasionLoader;
    public static VipCardLoader VipCardInfo = Instantiate("VipCardLoader") as VipCardLoader;
    public static WallPointXMLLoader WallPoint = Instantiate("WallPointXMLLoader") as WallPointXMLLoader;
    public static ContractShopInfoLoader ContractShopInfo = Instantiate("ContractShopInfoLoader") as ContractShopInfoLoader;
    public static TransmitInfoLoader TransmitInfo = Instantiate("TransmitInfoLoader") as TransmitInfoLoader;
    public static TaletInfoLoader TaletInfo = Instantiate("TaletInfoLoader") as TaletInfoLoader;
    public static CompaignMapXMLLoader CompaignMapInfo = Instantiate("CompaignMapXMLLoader") as CompaignMapXMLLoader;
    /// <summary>
    /// 服务器的XML
    /// </summary>
    //public static ServerInfoLoader Server = Instantiate("ServerInfoLoader") as ServerInfoLoader;
}

