//package com.snail.webgame.engine.common.pathfinding.heuristics;

//import com.snail.webgame.engine.common.pathfinding.AStarHeuristic;
//import com.snail.webgame.engine.common.pathfinding.Mover;
//import com.snail.webgame.engine.common.pathfinding.TileBasedMap;

/**
 * A heuristic that uses the tile that is closest to the target
 * as the next best tile.
 * 
 * @author Kevin Glass
 */
using System;
public class ClosestHeuristic : AStarHeuristic {
	/**
	 * @see AStarHeuristic#getCost(TileBasedMap, Mover, int, int, int, int)
	 */
	public float getCost(TileBasedMap map, Mover mover, int x, int y, int tx, int ty) {		
		float dx = tx - x;
		float dy = ty - y;
		
		float result = (float) (Math.Sqrt((dx*dx)+(dy*dy)));
		
		return result;
	}

}
