public class CreateRoleReq : MessageBody
{
    private int IP;
    private string account;
    private string MD5Pass;
    private int cilentType;
    private string roleName;
    private byte sex; //性别(0-女 1-男) 
    private byte castleStyle; //城堡风格(0-人类、1-精灵、2-野蛮人、3-亡灵) 
    private int verifyType;
    private string extendPass;
    private string validate;
    private string loginFlag;
    private string token; //设备唯一ID 
    private string version; //版本号 
    private byte platformType;//第三方平台类型 2-PP,3-UC
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("IP");
        ps.addString("account", "flashCode");
        ps.addString("MD5Pass", "flashCode");
        ps.add("cilentType");
        ps.addString("roleName", "flashCode");
        ps.add("sex");
        ps.add("castleStyle");
        ps.add("verifyType");
        ps.addString("extendPass", "flashCode");
        ps.addString("validate", "flashCode");
        ps.addString("loginFlag", "flashCode");
        ps.addString("token", "flashCode");
        ps.addString("version", "flashCode");
        ps.add("platformType");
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

    public string getMD5Pass()
    {
        return MD5Pass;
    }

    public void setMD5Pass(string mD5Pass)
    {
        this.MD5Pass = mD5Pass;
    }

    public int getCilentType()
    {
        return cilentType;
    }

    public void setCilentType(int cilentType)
    {
        this.cilentType = cilentType;
    }

    public string getRoleName()
    {
        return roleName;
    }

    public void setRoleName(string roleName)
    {
        this.roleName = roleName;
    }

    public byte getSex()
    {
        return sex;
    }

    public void setSex(byte sex)
    {
        this.sex = sex;
    }

    public byte getCastleStyle()
    {
        return castleStyle;
    }

    public void setCastleStyle(byte castleStyle)
    {
        this.castleStyle = castleStyle;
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

    public string getValidate()
    {
        return validate;
    }

    public void setValidate(string validate)
    {
        this.validate = validate;
    }

    public string getLoginFlag()
    {
        return loginFlag;
    }

    public void setLoginFlag(string loginFlag)
    {
        this.loginFlag = loginFlag;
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

    public byte getPlatformType()
    {
        return platformType;
    }

    public void setPlatformType(byte platformType)
    {
        this.platformType = platformType;
    }

}