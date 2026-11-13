using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MissionInfo
{
    public enum Props
    {
        Exp = 1,
        Gold = 2,
        Wood = 3,
        Rock = 4,
        Crystal = 5,
        SourceBag = 6
    }

    private int id;
    private string name;
    private int line;
    private int minDegree;
    private int prevId;
    private int nextId;
    private bool canGiveUp;
    private int type;
    private int targetId;
    private int targetNum;
    private int targetSceneId;

    private Dictionary<int, int> rewardProps;
    private Dictionary<int, int> rewardItems;

    private string request;
    private string desc;

    public int Id
    {
        set
        {
            this.id = value;
        }
        get
        {
            return this.id;
        }
    }

    public string Name
    {
        set
        {
            this.name = value;
        }
        get
        {
            return this.name;
        }
    }

    public int Line
    {
        set
        {
            this.line = value;
        }
        get
        {
            return this.line;
        }
    }

    public int MinDegree
    {
        set
        {
            this.minDegree = value;
        }
        get
        {
            return this.minDegree;
        }
    }

    public int PrevId
    {
        set
        {
            this.prevId = value;
        }
        get
        {
            return this.prevId;
        }
    }

    public int NextId
    {
        set
        {
            this.nextId = value;
        }
        get
        {
            return this.nextId;
        }
    }

    /// <summary>
    /// 设置任务可否放弃
    /// </summary>
    /// <param name="flag">1.可放弃2.不可放弃</param>
    public void SetCanGiveUp(int flag)
    {
        if (flag == 1)
            this.canGiveUp = true;
        else if (flag == 2)
            this.canGiveUp = false;
    }

    public bool CanGiveUp
    {
        get
        {
            return this.canGiveUp;
        }
    }

    public int Type
    {
        set
        {
            this.type = value;
        }
        get
        {
            return this.type;
        }
    }

    public int TargetId
    {
        set
        {
            this.targetId = value;
        }
        get
        {
            return this.targetId;
        }
    }

    public int TargetNum
    {
        set
        {
            this.targetNum = value;
        }
        get
        {
            return this.targetNum;
        }
    }

    public int TargetSceneId
    {
        set
        {
            this.targetSceneId = value;
        }
        get
        {
            return this.targetSceneId;
        }
    }

    public Dictionary<int, int> RewardProps
    {
        get
        {
            return this.rewardProps;
        }
    }

    public Dictionary<int, int> RewardItems
    {
        get
        {
            return this.rewardItems;
        }
    }

    public string Request
    {
        set
        {
            this.request = value;
        }
        get
        {
            return this.request;
        }
    }

    public string Desc
    {
        set
        {
            this.desc = value;
        }
        get
        {
            return this.desc;
        }
    }

    public void AddRewardProp(int propType, int value)
    {
        if (rewardProps == null)
            rewardProps = new Dictionary<int, int>();
        if (rewardProps.ContainsKey(propType))
        {
            if (rewardProps[propType] > 0)
                rewardProps[propType] += value;
            else
                rewardProps[propType] = value;
        }
        else
        {
            rewardProps.Add(propType, value);
        }
    }

    public void AddRewardItem(int itemId, int num)
    {
        if (rewardItems == null)
            rewardItems = new Dictionary<int, int>();
        if (rewardItems.ContainsKey(itemId))
        {
            if (rewardItems[itemId] > 0)
                rewardItems[itemId] += num;
            else
                rewardItems[itemId] = num;
        }
        else
        {
            rewardItems.Add(itemId, num);
        }
    }

    public static int SortByMinDegree(MissionInfo a, MissionInfo b)
    {
        if (a == null || b == null)
        {
            return 0;
        }
        if (a.minDegree < b.minDegree)
            return -1;
        else if (a.minDegree > b.minDegree)
            return 1;
        else
            return 0;
    }
}
