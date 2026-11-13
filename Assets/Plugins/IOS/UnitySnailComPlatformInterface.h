/*
 *  UnitySnailComPlatformInterface.h
 *  Untitled
 *
 *  CCreated by tianyt on 13-9-23.
 *
 */

#ifndef _U3D_NDCOMPLATFORM_INTERFACE_H_
#define _U3D_NDCOMPLATFORM_INTERFACE_H_

#define shareSendNotification @"shareSendNotification"
#define chooseImageNotification @"chooseImageNotification"

/**
 * 腾讯微博
 */
#define TCAPPLEID       @"801476176"
#define TCSECRET        @"840e94900bd9c43f181f30403da62adc"
#define TCURI           @"http://hero2.woniu.com/"

/**
 * 新浪 微博
 */
#define XLAPPLEID       @"3551445323"

/**
 * 微信／朋友圈
 */
#define WXAPPLEID       @"wx3f99547cade2e101"

#import "WeiboSDK.h"
#import "WeiboApi.h"
#import "Reachability.h"
typedef enum
{
    iphone           = 0,
    ipad             = 1,
    ipod             = 2
}SnailModel;
@interface TenXunWeiBo : UIViewController<WeiboRequestDelegate,WeiboAuthDelegate>
{
    WeiboApi                    *wbapi;
}
@property (nonatomic , retain) WeiboApi                    *wbapi;

+ (TenXunWeiBo *) getInstance;

/**
 * ============================注册微博
 */
- (void)registerTenXunWeiBo:(NSString *)appleid secret:(NSString *)_secret;

//点击一键分享(自带登录功能)
- (void)sendShareMessage:(NSString*)text url:(NSString*)_url;
- (void)reSendMessage;

- (void)onLogin;

@end

@interface XinLangWeiBo : NSObject<WeiboSDKDelegate>
{
    NSString* wbtoken;
}

+ (XinLangWeiBo *) getInstance;

/**
 * 注册新浪微博
 */
- (void)registerXinlangWeiBo:(NSString *)appleid;
/**
 * 分享信息
 */
- (void)sendMessage:(NSString*)text url:(NSString*)_url;

@property (nonatomic, retain) NSString   *wbtoken;

@end

@interface SnailComPlugin : NSObject<WXApiDelegate,UIActionSheetDelegate,UIImagePickerControllerDelegate,UINavigationControllerDelegate>
{
    //Unity中用于接收回调的GameObject名称
    NSString *_gameObjectName;
    
    enum WXScene _scene;
    NSString*           _gameURL;
    UIPopoverController* popoVC;
    UIImagePickerController* imageVC;
}

+ (SnailComPlugin *) getInstance;

/**
 * 获取设备型号 ipad iphone ipod
 */
+ (SnailModel) getModel;
/**
 * 自定长宽缩放图片
 */
+ (UIImage *) imageWithImageSimple:(UIImage *)image scaleToSize:(CGSize)newSize;
/**
 * 等比例缩放图片
 */
+ (UIImage *) scaleImageSimple:(UIImage *) image toScale:(float)scaleSize;
/**
 * 等比例缩放图片
 */
+ (float) getScale:(UIImage *)image;

+ (bool)IsEnableWIFI;

+ (bool)IsEnable3G;

/**
 * 获取当前的网络状态  0 无网络   1 wifi   2 2g/3g
 */
+ (NetworkStatus)GetCurrentNetState;

/**
 * ===========微信相关
 */
- (void)registerWebChat:(NSString *)appleid;
- (void)setAppStoreURL:(NSString *)url;
- (void)changeScene:(int)scene;
- (void)onReq:(BaseReq*)req;
- (void)onResp:(BaseResp*)resp;
- (void)SendAppContent:(NSString *) title  descript:(NSString *) _desc url:(NSString *) _url custenXML:(NSString *)_xml;
- (void)SendImageContent:(NSString *) title  descript:(NSString *) _desc url:(NSString *) _url;
- (WXScene)getScene;
/**
 * ===========选择相机
 */
- (void)chooseImage;
@end

#if defined(__cplusplus)
extern "C" { 
#endif

#pragma mark interface
	
    /** 设置回调对象 **/
    void U3DSetCallBack(const char *gameObjectName);
    
    /** 初使化注册服务器IP
     * @param _serverIP     注册服务器IP
     **/
    void U3DInitRegisterServerAddress(const char *registerServerAddress);
    
    /** 打开蜗牛用户注册中心 **/
    void U3DPopSnailGameRegisterCenter(int gameId);
    
    /** 检查版本更新 **/
    void U3DCheckUpdate(const char *appUpdateUrl);
    
    /** 设置注册模式(true-测试 false-正式) **/
    void U3DSetDebug(bool isDebug);
    
    /** 获取注册模式(true-测试 false-正式) **/
    bool U3DGetDebugModel();
    
    /** 普通用户注册 **/
    void U3DCommondRegister(const char *uname, const char *password, const char *accessId, const char *accessPwd, const char *accessType, const char *seed, const char *gameId, const char *channelID);
    
    /** 手机用户注册 **/
    void U3DMobileRegister(const char *mobile, const char *password, const char *smscode, const char *accessId, const char *accessPwd, const char *accessType, const char *seed, const char *gameId, const char *channelID);
    
    /** 发送手机验证码 **/
    void U3DSendSMS(const char *mobile);
    
    /** 开始Loading **/
    void U3DStartLoading(const char *tipText);
    
    /** 结束Loading **/
    void U3DStopLoading();
    
    
    //数据采集
    /** 初使化 @param _gameId  游戏ID
     * @param _severId      服务器ID
     * @param _severIp       服务器IP
     * @param _account      帐号
     * @param _roleName     角色名
     * @param _gameKey    gameKey
     * @param _channelID   频道id     
     **/
    void U3DDataCollectionInit(int gameId, int serverId, const char * serverIp, const char * account, const char * roleName, const char * channelID);
    
    /** 登陆
     * @param time        登陆所消耗的时间(毫秒)
     **/
    void U3DCollectLogin(long time);
    
    /** 创建角色
     * @param time        创建角色所消耗的时间(毫秒)
     **/
    void U3DCollectCreate(long time);
    
    /** 掉线
     * @param time        掉线时间(毫秒)
     **/
    void U3DCollectDisConnect(long time);
    
    /** 挂起时间
     * @param time        挂起时间(毫秒)
     **/
    void U3DCollectBackGround(long time);
    
    /** 资源加载
     * @param success        是否成功
     **/
    void U3DCollectLoadResource(bool isSuccess);
    
    /**  广告植入
     * @param success        是否成功
     **/
    void U3DshowADFromURL(const char *url);
    
    /** 帐号激活
	 * @param accout        帐号
	 * @param _actKey       激活码
	 * @param _gameId       游戏ID
	 * @param _serverId     服务器ID（如果游戏是按服务器激活的,则传具体的服务器id,如果是按整个游戏激活的,则传0(某款游戏按哪种激活方式,询问运营)(必传).
	 **/
	void U3DAccountActive(const char * accout, const char * actKey, const char * gameId, const char * serverId);
    
    /**
     * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝微信接口Start
     **/
    
    /** 注册微信
     * @param appleid          微信appleid
     **/
    void U3DRegistWebChat(const char * appleid);
    
    /** 设置官网地址
     * @param url          官网地址
     **/
    void U3DSetAppStoreURL(const char * url);
    
    /** 切换使用类型
     * @param type          微信会话／朋友圈
     **/
    void U3DChangeShareScene(int sceneid);
    
    /** 发送文本数据
     * @param title          标题
     * @param contont        内容
     * @param customXML      自定义数据
     **/
    void U3DSendShareStringContent(const char * title ,const char * content, const char * customXML);
    
    /** 发送带图片的文本数据
     * @param title          标题
     * @param contont        内容
     * @param url            图片地址
     * @param customXML      自定义数据
     **/
    void U3DSendShareImageStringContent(const char * title ,const char * content, const char * url, const char * customXML);
    
    /** 发送带图片
     * @param url            图片地址
     **/
    void U3DSendImageContent(const char * title ,const char * content, const char * url);
    
    /**
     * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝微信接口end
     **/
    
    /**
     * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝新浪微博接口start
     **/
    /** 注册微博
     * @param appleid          微博appleid
     **/
    void U3DRegistXinLangWeiBo(const char * appleid);
    /**
     * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝新浪微博接口end
     **/
    
    /**
     * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝腾讯微博接口start
     **/
    /** 注册微博
     * @param appleid          微博appleid
     * @param secret          微博secret
     **/
    void U3DRegistTenXunWeiBo(const char * appleid, const char * secret);
    /**
     * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝腾讯微博接口end
     **/
    
    /**
     * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝选择相片start
     **/
    void U3DChooseImage();
    /**
     * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝选择相片end
     **/
    
    /**
     * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝获取网络状态start
     **/
    int U3DgetCurrentNetState();
    /**
     * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝获取网络状态end
     **/
    
#if defined(__cplusplus)
}
#endif
        
    
#endif

