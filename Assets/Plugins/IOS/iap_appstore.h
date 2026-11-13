#ifndef IAP_APPSTORE_h__
#define IAP_APPSTORE_h__

#include <string>
#include <vector>
namespace M_Logic{

 
typedef void(*Callback_OnGotProductsInfo)(const std::vector< size_t > &,const std::vector< std::pair < std::string ,std::string > > &);
    
    class IPaymentDelegate
    {
    public:
        virtual bool payForCoins(const char *) = 0;
        
//        virtual bool payForProducts(const IPayment *) = 0;
    };
    
class CAppStoreIap
    :public IPaymentDelegate
{
    
    CAppStoreIap();
    
    void __payProduct(const char * id , size_t amount);
public:
    ~CAppStoreIap();
    
	static CAppStoreIap & instance();

	//0:
	int canPay();
	
	bool initIap();

	void beginGetProductsInfo(const std::vector<std::string> & ,Callback_OnGotProductsInfo _callback);


    
  	virtual bool payForCoins(const char *) ;
	
//	virtual bool payForProducts(const IPayment *) ;
	
};

}


#endif //IAP_APPSTORE_h__