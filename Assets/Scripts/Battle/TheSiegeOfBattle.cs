using UnityEngine;
using System.Collections;

public class TheSiegeOfBattle : MonoBehaviour
{
    static private TheSiegeOfBattle mInstance;
    static public TheSiegeOfBattle Instance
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

    Transform myTransform = null;

    Transform mFullWall = null;           //城墙原始状态
    Transform mCollapse = null;         //城墙倒塌状态

    GameObject mCatapult = null;

    public bool mIsCollapse = false;
    // Use this for initialization
    void Awake()
    {
        Initialization();
    }

    /// <summary>
    /// 初始化
    /// </summary>
    void Initialization()
    {
        mInstance = this;
        myTransform = this.transform;
        mFullWall = myTransform.Find("FULL_wall");
        mCollapse = myTransform.Find("wall");
    }

    /// <summary>
    /// 接收攻城战城墙信息
    /// </summary>
    /// <param name="res"></param>
    public void ReveObjectInfo(int groupId, string destGroupId)
    {
        string[] attackedInfo = destGroupId.Split(':');
        if (groupId == 19)
        {
            CatapultAttack();
            if (int.Parse(attackedInfo[1]) <= 0)
            {
                mIsCollapse = true;
                CityWallOfCollapse(int.Parse(attackedInfo[0]));
            }
            else
            {
                CityWallOfBroken(int.Parse(attackedInfo[0]));
            }
        }
        else if (groupId == 11 || groupId == 18)
        {
            ArrowTowerAttack(groupId, int.Parse(attackedInfo[0]), destGroupId);
        }
    }

    /// <summary>
    /// 处理城墙倒塌的事件
    /// </summary>
    public void CityWallOfCollapse(int groupId)
    {
        WallXmlInfo wallInfo = XMLManager.WallOfSiege.GetWallByNo(groupId);
        float animationEnd = mCatapult.GetComponent<Animation>()["attack"].length/2;
        UnityTimer.Start(this, animationEnd, delegate()
        {
            mFullWall.Find(wallInfo.FullState).gameObject.SetActive(false);
            GameObject collapse = mCollapse.Find(wallInfo.CollapseState).gameObject;
            AttackToFight.Instance.CameraShock();
            collapse.SetActive(true);
            Destroy(collapse, 3);
        });       
    }

    /// <summary>
    /// 处理城墙受击事件
    /// </summary>
    public void CityWallOfBroken(int groupId)
    {
        WallXmlInfo wallInfo = XMLManager.WallOfSiege.GetWallByNo(groupId);
        float animationEnd = mCatapult.GetComponent<Animation>()["attack"].length;

        UnityTimer.Start(this, animationEnd, delegate()
        {
            GameObject brokenEffect = InitGame.Instance.GetCurrentSceneAssetPrefab("effect_broken");
            GameObject go = NGUITools.AddChild(AttackToFight.Instance.transform.gameObject, brokenEffect);
            go.transform.position = mFullWall.Find(wallInfo.FullState).position;
            go.AddComponent<DestoryThisTimed>();
        });
    }

    /// <summary>
    /// 处理投石车攻击的消息
    /// </summary>
    public void CatapultAttack()
    {   
        mCatapult = InitToFight.Instance.transform.Find("Catapult").gameObject;
        mCatapult.GetComponent<Animation>()["attack"].speed = 0.5f;
        if (mCatapult != null)
        {    
            mCatapult.GetComponent<Animation>().Play("attack");
        }
        float animationEnd = mCatapult.GetComponent<Animation>()["attack"].length;
        UnityTimer.Start(this, animationEnd*2, delegate()
       {
           SendMessageOfFight.Instance.SendActionEndMessage(InitToFight.Instance.GetFightId);
       });
    }

    /// <summary>
    /// 箭塔攻击
    /// </summary>
    public void ArrowTowerAttack(int groupId, int attackedGroupId, string destGroupId)
    {
        WallXmlInfo wallInfo = XMLManager.WallOfSiege.GetWallByNo(groupId);
        Transform arrowTower=mFullWall.Find(wallInfo.FullState);
        GameObject attacked= InitToFight.Instance.GetArmyByGroupId(attackedGroupId);
        GameObject skillEffect = InitGame.Instance.GetCurrentSceneAssetPrefab("jiantou");
        GameObject go = NGUITools.AddChild(AttackToFight.Instance.transform.gameObject, skillEffect);
        go.transform.position = arrowTower.position;
        Quaternion tranTemp = Quaternion.LookRotation(attacked.transform.localPosition);
        go.transform.localRotation = tranTemp;
        TweenPosition.Begin(go, 0.5f, attacked.transform.localPosition);

        Destroy(go, 0.5f);
        UnityTimer.Start(this, 0.5f, delegate()
        {
            AttackToFight.Instance.LoseBlood(destGroupId);
            AttackToFight.Instance.AttackEdAndDead(destGroupId);
            UnityTimer.Start(this, 1f, delegate()
            {
                SendMessageOfFight.Instance.SendActionEndMessage(InitToFight.Instance.GetFightId);
            });
           
        });
    }
}
