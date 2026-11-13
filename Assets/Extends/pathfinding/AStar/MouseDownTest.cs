using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MouseDownTest : MonoBehaviour {
	
	GetMapPoint theGetMapPoint;
	// Use this for initialization
	void Start () {
		theGetMapPoint = GetComponent<GetMapPoint>();
		List<Step> a = new List<Step>();
		a.Add(new Step(1,1));
		a.Add(new Step(2,2));
		a.Add(new Step(3,3));
		a.Add(new Step(4,4));
		
		for(int i = 0; i < a.Count; i ++){
				Step step = a[i];
				print("[" + step.getX() + ", " + step.getY() + "]   ");	
			}
	}
	
	// Update is called once per frame
	void Update () {
		if(Input.GetMouseButtonDown(0))
		{
			LandMapData landmapData = SceneMapCache.getLandMapData("Map001");
			int width = landmapData.getTileWidth();
			int height = landmapData.getTileHeight();
			byte[,] mapData = landmapData.getMapData();
			string[,] u = new string[width,height];
			bool[,] b = new bool[width,height];
			GameMap gameMap = new GameMap(mapData, u, b, width, height);  
			
			AStarPathFinder finder = new AStarPathFinder(gameMap, 500, true, new ManhattanHeuristic(10));
			
			Path path = finder.findPath(new UnitMover(null, 0, false), 200, 160, 200, 170);
			
			List<Step> steps = path.getSteps();
			
			for(int i = 0; i < steps.Count; i ++){
				Step step = steps[i];
				print("[" + step.getX() + ", " + step.getY() + "]   ");	
			}
			
			theGetMapPoint.floyd(gameMap,path);
	//		floyd(gameMap, path);
			print("=============================================");	
			steps = path.getSmoothPaths();
			
			for(int i = 0; i < steps.Count; i ++){
				Step step = steps[i];
				print("[" + step.getX() + ", " + step.getY() + "]   ");	
			}
		}
	}
	
	/**
	 * 弗洛伊德路径平滑处理
	 * @return
	 */
	private int len;
	private void floyd(GameMap gameMap, Path path){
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
				if (!gameMap.blocked(new UnitMover(gameMap.getUnit(smoothPaths[i].getX(),
								smoothPaths[i].getY()),
								0, false), smoothPaths[j].getX(),
						smoothPaths[j].getY())) {
					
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
	
	private Vector2 floydVector(Vector2 target,Step n1,Step n2){
		target.x = n1.getX() - n2.getX();
		target.y = n1.getY() - n2.getY();
		return target;
	}


}
