using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerControl : MonoBehaviour
{
    private List<AroundInfo> mAroundInfoList = new List<AroundInfo>();
    private int girdX = 1;
    private int girdY = 1;
    private string mPlayerName = "";

    private byte mGroupId = 0;
    private int mEndX;
    private int mEndY;
    private bool mSendAttMes = true;


    void Start()
    {
        GUIManager.Instance.AddUIView(UIConfig.TipPanel);
    }

    void OnMouseDown()
    {
        if (!Global.mIsUseSkill && !GUIManager.Instance.GetUIView(UIConfig.MagicBookPanel))
        {
            mGroupId = byte.Parse(this.transform.name.Substring(4));
            StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(mGroupId);
            if (res.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId)
            {
                return;
            }
            if (!Global.mCurAttacked)
            {
                if (AttackToFight.Instance.bIsAttack && mSendAttMes)
                {
                    SendMessageOfFight.Instance.SendGroupAttackMessage(InitToFight.Instance.GetFightId, mGroupId, InitToFight.Instance.mStartX, InitToFight.Instance.mStartY);
                    mSendAttMes = false;
                }
                else
                {
                    SendMessageOfFight.Instance.SendGroupAttackMessage(InitToFight.Instance.GetFightId, mGroupId, 0, 0);
                }
            }

            UnityTimer.Start(this, 0.5f, delegate()
            {
                mSendAttMes = true;
            });
        }
        else
        {
            GetEndXAndY(this.transform.position.x, this.transform.position.z);
            if (GUIManager.Instance.GetUIView(UIConfig.MagicBookPanel)==null)
            {
                Debug.Log("OnClick!!!!!!!!!");
                MagicOfHero.Instance.mClickArmyGroupId = byte.Parse(this.transform.name.Substring(4));
                MagicOfHero.Instance.mIsClickArmy = true;
                MagicOfHero.Instance.mSkillPosX = mEndX;
                MagicOfHero.Instance.mSkillPosY = mEndY;
                SendMessageOfFight.Instance.SendRoleSkillAttackMessage(InitToFight.Instance.GetFightId, InitToFight.Instance.mSkillId, mEndX, mEndY);
            }
        }
    }

    void OnMouseOver()
    {
        //string showHp = "";
        //int groupId = int.Parse(this.transform.name.Substring(4));
        //mPlayerName = this.transform.name;
        //if (!ReadyToFight.Instance.mSurplus.ContainsKey(groupId))
        //{
        //    StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(groupId);
        //    showHp = res.getHp() + "/" + res.getInitHp();
        //}
        //else
        //{
        //    StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(groupId);
        //    showHp = ReadyToFight.Instance.GetHpByGroupId(groupId) + "/" + res.getInitHp();
        //}
       
        //UIItemTip.ShowText(showHp);
    }

    private void GetEndXAndY(float endPosX, float endPosY)
    {
        mEndX = (int)((endPosX - 8.5f) / 1.49f + 0.5);
        mEndY = (int)((18.5f - endPosY + 0.5) / 1.49f);
    }

    private void GetAround(int rows, int clos)
    {
        if (mAroundInfoList.Count >= 0 && mAroundInfoList != null)
        {
            mAroundInfoList.Clear();
        }
        for (int i = 0; i < girdX + 1; i++)
        {
            for (int j = 0; j < girdY + 1; j++)
            {
                AroundInfo aroundInfo = new AroundInfo();
                if (i == girdX + 1 && j == girdY + 1)
                    return;
                if ((rows - i) >= 0 && (clos + j) < 8)
                {
                    aroundInfo.setAroundX(rows - i);
                    aroundInfo.setAroundY(clos + j);
                    if (!mAroundInfoList.Contains(aroundInfo))
                    {
                        mAroundInfoList.Add(aroundInfo);
                    }
                }
                if ((rows + i) < 10 && (clos - j) >= 0)
                {
                    aroundInfo.setAroundX(rows + i);
                    aroundInfo.setAroundY(clos - j);
                    if (!mAroundInfoList.Contains(aroundInfo))
                    {
                        mAroundInfoList.Add(aroundInfo);
                    }
                }
                if ((rows + i) < 10 && (clos + j) < 8)
                {
                    aroundInfo.setAroundX(rows + i);
                    aroundInfo.setAroundY(clos + j);
                    if (!mAroundInfoList.Contains(aroundInfo))
                    {
                        mAroundInfoList.Add(aroundInfo);
                    }
                }
                if ((rows - i) >= 0 && (clos - j) >= 0)
                {
                    aroundInfo.setAroundX(rows - i);
                    aroundInfo.setAroundY(clos - j);
                    if (!mAroundInfoList.Contains(aroundInfo))
                    {
                        mAroundInfoList.Add(aroundInfo);
                    }
                }
            }
        }
    }

    /// <summary>
    /// 获取可以移动和攻击的坐标
    /// </summary>
    public void GetCanRunAndAttackPath()
    {
        if (mAroundInfoList.Count >= 0 && mAroundInfoList != null)
        {
            List<AroundInfo> remeList = new List<AroundInfo>();
            int reMoveSize = mAroundInfoList.Count;
            AroundInfo aroundRemoveInfo;
            for (int i = 0; i < reMoveSize; i++)
            {
                aroundRemoveInfo = mAroundInfoList[i];
                int reMoveSize1 = ReadyToFight.Instance.mCarrierOfTrendList.Count;
                AroundInfo otherAroundRemoveInfo;
                for (int j = 0; j < reMoveSize1; j++)
                {
                    otherAroundRemoveInfo = ReadyToFight.Instance.mCarrierOfTrendList[j];
                    if (aroundRemoveInfo.getAroundX() == otherAroundRemoveInfo.getAroundX() &&
                        aroundRemoveInfo.getAroundY() == otherAroundRemoveInfo.getAroundY())
                    {
                        continue;
                    }
                    else
                    {
                        if (!remeList.Contains(aroundRemoveInfo))
                        {
                            remeList.Add(aroundRemoveInfo);
                        }
                    }
                }
            }
            if (remeList != null)
            {
                mAroundInfoList.Clear();
                mAroundInfoList = remeList;
            }
        }

        if (mAroundInfoList.Count >= 0 && mAroundInfoList != null)
        {
            List<AroundInfo> tempList = new List<AroundInfo>();
            int size = mAroundInfoList.Count;
            AroundInfo aroundInfo;
            for (int i = 0; i < size; i++)
            {
                aroundInfo = mAroundInfoList[i];
                int size1 = ReadyToFight.Instance.mRunInfoList.Count;
                AroundInfo otherAroundInfo;
                for (int j = 0; j < size1; j++)
                {
                    otherAroundInfo = ReadyToFight.Instance.mRunInfoList[j];
                    if (aroundInfo.getAroundX() == otherAroundInfo.getAroundX() &&
                        aroundInfo.getAroundY() == otherAroundInfo.getAroundY())
                    {
                        if (!tempList.Contains(aroundInfo))
                        {
                            tempList.Add(aroundInfo);
                        }
                    }
                }
            }
            if (tempList.Count >= 0 && tempList != null)
            {
                for (int i = 0; i < tempList.Count; i++)
                {
                    AroundInfo endAroundInfo = tempList[i];
                    int endX = endAroundInfo.getAroundX();
                    int endY = endAroundInfo.getAroundY();
                    if (endX == InitToFight.Instance.mStartX && endY == InitToFight.Instance.mStartY)
                    {
                        SendMessageOfFight.Instance.SendGroupAttackMessage(InitToFight.Instance.GetFightId, mGroupId, endX, endY);
                        return;
                    }
                }
                for (int i = 0; i < tempList.Count; i++)
                {
                    AroundInfo endAroundInfo = tempList[i];
                    int endX = endAroundInfo.getAroundX();
                    int endY = endAroundInfo.getAroundY();

                    if (endX == mEndX+1 && endY == mEndY)
                    {
                        SendMessageOfFight.Instance.SendGroupAttackMessage(InitToFight.Instance.GetFightId, mGroupId, endX, endY);
                    }
                    else if (endX == mEndX-1 && endY == mEndY)
                    {
                        SendMessageOfFight.Instance.SendGroupAttackMessage(InitToFight.Instance.GetFightId, mGroupId, endX, endY);
                    }
                    else if (endX == mEndX  && endY == mEndY + 1)
                    {
                        SendMessageOfFight.Instance.SendGroupAttackMessage(InitToFight.Instance.GetFightId, mGroupId, endX, endY);
                    }
                    else if (endX == mEndX && endY == mEndY - 1)
                    {
                        SendMessageOfFight.Instance.SendGroupAttackMessage(InitToFight.Instance.GetFightId, mGroupId, endX, endY);
                    }
                    else if (endX == mEndX + 1 && endY == mEndY + 1)
                    {
                        SendMessageOfFight.Instance.SendGroupAttackMessage(InitToFight.Instance.GetFightId, mGroupId, endX, endY);
                    }
                    else if (endX == mEndX - 1 && endY == mEndY + 1)
                    {
                        SendMessageOfFight.Instance.SendGroupAttackMessage(InitToFight.Instance.GetFightId, mGroupId, endX, endY);
                    }
                    else if (endX == mEndX + 1 && endY == mEndY - 1)
                    {
                        SendMessageOfFight.Instance.SendGroupAttackMessage(InitToFight.Instance.GetFightId, mGroupId, endX, endY);
                    }
                    else if (endX == mEndX - 1 && endY == mEndY - 1)
                    {
                        SendMessageOfFight.Instance.SendGroupAttackMessage(InitToFight.Instance.GetFightId, mGroupId, endX, endY);
                    }
                    else
                    {
                        Debug.Log("Cannot attack!");
                    }
                }
                mAroundInfoList.Clear();
            }
            else
            {
                Debug.Log("Cannot attack!");
            }
        }
    }
}
public struct AroundInfo
{
    int aroundX;
    int aroundY;
    public void setAroundX(int aroundX)
    {
        this.aroundX = aroundX;
    }

    public int getAroundX()
    {
        return aroundX;
    }

    public void setAroundY(int aroundY)
    {
        this.aroundY = aroundY;
    }

    public int getAroundY()
    {
        return aroundY;
    }

    public override bool Equals(object obj)
    {
        AroundInfo otherObj = (AroundInfo)obj;
        if (otherObj.aroundX != this.aroundX || otherObj.aroundY != this.aroundY)
        {
            return false;
        }
        return true;
    }
}
