//package com.snail.webgame.engine.component.scene.cache;

//import java.util.Set;
//import java.util.concurrent.ConcurrentHashMap;

//import com.snail.webgame.engine.component.scene.info.LandMapData;
using System;
using System.CodeDom;
using System.Collections.Generic;


public class SceneMapCache {
	
	
	public static  Dictionary<string,LandMapData > map = new Dictionary<string,LandMapData>();

	public static void addMap(string mapId,LandMapData mapData)
	{
		 
		map.Add(mapId, mapData);
	}
 
	public static byte [,] getMapCopy(string mapId)
	{
		if(map.ContainsKey(mapId))
		{
			LandMapData landMapData = null;
			map.TryGetValue(mapId, out landMapData);
			byte [,] mapDate = landMapData.getMapData();
			
			return mapDate;
		}
		return null;
	}

	public static LandMapData getLandMapData(string mapId)
	{
		LandMapData result = null;
		if(map.ContainsKey(mapId))
		{
			 
			map.TryGetValue(mapId, out result);
		}
		return result;
	}
	
	public static Dictionary<String,LandMapData >.KeyCollection keys(){
		return map.Keys;
		
	}
 
}
