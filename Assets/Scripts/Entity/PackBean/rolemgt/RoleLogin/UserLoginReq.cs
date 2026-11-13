public class UserLoginReq : MessageBody
{
    private int IP; //客户端IP 
    private string account; //玩家登录帐号 
    private string md5Pass; //MD5密码 
    private int verifyType; //验证类型 
    private string extendPass;
    private string loginFlag;
    private string validate;
    private int cilentType;
    private string Reserved;
    private string chargeAccount; //计费返回的帐号 
    private string token; //设备唯一ID 
    private string version;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("IP");
        ps.addString("account", "flashCode");
        ps.addString("md5Pass", "flashCode");
        ps.add("verifyType");
        ps.addString("extendPass", "flashCode");
        ps.addString("loginFlag", "flashCode");
        ps.addString("validate", "flashCode");
        ps.add("cilentType");
        ps.addString("Reserved", "flashCode");
        ps.addString("chargeAccount", "flashCode");
        ps.addString("token", "flashCode");
        ps.addString("version", "flashCode");
    }

    public int getIP()
    {
        return IP;
    }

    public void setIP(int IP)
    {
        this.IP = IP;
    }

    public string getAccount()
    {
        return account;
    }

    public void setAccount(string account)
    {
        this.account = account;
    }

    public string getMd5Pass()
    {
        return md5Pass;
    }

    public void setMd5Pass(string md5Pass)
    {
        this.md5Pass = md5Pass;
    }

    public int getVerifyType()
    {
        return verifyType;
    }

    public void setVerifyType(int verifyType)
    {
        this.verifyType = verifyType;
    }

    public string getExtendPass()
    {
        return extendPass;
    }

    public void setExtendPass(string extendPass)
    {
        this.extendPass = extendPass;
    }

    public string getLoginFlag()
    {
        return loginFlag;
    }

    public void setLoginFlag(string loginFlag)
    {
        this.loginFlag = loginFlag;
    }

    public string getValidate()
    {
        return validate;
    }

    public void setValidate(string validate)
    {
        this.validate = validate;
    }

    public int getCilentType()
    {
        return cilentType;
    }

    public void setCilentType(int cilentType)
    {
        this.cilentType = cilentType;
    }

    public string getReserved()
    {
        return Reserved;
    }

    public void setReserved(string reserved)
    {
        this.Reserved = reserved;
    }

    public string getChargeAccount()
    {
        return chargeAccount;
    }

    public void setChargeAccount(string chargeAccount)
    {
        this.chargeAccount = chargeAccount;
    }

    public string getToken()
    {
        return token;
    }

    public void setToken(string token)
    {
        this.token = token;
    }

    public string getVersion()
    {
        return version;
    }

    public void setVersion(string version)
    {
        this.version = version;
    }

}