//
//  UnitySnailGameComPlatformSupport.mm
//  Unity-iPhone
//
//  Created by tianyt on 13-9-23.
//
//

#import "MobileSnailKit/MobileSnailKit.h"
#import <UIKit/UIKit.h>
#import "WeiboSDK.h"
#import "WXApi.h"
#include "UnitySnailComPlatformInterface.h"
#include "AppController.h"

/**
 * 腾讯微博
 */
@implementation TenXunWeiBo

static TenXunWeiBo *instanceTenXun = nil;
static NSString *txContont;
static NSString *txUrl;
@synthesize wbapi;

+ (id)allocWithZone:(NSZone *)zone
{
    return [[self getInstance] retain]; //回返单例
}

+ (TenXunWeiBo *) getInstance
{
    if(instanceTenXun == nil)
    {
        instanceTenXun = [[super allocWithZone:NULL] init];
    }
    
    return instanceTenXun;
}

//点击登录按钮
- (void)onLogin
{
    [wbapi loginWithDelegate:self andRootController:GetAppController()];
}

/**
 * @brief   授权成功后的回调
 * @param   INPUT   wbapi 成功后返回的WeiboApi对象，accesstoken,openid,refreshtoken,expires 等授权信息都在此处返回
 * @return  无返回
 */
- (void)DidAuthFinished:(WeiboApi *)wbapi_
{
    NSString *str = [[NSString alloc]initWithFormat:@"accesstoken = %@\r openid = %@\r appkey=%@ \r appsecret=%@\r", wbapi_.accessToken, wbapi_.openid, wbapi_.appKey, wbapi_.appSecret];
    
    NSLog(@"DidAuthFinished1 = %@",str);
    
    [str release];
    
    NSLog(@"重新发送微博！");
    [[TenXunWeiBo getInstance] reSendMessage];
}

/**
 * @brief   授权失败后的回调
 * @param   INPUT   error   标准出错信息
 * @return  无返回
 */
- (void)DidAuthFailWithError:(NSError *)error
{
    NSString *str = [[NSString alloc] initWithFormat:@"refresh token error, errcode = %@",error.userInfo];
    NSLog(@"DidAuthFailWithError1 = %@",str);
    NSString *jsonStr;
    jsonStr = [NSString stringWithFormat:@"{\"message\":\"%@\",\"msgCode\":\"%@\"}",@"fail", error.userInfo];
    NSData *jsonstr =[jsonStr dataUsingEncoding:NSUTF8StringEncoding];
    NSDictionary *resultJSON = [NSJSONSerialization JSONObjectWithData:jsonstr options:kNilOptions error:nil];
    [[NSNotificationCenter defaultCenter] postNotificationName:shareSendNotification object:resultJSON];
    [str release];
}

/**
 * @brief   接口调用成功后的回调
 * @param   INPUT   data    接口返回的数据
 * @param   INPUT   request 发起请求时的请求对象，可以用来管理异步请求
 * @return  无返回
 */
- (void)didReceiveRawData:(NSData *)data reqNo:(int)reqno
{
    NSString *strResult = [[NSString alloc] initWithBytes:[data bytes] length:[data length] encoding:NSUTF8StringEncoding];
    //[NSString stringWithCharacters:[data bytes] length:[data length]];
    NSLog(@"腾讯微博发送成功didReceiveRawData = %@",strResult);
    txContont = nil;
    txUrl = nil;
    [strResult release];
    NSString *jsonStr;
    jsonStr = [NSString stringWithFormat:@"{\"message\":\"%@\",\"msgCode\":\"%d\"}",@"success", 0];
    NSData *jsonstr =[jsonStr dataUsingEncoding:NSUTF8StringEncoding];
    NSDictionary *resultJSON = [NSJSONSerialization JSONObjectWithData:jsonstr options:kNilOptions error:nil];
    [[NSNotificationCenter defaultCenter] postNotificationName:shareSendNotification object:resultJSON];
    
}
/**
 * @brief   接口调用失败后的回调
 * @param   INPUT   error   接口返回的错误信息
 * @param   INPUT   request 发起请求时的请求对象，可以用来管理异步请求
 * @return  无返回
 */
- (void)didFailWithError:(NSError *)error reqNo:(int)reqno
{
    NSString *str = [[NSString alloc] initWithFormat:@"refresh token error, errcode = %@",error.userInfo];
    
    [self onLogin];
    NSLog(@"didFailWithError = %@",str);
    if(![[error.userInfo objectForKey:@"errcode"] isEqualToString:@"203"]){
        NSString *jsonStr;
        jsonStr = [NSString stringWithFormat:@"{\"message\":\"%@\",\"msgCode\":\"%d\"}",@"fail", -3];
        NSData *jsonstr =[jsonStr dataUsingEncoding:NSUTF8StringEncoding];
        NSDictionary *resultJSON = [NSJSONSerialization JSONObjectWithData:jsonstr options:kNilOptions error:nil];
        [[NSNotificationCenter defaultCenter] postNotificationName:shareSendNotification object:resultJSON];
    }
    [str release];
}

- (void)reSendMessage
{
    [self sendShareMessage:txContont url:txUrl];
}

//点击一键分享
- (void)sendShareMessage:(NSString*)text url:(NSString*)_url
{
    txContont = text;
    txUrl = _url;
    UIImage* image = [UIImage imageWithContentsOfFile:_url];
        
    image = [SnailComPlugin scaleImageSimple:image toScale:[SnailComPlugin getScale:image]];
        
    // 分享
    NSMutableDictionary *params = [[NSMutableDictionary alloc]initWithObjectsAndKeys:@"json",@"format",text, @"content",image, @"pic",nil];
    [wbapi requestWithParams:params apiName:@"t/add_pic" httpMethod:@"POST" delegate:self];
    NSLog(@"腾讯微博一键分享");
    
    //[image release];
    //[params release];
}

/**
 * ============================注册微博
 */
- (void)registerTenXunWeiBo:(NSString *)appleid secret:(NSString *)_secret
{
    if(self->wbapi == nil)
    {
        self->wbapi = [[WeiboApi alloc]initWithAppKey:TCAPPLEID andSecret:TCSECRET andRedirectUri:TCURI] ;
        NSLog(@"registerTenXunWeiBo %@, %@", appleid, _secret);
    }
}
@end

/**
 * 新浪微博
 */
@implementation XinLangWeiBo

static XinLangWeiBo *instance = nil;

@synthesize wbtoken;

+ (id)allocWithZone:(NSZone *)zone
{
    return [[self getInstance] retain]; //回返单例
}

+ (XinLangWeiBo *) getInstance
{
    if(instance == nil)
    {
        instance = [[super allocWithZone:NULL] init];
    }
    
    return instance;
}

- (void)didReceiveWeiboRequest:(WBBaseRequest *)request
{
    if ([request isKindOfClass:WBProvideMessageForWeiboRequest.class])
    {
        //[GetAppController() presentModalViewController:controller animated:YES];
    }
}

- (void)didReceiveWeiboResponse:(WBBaseResponse *)response
{
    if ([response isKindOfClass:WBSendMessageToWeiboResponse.class])
    {
        NSString *title = @"发送结果";
        NSString *message = [NSString stringWithFormat:@"响应状态: %d\n响应UserInfo数据: %@\n原请求UserInfo数据: %@",
                             response.statusCode, response.userInfo, response.requestUserInfo];
        NSLog(@"新浪微博发送成功title : %@, message : %@", title, message);
        NSString *jsonStr;
        jsonStr = [NSString stringWithFormat:@"{\"message\":\"%@\",\"msgCode\":\"%d\"}",@"success", response.statusCode];
        NSData *jsonstr =[jsonStr dataUsingEncoding:NSUTF8StringEncoding];
        NSDictionary *resultJSON = [NSJSONSerialization JSONObjectWithData:jsonstr options:kNilOptions error:nil];
        [[NSNotificationCenter defaultCenter] postNotificationName:shareSendNotification object:resultJSON];
    }
    else if ([response isKindOfClass:WBAuthorizeResponse.class])
    {
        NSString *title = @"认证结果";
        NSString *message = [NSString stringWithFormat:@"响应状态: %d\nresponse.userId: %@\nresponse.accessToken: %@\n响应UserInfo数据: %@\n原请求UserInfo数据: %@",
                             response.statusCode, [(WBAuthorizeResponse *)response userID], [(WBAuthorizeResponse *)response accessToken], response.userInfo, response.requestUserInfo];
        
        NSLog(@"title : %@, message : %@", title, message);
        
        self->wbtoken = [(WBAuthorizeResponse *)response accessToken];
    }
}

/**
 * ============================注册微博
 */
- (void)registerXinlangWeiBo:(NSString *)appleid
{
    BOOL registers = YES;
    [WeiboSDK enableDebugMode:YES];
    registers = [WeiboSDK registerApp:XLAPPLEID];
    NSLog(@"registerXinLangWeiBo : %d" , registers);
}

- (void)sendMessage:(NSString*)text url:(NSString*)_url
{
    WBMessageObject *message = [WBMessageObject message];
    message.text = text;
    
    WBImageObject *images = [WBImageObject object];
    
    UIImage* image = [UIImage imageWithContentsOfFile:_url];
    
    image = [SnailComPlugin scaleImageSimple:image toScale:[SnailComPlugin getScale:image]];
    
    images.imageData = UIImagePNGRepresentation(image);
    
    message.imageObject = images;
    
    WBSendMessageToWeiboRequest *request = [WBSendMessageToWeiboRequest requestWithMessage:message];
    request.userInfo = @{@"ShareMessageFrom": @"SendMessageToWeiboViewController"};//,
                         //@"Other_Info_1": [NSNumber numberWithInt:123],
                         //@"Other_Info_2": @[@"obj1", @"obj2"],
                         //@"Other_Info_3": @{@"key1": @"obj1", @"key2": @"obj2"}};
    //    request.shouldOpenWeiboAppInstallPageIfNotInstalled = NO;
    
    [WeiboSDK sendRequest:request];
}

@end

@implementation SnailComPlugin

static SnailComPlugin *instances = nil;

+ (SnailComPlugin *) getInstance
{
    if(instances == nil)
    {
        instances = [[super allocWithZone:NULL] init];
    }
    
    return instances;
}

+ (bool)IsEnableWIFI
{
    return ([[Reachability reachabilityForLocalWiFi] currentReachabilityStatus] == ReachableViaWiFi);
}

+ (bool)IsEnable3G
{
    return ([[Reachability reachabilityForInternetConnection] currentReachabilityStatus] == ReachableViaWWAN);
}

/**
 * 获取当前的网络状态  0 无网络   1 wifi   2 2g/3g
 */
+ (NetworkStatus)GetCurrentNetState
{
    return [[Reachability reachabilityForInternetConnection] currentReachabilityStatus];
}

/**
 * 获取图片缩放比例
 */
+ (float) getScale:(UIImage *)image
{
    float scale = 1;
    NSLog(@"image size is %f", image.size.width);
    if([self IsEnable3G] == YES){
        if(image.size.width > 1024){
            scale = 0.2;
        }else{
            scale = 0.4;
        }
        NSLog(@"Net is 3G");
    }else if([self IsEnableWIFI] == YES){
        if(image.size.width > 1024){
            scale = 0.4;
        }else{
            scale = 0.8;
        }
        NSLog(@"Net is Wifi");
    }else{
        if(image.size.width > 1024){
            scale = 0.4;
        }else{
            scale = 0.8;
        }
        NSLog(@"Net is nil");
    }
    return scale;
}

/**
 * 等比例缩放图片
 */
+ (UIImage *) scaleImageSimple:(UIImage *) image toScale:(float)scaleSize
{
    UIGraphicsBeginImageContext(CGSizeMake(image.size.width * scaleSize, image.size.height * scaleSize));
    [image drawInRect:CGRectMake(0, 0, image.size.width * scaleSize, image.size.height * scaleSize)];
    
    UIImage *scaleImage = UIGraphicsGetImageFromCurrentImageContext();
    NSData* data = UIImageJPEGRepresentation(scaleImage, 0.9);
    NSLog(@"imageData +++++++++++++++++++++++%d ++++++%f", data.length, scaleImage.size.width);
    scaleImage = [UIImage imageWithData:data];
    return scaleImage;
}
/**
 * 自定长宽缩放图片
 */
+ (UIImage *) imageWithImageSimple:(UIImage *)image scaleToSize:(CGSize)newSize
{
    UIGraphicsBeginImageContext(newSize);
    
    [image drawInRect:CGRectMake(0,0,newSize.width,newSize.height)];
    
    UIImage* newImage = UIGraphicsGetImageFromCurrentImageContext();
    
    UIGraphicsEndImageContext();
    
    return newImage;
}

+ (id)allocWithZone:(NSZone *)zone
{
    return [[self getInstance] retain]; //回返单例
}

- (void)initWithGameObjectName: (const char *)gameObjectName_
{
    _gameObjectName = [[NSString stringWithUTF8String:gameObjectName_] retain];
}

- (void)dealloc
{
    [_gameObjectName release];
    [self removePlatformObservers];    
    [super dealloc];
}

- (void)sendU3dMessage:(NSString *)messageName param:(NSDictionary *)dict
{
    NSString *param = @"";
    for (NSString *key in [dict allKeys])
    {
        if ([param length] == 0)
        {
            param = [param stringByAppendingFormat:@"%@=%@", key, [dict valueForKey:key]];
        }
        else
        {
            param = [param stringByAppendingFormat:@"&%@=%@", key, [dict valueForKey:key]];
        }
    }
    UnitySendMessage([_gameObjectName UTF8String], [messageName UTF8String], [param UTF8String]);
}



- (void)addPlatformObservers
{
    [[NSNotificationCenter defaultCenter] addObserver:self selector:@selector(commonRegisterFinished:) name:kSgCommonRegisterNotification object:nil ];
    
    [[NSNotificationCenter defaultCenter] addObserver:self selector:@selector(mobileregisterFinished:) name:kSgMobileRegisterNotification object:nil ];
    
    [[NSNotificationCenter defaultCenter] addObserver:self selector:@selector
        (sendSMSFinished:) name:kSgSendSMSNotification object:nil ];
    
    [[NSNotificationCenter defaultCenter] addObserver:self selector:@selector
        (registerSuccessed:) name:kSgRegisterSuccess object:nil ];
    
    [[NSNotificationCenter defaultCenter] addObserver:self selector:@selector
        (registerPushServerFinished:) name:kSgTokenRegisterSuccess object:nil ];
    
    [[NSNotificationCenter defaultCenter] addObserver:self selector:@selector
        (wxSendFinished:) name:shareSendNotification object:nil ];
    
    [[NSNotificationCenter defaultCenter] addObserver:self selector:@selector
        (chooseImageFinished:) name:chooseImageNotification object:nil ];


}

- (void)removePlatformObservers
{
    [[NSNotificationCenter defaultCenter] removeObserver:self name:kSgCommonRegisterNotification object:nil ];
    
    [[NSNotificationCenter defaultCenter] removeObserver:self name:kSgMobileRegisterNotification object:nil ];
    
    [[NSNotificationCenter defaultCenter] removeObserver:self name:kSgSendSMSNotification
        object:nil ];
    
    [[NSNotificationCenter defaultCenter] removeObserver:self name:kSgRegisterSuccess
        object:nil ];
    
    [[NSNotificationCenter defaultCenter] removeObserver:self name:kSgTokenRegisterSuccess
        object:nil ];
    
    [[NSNotificationCenter defaultCenter] removeObserver:self name:shareSendNotification
        object:nil ];
    
    [[NSNotificationCenter defaultCenter] removeObserver:self name:chooseImageNotification
        object:nil ];
}


- (void)commonRegisterFinished:(NSNotification *)noti
{
    
    NSDictionary *dict = noti.object;
    [self sendU3dMessage:@"commonRegisterFinished" param:dict];
}

- (void)mobileregisterFinished:(NSNotification *)noti
{
    NSDictionary *dict = noti.object;
    [self sendU3dMessage:@"mobileregisterFinished" param:dict];

}

- (void)sendSMSFinished:(NSNotification *)noti
{
    NSDictionary *dict = noti.object;
    [self sendU3dMessage:@"sendSMSFinished" param:dict];
}

- (void)registerSuccessed:(NSNotification *)noti
{
    NSDictionary *dict = noti.object;
    [self sendU3dMessage:@"registerSuccessed" param:dict];
}

- (void)registerPushServerFinished:(NSNotification *)noti
{
    NSDictionary *dict = noti.object;
    [self sendU3dMessage:@"registerPushServerFinished" param:dict];
}

- (void)wxSendFinished:(NSNotification *)noti
{
    NSDictionary *dict = noti.object;
    [self sendU3dMessage:@"wxSendFinished" param:dict];
}

- (void)chooseImageFinished:(NSNotification *)noti
{
    NSDictionary *dict = noti.object;
    [self sendU3dMessage:@"chooseImageFinished" param:dict];
}


/**
 * ============================微信相关
 */
- (void)registerWebChat:(NSString *)appleid
{
    //appleid = [NSString stringWithFormat:@"wx8dd0e24b1c6c6640"];
    //向微信注册
    BOOL registers = YES;
    registers = [WXApi registerApp:WXAPPLEID];
    
    _scene = WXSceneSession;
}

- (void)setAppStoreURL:(NSString *)url
{
    _gameURL = url;
    NSLog(@"setAPPStoreURL==================%@", _gameURL);
}

-(void) changeScene:(int)scene
{
    _scene = (WXScene)scene;
}
-(void) onReq:(BaseReq*)req
{
    if([req isKindOfClass:[GetMessageFromWXReq class]])
    {
        // 微信请求App提供内容， 需要app提供内容后使用sendRsp返回
        NSString *strTitle = [NSString stringWithFormat:@"微信请求App提供内容"];
        NSString *strMsg = @"微信请求App提供内容，App要调用sendResp:GetMessageFromWXResp返回给微信";
        
        //UIAlertView *alert = [[UIAlertView alloc] initWithTitle:strTitle message:strMsg delegate:self cancelButtonTitle:@"OK" otherButtonTitles:nil, nil];
        //alert.tag = 1000;
        NSLog(@"GetMessageFromWXReq   %@:::%@:::   11", strTitle, strMsg);
        //[alert show];
        //[alert release];
    }
    else if([req isKindOfClass:[ShowMessageFromWXReq class]])
    {
        ShowMessageFromWXReq* temp = (ShowMessageFromWXReq*)req;
        WXMediaMessage *msg = temp.message;
        
        //显示微信传过来的内容
        WXAppExtendObject *obj = msg.mediaObject;
        
        NSString *strTitle = [NSString stringWithFormat:@"微信请求App显示内容"];
        NSString *strMsg = [NSString stringWithFormat:@"标题：%@ \n内容：%@ \n附带信息：%@ \n缩略图:%u bytes\n\n", msg.title, msg.description, obj.extInfo, msg.thumbData.length];
        
        //UIAlertView *alert = [[UIAlertView alloc] initWithTitle:strTitle message:strMsg delegate:self cancelButtonTitle:@"OK" otherButtonTitles:nil, nil];
        //[alert show];
        //[alert release];
        NSLog(@"ShowMessageFromWXReq   %@:::%@:::   22", strTitle, strMsg);
    }
    else if([req isKindOfClass:[LaunchFromWXReq class]])
    {
        //从微信启动App
        NSString *strTitle = [NSString stringWithFormat:@"从微信启动"];
        NSString *strMsg = @"这是从微信启动的消息";
        
        //UIAlertView *alert = [[UIAlertView alloc] initWithTitle:strTitle message:strMsg delegate:self cancelButtonTitle:@"OK" otherButtonTitles:nil, nil];
        //[alert show];
        //[alert release];
        NSLog(@"LaunchFromWXReq   %@:::%@:::   33", strTitle, strMsg);
    }
    
}

-(void) onResp:(BaseResp*)resp
{
    if([resp isKindOfClass:[SendMessageToWXResp class]])
    {
        NSString *strTitle = [NSString stringWithFormat:@"发送媒体消息结果"];
        NSString *strMsg = [NSString stringWithFormat:@"errcode:%d, %@", resp.errCode, resp.errStr];
        
        //UIAlertView *alert = [[UIAlertView alloc] initWithTitle:strTitle message:strMsg delegate:self cancelButtonTitle:@"OK" otherButtonTitles:nil, nil];
        //[alert show];
        //[alert release];
        NSLog(@"微信/朋友圈发送成功SendMessageToWXResp   %@:::%@:::   44", strTitle, strMsg);
        NSString *jsonStr = [NSString stringWithFormat:@"{\"message\":\"%@\",\"msgCode\":\"%d\"}",resp.errStr, resp.errCode];
        NSData *jsonstr =[jsonStr dataUsingEncoding:NSUTF8StringEncoding];
        NSDictionary *resultJSON = [NSJSONSerialization JSONObjectWithData:jsonstr options:kNilOptions error:nil];
        [[NSNotificationCenter defaultCenter] postNotificationName:shareSendNotification object:resultJSON];
    }
}

- (void) SendAppContent:(NSString *) title  descript:(NSString *) _desc url:(NSString *) _url custenXML:(NSString *)_xml

{
    if ([WXApi isWXAppInstalled] == NO) {
        NSString *jsonStr = [NSString stringWithFormat:@"{\"message\":\"%@\",\"msgCode\":\"%d\"}",@"", -1000];
        NSData *jsonstr =[jsonStr dataUsingEncoding:NSUTF8StringEncoding];
        NSDictionary *resultJSON = [NSJSONSerialization JSONObjectWithData:jsonstr options:kNilOptions error:nil];
        [[NSNotificationCenter defaultCenter] postNotificationName:shareSendNotification object:resultJSON];
        UIAlertView* alert = [[UIAlertView alloc]initWithTitle:nil
                                                       message:@"微信没有被安装"
                                                      delegate:nil
                                             cancelButtonTitle:@"确定"
                                             otherButtonTitles:nil];
        [alert show];
        [alert release];
        return;
    }
    WXMediaMessage *message = [WXMediaMessage message];
    message.title = title;
    message.description = _desc;
    // 检查图片路径
    if(_url != nil && [_url isEqualToString:@""]){
        _url = @"Icon-144.png";
        [message setThumbImage:[UIImage imageNamed:_url]];
    }else{
        UIImage* image = [UIImage imageWithContentsOfFile:_url];
        [message setThumbImage:[SnailComPlugin imageWithImageSimple:image scaleToSize:CGSizeMake(108, 108)]];
    }
    
    WXAppExtendObject *ext = [WXAppExtendObject object];
    ext.extInfo = _xml;
    if(_scene == (int)WXSceneTimeline){
        ext.url = _gameURL;
    }
    
    message.mediaObject = ext;
    
    SendMessageToWXReq* req = [[[SendMessageToWXReq alloc] init]autorelease];
    req.bText = NO;
    req.message = message;
    req.scene = _scene;
    
    [WXApi sendReq:req];
    NSLog(@"SendAppContent   %@:::%@:::%@:::%@", title, _desc, _url, _xml);
}

- (void)SendImageContent:(NSString *) title  descript:(NSString *) _desc url:(NSString *) _url
{
    if ([WXApi isWXAppInstalled] == NO) {
        NSString *jsonStr = [NSString stringWithFormat:@"{\"message\":\"%@\",\"msgCode\":\"%d\"}",@"", -1000];
        NSData *jsonstr =[jsonStr dataUsingEncoding:NSUTF8StringEncoding];
        NSDictionary *resultJSON = [NSJSONSerialization JSONObjectWithData:jsonstr options:kNilOptions error:nil];
        [[NSNotificationCenter defaultCenter] postNotificationName:shareSendNotification object:resultJSON];
        UIAlertView* alert = [[UIAlertView alloc]initWithTitle:nil
                                                       message:@"微信没有被安装"
                                                      delegate:nil
                                             cancelButtonTitle:@"确定"
                                             otherButtonTitles:nil];
        [alert show];
        [alert release];
        return;
    }
    UIImage* image = [UIImage imageWithContentsOfFile:_url];
    WXMediaMessage *message = [WXMediaMessage message];
    message.title = title;
    message.description = _desc;
    [message setThumbImage:[SnailComPlugin imageWithImageSimple:image scaleToSize:CGSizeMake(108, 108)]];
    
    if(_scene == (int)WXSceneTimeline){
        WXImageObject *ext = [WXImageObject object];
        ext.imageData = UIImageJPEGRepresentation(image, 0.5);
        ext.imageUrl = _gameURL;
        message.mediaObject = ext;
    }else if(_scene == (int)WXSceneSession){
        WXFileObject *extFile = [WXFileObject object];
        extFile.fileExtension = @"png";
        extFile.fileData = [NSData dataWithContentsOfFile:_url];
        message.mediaObject = extFile;
    }
    
    SendMessageToWXReq* req = [[[SendMessageToWXReq alloc] init]autorelease];
    req.bText = NO;
    req.message = message;
    req.scene = _scene;
    
    [WXApi sendReq:req];
    NSFileManager* fileMgr = [NSFileManager defaultManager];
    bool isExist = [fileMgr fileExistsAtPath:_url];
    NSLog(@"sendImageContent:res5thumb.png  1 %@, %d", _url, isExist);
}

/**
 * 选择相片相关
 */
#pragma mark - 保存图片至沙盒
- (void) saveImage:(UIImage *)currentImage withName:(NSString *)imageName
{
    float s = 0;
    float _s = 138/currentImage.size.width;
    float _s1 = 138/currentImage.size.height;
    if(_s > _s1){
        s = _s1;
    }else{
        s = _s;
    }
    
    UIImage *_image = [SnailComPlugin scaleImageSimple:currentImage toScale:s];
    
    NSData *imageData = UIImagePNGRepresentation(_image);
    
    // 获取沙盒目录
    
    NSString *fullPath = [[NSHomeDirectory() stringByAppendingPathComponent:@"Documents"] stringByAppendingPathComponent:imageName];
    
    // 将图片写入文件
    
    [imageData writeToFile:fullPath atomically:NO];
    NSLog(@"saveImage %@", fullPath);
    
    // 将图片写入相册
    //UIImageWriteToSavedPhotosAlbum(_image, self, @selector(image:didFinishSavingWithError:contextInfo:), NULL);
    
    NSString *jsonStr = [NSString stringWithFormat:@"{\"message\":\"%@\",\"msgCode\":\"%d\"}",fullPath, 0];
    NSData *jsonstr =[jsonStr dataUsingEncoding:NSUTF8StringEncoding];
    NSDictionary *resultJSON = [NSJSONSerialization JSONObjectWithData:jsonstr options:kNilOptions error:nil];
    
    [[NSNotificationCenter defaultCenter] postNotificationName:chooseImageNotification object:resultJSON];
}

-(void)image:(UIImage *)image didFinishSavingWithError:(NSError *) error contextInfo:(void *)contextInfo
{
    
}

#pragma mark - image picker delegte
- (void)imagePickerController:(UIImagePickerController *)picker didFinishPickingMediaWithInfo:(NSDictionary *)info
{
	[picker dismissViewControllerAnimated:YES completion:^{}];
    if(popoVC != nil)
        [popoVC dismissPopoverAnimated:YES];
    
    UIImage *image = [info objectForKey:UIImagePickerControllerOriginalImage];
    NSLog(@"startSaveImage");
    
    [self saveImage:image withName:@"currentImage.png"];
}
- (void)imagePickerControllerDidCancel:(UIImagePickerController *)picker
{
	[GetAppController() dismissViewControllerAnimated:YES completion:^{}];
    NSLog(@"imagePickerControllerDidCancel");
}
#pragma mark - actionsheet delegate
-(void) actionSheet:(UIActionSheet *)actionSheet clickedButtonAtIndex:(NSInteger)buttonIndex
{
    NSLog(@"actionSheet");
    if (actionSheet.tag == 255) {
        
        NSUInteger sourceType = 0;
        
        // 判断是否支持相机
        //if([UIImagePickerController isSourceTypeAvailable:UIImagePickerControllerSourceTypeCamera]) {
            
            switch (buttonIndex) {
                case 0:
                    // 取消
                    return;
                case 1:
                    // 相机
                    //sourceType = UIImagePickerControllerSourceTypeCamera;
                    sourceType = UIImagePickerControllerSourceTypePhotoLibrary;
                    break;
                    
                case 2:
                    // 相册
                    sourceType = UIImagePickerControllerSourceTypePhotoLibrary;
                    break;
                default:
                    return;
            }
        //}
        //else {
        //    if (buttonIndex == 0) {
                
        //        return;
        //    } else {
        //        sourceType = UIImagePickerControllerSourceTypeSavedPhotosAlbum;
        //    }
        //}
        if(popoVC != nil && popoVC.popoverVisible == NO){
            [popoVC release];
            [imageVC release];
        }
        // 跳转到相机或相册页面
        imageVC = [[UIImagePickerController alloc] init];
        
        imageVC.delegate = self;
        
        imageVC.allowsEditing = YES;
        
        imageVC.modalPresentationStyle = UIModalPresentationFullScreen;
        
        imageVC.sourceType = sourceType;
    
        if([SnailComPlugin getModel] == ipad && [[[UIDevice currentDevice] systemVersion] hasPrefix:@"6"]){
            popoVC = [[UIPopoverController alloc] initWithContentViewController:imageVC];
        
            float w = [UIScreen mainScreen].currentMode.size.width;
            float h = [UIScreen mainScreen].currentMode.size.height;
            UIDeviceOrientation device = [UIDevice currentDevice].orientation;
            if(UIDeviceOrientationIsLandscape(device)){// heng向
                [popoVC presentPopoverFromRect:CGRectMake(0, 0, h, w) inView:GetAppController().view permittedArrowDirections:UIPopoverArrowDirectionAny animated:YES];
            }else{
                [popoVC presentPopoverFromRect:CGRectMake(0, 0, w, h) inView:GetAppController().view permittedArrowDirections:UIPopoverArrowDirectionAny animated:YES];
            }
        }else{
            [GetAppController() presentViewController:imageVC animated:YES completion:^{}];
        }
    }
}
+ (SnailModel) getModel
{
    NSString* strModel = [UIDevice currentDevice].model;
    NSLog(@"%@",strModel);
    if([strModel hasPrefix:@"iPhone"]){
        NSLog(@"iPhone");
        return iphone;
    }else if([strModel hasPrefix:@"iPod"]){
        NSLog(@"iPod");
        return ipod;
    }else{
        NSLog(@"iPad");
        return ipad;
    }
}
- (void)chooseImage
{
    
    NSLog(@"chooseImage");
    UIActionSheet *sheet;
    
    // 判断是否支持相机
    //if([UIImagePickerController isSourceTypeAvailable:UIImagePickerControllerSourceTypeCamera])
    //{
    //    sheet  = [[UIActionSheet alloc] initWithTitle:@"选择" delegate:self cancelButtonTitle:nil destructiveButtonTitle:@"取消" otherButtonTitles:@"拍照",@"从相册选择", nil];
    //}
    //else {
        
        sheet = [[UIActionSheet alloc] initWithTitle:@"选择" delegate:self cancelButtonTitle:nil destructiveButtonTitle:@"取消" otherButtonTitles:@"从相册选择", nil];
    //}
    
    sheet.tag = 255;
    
    [sheet showInView:GetAppController().view];
    
}

-(WXScene)getScene
{
    return _scene;
}
@end

/**
 * 立即销毁
 **/
NSString* CreateNSString(const char * string)
{
    if(string)
        return [NSString stringWithUTF8String:string];
    else
        return [NSString stringWithUTF8String:""];
}

/**
 * 不销毁
 **/
NSString* CreateNSStringAlloc(const char * string)
{
    if(string)
        return [[NSString alloc] initWithCString:(const char*)string encoding:NSUTF8StringEncoding];
    else
        return [[NSString alloc] initWithCString:"" encoding:NSUTF8StringEncoding];
}


//初始化回调，传入回调的gameObjectName
void U3DSetCallBack(const char *gameObjectName)
{
    [[SnailComPlugin getInstance] initWithGameObjectName:gameObjectName];
    [[SnailComPlugin getInstance] addPlatformObservers];
}

/** 初使化注册服务器IP
 * @param _serverIP     注册服务器IP
 **/
void U3DInitRegisterServerAddress(const char *registerServerAddress)
{
    [MobileSnailKit initRegisterServerAddress:CreateNSString(registerServerAddress)];
}

/** 打开蜗牛用户注册中心**/
void U3DPopSnailGameRegisterCenter(int gameId)
{
    [MobileSnailKit popSnailGameRegisterCenter:gameId];
}

//检查版本更新
void U3DCheckUpdate(const char *appUpdateUrl)
{
    [MobileSnailKit checkUpdateForUrl:CreateNSString(appUpdateUrl)];
}

//设置注册模式
void U3DSetDebug(bool isDebug)
{
    [MobileSnailKit setDebugModel:isDebug];
}

//获取注册模式
bool U3DGetDebugModel()
{
    return [MobileSnailKit getDebugModel];
}

//普通用户注册
void U3DCommondRegister(const char *uname, const char *password, const char *accessId, const char *accessPwd, const char *accessType, const char *seed, const char *gameId, const char *channelID)
{
    [MobileSnailKit commondRegister:CreateNSString(uname) password:CreateNSString(password) accessId:CreateNSString(accessId) accessPwd:CreateNSString(accessPwd) accessType:CreateNSString(accessType) seed:CreateNSString(seed) gameId:CreateNSString(gameId) channelID:CreateNSString(channelID)];
}

//手机用户注册
void U3DMobileRegister(const char *mobile, const char *password, const char *smscode, const char *accessId, const char *accessPwd, const char *accessType, const char *seed, const char *gameId, const char *channelID)
{
    [MobileSnailKit mobileRegister:CreateNSString(mobile) password:CreateNSString(password) smscode:CreateNSString(smscode) accessId:CreateNSString(accessId) accessPwd:CreateNSString(accessPwd) accessType:CreateNSString(accessType) seed:CreateNSString(seed) gameId:CreateNSString(gameId) channelID:CreateNSString(channelID)];
}

//发送手机验证码
void U3DSendSMS(const char *mobile)
{
    [MobileSnailKit sendSMS:CreateNSString(mobile)];
}

//开始Loading
void U3DStartLoading(const char *tipText)
{
    [MobileSnailKit startLoading:CreateNSString(tipText)];
}

//结束Loading
void U3DStopLoading()
{
    [MobileSnailKit stopLoading];
}

//广告的植入显示
void U3DshowADFromURL(const char *url)
{
    [MobileSnailKit showADFromURL:CreateNSString(url) baseView:GetAppController().view];
}

//数据采集
/** 初使化 @param _gameId  游戏ID
 * @param _severId      服务器ID
 * @param _severIp       服务器IP
 * @param _account      帐号
 * @param _roleName     角色名
 * @param _gameKey    gameKey
 * @param _channelID   频道id
 **/
void U3DDataCollectionInit(int gameId, int serverId, const char * serverIp, const char * account, const char * roleName, const char * channelID)
{
    [MobileSnailKit dataCollectionInit:gameId serverId:serverId serverIp:CreateNSString(serverIp) account:CreateNSString(account) roleName:CreateNSString(roleName) channelID:CreateNSString(channelID) debug:NO];
}

/** 登陆
 * @param time        登陆所消耗的时间(毫秒)
 **/
void U3DCollectLogin(long time)
{
    [MobileSnailKit collectLogin:time];
}

/** 创建角色
 * @param time        创建角色所消耗的时间(毫秒)
 **/
void U3DCollectCreate(long time)
{
    [MobileSnailKit collectCreateRole:time];
}

/** 掉线
 * @param time        掉线时间(毫秒)
 **/
void U3DCollectDisConnect(long time)
{
    [MobileSnailKit collectOffLine:time];
}

/** 挂起时间
 * @param time        挂起时间(毫秒)
 **/
void U3DCollectBackGround(long time)
{
    [MobileSnailKit collectBackGround:time];
}

/** 资源加载
 * @param success        是否成功
 **/
void U3DCollectLoadResource(bool isSuccess)
{
    [MobileSnailKit collectLoadResource:isSuccess];
}

/** 帐号激活
 * @param accout        帐号
 * @param _actKey       激活码
 * @param _gameId       游戏ID
 * @param _serverId     服务器ID（如果游戏是按服务器激活的,则传具体的服务器id,如果是按整个游戏激活的,则传0(某款游戏按哪种激活方式,询问运营)(必传).
 **/
void U3DAccountActive(const char * accout, const char * actKey, const char * gameId, const char * serverId)
{
	[MobileSnailKit accountActive:CreateNSString(accout) actKey:CreateNSString(actKey) gameId:CreateNSString(gameId) serverId:CreateNSString(serverId)];
}

/** 注册微信
 * @param appleid          微信appleid
 **/
void U3DRegistWebChat(const char * appleid)
{
    [[SnailComPlugin getInstance] registerWebChat:CreateNSString(appleid)];
}

/** 注册微博
 * @param appleid          微博appleid
 **/
void U3DRegistXinLangWeiBo(const char * appleid)
{
    [[XinLangWeiBo getInstance] registerXinlangWeiBo:CreateNSStringAlloc(appleid)];
}

/** 注册微博
 * @param appleid          微博appleid
 * @param secret          微博secret
 **/
void U3DRegistTenXunWeiBo(const char * appleid, const char * secret)
{
    [[TenXunWeiBo getInstance] registerTenXunWeiBo:CreateNSStringAlloc(appleid) secret:CreateNSStringAlloc(secret)];
}

/** 设置官网地址
 * @param url          官网地址
 **/
void U3DSetAppStoreURL(const char * url)
{
    [[SnailComPlugin getInstance] setAppStoreURL:CreateNSStringAlloc(url)];
}

/** 切换使用类型
 * @param type          微信会话／朋友圈
 **/
void U3DChangeShareScene(int sceneid)
{
    [[SnailComPlugin getInstance] changeScene:sceneid];
}


/** 发送文本数据
 * @param title          标题
 * @param contont        内容
 **/
void U3DSendShareStringContent(const char * title ,const char * content, const char * customXML)
{
    [[SnailComPlugin getInstance] SendAppContent:CreateNSString(title) descript:CreateNSString(content) url:CreateNSString(nil) custenXML:CreateNSString(customXML)];
}

/** 发送带图片的文本数据
 * @param title          标题
 * @param contont        内容
 * @param url            图片地址
 **/
void U3DSendShareImageStringContent(const char * title ,const char * content, const char * url, const char * customXML)
{
    // 微信  朋友圈
    if ((int)[[SnailComPlugin getInstance] getScene] == 0 ||
        (int)[[SnailComPlugin getInstance] getScene] == 1) {
        [[SnailComPlugin getInstance] SendAppContent:CreateNSStringAlloc(title) descript:CreateNSStringAlloc(content) url:CreateNSStringAlloc(url) custenXML:CreateNSStringAlloc(customXML)];
    // 新浪微博
    }else if((int)[[SnailComPlugin getInstance] getScene] == 2){
        [[XinLangWeiBo getInstance] sendMessage:CreateNSStringAlloc(content) url:CreateNSStringAlloc(url)];
    // 腾讯微博
    }else if((int)[[SnailComPlugin getInstance] getScene] == 3){
        [[TenXunWeiBo getInstance] sendShareMessage:CreateNSStringAlloc(content) url:CreateNSStringAlloc(url)];
    }
    
}

/** 发送图片
 * @param url            图片地址
 **/
void U3DSendImageContent(const char * title ,const char * content, const char * url)
{
    // 微信  朋友圈
    if ((int)[[SnailComPlugin getInstance] getScene] == 0 ||
        (int)[[SnailComPlugin getInstance] getScene] == 1) {
        [[SnailComPlugin getInstance] SendImageContent:CreateNSStringAlloc(title) descript:CreateNSStringAlloc(content) url:CreateNSStringAlloc(url)];
    // 新浪微博
    }else if((int)[[SnailComPlugin getInstance] getScene] == 2){
        [[XinLangWeiBo getInstance] sendMessage:CreateNSStringAlloc(content) url:CreateNSStringAlloc(url)];
    // 腾讯微博
    }else if((int)[[SnailComPlugin getInstance] getScene] == 3){
        [[TenXunWeiBo getInstance] sendShareMessage:CreateNSStringAlloc(content) url:CreateNSStringAlloc(url)];
        NSLog(@"==================================================%s,=======%s,",content,url);
    }
}

/**
 * 选择图片
 */
void U3DChooseImage()
{
    [[SnailComPlugin getInstance] chooseImage];
}

/**
 * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝获取网络状态start
 * 0 无网络   1 wifi   2 2g/3g
 **/
int U3DgetCurrentNetState()
{
    return [SnailComPlugin GetCurrentNetState];
}



