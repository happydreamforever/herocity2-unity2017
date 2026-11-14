using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class MinePage : MonoBehaviour {
    public MinePoint[] minePoints;
    private Action<int, int, int> oreSelected;
    private int index;
    public int Index
    {
        set
        {
            this.index = value;
            PageBaseSet();
        }
        get
        {
            return this.index;
        }
    }
    public void SetOreClickDelegate(Action<int, int, int> handler)
    {
        if (handler != null)
            oreSelected = handler;
    }

    public int Totaltime
    {
        get
        {
            return XMLManager.baseInfo.GetBaseInfo().MineMaxHoldTime;
        }
    }
	void Start () {
        if (minePoints == null || minePoints.Length < 10)
        {
            minePoints = GetComponentsInChildren<MinePoint>();
            List<MinePoint> mpList = new List<MinePoint>(minePoints);
            mpList.Sort(SortByIndex);
            minePoints = mpList.ToArray();
        }
	}

    public void SetMinePoint(int oreIndex, string owner, int restTime)
    {
        if (oreIndex < minePoints.Length)
        {
            minePoints[oreIndex].owner.preserveUserText = true;
            minePoints[oreIndex].owner.MarkAsChanged();
            minePoints[oreIndex].owner.text = owner;
            minePoints[oreIndex].progress.sliderValue = restTime / Totaltime;
            
        }
    }

    public void StartProgress()
    {
        LoopTimer.Run(60, this, ()=>{
            foreach(MinePoint mp in minePoints)
            {
                if(mp.progress.sliderValue > 1)
                    mp.progress.sliderValue -= 1/Totaltime;
            }
        });
    }

    private void PageBaseSet()
    {
        if (index == 1)
            MinePointsInit(1);
        else if (index > 1 && index <= 11)
            MinePointsInit(2);
        else if (index > 11 && index <= 30)
            MinePointsInit(3);
        else if (index > 30 && index <= 50)
            MinePointsInit(4);
    }

    private void MinePointsInit(int mapType)
    {
        OreMapInfo omi = XMLManager.OreMap.GetOreMapInfoByType(mapType);
        for (int i = 0; i < minePoints.Length; i++)
        {
            minePoints[i].image.spriteName = omi.Info[minePoints[i].index + 1].image;
            minePoints[i].owner.text = "";
            minePoints[i].progress.gameObject.SetActive(false);
            UIEventListener.Get(minePoints[i].gameObject).onClick = (GameObject go) => oreSelected(index, minePoints[i].index, omi.Info[minePoints[i].index + 1].oreType);
        }
    }

    public static int SortByIndex(MinePoint a, MinePoint b) 
    {
        if (a.index < b.index)
            return -1;
        else if (a.index > b.index)
            return 1;
        else
            return 0;
    }
}
