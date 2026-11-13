using UnityEngine;
using System.Collections;

public class EnhanceInfo{
    private int level;
    private float enhanceFactor;
    private float consumeFactor;
    private float successRatio;
    private int stoneId;
    private int stoneNum;
    private int luckId;
    private int luckNum;
    private float luckAddEnhanceFactor;
    private int failureId;
    private int failureNum;

    public int Level
    {
        set { level = value; }
        get { return level; }
    }

    public float EnhanceFactor
    {
        set { enhanceFactor = value; }
        get { return enhanceFactor; }
    }
    public float ConsumeFactor
    {
        set { consumeFactor = value; }
        get { return consumeFactor; }
    }
    public float SuccessRatio
    {
        set { successRatio = value; }
        get { return successRatio; }
    }
    public int StoneId
    {
        set { stoneId = value; }
        get { return stoneId; }
    }
    public int StoneNum
    {
        set { stoneNum = value; }
        get { return stoneNum; }
    }
    public int LuckId
    {
        set { luckId = value; }
        get { return luckId; }
    }
    public int LuckNum
    {
        set { luckNum = value; }
        get { return luckNum; }
    }
    public float LuckAddEnhanceFactor
    {
        set { luckAddEnhanceFactor = value; }
        get { return luckAddEnhanceFactor; }
    }

    public int FailureId
    {
        set { failureId = value; }
        get { return failureId; }
    }

    public int FailureNum
    {
        set { failureNum = value; }
        get { return failureNum; }
    }
}
