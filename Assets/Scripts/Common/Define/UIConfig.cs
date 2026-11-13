using UnityEngine;
using System.Collections;

public class UIConfig
{
    public const string AssetSuffixal = ".assetBundle";
    //
    public const string FontAssetURL = "UIPanel/Font/font" + AssetSuffixal;
    public const string PublicAtlasAssetURL = "UIPanel/public" + AssetSuffixal;
    //场景定义
    public const string GameLoginScenes = "5_GameLogin";
    public const string GameStartScenes = "1_GameStart";
    public const string GameLoadingScenes = "1_GameLoading";
    public const string GameCityScenes = "2_GameCitying";
    public const string GamePVEScenes = "3_GamePVE";
    public const string GameRunScenes = "4_GameRun";
    public const string GameCreactRoleScenes = "5_CreactRole";

    //uipanel定义
    //1_GameStart
    public const string LoginPanelAssetId = "11000";
    public const string AccoutRegisterPanel = "11001";
    public const string ServerOptionPanel = "11002";
    public const string ActiveUseNamePanel = "11003";
    //1_GameLoading
    public const string LoadingPanel = "12000";
    //city
    public const string CityPanel = "13001";
    public const string EmbattlePanel = "13002";
    public const string BackpackPanel = "13003";
    public const string TipPanel = "13004";
    public const string HeroPanel = "13005";
    public const string HeroBackpackPanel = "13040";

    public const string ArmCallOrStarUpPanel = "13006";
    public const string ArmUnLockPanel = "13007";
    public const string ArmChoosePanelControl = "13008";
    public const string MagicTowerPanelControl = "13009";
    public const string ArmySetUpPanel = "13010";

    public const string ArmySetUpRecruitPanel = "13011";
    public const string ScientificCenterPanel = "13012";
    public const string WarCollegePanel = "13058";
    public const string MonsterInvadePanel = "13059";
    public const string ShopPanel = "13054";
    public const string VipCardInfoPanel = "13061";
    public const string ContractShopPanel = "13062";
    public const string CallArmSucessPanel = "13063";
   // public const string EneminsListPanel = "13064";//仇家名单
    //pve level
    public const string WorldMapPanel = "13013";
    public const string MissionPanel = "13014";
    public const string PveLevelPanel = "13015";
    public const string PveWipePanel = "13016";
    public const string OccupyArmyBuildingPanel = "13024";
    public const string OccupyArmyTipPanel = "13025";
    public const string OccupyGoldBuildingPanel = "13026";
    public const string PassRewardPanel = "13027";
    public const string MoveConfirmPanel = "13035";
    public const string AchieveTargetPanel = "13028";
    public const string KnightPanel = "13017";
    public const string SportFieldPanel = "13018";
    public const string MailBoxPanel = "13019";
    public const string WriteMailPanel = "13020";
    public const string HeroTowerPanel = "13022";
    public const string RankingPanel = "13023";
    public const string ArmIntentViewChoose = "13028";
    public const string ArmInfoPanel = "13029";

    public const string TryOfTowerInfo = "13031";
    public const string EquipEnhancePanel = "13033";
    public const string GMCommondPanel = "13034";
    public const string ChatPanel = "13036";
    public const string ArrangArmyNumPanel = "13038";
    public const string ArrangArmyPlanPanel = "17011";
   
    public const string GiftPanel = "13039";
    public const string CallOfArm = "13050";
    public const string StarOfArm = "13051";
    public const string StarOfArmAfter = "13052";
    public const string GameSetting = "13053";
    public const string NewMagicTower = "13057";
    public const string TheSiegeOfBattle = "13060";
    //pve
    public const string FightReadyPanel = "14000";
    public const string PVETalkPanel = "13056";
    //finght
    public const string BattlePanel = "15000";
    public const string BattleOtherPanel = "15001";
    public const string BattleOverPanel = "15002";
    public const string ShowSkillName = "15003";
    public const string BattleRoundPanel = "15004";
    public const string MagicBookPanel = "15005";
    //public asset
    public const string DialogBoxPanel = "17000";
    public const string ArmyItemCursorIconPanel = "17001";
    public const string RegisterPanel = "17002";
    public const string CurosrIconPanel = "17003";
    public const string NotificationPlanel = "17004";
    public const string FadeDialogBox = "17005";
    public const string MouseIconPanel = "17006";
    public const string DelayTimeTipsPanel = "17007";
    public const string GuidePanel = "17008";
    public const string BuyBoxPanel = "17009";
    public const string Loading = "17010";
    public const string GMCCPanel = "17012";
    //防沉迷
    public const string AddicitionPrevention = "17103";


    //加载资源时的标识
    public const string UIMarkType = "uiPanel";
    public const string AssetMarkType = "asset";
    public const string OtherMarkType = "other";

    //标识特殊UI的层级关系
    public const float KnightDepeth = -2;

}