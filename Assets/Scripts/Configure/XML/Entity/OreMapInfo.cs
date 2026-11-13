using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class OreMapInfo {
    public struct OrePoint
    {
        public int index;
        public int oreType;
        public string image;
        public OrePoint(int index, int oreType, string image)
        {
            this.index = index;
            this.oreType = oreType;
            this.image = image;
        }
    }

    private Dictionary<int, OrePoint> mInfo;

    public Dictionary<int, OrePoint> Info
    {
        get
        {
            return mInfo;
        }
    }

    public void AddOre(OrePoint op)
    {
        if (mInfo == null)
            mInfo = new Dictionary<int, OrePoint>();
        if(mInfo.ContainsKey(op.index))
            mInfo.Remove(op.index);
        mInfo.Add(op.index, op);
    }

}
