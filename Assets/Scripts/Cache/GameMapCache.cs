using System.Collections;
using System.Collections.Generic;

public class GameMapCache {

    public static Dictionary<string, LandMapData> map = new Dictionary<string, LandMapData>();

    public static void addMap(string mapId, LandMapData mapData)
    {
        if (map.ContainsKey(mapId))
        {
            map[mapId] = mapData;
            return;
        }
        map.Add(mapId, mapData);
    }

    public static byte[,] getMapCopy(string mapId)
    {
        if (map.ContainsKey(mapId))
        {
            LandMapData landMapData = null;
            map.TryGetValue(mapId, out landMapData);
            byte[,] mapDate = landMapData.getMapData();

            return mapDate;
        }
        return null;
    }

    public static LandMapData getLandMapData(string mapId)
    {
        LandMapData result;
        if (map.TryGetValue(mapId, out result))
        {
            return result;
        }
        return null;
    }

    public static Dictionary<string, LandMapData>.KeyCollection keys()
    {
        return map.Keys;
    }
}
