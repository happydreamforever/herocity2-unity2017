using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class EnhanceHeroList : MonoBehaviour {

    public GameObject prefab;
    private bool hasInit = false;
    private List<EnhanceHeroItem> heroItems = new List<EnhanceHeroItem>();
    void Awake()
    {
        hasInit = false;
        if (prefab == null)
            prefab = transform.parent.Find("HeroPrefab").gameObject;
        RefreshShow(HeroListManager.mHeroList);
    }

    public void RefreshShow(List<HeroCurInfo> heroList)
    {
        if (heroList.Count == 0)
            return;
        //以下代码是为了建立显示用的列表条目实体，考虑到复用性故先找到已存在的条目实体，并通过active 设false和 实例化新的 来匹配需要个数，这样的好处是不用过多的新建和销毁实例
        EnhanceHeroItem[] mItems = GetComponentsInChildren<EnhanceHeroItem>(true);
        heroItems.Clear();
        if (mItems.Length > heroList.Count)
        {
            for (int i = 0; i < heroList.Count + 1; ++i)
            {
                heroItems.Add(mItems[i]);
                mItems[i].gameObject.SetActive(true);
            }
            for (int j = heroList.Count + 1; j < mItems.Length; ++j)
            {
                mItems[j].gameObject.SetActive(false);
            }
        }
        else
        {
            if (mItems != null && mItems.Length >= 1)
                heroItems.AddRange(mItems);
            int forEnd = (mItems != null) ? heroList.Count - mItems.Length : heroList.Count;
            //Debug.Log("forEnd = " + forEnd);
            for (int i = 0; i < forEnd + 1; ++i)
            {
                GameObject go = NGUITools.AddChild(gameObject, prefab);
                go.SetActive(true);
                heroItems.Add(go.GetComponent<EnhanceHeroItem>());
            }
        }

        //设置各个英雄的显示和行为
        for (int i = 0; i < heroList.Count; ++i)
        {
            //heroItems[i].SetContent(heroList[i]);
            heroItems[i].type = EnhanceHeroItem.Type.Hero;
            heroItems[i].heroId = heroList[i].ID;
            heroItems[i].headImage.spriteName = heroList[i].HeadImage;
            heroItems[i].name = "Hero" + i.ToString().PadLeft(3, '0');
            int index = i;
            heroItems[i].checkAction = new Action<bool>((bool isActive) =>
            {
                if (isActive)
                {
                    //请求装备
                    GetEquipmentsReq((int)heroItems[index].type, heroItems[index].heroId);
                }
            });
        }
        heroItems[heroList.Count].type = EnhanceHeroItem.Type.Backpack;
        heroItems[heroList.Count].heroId = -1;
        heroItems[heroList.Count].headImage.spriteName = "";
        heroItems[heroList.Count].name = "Package";

        heroItems[heroList.Count].checkAction = new Action<bool>((bool isActive) =>
        {
            if (isActive)
            {
                //请求装备
                GetEquipmentsReq((int)heroItems[heroList.Count].type, heroItems[heroList.Count].heroId);
            }
        });

        UIGrid grid = GetComponent<UIGrid>();
        if (grid)
            grid.Reposition();
    }

    #region 通信接口
    private void GetEquipmentsReq(int isHero, int heroId)
    {

    }

    #endregion
}
