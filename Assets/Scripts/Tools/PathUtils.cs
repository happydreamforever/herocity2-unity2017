using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Threading;

public class PathUtils
{

    public static int GetPosAtProg(float[] prog_arr, float prog_cur, float[] pos_arr, int pos_cur, out float x, out float y, out float rate)
    {
        int length = prog_arr.Length;
        Assert((length >= 2) && (length == (pos_arr.Length / 2)));
        Assert((pos_cur >= 0) && (pos_cur < length));
        for (int i = pos_cur; i < (length - 1); i++)
        {
            float num3 = prog_arr[i + 1];
            if (prog_cur < num3)
            {
                float num4 = prog_arr[i];
                if (prog_cur < num4)
                {
                    rate = 0f;
                    x = pos_arr[0];
                    y = pos_arr[1];
                    return i;
                }
                rate = (prog_cur - num4) / (num3 - num4);
                int index = i * 2;
                x = pos_arr[index] + ((pos_arr[index + 2] - pos_arr[index]) * rate);
                index++;
                y = pos_arr[index] + ((pos_arr[index + 2] - pos_arr[index]) * rate);
                return i;
            }
        }
        rate = 1f;
        x = pos_arr[pos_arr.Length - 2];
        y = pos_arr[pos_arr.Length - 1];
        return (length - 1);
    }

    public static void Assert(bool exp)
    {
        if (!exp)
        {
            Debug.LogError("Assert Failed!");
            throw new Exception();
        }
    }

    //public static List<Step> FindPath(int startX, int startZ, int endX, int endZ)
    //{
    //    string currSceneId = "map001"; //临时测试
    //    LandMapData currMapData = GameMapCache.getLandMapData(currSceneId);

    //    if (currMapData != null)
    //    {
    //        int width = currMapData.getTileWidth();
    //        int height = currMapData.getTileHeight();
    //        byte[,] mapData = currMapData.getMapData();

    //        string[,] terrains = new string[width, height];
    //        GameMap gameMap = new GameMap(mapData, new string[width, height], new bool[width, height], width, height);

    //        Path path = null;
    //        if (gameMap.hasBarrier(startX, startZ, endX, endZ))
    //        {
    //            AStarPathFinder finder = new AStarPathFinder(gameMap, 500, true, new ManhattanHeuristic(10));
    //            path = finder.findPath(new UnitMover(null, 0, false), startX, startZ, endX, endZ);
    //            floyd(gameMap, path);
    //        }
    //        else
    //        {
    //            path = new Path();
    //            path.appendStep(startX, startZ);
    //            path.appendStep(endX, endZ);
    //            path.setSmoothPaths(path.getSteps());
    //        }
    //        Debug.Log("===================" + path.getSteps().Count);
    //        if (path == null)
    //        {
    //            Debugging.Log("FindPath is failed, not find available  path!");
    //            return null;
    //        }

    //        return path.getSmoothPaths();
    //    }

    //    return null;
    //}

    public static void FindPath(string mapId, int startX, int startZ, int endX, int endZ, out List<Step> steps)
    {
        steps = FindPath(mapId, startX, startZ, endX, endZ);
        Debug.Log("Path found successfully.");
    }

    public static void FindPath(string mapId, int startX, int startZ, int endX, int endZ, out List<Step> steps, AutoResetEvent autoEvent)
    {
        steps = FindPath(mapId, startX, startZ, endX, endZ);
        Debug.Log("Path found successfully.");
        autoEvent.Set();
    }

    public static List<Step> FindPath(string mapId, int startX, int startZ, int endX, int endZ)
    {

        byte[,] mapData = GameMapCache.getMapCopy(mapId);
        if (mapData == null)
        {
            Debugging.LogError("map is not found! mapId = " + mapId);
            return null;
        }

        int width = mapData.GetLength(0);
        int height = mapData.GetLength(1);
        
        string[,] units = new string[width, height];
        bool[,] visited = new bool[width, height];
        GameMap gameMap = new GameMap(mapData, units, visited, width, height);

        Path path = null;
        if (gameMap.hasBarrier(startX, startZ, endX, endZ))
        {
            AStarPathFinder finder = new AStarPathFinder(gameMap, 500, true, new ManhattanHeuristic(10));
            path = finder.findPath(new UnitMover(null, 0, false), startX, startZ, endX, endZ);
            floyd(gameMap, path);
        }
        else
        {
            path = new Path();
            path.appendStep(startX, startZ);
            path.appendStep(endX, endZ);
            path.setSmoothPaths(path.getSteps());
        }

        if (path == null)
        {
            Debugging.Log("FindPath is failed, not find available  path!");
            return null;
        }

        return path.getSmoothPaths();
    }


    private static void floyd(GameMap gameMap, Path path)
    {
        if (path == null)
            return;
        List<Step> smoothPaths = new List<Step>();
        smoothPaths.AddRange(path.getSteps());
        int len = smoothPaths.Count;
        if (len > 2)
        {
            Vector2 vector = new Vector2(0, 0);
            Vector2 tempVector = new Vector2(0, 0);

            // 遍历路径数组中全部路径节点，合并在同一直线上的路径节点
            // 假设有1，2，3三点，若2与1的横、纵坐标差值分别与3与2的横、纵坐标差值相等则
            // 判断此三点共线，此时可以删除中间点2
            vector = floydVector(smoothPaths[len - 1],
                    smoothPaths[len - 2]);
            for (int i = smoothPaths.Count - 3; i >= 0; i--)
            {
                tempVector = floydVector(smoothPaths[i + 1],
                        smoothPaths[i]);
                if (vector.x == tempVector.x && vector.y == tempVector.y)
                {
                    smoothPaths.RemoveAt(i + 1);
                }
                else
                {
                    vector.x = tempVector.x;
                    vector.y = tempVector.y;
                }
            }
        }

        // 合并共线节点后进行第二步，消除拐点操作。算法流程如下：
        // 如果一个路径由1-10十个节点组成，那么由节点10从1开始检查
        // 节点间是否存在障碍物，若它们之前不存在障碍物，则直接合并
        // 此两路径节点间所有节点
        len = smoothPaths.Count;
        for (int i = len - 1; i >= 0; i--)
        {
            for (int j = 0; j <= i - 2; j++)
            {
                Step step1 = smoothPaths[i];
                Step step2 = smoothPaths[j];
                if (!gameMap.hasBarrier((int)step1.getX(), (int)step1.getY(), (int)step2.getX(), (int)step2.getY()))
                {
                    for (int k = i - 1; k > j; k--)
                    {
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

    private static Vector2 floydVector(Step n1, Step n2)
    {
		return new Vector2(((int)n1.getX() - (int)n2.getX()),((int)n1.getY() - (int)n2.getY()));
    }

    public static Step WorldToGrid(Vector3 worldPoint)
    {
        return PointExchange.Instance.WorldToDirect(worldPoint);
    }

    public static Vector3 GridToWorld(int x, int y)
    {
        return PointExchange.Instance.DirectToWorld(new Step(x, y));
    }
}
