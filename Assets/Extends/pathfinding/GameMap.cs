//package com.snail.webgame.engine.common.pathfinding;

//import java.util.ArrayList;
//import java.util.List;

//import com.snail.webgame.engine.common.info.MapPoint;

using UnityEngine;
using System.Collections.Generic;
using System.Collections;
 
public class GameMap : TileBasedMap {
//	public class GameMap :implements TileBasedMap {
 
	private  int WIDTH = 0;
 
	private  int HEIGHT = 0;
 
	
 
	private byte[,] terrain = null;
	 
	private string[,] units = null;
 
	private bool[,] visited = null;
	
//	private MapPoint[,] mapPoints = null;
	 
	public GameMap( byte[,] terrain,string[,] units,bool[,] visited,int width,int height) {
		
		this.terrain = terrain;
		this.units = units;
		this.visited = visited;
	//	this.mapPoints = mapPoints;
		
		this.WIDTH = width;
		this.HEIGHT = height;
	}

 
	
 
	public void clearVisited() {
		for (int x=0;x<getWidthInTiles();x++) {
			for (int y=0;y<getHeightInTiles();y++) {
				visited[x,y] = false;
			}
		}
	}
	
 
//	public bool visited(int x, int y) {
//		return visited[x,y];
//	}
	
	public bool visited1(int x, int y) {
		return visited[x,y];
	}
	
 
	public int getTerrain(int x, int y) {
		return terrain[x,y];
	}
	
	public void setTerrain(int x, int y, byte unit) {
		terrain[x,y] = unit;
	}
	
	
	public string getUnit(int x, int y) {
		return units[x,y];
	}
	
 	public void setUnit(int x, int y, string unit,int gridNum) {
 		
 		units[x,y] = unit;

	}
 	
	public byte[,] getTerrain()
 	{
 		return terrain;
 	}
 
	public bool blocked(Mover mover, int x, int y) {
	 
		string type = null;
		int num = 1;
		bool moveFlag = false;
		if(mover==null)
		{
			return true;
		}
		else
		{
			type = ((UnitMover) mover).getType();
			num = ((UnitMover) mover).getGridNum();
			moveFlag = ((UnitMover) mover).isMoveFlag();
		}
		
	
		
		if(x<0||x>=WIDTH||y<0||y>=HEIGHT)
		{
			return true;
		}
		
		if(terrain[x,y]==1||terrain[x,y]==9)
		{
			return true;
		}
		
		if(moveFlag)
		{
			return false;
		}
		
		string gridStr1 = getUnit(x,y);
		
		if (gridStr1==null||gridStr1.Equals(type)) 
		{
			return false;
		}
		
	 
		return true;
	}

	 
	public float getCost(Mover mover, int sx, int sy, int tx, int ty) {
		if(sx == tx || sy == ty)
			return 10;
		else
			return 14;
	}

	 
	public int getHeightInTiles() {
		return HEIGHT;
	}

	 
	public int getWidthInTiles() {
		
		return WIDTH;
	}

	 
	public void pathFinderVisited(int x, int y) {
		visited[x,y] = true;
	}

	public bool hasBarrier(int startX, int startY, int endX, int endY) {
		if (startX == endX && startY == endY)
			return false;

	
		Vector2 point1 = new Vector2(startX, startY);
		Vector2 point2 = new Vector2(endX, endY);
		int distX = Mathf.Abs(endX - startX);
		int distY = Mathf.Abs(endY - startY);

		bool loopDirection = distX > distY ? true : false;

		double i;

		int loopStart;

		int loopEnd;

		List<Vector2> passedNodeList;

		if (loopDirection)
		{

			loopStart = Mathf.Min(startX, endX);
			loopEnd = Mathf.Max(startX, endX);

			for (i = loopStart; i <= loopEnd; i++) {
				if (i == loopStart){
					i += 0.5d;
				}
				double yPos = getLineFunc(point1 , point2, 0, i);
				if(yPos == -1){
					return true;
				}
				passedNodeList = getNodesUnderPoint(i, yPos, null);

				foreach (Vector2 passedNode in passedNodeList) 
				{
					if (blocked(new UnitMover(null, 0, false), (int)passedNode.x,
							(int)passedNode.y))
					{
						return true;
					}
				}

				if (i == loopStart + 0.5d)
				{
					i -= 0.5d;
				}
	
			}
		}
		else 
		{
			loopStart = Mathf.Min(startY, endY);
			loopEnd = Mathf.Max(startY, endY);

			for (i = loopStart; i <= loopEnd; i++) {
				if (i == loopStart){
					i += 0.5d;
				}
				double xPos = getLineFunc(point1, point2, 1, i);
				if(xPos == -1){
					return true;
				}
				passedNodeList = getNodesUnderPoint(xPos, i, null);

				foreach (Vector2 passedNode in passedNodeList) {
					if (blocked(new UnitMover(null, 0, false), (int)passedNode.x,
							(int)passedNode.y)){
						return true;
					}
				}

				if (i == loopStart + 0.5d){
					i -= 0.5d;
				}
			}
		}
		
		return false;
	}

	public List<Vector2> getNodesUnderPoint(double xPos, double yPos,
			List<Vector2> exception) {
		List<Vector2> result = new List<Vector2>();
		bool xIsInt = xPos % 1 == 0;
		bool yIsInt = yPos % 1 == 0;

		if (xIsInt && yIsInt) {
			result.Add(new Vector2((int)(xPos - 1), (int)(yPos - 1)));
			result.Add(new Vector2((int)xPos, (int)(yPos - 1)));
			result.Add(new Vector2((int)(xPos - 1), (int)yPos));
			result.Add(new Vector2((int)xPos, (int)yPos));
		}
		else if (xIsInt && !yIsInt) {
			result.Add(new Vector2((int)(xPos - 1), (int)yPos));
			result.Add(new Vector2((int)xPos, (int)yPos));
		}
		else if (!xIsInt && yIsInt) {
			result.Add(new Vector2((int)xPos, (int)(yPos - 1)));
			result.Add(new Vector2((int)xPos, (int)yPos));
		}
		else {
			result.Add(new Vector2((int)xPos, (int)yPos));
		}

		if (exception != null && exception.Count > 0) {
			for (int i = 0; i < result.Count; i++) {
				if (exception.Contains(result[i])) {
					result.RemoveAt(i);
					i--;
				}
			}
		}

		return result;
	}


	public double getLineFunc(Vector2 ponit1, Vector2 point2, int type, double xy) {

		if (ponit1.x == point2.x) {
			if (type == 0) {
				return -1;
			}
			else if (type == 1) {
				return ponit1.x;

			}
		}
		else if (ponit1.y == point2.y) {
			if (type == 0) {

				return ponit1.y;

			}
			else if (type == 1) {
				return -1;
			}
		}

		double a;


		a = (double)(ponit1.y- point2.y) / (double)(ponit1.x - point2.x);

		double b;

		b = ponit1.y+0.5 - a * (ponit1.x+0.5);

		if (type == 0) {

			return a * xy + b;

		}
		else if (type == 1) {
			return (xy - b) / a;
		}

		return -1;

	}
}
