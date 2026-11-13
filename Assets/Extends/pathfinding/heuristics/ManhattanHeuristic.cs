//package com.snail.webgame.engine.common.pathfinding.heuristics;

//import com.snail.webgame.engine.common.pathfinding.AStarHeuristic;
//import com.snail.webgame.engine.common.pathfinding.Mover;
//import com.snail.webgame.engine.common.pathfinding.TileBasedMap;

/**
 * A heuristic that drives the search based on the Manhattan distance
 * between the current location and the target
 * 
 * @author Kevin Glass
 */
using System;
public class ManhattanHeuristic : AStarHeuristic {
	/** The minimum movement cost from any one square to the next */
	private int minimumCost;
	
	/**
	 * Create a new heuristic 
	 * 
	 * @param minimumCost The minimum movement cost from any one square to the next
	 */
	public ManhattanHeuristic(int minimumCost) {
		this.minimumCost = minimumCost;
	}
	
	/**
	 * @see AStarHeuristic#getCost(TileBasedMap, Mover, int, int, int, int)
	 */
	public float getCost(TileBasedMap map, Mover mover, int x, int y, int tx,
			int ty) {
		return minimumCost * (Math.Abs(x-tx) + Math.Abs(y-ty));
	}

}
