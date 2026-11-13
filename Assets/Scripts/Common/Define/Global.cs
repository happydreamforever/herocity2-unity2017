public class Global
{
    //客户端类型(None-本地开发)
    public const ClientType clientType = ClientType.None;

    //用户注册功能开关(0-关闭  1-开启)
    public const byte REGISTER_IS_OPEN = 1;
    //客户端数据采集开关(0-关闭 1-开启)
    public const byte CLIENT_COLLECTION_OPEN = 1;
    //客户端消息推送开关(0-关闭 1-开启)
    public const byte CLIENT_APP_PUSH_OPEN = 1;

    public static ResultInfo Result = new ResultInfo();
    public static TextData Text = new TextData();
    public static int TargetId = 0;
    public const int MISSION_PASS_PROGRESS = 100;


    public const int PVE_WIPE_MAX_VALUE = 999; //单次扫荡最大值

    //正则表达式
    public const string RegExp_LeftMark = @"\{\{";
    public const string RegExp_ReParamMark = @"\{@\d+:[^\}]*\}";
    public const string RegExp_ReNumberMark = @"\d+";
    public const string RegExp_StringColorMark = @"\[\w{6}\][^(\[-\])]+\[-\]";
    public const string RegExp_LabelColorMarkHead = @"\[[a-fA-F0-9]{6}\]";
    public const string RegExp_LabelColorMarkEnd = @"\[-\]";

    public const string RegExp_Phone_Number = @"^[1][3-8]\d{9}$"; //验证手机号
    public const string RexExp_Account = @"^\w{6,18}$"; //验证账号，6-18位(包含字母、数字或下划线)
    public const string RexExp_Password = @"^\w{6,18}$"; //验证密码，6-18位(包含字母、数字或下划线)

    public const string RexExp_Validate = @"SnailBoxBegin.+SnailBoxEnd"; //匹配登录串

    //场景名定义
    public const string PVE_COPY_SCENE_NAME = "2_GamePVE"; //pve副本场景名
    public const string SCENE_INSIDE_CITY = "3_GameCity"; //内城场景名
    public static int PVE_LEVEL_NO = 0;

    public static string FIGHT_MAP = "herocity2_fightscene_jingjichang";
    public static string FIGHT_LIGHTMAP = "LightmapFar-0JJC";

    public static bool mCurAttacked = false;
    public static bool mIsUseSkill = false;    //是否使用技能
    public static bool mYetUsedSkill = false;
    public static StartFightResponse resp = null;

    public static bool mIsMeAtion = false;
    public static GroupTurnResponse mGroupTurnResp = null;

    //===兵种图片Army图集内的资源在不同场 合需做缩放===
    public const float IN_FIGHT_BIG_ICON_SCALE_RATE = 0.7f; //战斗场景图标最大的圈
    public const float IN_FIGHT_SMALL_ICON_SCALE_RATE = 0.5f; //战斗场景图标最大的圈
    public const float IN_PVE_EVENTPOINT_ICON_SCALE_RATE = 0.65f; // pve地图
    public const float IN_ARMY_COMPOSE_ICON_SCALE_RATE = 0.7f; //兵种融合：图标70%
    public const float IN_ARMY_EMBATTLE_ICON_SCALE_RATE = 0.5f; //布阵界面 50%
    public const float IN_FIGHT_OVER_ICON_SCALE_RATE = 0.5f; //战斗结束：兵种图标

    //===副本地图中占领旗帜名称
    public const string GAME_PVE_OCCUPY_FLAG_NAME = "building_occupy";
    public const int GAME_PVE_OCCUPY_FLAG_OFFSET_Y = 10;
    //加载方式
    public enum LoadAssetType
    {
        ResourceLoad,
        WWWLoad,
    };
    public const LoadAssetType GAME_LOAD_ASSET_TYPE = LoadAssetType.ResourceLoad;

    public const float AsyncLoadDelayTime = 0.05f;

    public const int PveFightType = 0;//pve战斗
    public const int PvpFightType = 1;//竞技场战斗
    public const int PveTowerFightType = 3;//试练塔战斗
    public const int TheSiegeFightType = 4;//攻城战
    public const int PveAndSiegeBattle = 5;//pve和攻城战
    public const string Game_Version = "0.0.20";
    public const int LoginProtectTime = 1;//登陆保护时间
    public const int CityUICostMaxNum = 5000;

    public static int SiegeRace = -1;

    public static BattleState BATTLESTATE = BattleState.None;
    public enum BattleState
    {
        None,
        PveBattle,
        SportBattle,
        TrialBattle,
        TheSiegeBattle,
        PveAndSiegeBattle,
        GameOver,
    }

    public static int ServrtCount = 0;
    public static int HeroMagicCount = 0;
}
