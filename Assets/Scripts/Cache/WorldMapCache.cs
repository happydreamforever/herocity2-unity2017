using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WorldMapCache 
{

    /// <summary> 副本地图信息<区域ID,<城市ID,List<关卡信息>>></summary>
    private static Dictionary<int, Dictionary<int, Dictionary<int, MissionPointInfo>>> worldMaps = new Dictionary<int, Dictionary<int, Dictionary<int, MissionPointInfo>>>();

    private static Dictionary<int, MissionPointInfo> missionMap = new Dictionary<int, MissionPointInfo>();
    
    public static void AddWorldMapData(int placeAreaNo, Dictionary<int, Dictionary<int, MissionPointInfo>> areaMapData)
    {
        if (worldMaps.ContainsKey(placeAreaNo))
        {
            worldMaps[placeAreaNo] = areaMapData;
            return;
        }
        worldMaps.Add(placeAreaNo, areaMapData);
    }


    public static void AddMissionMapData(int missionNo, MissionPointInfo missionInfo)
    {
        if(missionMap.ContainsKey(missionNo))
        {
            missionMap[missionNo] = missionInfo;
            return;
        }
        missionMap.Add(missionNo, missionInfo);
    }

    public static MissionPointInfo GetMissionByNo(int missionNo)
    {
        return missionMap.ContainsKey(missionNo) ? missionMap[missionNo] : null;
    }

    /// <summary>
    /// 初始化关卡信息
    /// </summary>
    /// <param name="missionNo">当前所在关卡</param>
    /// <param name="progress">进度</param>
    public static void SetPassMission(int missionNo, int progress)
    {
        foreach (KeyValuePair<int, MissionPointInfo> entity in missionMap)
        {
            if(entity.Key > missionNo) //加锁
                continue;
            
            if(entity.Key < missionNo) //表示已通关, 解锁
            {
                entity.Value.Progress = Global.MISSION_PASS_PROGRESS;
            }
            else if (entity.Key == missionNo) //表示当前所在关卡
            {
                entity.Value.Progress = progress;
            }
        }
    }

}
