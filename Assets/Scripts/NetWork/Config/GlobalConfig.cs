
public class GlobalConfig
{
    public const string FUNCTION_CONFIG_PATH = "Config/System/function-config";
    public const string MESSAGE_ENCRYPT_KEY = "94046F3C";
    public const bool MESSAGE_ENCRYPT_OPEN = false; //消息是否加密
    public const float PING_SERVER_INTERVAL_TIME = 10f;//心跳频率
    public const float PING_SERVER_INTERVAL_RANGE_TIME = 20f; //心跳返回间隔时间
    public const int NETWORK_RECONNECT_MAX_NUM = 3; //断线重连最大次数
}

