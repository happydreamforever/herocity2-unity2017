using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class StageClearConditionInfo {
    public enum ConditionType
    {
        DestroyMonster = 1,
        OccupyBuilding = 2,
        Progress = 3,
        GetItem = 4

    }

    public struct Condition
    {
        private ConditionType conditionType;
        private int eventId;
        private int needNum;//?
        private int buildType;//仅当conditionType为2时有用
        private string desc;
        public Condition(ConditionType conditionType, int eventId, int needNum, int buildType, string desc)
        {
            this.conditionType = conditionType;
            this.eventId = eventId;
            this.needNum = needNum;
            this.buildType = buildType;
            this.desc = desc;
        }
        public ConditionType ConditionType
        {
            get
            {
                return this.conditionType;
            }
        }
        public int EventId
        {
            get
            {
                return this.eventId;
            }
        }
        public int NeedNum
        {
            get
            {
                return this.needNum;
            }
        }
        public int BuildType
        {
            get
            {
                return this.buildType;
            }
        }

        public string Desc
        {
            get
            {
                return this.desc;
            }
        }
    }
    private int no;

    public int No
    {
        get { return no; }
        set { no = value; }
    }
    private int stageClearedReward;

    public int StageClearedReward
    {
        get { return stageClearedReward; }
        set { stageClearedReward = value; }
    }

    private Dictionary<ConditionType, List<Condition>> allConditions;
    private List<Condition> conditions = new List<Condition>();
    public List<Condition> Conditions
    {
        get
        {
            return conditions;
        }
    }
    private int conditionNum = 0;

    public int ConditionNum
    {
        get { return conditionNum; }
    }

    public void AddCondition(Condition condition)
    {
        if (allConditions == null)
            allConditions = new Dictionary<ConditionType, List<Condition>>();
        if (!allConditions.ContainsKey(condition.ConditionType))
            allConditions.Add(condition.ConditionType, new List<Condition>());
        if (!allConditions[condition.ConditionType].Contains(condition))
        {
            allConditions[condition.ConditionType].Add(condition);
            conditions.Add(condition);
            conditionNum++;
        }
    }

    public bool CheckEventIdIsCondition(int eventId)
    {
        if(allConditions.ContainsKey(ConditionType.DestroyMonster))
        {
            foreach (Condition condition in allConditions[ConditionType.DestroyMonster])
            {
                if (condition.EventId == eventId)
                    return true;
            }
        }
        if (allConditions.ContainsKey(ConditionType.OccupyBuilding))
        {
            foreach (Condition condition in allConditions[ConditionType.OccupyBuilding])
            {
                if (condition.EventId == eventId)
                    return true;
            }
        }
        return false;
    }

    public bool CheckItemIdIsCondition(int itemId, int num)
    {
        if (allConditions.ContainsKey(ConditionType.GetItem))
        {
            foreach (Condition condition in allConditions[ConditionType.GetItem])
            {
                if (condition.EventId == itemId)
                {
                    if (num >= condition.NeedNum)
                        return true;
                    else
                        return false;
                }
            }
        }
        return false;
    }
    public bool CheckProgress(float progress)
    {
        if (allConditions.ContainsKey(ConditionType.Progress))
        {
            foreach (Condition condition in allConditions[ConditionType.Progress])
            {
                if (Convert.ToInt32((progress * 100)) >= condition.NeedNum)
                    return true;
                else
                    return false;
            }
        }
        return false;
    }
}
