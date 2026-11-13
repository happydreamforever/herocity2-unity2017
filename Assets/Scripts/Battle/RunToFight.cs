using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Resource;

public class RunToFight : MonoBehaviour
{
    private Vector3 movePath;               //移动路线
    private Vector3 mNextMovePath;           //移动结束点
    private GameObject mCurTurnGroup;

    private static RunToFight mInstance;
    public static RunToFight Instance
    {
        get
        {
            return mInstance;
        }
        set
        {
            mInstance = value;
        }
    }
    Transform myTransform = null;
    public GameObject mCameraShock = null;
    public GameObject mMoveAre = null;

    public float mZoomAmount = 0;

    // Use this for initialization
    void Awake()
    {
        mInstance = this;
        Initialization();
    }

    /// <summary>
    ///获取当前行动的Group
    /// </summary>
    public GameObject GetCurTurnGroup
    {
        set
        {
            mCurTurnGroup = value;
        }
        get
        {
            return mCurTurnGroup;
        }
    }

    /// <summary>
    /// 移动路径的结束坐标
    /// </summary>
    Vector3 NextMovePath
    {
        get
        {
            return mNextMovePath;
        }
        set
        {
            mNextMovePath = value;
        }
    }

    /// <summary>
    /// 部队移动
    /// </summary>
    /// <param name="groupId"></param>
    /// <param name="endX"></param>
    /// <param name="endY"></param>
    public void ArmyMove(GroupMoveResponse resp)
    {
        GetCurTurnGroup = InitToFight.Instance.GetArmyByGroupId(resp.getGroupId());
        if (GetCurTurnGroup==null)
        {
            Debug.LogError("Group Is Null");
        }
        ReadyToFight.Instance.CloseAll();
        AnimationControl.Instance.GetAnimationOfCurPlayer = GetCurTurnGroup;

        int range=0;          //两点之间的距离
        if (resp.getPath() == "")
            return;
        string[] moveOfPath = resp.getPath().Split(';');
        range = moveOfPath.Length;
        int starMove = 0;
        Vector3 endMovePath = InitToFight.Instance.AchieveGroupPos(resp.getEndX(),resp.getEndY());
        UnityTimer.Start(this, 0.3f, delegate()
        {
            AnimationControl.Instance.PlayAnimation(AllAnimationState.move);
        });
        for (int i = 0; i < range;i++ )
        {
            UnityTimer.Start(this, 0.4f * i, delegate()
            {
                string[] getXAndY = moveOfPath[starMove].Split(',');

                NextMovePath = InitToFight.Instance.AchieveGroupPos(int.Parse(getXAndY[0]), int.Parse(getXAndY[1]));
                movePath = (endMovePath - GetCurTurnGroup.transform.position).normalized;
                Quaternion tranTemp = Quaternion.LookRotation(movePath);
                if (GetCurTurnGroup == null)
                {
                    Debug.LogError("This is Null");
                    return;
                }
           
                
                TweenPosition.Begin(GetCurTurnGroup, 0.4f, NextMovePath);
                TweenRotation.Begin(GetCurTurnGroup, 0.4f, tranTemp);
                ++starMove;
            });     
        }
       
        ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(ReadyToFight.Instance.GetStartFightResInfoByGroupId(resp.getGroupId()).getArmyType());
        AudioManagerControl.Instance.PlayAudio(armyInfo.MoveMusic, 0.4f * range);
        UnityTimer.Start(this, 0.4f * range-0.2f, delegate()
        {
            AnimationControl.Instance.PlayAnimation(AllAnimationState.stand);
            SendMessageOfFight.Instance.SendActionEndMessage(InitToFight.Instance.GetFightId);
        });   
    }

    //初始化
    void Initialization()
    {
        myTransform = this.transform;
        mCameraShock = myTransform.Find("CameraShock").gameObject;
        mMoveAre = myTransform.Find("MoveAre").gameObject;
    }

    //增加移动场景的脚本
    public void AddComponentOfTBPan()
    {
        if (!mCameraShock.transform.GetComponent<TBPanOfFight>())
        {
            mCameraShock.AddComponent<TBPanOfFight>();
            mCameraShock.transform.GetComponent<TBPanOfFight>().moveArea = mMoveAre.transform.GetComponent<BoxCollider>();
            return;
        }
    }

    //删除场景移动的脚本
    public void ReMoveComponentOfTBPan()
    {
        if (mCameraShock.transform.GetComponent<TBPanOfFight>())
        {
            Destroy(mCameraShock.transform.GetComponent<TBPanOfFight>());
            Destroy(mCameraShock.transform.GetComponent<DragRecognizer>());
        }
    }

    //场景回到原始位置
    public void ScenesBackToFirsthand()
    {
        GameObject cameraShock = GameObject.Find("GameRun/CameraShock");
        GameObject cameraShockChild = GameObject.Find("GameRun/CameraShock/CameraShockChild");
        if (cameraShock.transform.position != Vector3.zero)
        {
            TweenPosition.Begin(cameraShock, 0.2f, Vector3.zero);
        }
        if (cameraShock.transform.rotation != Quaternion.identity)
        {
            TweenRotation.Begin(cameraShock, 0.2f, Quaternion.identity);
        }
        if (cameraShockChild.transform.position != Vector3.zero)
        {
            TweenPosition.Begin(cameraShock, 0.2f, Vector3.zero);
        }
        if (cameraShockChild.transform.rotation != Quaternion.identity)
        {
            TweenRotation.Begin(cameraShock, 0.2f, Quaternion.identity);
        }
        return;
    }

    /// <summary>
    /// 处理当前行动的人的信息
    /// </summary>
    /// <param name="resp"></param>
    public void CurAtionArmy(GroupTurnResponse resp)
    {
        if (resp.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId)
        {
            StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(resp.getGroupId());
            if (res.getAttackType() == 2)
            {
                AttackToFight.Instance.bIsAttack = true;
            }
            else
            {
                AttackToFight.Instance.bIsAttack = false;
            }
            ReadyToFight.Instance.girdX = res.getMoveRange();
            ReadyToFight.Instance.girdY = res.getMoveRange();
            ReadyToFight.Instance.CloseAll();
            ReadyToFight.Instance.SetMapOpen(resp.getX(), resp.getY());
            ReadyToFight.Instance.CanAttackOfTrends(resp.getAttackUnits());
            ReadyToFight.Instance.CloseNoRun();
            Global.mCurAttacked = false;
        }
        ReadyToFight.Instance.CarrierOfTrends(resp.getUnits());
        InitToFight.Instance.mAction.transform.localPosition = InitToFight.Instance.AchieveGroupPos(resp.getX(), resp.getY());
        InitToFight.Instance.mStartX = resp.getX();
        InitToFight.Instance.mStartY = resp.getY();

        GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().SetCurArmyIcon(resp.getGroupId());
    }
}
