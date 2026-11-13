using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RankingData{
    private RankingInfo titleInfo;//爵位排行数据
    private RankingInfo gymInfo;//竞技排行数据
    private RankingInfo titleWorldInfo;//爵位世界排行
    private RankingInfo gymWorldInfo;//竞技世界排行

    public RankingInfo GymWorldInfo
    {
        get { return this.gymWorldInfo; }
        set { this.gymWorldInfo = value; }
    }
    public RankingInfo TitleWorldInfo
    {
        get { return this.titleWorldInfo; }
        set { this.titleWorldInfo = value; }
    }
    public RankingInfo TitleInfo
    {
        get { return this.titleInfo; }
        set { this.titleInfo = value; }
    }

    public RankingInfo GymInfo
    {
        get { return this.gymInfo; }
        set { this.gymInfo = value; }
    }
}

public class RankingInfo
{
    private int myRank;//我的排名
    private int myRankIndex;
    private int myFight;//我的战斗力
    private int myTendency;//我的排名 0：持平；1:上升；2：下降；
    private string myLeague;//所属公会
    private int count;//list size
    private List<RoleTitleInfo> list;

    public int MyRankIndex
    {
        get { return this.myRankIndex; }
        set { this.myRankIndex = value; }
    }
    public string MyLeague
    {
        get { return this.myLeague; }
        set { this.myLeague = value; }
    }

    public List<RoleTitleInfo> MyList
    {
        get { return this.list; }
        set { this.list = value; }
    }
    public int Count
    {
        get { return this.count; }
        set { this.count = value; }
    }
    public int MyTendency
    {
        get { return this.myTendency; }
        set { this.myTendency = value; }
    }
    public int MyFight
    {
        get { return this.myFight; }
        set { this.myFight = value; }
    }
    public int MyRank
    {
        get { return this.myRank; }
        set { this.myRank = value; }
    }
}
