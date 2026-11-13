using UnityEngine;
using System.Collections;

public class UrlManager
{
    //外网版本客户端配置路径
    public const string GAME_CLIENT_CONFIG_DIRECTORY_INTERNET = "http://updateps.hero2.woniu.com/HeroCity2/Version/Config/";
    public const string GAME_CLIENT_CONFIG_DIRECTORY_INTERNET_2 = "http://updatesh.hero2.woniu.com/HeroCity2/Version/Config/";
    public const string GAME_CLIENT_CONFIG_DIRECTORY_INTERNET_3 = "http://config.hero2.woniu.com/HeroCity2/Version/Config/";

    //QC版本客户端配置路径
    public const string GAME_CLIENT_CONFIG_DIRECTORY_QC = "http://10.104.2.82/HeroCity2/Version/Config/";
    //内网版本客户端配置路径
    public const string GAME_CLIENT_CONFIG_DIRECTORY_LOCAL = "http://10.104.2.66/HeroCity2/Version/Config/";
     

    public const string GAME_WONIU_REGISTER_URL = "http://www.woniu.com/account/register/index.html";
    public const string GAME_BUG_REPORT = "http://10.101.2.11/MessageCollect/collect";

    public const string GAME_DATA_XML_DIRECTORY = "Config/Games";
    public const string GAME_MAP_DIRECTORY = "Config/Maps";

    public const string GAME_ERROR_INFO = "Config/System/game-error";
    public const string GAME_TEXT_INFO = "Config/System/text";
    public const string GAME_AUDIO_INFO = "Config/System/Audio";

    //pve相关资源定义
    public const string GAME_PVE_HERO_DIRECTORY = "Prefabs/PVE/Hero/"; //英雄
    public const string GAME_PVE_MONSTER_DIRECTORY = "Prefabs/PVE/Monster/"; //场景中NPC
    public const string GAME_PVE_MAP_SINGLE_PATH = "Prefabs/PVE/Single/"; //单一资源
    public const string GAME_PVE_GOODS_PATHDOT_PATH = "Prefabs/PVE/Goods/"; //建筑物资源
    public const string GAME_PVE_TILE_MAP_ASSET_DIRECTORY = "Pictures/PVE/Tiles/"; //TileMap资源
    public const string GAME_PVE_HERO_TRANSPORT_EFFECT_PATH = "Prefabs/PVE/Effects/effect_chuansongdian 1";//英雄传送、出生特效
    public const string GAME_PVE_SOURCE_EFFECT_PATH = "Prefabs/PVE/Effects/SourceEffect";
    public const string GAME_PVE_HERO_EFFECT_PATH = "Prefabs/PVE/Effects/HeroEffect";
    public const string GAME_PVE_MONSTER_EFFECT_PATH = "Prefabs/PVE/Effects/MonsterEffect";
    public const string GAME_PVE_HERO_SMOKE_EFFECT_PATH = "Prefabs/PVE/Effects/effect_yanchen";//英雄行走烟尘特效

    public const string GAME_PVE_OTHER = "";

    public static string ANNOUNCEWEBSITE = "";

    public const string SHOW_PIC = "showPic";
}
