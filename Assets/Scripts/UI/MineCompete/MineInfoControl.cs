using UnityEngine;
using System.Collections;

public enum MineButtonType
{
    Unknown = 0,
    Occupy = 1,//占领
    Abandon = 2,//放弃
    Grab = 3,//抢夺
    Cooldown = 4//冷却中
}

public class MineInfoControl : MonoBehaviour
{
    public UILabel goldLabel;
    public UILabel woodLabel;
    public UILabel rockLabel;
    public UILabel crystalLabel;
    public UILabel oreName;

    public UILabel oreOwner;
    public UILabel guild;
    public UILabel fightForce;
    public CountDown occupyTime;
    public CountDown protectTime;
    public GameObject button;
    public UILabel buttonLabel;

    private int areaIndex;
    private int pageIndex;
    private int oreIndex;
    // Use this for initialization
    void Start()
    {
        if (goldLabel == null)
            goldLabel = transform.Find("Output/GoldLabel").GetComponent<UILabel>();
        if (woodLabel == null)
            woodLabel = transform.Find("Output/WoodLabel").GetComponent<UILabel>();
        if (rockLabel == null)
            rockLabel = transform.Find("Output/RockLabel").GetComponent<UILabel>();
        if (crystalLabel == null)
            crystalLabel = transform.Find("Output/CrystalLabel").GetComponent<UILabel>();
        if (oreName == null)
            oreName = transform.Find("Ore/Name").GetComponent<UILabel>();
        if (oreOwner == null)
            oreOwner = transform.Find("StatusInfo/OwnerLabel").GetComponent<UILabel>();
        if (guild == null)
            guild = transform.Find("StatusInfo/GuildLabel").GetComponent<UILabel>();
        if(fightForce == null)
            fightForce = transform.Find("StatusInfo/FightLabel").GetComponent<UILabel>();
        if (occupyTime == null)
            occupyTime = transform.Find("StatusInfo/OccupyTimeLabel").GetComponent<CountDown>();
        if (protectTime == null)
            protectTime = transform.Find("StatusInfo/ProtectTimeLabel").GetComponent<CountDown>();
        if (button == null)
            button = transform.Find("Button").gameObject;
        if (buttonLabel == null)
            buttonLabel = transform.Find("Button/Label").GetComponent<UILabel>();
    }


    public void SetOreInfo(OreInfo.Ore ore, int areaIndex, int pageIndex, int oreIndex)
    {
        goldLabel.text = ore.gold.ToString();
        woodLabel.text = ore.wood.ToString();
        rockLabel.text = ore.rock.ToString();
        crystalLabel.text = ore.crystal.ToString();

        this.areaIndex = areaIndex;
        this.pageIndex = pageIndex;
        this.oreIndex = oreIndex;
    }

    public void SetStatusInfo(int ownerId, string ownerName, string guild, int fightForce, int occupyTime, bool isProtecting, int CooldownTime)
    {
        oreOwner.preserveUserText = true;
        oreOwner.MarkAsChanged();
        oreOwner.text = ownerName;
        this.guild.preserveUserText = true;
        this.guild.MarkAsChanged();
        this.guild.text = guild;
        this.fightForce.text = fightForce.ToString();
        this.occupyTime.StartCount(occupyTime);
        if (isProtecting)
            this.protectTime.StartCount(occupyTime - (XMLManager.baseInfo.GetBaseInfo().MineMaxHoldTime - XMLManager.baseInfo.GetBaseInfo().MineProtectTime) * 60);
        else
            this.protectTime.enabled = false;

        MineButtonType buttonType = MineButtonType.Unknown;
        if (ownerId == RoleInfo.roleId)
            buttonType = MineButtonType.Abandon;
        else if (ownerId == 0)
        {
            if (CooldownTime > 0)
                buttonType = MineButtonType.Cooldown;
            else
                buttonType = MineButtonType.Occupy;
        }
        else
            buttonType = MineButtonType.Grab;


        bool tmpFlag = buttonType != MineButtonType.Cooldown;
        button.GetComponent<UIImageButton>().isEnabled = tmpFlag;
        CountDown buttonCD = button.GetComponent<CountDown>();
        if (buttonCD != null)
        {
            if (tmpFlag)
                buttonCD.StartCount(CooldownTime);
            else
                buttonCD.enabled = false;
        }
        else
        {
            if (tmpFlag)
            {
                buttonCD = button.AddComponent<CountDown>();
                buttonCD.StartCount(CooldownTime);
            }
        }

        switch (buttonType)
        {
            case MineButtonType.Unknown:
                break;
            case MineButtonType.Occupy:
                buttonLabel.text = UITextConfig.Instance.GetUIText("MineBtnOccupy");
                UIEventListener.Get(button).onClick = (GameObject go) => Occupy();
                break;
            case MineButtonType.Abandon:
                buttonLabel.text = UITextConfig.Instance.GetUIText("MineBtnGiveup");
                UIEventListener.Get(button).onClick = (GameObject go) => Abandon();
                break;
            case MineButtonType.Grab:
                buttonLabel.text = UITextConfig.Instance.GetUIText("MineBtnGrab");
                UIEventListener.Get(button).onClick = (GameObject go) => Grab(ownerId);
                break;
            case MineButtonType.Cooldown:
                UIEventListener.Get(button).onClick = null;
                button.GetComponent<UIImageButton>().isEnabled = false;
                break;
            default:
                break;
        }

    }

    #region 通信请求
    private void Occupy()
    {
        OccupyOreReq request = new OccupyOreReq();
        request.setArea(areaIndex);
        request.setPage(pageIndex);
        request.setPosition(oreIndex);
    }

    private void Abandon()
    {
        AbandonOreReq request = new AbandonOreReq();
        request.setArea(areaIndex);
        request.setPage(pageIndex);
        request.setPosition(oreIndex);
    }

    private void Grab(int ownerId)
    {
        SnatchOreReq request = new SnatchOreReq();
        request.setArea(areaIndex);
        request.setPage(pageIndex);
        request.setPosition(oreIndex);
        request.setDefendRoleId(ownerId);
        request.setAttackRoleId(RoleInfo.roleId);
    }
    #endregion
}
