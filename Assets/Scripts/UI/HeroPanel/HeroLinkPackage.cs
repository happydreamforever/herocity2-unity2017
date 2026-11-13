using UnityEngine;
using System.Collections;
using System.Collections.Generic;
/// <summary>
/// 这是一个单例类，随处可访问，以便在背包和英雄其中一面b板移除后也能进行 装备、卸下等“互动”操作
/// 状况1：英雄装备栏打开、背包未打开 --- 只需要判断背包中有没有满，故需要背包格子数和背包中已占格子个数
/// 状况2：背包打开、英雄装备栏未打开 --- 因为HeroListManager的static字段和方法有效，故只需英雄list中的index即可
/// </summary>
public class HeroLinkPackage {
    /// <summary>
    /// 英雄列表中当前选中的英雄
    /// </summary>
    private int currentHeroIndex;
    /// <summary>
    /// 暂时用不上
    /// 背包中的物品索引（包括空单元）
    /// </summary>
    //private List<GameItem> packageItems;
    /// <summary>
    /// 标记，是否已经初始化背包空间了
    /// </summary>
    private bool hasInitPackage;

    private int restEmptyGridNum;

    private static HeroLinkPackage mInstance;

    public static HeroLinkPackage GetInstance()
    {
        if (mInstance == null)
            mInstance = new HeroLinkPackage();
        return mInstance;
    }

    private HeroLinkPackage()
    {
        currentHeroIndex = 0;
        //packageItems = new List<GameItem>();
        hasInitPackage = false;
    }

    public int CurrentHeroIndex
    {
        set
        {
            this.currentHeroIndex = value;
        }
        get
        {
            return this.currentHeroIndex;
        }
    }

    public bool CanUnequip()
    {
        if (restEmptyGridNum > 0)
            return true;
        return false;
    }

    public void InitPackageRestNum(int itemNum)
    {
        if (hasInitPackage)
            return;
        restEmptyGridNum = BackpackCache.ActiveNum - itemNum;//ModelManager.GetModel<RoleModelManager>().MainRoleModel.RolePackageSize - itemNum;
        if (restEmptyGridNum < 0)
            restEmptyGridNum = 0;
        hasInitPackage = true;
    }

    public void ExpendPackage(int expendNum)
    {
        if(expendNum >= 1)
            restEmptyGridNum += expendNum;
    }

    public void AddItem(int gridNum)
    {
        if (gridNum >= 1)
            restEmptyGridNum -= gridNum;
    }
}
