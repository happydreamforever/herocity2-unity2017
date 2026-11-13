using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class HeroListManager : MonoBehaviour {

    public GameObject prefab;
    public static List<HeroCurInfo> mHeroList = new List<HeroCurInfo>();


    public static string majorArmy;//主力部队(id:num:index;)
    public static string defenseArmy;//守城部队(id:num:index;)
    public static string innerArmy;//内政部队(id:num:index;)
    public static Dictionary<int, AssignArmyInfo> ArmyInfo;

    private static HeroListManager mInstance;
    // Use this for initialization
    void Awake() {
        mInstance = this;
    }

    public static HeroListManager GetInstance()
    {
        return mInstance;
    }


    public void RefreshShow()
    {
        List<HeroCurInfo> tmpList = new List<HeroCurInfo>(mHeroList);
        RefreshShow(tmpList);
    }

    public void RefreshShow(List<HeroCurInfo> heroList)
    {
        if (heroList != mHeroList)
        {
            mHeroList.Clear();
            mHeroList = new List<HeroCurInfo>(heroList);
        }

        if (heroList.Count == 0)
            return;

        UIHero[] uiHeros = GetComponentsInChildren<UIHero>(true);
        List<UIHero> heros ;
        if (heroList.Count <= uiHeros.Length)
        {
            heros = new List<UIHero>(heroList.Count);
            for (int i = 0; i < heroList.Count; ++i)
            {
                heros.Add(uiHeros[i]);
                heros[i].gameObject.SetActive(true);
            }
            for (int j = heroList.Count; j < uiHeros.Length; ++j)
            {
                uiHeros[j].gameObject.SetActive(false);
            }
        }
        else
        {
            heros = new List<UIHero>();
            if (uiHeros != null && uiHeros.Length >= 1)
            { 
                heros.AddRange(uiHeros);
            }
            int end = uiHeros != null ? heroList.Count - uiHeros.Length : heroList.Count;
            //Debug.Log("end = " + end);
            for (int i = 0; i < end; i++)
            {
                GameObject go = NGUITools.AddChild(gameObject, prefab);
                go.SetActive(true);
                UIHero tmp = go.GetComponent<UIHero>();
                heros.Add(tmp);
            }
        }

        int count = 0;
        //Debug.Log("heroList == null :" + (heroList == null));
        foreach (HeroCurInfo info in heroList)
        {
            //Debug.Log(info.HeadImage);
            heros[count].headImage.spriteName = info.HeadImage;
            if (info.Status == 0)
            {
                heros[count].statusIcon.spriteName = "hero_shuxing_06";
            }
            else
                heros[count].statusIcon.spriteName = "hero_shuxing_05";
            heros[count].index = count;
            heros[count].manager = this;
            heros[count].name = "Item" + count.ToString().PadLeft(3, '0');
            count++;
        }
        UIGrid grid = GetComponent<UIGrid>();
        if(grid != null)
            grid.repositionNow = true;
        if (mHeroList.Count == HeroBackpackPanelControl.GetCurrentHeroIndex())
        {
            heros[mHeroList.Count - 1].GetComponent<UICheckbox>().isChecked = true;
            HeroBackpackPanelControl.SetCurrentHeroIndex(mHeroList.Count - 1);
        }
    }

    /// <summary>
    /// 根据HeroID获取英雄数据
    /// </summary>
    /// <param name="heroId">英雄ID</param>
    /// <returns>英雄对象</returns>
    public static HeroCurInfo GetHeroInfo(int heroId)
    {
        foreach (HeroCurInfo heroInfo in mHeroList)
        {
            if(heroInfo.ID == heroId)
            {
                return heroInfo;
            }
        }
        return null;
    }
}
