using UnityEngine;
using System.Collections;

public class MapOfGrid : MonoBehaviour
{
    static private MapOfGrid mInstance;
    static public MapOfGrid Instance
    {
        set
        {
            mInstance = value;
        }
        get
        {
            return mInstance;
        }
    }

    int gridX = 0;
    int gridY = 0;

    // Use this for initialization
    void Start()
    {
        mInstance = this;
    }

    void OnMouseDown()
    {
        if (!Global.mIsUseSkill)
        {
            if (GetComponent<Renderer>().material.name == "GridOnMap (Instance)" && !InitToFight.Instance.bUIShow)
            {
                SendMessageOfFight.Instance.SendGroupMoveMessage(InitToFight.Instance.GetFightId, gridX, gridY);
            }
        }
        else
        {
            MagicOfHero.Instance.mIsClickArmy = false;
            MagicOfHero.Instance.mSkillPosX = gridX;
            MagicOfHero.Instance.mSkillPosY = gridY;
            SendMessageOfFight.Instance.SendRoleSkillAttackMessage(InitToFight.Instance.GetFightId, InitToFight.Instance.mSkillId, gridX, gridY);
        }
    }

    /// <summary>
    /// 获取格子的X，Y
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public void SetGridPos(int x, int y)
    {
        gridX = x;
        gridY = y;
    }

    /// <summary>
    /// 设置可行走区域
    /// </summary>
    public void Open()
    {
        GetComponent<Renderer>().material = ReadyToFight.Instance.matActivate;
    }


    /// <summary>
    /// 可以攻击区域
    /// </summary>
    public void Attack()
    {
        GetComponent<Renderer>().material = ReadyToFight.Instance.matAttackActive;
    }

    /// <summary>
    /// 关闭打开的网格
    /// </summary>
    public void Close()
    {
        GetComponent<Renderer>().material = ReadyToFight.Instance.matNoActivate;
    }

    /// <summary>
    /// 用于判断是否为攻击范围的网格。如果是则不关闭
    /// </summary>
    public void CloseCarrierOfTrends()
    {
        if (GetComponent<Renderer>().material.name != "GridAttackMap (Instance)")
        {
            GetComponent<Renderer>().material = ReadyToFight.Instance.matNoActivate;
        }
    }
}
