using System;
using System.Collections.Generic;

public class LandMapData {

    private string mapNo;
	private byte[,] mapData;
	private int tileWidth;
	private int tileHeight;
    private int row;
    private int col;

    private string topTileName; //顶部TileMap图片名称
    private int topTileRotation_Y; //顶部TileMap Y轴旋转角度
    private string bottomTileName; //底部TileMap图片名称
    private int bottomTile_Y; //底部TileMap Y轴旋转角度
    private float collideRate; //碰撞区域占整张图片百分比

    private Dictionary<string, MapGoodsInfo> goods = new Dictionary<string, MapGoodsInfo>();

    public string MapNo
    {
        get { return mapNo; }
        set { mapNo = value; }
    }

    public string TopTileName
    {
        get { return topTileName; }
        set { topTileName = value; }
    }

    public int TopTileRotation_Y
    {
        get { return topTileRotation_Y; }
        set { topTileRotation_Y = value; }
    }
    
    public string BottomTileName
    {
        get { return bottomTileName; }
        set { bottomTileName = value; }
    }

    public int BottomTile_Y
    {
        get { return bottomTile_Y; }
        set { bottomTile_Y = value; }
    }

    public float CollideRate
    {
        get { return collideRate; }
        set { collideRate = value; }
    }

    /// <summary>
    /// <eventNo, eventInfo>
    /// </summary>
    public Dictionary<string, MapGoodsInfo> Goods
    {
        get { return goods; }
        set { goods = value; }
    }

    /// <summary>
    /// 根据EventType获取物件列表
    /// </summary>
    /// <param name="type">EventType</param>
    /// <returns></returns>
    public List<MapGoodsInfo> GetGoodsByType(EventPointType type)
    {
        List<MapGoodsInfo> list = new List<MapGoodsInfo>();
        foreach (MapGoodsInfo info in goods.Values)
        {
            if(info.eventType == (int) type)
            {
                list.Add(info);
            }
        }
        return list;
    }

	public byte[,] getMapData() {
		return mapData;
	}
	public void setMapData(byte[,] mapData) {
		this.mapData = mapData;
	}
	public int getTileWidth() {
		return tileWidth;
	}
	public void setTileWidth(int tileWidth) {
		this.tileWidth = tileWidth;
	}
	public int getTileHeight() {
		return tileHeight;
	}
	public void setTileHeight(int tileHeight) {
		this.tileHeight = tileHeight;
	}
    public int getRow()
    {
        return row;
    }
    public void setRow(int row)
    {
        this.row = row;
    }
    public int getCol()
    {
        return col;
    }
    public void setCol(int col)
    {
        this.col = col;
    }
}

public class MapGoodsInfo
{
    public string no;
    public string name;
    public int eventType;
    public int eventDataNo;
    public int screenX;
    public int screenY;
    public int gridX; 
    public int gridY;
    public string tips;
    public string icon;
    public int nextEventType = -1;
    public int nextEventDataNo;
}
