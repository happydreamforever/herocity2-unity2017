using System;
using UnityEngine;
/**
	 * 坐标转换
	 * @author aimin
	 */
public class PointExchange
{
    private int _tileWidth;	// tile宽
    private int _tileHeight; // tile高
    private int _col;	 // 列（行数）
    private int _row; // 行 (列数)

    private int direct_Length;
    private int offsetPosition = -1;

    public static PointExchange Instance = null;

    private PointExchange()  {    }   

    public PointExchange(int tileWidth, int tileHeight, int col, int row)
    {
        this._tileWidth = tileWidth;
        this._tileHeight = tileHeight;

        this._col = col;
        this._row = row;
        this.direct_Length = col / 2 - 1;

        Instance = this;
    }

    /**
     * 舞台坐标转逻辑坐标
     * @param	stagePoint
     * @return
     */
    public Step StageToLogic(int stageX, int stageY)
    {
        int tileX = 0;
        int tileY = 0;

        // 中心点
        int centerX = (int)(stageX / _tileWidth) * _tileWidth + _tileWidth / 2;
        int centerY = (int)(stageY / _tileHeight) * _tileHeight + _tileHeight / 2;


        int rx = (stageX - centerX) * _tileHeight / 2;
        int ry = (stageY - centerY) * _tileWidth / 2;

        if (Math.Abs(rx) + Math.Abs(ry) <= _tileWidth / 2 * _tileHeight / 2)
        {
            // 在菱形内部
            tileX = (int)(stageX / _tileWidth);
            tileY = (int)(stageY / _tileHeight) * 2;
        }
        else
        {
            // 在菱形外部
            stageX = stageX - _tileWidth / 2;
            stageY = stageY - _tileHeight / 2;

            tileX = (int)(stageX / _tileWidth) + 1;
            tileY = (int)(stageY / _tileHeight) * 2 + 1;
        }
        return new Step(tileX - (tileY & 1), tileY);
    }

    /**
     * 逻辑坐标转舞台坐标
     * @param	tileX
     * @param	tileY
     */
    public Step LogicToStage(Step tile)
    {
        //tile中心	
        int tileCenter = (tile.getX() * _tileWidth) + _tileWidth / 2;

        int stageX = tileCenter + (tile.getY() & 1) * _tileWidth / 2;
        int stageY = (tile.getY() + 1) * _tileHeight / 2;

        return new Step(stageX, stageY);
    }

    /**
 * 逻辑坐标 转 直角坐标 
 * @param logic 逻辑坐标
 * @param rows 总列数
 * @return 直角坐标
 */
    public Step LogicToDirect(Step logic, int rows)
    {
        int x = (int)(Mathf.Round(logic.getY() / 16));
        int y = (int)(Mathf.Round(logic.getX() / 16));
        return new Step(x, y); 
    }

    /**取余数*/
	private int ODDOREVEN(int x){
		return x%2 == 1 ? 1 : 0;
	}

    /// <summary>
    /// 直角坐标转舞台坐标 
    /// </summary>
    /// <param name="direct">直角坐标</param>
    /// <param name="rows">列数</param>
    /// <returns>舞台坐标</returns>
    public Step directToStage(Step direct, int rows)
    {
       // Step logic = directToLogic(direct, rows);
        //Step step = LogicToStage(logic);
        Step step = new Step(direct.getY() * 16 , direct.getX() * 16 );
        return step;
    }

    public Step WorldToDirect(Vector3 worldPoint)
    {
        int x = (int)(worldPoint.x / _tileWidth);
        int y = (int)((worldPoint.y * offsetPosition) / _tileHeight); 

        return new Step(x, y);
    }

    public Vector3 DirectToWorld(Step direct)
    {

        float x = direct.getX() * _tileWidth + _tileWidth / 2;
        float y = direct.getY() * _tileHeight + _tileHeight / 2;

        y *= offsetPosition;

        return new Vector3(x, y,0);
    }
}