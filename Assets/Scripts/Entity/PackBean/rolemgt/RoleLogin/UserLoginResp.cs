
public class UserLoginResp : MessageBody {

	private int result;
	private int roleId;
	private string roleName;
	//private int allianceId;
    private int rolePackageSize;
    private byte sex;
	private int chatStatus;
	private long chatTime;
	private int vendorId;
	private int loginFlag;
	private int gateServerId;
	private int fightServerId;

    //新加字段
    private byte castleStyle;//0-人类、1-精灵、2-野蛮人、3-亡灵
    private int title;//角色等级
    //private string portrait;//玩家头像
    private int diamondNum;//钻石数量
    private long gold; // 金币
    private long mine;//矿山
    private long wood;//木材
    private long crystal;//水晶
    private byte vipLevel;//VIP等级
    private int action;//当前的行动力值
    private int maxAction;//最大的行动力值
    private int repute;//声望值
    private int charge;//统御力
    private byte heroNum;//可以招募的英雄数量
    private float moveSpeed;//PVE中英雄的移动速度
    private int trainNum;//当前最大训练位数
    private int actionCount;//可以购买体力值的次数
    private int guideFlag;//0-没有完成；1-已经完成；大于1-当前所在的步骤ID
    private int moveAction;//PVE走图的移动值
    private int moveActionCount;//可以购买PVE走图的移动值的次数
    private int actionTime;//单次回复过去时间
    private int serverId;//服务器ID 
    private string account;//账号
    private int honor;//荣誉值
    private int vipNo;//vip卡的no 默认是 0
    private long vipEndPoint;//vip到达时间
    private long contractCount;//契约数量
    public override void setSequnce(ProtocolSequence ps)
    {
		ps.add("result");
		ps.add("roleId");
		ps.addString("roleName", "flashCode");
		//ps.add("allianceId");
        ps.add("rolePackageSize");
        ps.add("sex");
        ps.add("castleStyle");
        ps.add("title");
        ps.add("diamondNum");
        ps.add("gold");
        ps.add("mine");
        ps.add("wood");
        ps.add("crystal");
        ps.add("vipLevel");
        ps.add("action");
        ps.add("maxAction");
        ps.add("repute");
        ps.add("charge");
        ps.add("heroNum");
        ps.add("moveSpeed");

		ps.add("chatStatus");
		ps.add("chatTime");
		ps.add("vendorId");
		ps.add("loginFlag");
		ps.add("gateServerId");
		ps.add("fightServerId");
        ps.add("trainNum");
        ps.add("actionCount");
        //新加字段
        ps.add("guideFlag");
        ps.add("moveAction");
        ps.add("moveActionCount");
        //ps.addString("portrait", "flashCode");
        ps.add("actionTime");
        ps.add("serverId");
        ps.addString("account", "flashCode");
        ps.add("honor");
        ps.add("vipNo");
        ps.add("vipEndPoint");
        ps.add("contractCount");
	}

    public long getContractCount()
    {
        return this.contractCount;
    }

    public void setContractCount(long contractCount)
    {
        this.contractCount = contractCount;
    }

    public int getVipNo()
    {
        return this.vipNo;
    }
    public void setVipNo(int vipNo)
    {
        this.vipNo = vipNo;
    }

    public long getVipEndPoint()
    {
        return this.vipEndPoint;
    }
    public  void setVipEndPoint(long vipEndPoint)
    {
        this.vipEndPoint = vipEndPoint;
    }

    public int getMoveActionCount()
    {
        return this.moveActionCount;
    }
    public void setMoveActionCount(int moveActionCount)
    {
        this.moveActionCount = moveActionCount;
    }

    public int getMoveAction()
    {
        return this.moveAction;
    }
    public void setMoveAction(int moveAction)
    {
        this.moveAction = moveAction;
    }

    public int getGuideFlag()
    {
        return this.guideFlag;
    }
    public void setGuideFlag(int guideFlag)
    {
        this.guideFlag = guideFlag;
    }
    public int getActionCount()
    { return this.actionCount; }
    public void setActionCount(int actionCount)
    { this.actionCount = actionCount; }
    public float getMoveSpeed()
    {
        return moveSpeed;
    }
    public void setMoveSpeed(float moveSpeed)
    {
        this.moveSpeed = moveSpeed;
    }
    public byte getHeroNum()
    {
        return this.heroNum;
    }
    public void setHeroNum(byte heroNum)
    {
        this.heroNum = heroNum;
    }
    public int getCharge()
    {
        return this.charge;
    }
    public void setCharge(int charge)
    {
        this.charge = charge;
    }
    public int getRepute()
    {
        return this.repute;
    }
    public void setRepute(int repute)
    {
        this.repute = repute;
    }
    public int getMaxAction()
    {
        return this.maxAction;
    }
    public void setMaxAction(int maxAction)
    {
        this.maxAction = maxAction;
    }
    public int getAction()
    {
        return this.action;
    }
    public void setAction(int action)
    {
        this.action = action;
    }
    public byte getVipLevel()
    {
        return this.vipLevel;
    }
    public void setVipLevel(byte vipLevel)
    {
        this.vipLevel = vipLevel;
    }
    public long getCrystal()
    {
        return this.crystal;
    }
    public void setCrystal(long crystal)
    {
        this.crystal = crystal;
    }
    public long getWood()
    {
        return this.wood;
    }
    public void setWood(long wood)
    {
        this.wood = wood;
    }
    public long getMine()
    {
        return this.mine;
    }
    public void setMine(long mine)
    {
        this.mine = mine;
    }
    public long getGold()
    {
        return this.gold;
    }
    public void setGold(long gold)
    {
        this.gold = gold;
    }
    public int getDiamondNum()
    {
        return this.diamondNum;
    }
    public void setDiamondNum(int diamondNum)
    {
        this.diamondNum = diamondNum;
    }
    //public void setPortrait(string portrait)
    //{
    //    this.portrait = portrait;
    //}
    //public string getPortrait()
    //{
    //    return portrait;
    //}
    //public void setPortrait(string portrait)
    //{
    //    this.portrait = portrait;
    //}

    public int getTitle()
    {
        return this.title;
    }
    public void setTitle(int level)
    {
        this.title = level;
    }
    public byte getCastleStyle()
    {
        return this.castleStyle;
    }
    public void setCastleStyle(byte castleStyle)
    {
        this.castleStyle = castleStyle;
    }

	public int getResult() {
		return result;
	}

	public void setResult(int result) {
		this.result = result;
	}

	public int getRoleId() {
		return roleId;
	}

	public void setRoleId(int roleId) {
		this.roleId = roleId;
	}

    public string getRoleName()
    {
		return roleName;
	}

    public void setRoleName(string roleName)
    {
		this.roleName = roleName;
	}

    //public int getAllianceId() {
    //    return allianceId;
    //}

    //public void setAllianceId(int allianceId) {
    //    this.allianceId = allianceId;
    //}

	public int getChatStatus() {
		return chatStatus;
	}

	public void setChatStatus(int chatStatus) {
		this.chatStatus = chatStatus;
	}

    public int getRolePackageSize()
    {
        return rolePackageSize;
    }

    public void SetRolePackageSize(int rolePackageSize)
    {
        this.rolePackageSize = rolePackageSize;
    }

    public byte getSex()
    {
        return sex;
    }

    public void setSex(byte sex)
    {
        this.sex = sex;
    }

	public long getChatTime() {
		return chatTime;
	}

	public void setChatTime(long chatTime) {
		this.chatTime = chatTime;
	}

	public int getVendorId() {
		return vendorId;
	}

	public void setVendorId(int vendorId) {
		this.vendorId = vendorId;
	}

	public int getLoginFlag() {
		return loginFlag;
	}

	public void setLoginFlag(int loginFlag) {
		this.loginFlag = loginFlag;
	}

	public int getGateServerId() {
		return gateServerId;
	}

	public void setGateServerId(int gateServerId) {
		this.gateServerId = gateServerId;
	}

	public int getFightServerId() {
		return fightServerId;
	}

	public void setFightServerId(int fightServerId) {
		this.fightServerId = fightServerId;
	}

    public int getTrainNum()
    {
        return trainNum;
    }
    public void setTrainNum(int trainNum)
    {
        this.trainNum = trainNum;
    }

    public int getActionTime()
    {
        return actionTime;
    }
    public void setActionTime(int actionTime)
    {
        this.actionTime = actionTime;
    }
    //
    public int getServerId()
    {
        return serverId;
    }
    public void setServerId(int serverId)
    {
        this.serverId = serverId;
    }

    public string getAccount()
    {
        return account;
    }
    public void setAccount(string account)
    {
        this.account = account;
    }

    public int getHonor()
    {
        return honor;
    }
    public void setHonor(int honor)
    {
        this.honor = honor;
    }
}
