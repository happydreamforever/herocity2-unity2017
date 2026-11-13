//#include "iap_appstore.h"
#import <Foundation/Foundation.h>
#import <UIKit/UIKit.h>
#import <StoreKit/StoreKit.h>

//typedef void* MonoDomain;
//typedef void* MonoAssembly;
//typedef void* MonoImage;
//typedef void* MonoClass;
//typedef void* MonoObject;
//typedef void* MonoMethodDesc;
//typedef void* MonoMethod;
//typedef void* MonoString;
//typedef int gboolean;
//
//MonoDomain *mono_domain_get();
//MonoAssembly *mono_domain_assembly_open(MonoDomain *domain, const char *assemblyName);
//MonoImage *mono_assembly_get_image(MonoAssembly *assembly);
//MonoMethodDesc *mono_method_desc_new(const char *methodString, gboolean useNamespace);
//MonoMethodDesc *mono_method_desc_free(MonoMethodDesc *desc);
//MonoMethod *mono_method_desc_search_in_image(MonoMethodDesc *methodDesc, MonoImage *image);
//MonoObject *mono_runtime_invoke(MonoMethod *method, void *obj, void **params, MonoObject **exc);
//MonoString     *mono_string_new(MonoDomain* domain, const char* str);

///////////////////////
// IF DONT WANT DEBUG DISABLE THIS MACRO DEFINE
// 注释会不输出debug信息
///////////////////////
#define MYDEBUG
///////////////////////
//注释会不向unity3d发信息通知，使用给其他不是unity3d的程序兼容控制
///////////////////////
#define UNITY3D
///////////////////////

#ifdef __cplusplus
extern "C" {
#endif
    void UnitySendMessage(const char* obj, const char* method, const char* msg);
#ifdef __cplusplus
}
#endif

@interface SKProduct(LocalizedPrice)
@property (nonatomic, readonly) NSString *localizedPrice;
@end

@implementation SKProduct(LocalizedPrice)

- (NSString *)localizedPrice
{
    NSNumberFormatter *numberFormatter = [[NSNumberFormatter alloc] init];
    [numberFormatter setFormatterBehavior:NSNumberFormatterBehavior10_4];
    [numberFormatter setNumberStyle:NSNumberFormatterCurrencyStyle];
    [numberFormatter setLocale:self.priceLocale];
    NSString *formattedString = [numberFormatter stringFromNumber:self.price];
    [numberFormatter release];
    return formattedString;
}

@end


@interface CIAP_AppStore:NSObject<SKProductsRequestDelegate,SKPaymentTransactionObserver>
{
    NSString* unityObject;
    NSMutableArray* mRequestProductDataQueue;
    NSMutableArray* mPaidTransactionQueue;
    NSArray * mResponseProductDataQueue;
//    M_Logic::Callback_OnGotProductsInfo mGPICallback;
}
-(id)init;

-(void) setUnityObject:(const char *) unityObjectName;

-(void)dealloc;

-(void)startTransacationObserver;

-(void) clearRequestQueue;

//-(void) setProductInfoCallback:(M_Logic::Callback_OnGotProductsInfo) callback;

-(void) pushToRequestProductDataQueue:(const char *) pid;

-(void) requestProductData;

-(bool) CanMakePay;

-(void) getProductInfo;

-(void) payProduct:(const char *)pid Amount:(int)amount;

-(void) paymentQueue:(SKPaymentQueue *)queue updatedTransactions:(NSArray *)transactions;

-(void) PurchasedTransaction: (SKPaymentTransaction *)transaction;

-(void) completeTransaction: (SKPaymentTransaction *)transaction;

-(void) failedTransaction: (SKPaymentTransaction *)transaction;

-(void) paymentQueueRestoreCompletedTransactionsFinished: (SKPaymentTransaction *)transaction;

-(void) paymentQueue:(SKPaymentQueue *) paymentQueue restoreCompletedTransactionsFailedWithError:(NSError *)error;

-(void) restoreTransaction: (SKPaymentTransaction *)transaction;

-(void) recordTransaction:(NSString *)product;

-(void) verifyTransaction:(SKPaymentTransaction *)transaction;

@end

@implementation CIAP_AppStore
static CIAP_AppStore * sta_iap = nil;

+(CIAP_AppStore*) getInstance
{
	if(sta_iap == nil)
	{
		sta_iap = [[CIAP_AppStore alloc] init];
	}
	return sta_iap;
}

-(id)init
{
    if (self = [super init]) {
        mRequestProductDataQueue =[[NSMutableArray alloc] init];
        mPaidTransactionQueue = [[NSMutableArray alloc ] init];
    }
//    mGPICallback = 0;
    return self;
}

-(void)setUnityObject:(const char *) unityObjectName
{
    unityObject = [[NSString stringWithUTF8String:unityObjectName] retain];
}

-(void)startTransacationObserver
{
	[[SKPaymentQueue defaultQueue] addTransactionObserver:self];
}

-(void)dealloc
{
    [mRequestProductDataQueue release];
    [mPaidTransactionQueue release];
    [super dealloc];
}
//清空查询队列
-(void) clearRequestQueue
{
    [mRequestProductDataQueue removeAllObjects];
}

//-(void) setProductInfoCallback:(M_Logic::Callback_OnGotProductsInfo) callback
//{
//    mGPICallback = callback;
//}

//插入到商品查询队列
//插入到商品查询队列
-(void) pushToRequestProductDataQueue:(const char *)pid
{
	if (mRequestProductDataQueue != nil )
	{
        [mRequestProductDataQueue addObject:[NSString stringWithCString:pid encoding:NSUTF8StringEncoding]];
	}
}
-(void) pushToRequestProductsDataQueue:(NSArray *)pids
{
	if (mRequestProductDataQueue != nil )
	{
        [mRequestProductDataQueue addObjectsFromArray:pids];
	}
}

//查询商品信息
-(void)getProductInfo
{
    if ([SKPaymentQueue canMakePayments]) {
        //((M_Engine::CPurchaseImp *)thePurchase)->onLog("允许程序内付费购买");
        [self requestProductData];
    }
    else
    {
        UIAlertView* alert = [[UIAlertView alloc]initWithTitle:nil
                                                           message:@"程序内付费购买不被允许"
                                                          delegate:nil
                                                 cancelButtonTitle:@"确定"
                                                 otherButtonTitles:nil];
        [alert show];
        [alert release];
    }
}

-(bool)CanMakePay
{
    return [SKPaymentQueue canMakePayments];
}

//请求商品信息接口
-(void)requestProductData
{
    //((M_Engine::CPurchaseImp *)thePurchase)->onLog("---------请求对应的产品信息------------");
    NSArray *product = nil;
    product=[NSArray arrayWithArray:mRequestProductDataQueue];
    NSSet *nsset = [NSSet setWithArray:product];
    SKProductsRequest *request=[[SKProductsRequest alloc] initWithProductIdentifiers: nsset];
    request.delegate=self;
    [request start];
}
//<SKProductsRequestDelegate> 请求协议
//收到的产品信息
- (void)productsRequest:(SKProductsRequest *)request didReceiveResponse:(SKProductsResponse *)response
{
    // ((M_Engine::CPurchaseImp *)thePurchase)->onLog("-----------收到产品反馈信息--------------");
    NSArray * myProduct = response.products;
    if([myProduct count] == 0)
    {
        UIAlertView* alertView = [[UIAlertView alloc]initWithTitle:nil
                                                           message:@"没有商品上架"
                                                          delegate:nil
                                                 cancelButtonTitle:@"确定"
                                                 otherButtonTitles:nil];
        [alertView show];
        [alertView release];
//        M_Logic::showStoreMessage(M_Logic::STORE_MSG_NON_PRODUCTLIST, "Products unregistered in AppStroe");
    }
    
//    std::vector<size_t> vsize ;
//    std::vector< std::pair< std::string, std::string > > vprops;
    
    NSMutableString * respNSStr = [[NSMutableString alloc] init];
    for(SKProduct *product in myProduct){
        const char * szTitle = [product.localizedTitle
                                cStringUsingEncoding:NSUTF8StringEncoding];
        const char * szDescription = [product.localizedDescription cStringUsingEncoding:NSUTF8StringEncoding];
        const char * szPrice = [[product.price stringValue] cStringUsingEncoding:NSUTF8StringEncoding];
//        NSString * nstrPriceDes = [product localizedPrice];
//        const char * szLocalizedPriceDes = [nstrPriceDes cStringUsingEncoding:NSUTF8StringEncoding];
        const char * szID = [product.productIdentifier cStringUsingEncoding:NSUTF8StringEncoding];
        
        if(!szID ||
           !szPrice ||
           !szTitle ||
           !szDescription)
            continue;
        [respNSStr appendFormat:@"%@&%@&%@&%@&%@#",product.productIdentifier,[product.price stringValue],product.localizedTitle,product.localizedDescription,[product localizedPrice]];
        
        
    }
//    if (mGPICallback) {
//        (*mGPICallback)(vsize,vprops);
//    }
#ifdef UNITY3D
    UnitySendMessage([unityObject UTF8String], "Message_ProductsInfo", [respNSStr cStringUsingEncoding:NSUTF8StringEncoding]);
#endif
    [request release];
}

//购买商品
-(void) payProduct:(const char *)pid Amount:(int)amount;
{
	NSString * nssPid = [NSString stringWithCString:pid encoding:NSUTF8StringEncoding];
    SKMutablePayment *payment = nil;
    
    payment  = [SKMutablePayment paymentWithProductIdentifier:nssPid];
    payment.quantity = amount;
    
    //NSLog(@"---------提交购买请求------ %@" ,pid );
    [[SKPaymentQueue defaultQueue] addPayment:payment];
}


//弹出错误信息
- (void)request:(SKRequest *)request didFailWithError:(NSError *)error
{
    //NSLog(@"-------请求商品列表发生错误信息-- %@ ",error);
    UIAlertView* alertView = [[UIAlertView alloc]initWithTitle:nil
                                                       message:[error localizedDescription]
                                                      delegate:nil
                                             cancelButtonTitle:@"确定"
                                             otherButtonTitles:nil];
    [alertView show];
    [alertView release];
//    M_Logic::showStoreMessage(M_Logic::STORE_MSG_IAPSYSTEM_ERROR, [[error localizedDescription] cStringUsingEncoding:NSUTF8StringEncoding]);
}

//结束一个请求
-(void) requestDidFinish:(SKRequest *)request
{
    //NSLog(@"----------请求信息结束--------------");
    
}

//已购买交易
-(void) PurchasedTransaction: (SKPaymentTransaction *)transaction
{
    //NSLog(@"-----PurchasedTransaction----");
    NSArray *transactions =[[NSArray alloc] initWithObjects:transaction, nil];
    [self paymentQueue:[SKPaymentQueue defaultQueue] updatedTransactions:transactions];
    [transactions release];
}

//<SKPaymentTransactionObserver> 千万不要忘记绑定，代码如下：
//----监听购买结果
- (void)paymentQueue:(SKPaymentQueue *)queue updatedTransactions:(NSArray *)transactions
{
    //NSLog(@"-----paymentQueue--------");
    for (SKPaymentTransaction *transaction in transactions)
    {
        switch (transaction.transactionState)
        {
            case SKPaymentTransactionStatePurchased://交易完成
            {
                //NSLog(@"付费成功");
                [self completeTransaction:transaction];
                UIAlertView* alertView = [[UIAlertView alloc]initWithTitle:nil
                                                                   message:@"付费成功！"
                                                                  delegate:nil
                                                         cancelButtonTitle:@"确定"
                                                         otherButtonTitles:nil];
                [alertView show];
                [alertView release];
//                M_Logic::showStoreMessage(M_Logic::STORE_MSG_PAY_SUCCESSED, "Pay successed!");
                break;
            }
            case SKPaymentTransactionStateFailed://交易失败
            {   [self failedTransaction:transaction];
                UIAlertView* alertView = [[UIAlertView alloc]initWithTitle:nil
                                                                   message:@"付费失败！"
                                                                  delegate:nil
                                                         cancelButtonTitle:@"确定"
                                                         otherButtonTitles:nil];
                [alertView show];
                [alertView release];
//                M_Logic::showStoreMessage(M_Logic::STORE_MSG_PAY_FAILED, "Pay failed!");
                //NSLog(@"----- 付费失败 --------");
                break;
            }
            case SKPaymentTransactionStateRestored://已经购买过该商品
            {    [self restoreTransaction:transaction];
                //NSLog(@"您已经购买过该商品!");
            }
            case SKPaymentTransactionStatePurchasing:      //商品添加进列表
                //NSLog(@"-----商品添加进列表 --------");
                break;
            default:
                break;
        }
    }
}

//支付成功回调
/*到了这里 appstore以及扣费成功了
 我们可以开始向服务器发送验证信息了
 */
- (void) completeTransaction: (SKPaymentTransaction *)transaction
{
    NSLog(@"-----completeTransaction--------");
    NSString *product = transaction.payment.productIdentifier;
    if ([product length] > 0)
    {
        
        //添加到已付费队列。
        [mPaidTransactionQueue addObject: transaction];
        [self verifyTransaction:transaction];   //提交服务器验证
    }
    //从支付队列中删除.
    [[SKPaymentQueue defaultQueue] finishTransaction: transaction];
}

//上次未处理完成的交易支付成功回调
- (void) restoreTransaction: (SKPaymentTransaction *)transaction

{
    //NSLog(@" 交易恢复处理");
    //这里是上次购买成功但是意外终止程序的交易。
    NSString *product = transaction.payment.productIdentifier;
    if ([product length] > 0)
    {   //添加到已付费队列
        [mPaidTransactionQueue addObject: transaction];
        [self verifyTransaction:transaction];  //提交服务器验证
    }
    [[SKPaymentQueue defaultQueue] finishTransaction: transaction];
}



//记录交易
-(void)recordTransaction:(NSString *)product{
    //((M_Engine::CPurchaseImp *)thePurchase)->onLog("-----记录交易--------");
}


//验证交易失败
- (void) failedTransaction: (SKPaymentTransaction *)transaction{
    if (transaction.error.code != SKErrorPaymentCancelled)
    {
		const char* szError = [[transaction.error localizedDescription] cStringUsingEncoding:NSUTF8StringEncoding];
        if (szError) {
            UIAlertView* alertView = [[UIAlertView alloc]initWithTitle:nil
                                                               message:[transaction.error localizedDescription]
                                                              delegate:nil
                                                     cancelButtonTitle:@"确定"
                                                     otherButtonTitles:nil];
            [alertView show];
            [alertView release];
//            M_Logic::showStoreMessage(M_Logic::STORE_MSG_IAPSYSTEM_ERROR, szError);
        }
        
    }
    [[SKPaymentQueue defaultQueue] finishTransaction: transaction];
    
}

-(void) paymentQueueRestoreCompletedTransactionsFinished: (SKPaymentTransaction *)transaction
{
    //NSLog(@"-------restoreCompletedTransactionsFailedWithError----");
}

-(void) paymentQueue:(SKPaymentQueue *) paymentQueue restoreCompletedTransactionsFailedWithError:(NSError *)error
{
    NSLog(@"-------restoreCompletedTransactionsFailedWithError----%@" , error );
}

-(void) verifyTransaction:(SKPaymentTransaction *)transaction
{
    NSData * _data = [transaction transactionReceipt];
    SKPayment * _payment = transaction.payment;
    int _amount = _payment.quantity;
    const char * _szid = [_payment.productIdentifier cStringUsingEncoding:NSUTF8StringEncoding];
    
//    theTransaction->addTransactionRow(_szid, _amount, (const char * )_data.bytes, _data.length);
//    [self callbackWithFunctionName:@"IAPBehaviour:Message_VerifyTransaction(int,int,string,string)" andInt0:_amount andInt1:_data.length andCString0:_szid andCString1:(const char * )_data.bytes];
    NSString *respNSStr = [NSString stringWithFormat:@"%d[divi]%d[divi]%s[divi]%s",_amount,_data.length,_szid,_data.bytes];
#ifdef UNITY3D
    UnitySendMessage([unityObject UTF8String], "Message_VerifyTransaction", [respNSStr cStringUsingEncoding:NSUTF8StringEncoding]);
#endif
    
}


/////////////////////////////////////////////////////////////////////////////////////
//只接受静态函数
/////////////////////////////////////////////////////////////////////////////////////

//-(void)callbackWithFunctionName:(NSString*) name andInt0:(int) intValue0 andInt1:(int) intValue1 andCString0:(const char *) CString0 andCString1:(const char *)CString1 {
//	MonoDomain *domain = mono_domain_get();
//	NSString *assemblyPath = [[[NSBundle mainBundle] bundlePath]
//							  stringByAppendingPathComponent:@"Data/Managed/Assembly-CSharp.dll"];
//	MonoAssembly *assembly = mono_domain_assembly_open(domain, [assemblyPath UTF8String]);
//	MonoImage *image = mono_assembly_get_image(assembly);
//	MonoMethodDesc *desc = mono_method_desc_new([name UTF8String], FALSE);//如"Oc2UnityTest:ChangeText(string)" OAuth2Share:QWeiboTokenHandler(string,double,string)
//	MonoMethod *method = mono_method_desc_search_in_image(desc, image);
//	mono_method_desc_free(desc);
//	MonoObject *strParam0 = mono_string_new(domain, CString0);
//    MonoObject *strParam1 = mono_string_new(domain, CString1);
//    void *args[] = {&intValue0,&intValue1,strParam0,strParam1};
//    mono_runtime_invoke(method, NULL, args, NULL);
//}

#pragma mark ---help methods

// Converts C style string to NSString
+(NSString*) CreateNSString:(const char*) string
{
	if (string)
		return [NSString stringWithUTF8String: string];
	else
		return [NSString stringWithUTF8String: ""];
}

// Helper method to create C string copy
+(char*) MakeStringCopy:(const char*) string
{
	if (string == NULL)
		return NULL;
	
	char* res = (char*)malloc(strlen(string) + 1);
	strcpy(res, string);
	return res;
}

@end

#pragma mark ---Extern c methods

extern "C"{
    
    //新建IAP对象，并注册监听（自己的）交易队列
    void _initIAP()
    {
        [[CIAP_AppStore getInstance] startTransacationObserver];
    }
    
    //设置unity端的gameobject名字，以便用sendmessage发回给unity回调函数
    void _setUnityObejctName(const char* objectName)
    {
        [[CIAP_AppStore getInstance] setUnityObject:objectName];
    }
    
    //向apple请求获取商品信息，以便商品展示和购买提示
    void _getProductsInfo(const char* pids)
    {
        NSString* pidsNS = [CIAP_AppStore CreateNSString:pids];
        NSArray* pidsArray = [pidsNS componentsSeparatedByString: [NSString stringWithUTF8String:";"]];
        [[CIAP_AppStore getInstance] clearRequestQueue];
//        [[CIAP_AppStore getInstance] setProductInfoCallback:_callback];

        [[CIAP_AppStore getInstance] pushToRequestProductsDataQueue:pidsArray];
        [[CIAP_AppStore getInstance] getProductInfo];
        
    }
    
    //开始付款请求
    void _payForProduct(const char* pid, int num)
    {
        [[CIAP_AppStore getInstance] payProduct:pid Amount:num];
    }
}
