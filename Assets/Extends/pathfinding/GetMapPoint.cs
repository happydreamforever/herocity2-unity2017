using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GetMapPoint : MonoBehaviour {
	
	//GameMap theGameMap =null;// new GameMap( byte[,] terrain,string[,] units,bool[,] visited,int width,int height);
	private string[] thePoint = null;
	private byte[,] terrainPoint = null;
	LandMapData  theLandMapData = new LandMapData();
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		if(ReadMapU3D.isShow)
		{
			FunTest();
			ReadMapU3D.isShow=false;
		}
	}
	void FunTest()
	{
		theLandMapData.setTileWidth(ReadMapU3D.mapWidth);
		theLandMapData.setTileHeight(ReadMapU3D.mapHeight);
		thePoint = ReadMapU3D.mapData.Split(',');
		//theGameMap = new GameMap( byte[,] terrain , string[,] units , bool[,] visited , int width , int height)

		
		terrainPoint = new byte[ReadMapU3D.mapWidth,ReadMapU3D.mapHeight];
		for(int i=0;i<ReadMapU3D.mapWidth;i++)
		{
			for(int j=0;j<ReadMapU3D.mapHeight;j++)
			{
				terrainPoint[i,j] = byte.Parse(thePoint[j+i*ReadMapU3D.mapHeight]);
			}
		}
		
		theLandMapData.setMapData(terrainPoint);
		
		SceneMapCache.addMap(ReadMapU3D.mapId, theLandMapData);
	}
	
	/**
	 * 弗洛伊德路径平滑处理
	 * @return
	 */
	private int len;
	public void floyd(GameMap gameMap, Path path){
		if(path == null)
			return;
		List<Step> smoothPaths = new List<Step>();
		smoothPaths.AddRange(path.getSteps());
		len = smoothPaths.Count;
		if(len > 2){
			Vector2 vector = new Vector2(0, 0);
			Vector2 tempVector = new Vector2(0, 0);
			
			//遍历路径数组中全部路径节点，合并在同一直线上的路径节点
			//假设有1，2，3三点，若2与1的横、纵坐标差值分别与3与2的横、纵坐标差值相等则
			//判断此三点共线，此时可以删除中间点2
			vector = floydVector(vector, smoothPaths[len-1], smoothPaths[len-2]);
			for(int i=smoothPaths.Count-3; i >= 0; i--){
				tempVector = floydVector(tempVector, smoothPaths[i+1], smoothPaths[i]);
				if(vector.x == tempVector.x && vector.y == tempVector.y){
					smoothPaths.RemoveAt(i+1);
					
				}
				else{
					vector.x = tempVector.x;
					vector.y = tempVector.y;
				}
				
			}
			
		}
		
		//合并共线节点后进行第二步，消除拐点操作。算法流程如下：
		//如果一个路径由1-10十个节点组成，那么由节点10从1开始检查
		//节点间是否存在障碍物，若它们之前不存在障碍物，则直接合并
		//此两路径节点间所有节点

		len = smoothPaths.Count;
		for(int i = len-1; i >= 0; i--){
			for(int j = 0; j <= i-2; j ++){
				if (!gameMap.hasBarrier(smoothPaths[i].getX(), smoothPaths[i].getY(),
						smoothPaths[j].getX(), smoothPaths[j].getY())) {
					
					for(int k=i-1; k > j; k --){
						smoothPaths.RemoveAt(k);
					}
					i = j;
					len = smoothPaths.Count;
					break;
				}
			}
		}
		path.setSmoothPaths(smoothPaths);
	}
	
	public Vector2 floydVector(Vector2 target,Step n1,Step n2){
		target.x = n1.getX() - n2.getX();
		target.y = n1.getY() - n2.getY();
		return target;
	}

	
	
}
