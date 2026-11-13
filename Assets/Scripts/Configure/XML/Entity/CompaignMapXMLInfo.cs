using UnityEngine;
using System.Collections;

public class CompaignMapXMLInfo
{
    private int no;
    public int No
    {
        set
        {
            no = value;
        }
        get
        {
            return no;
        }
    }

    private string name;
    public string Name
    {
        set
        {
            name = value;
        }
        get
        {
            return name;
        }
    }

    private int wallLevel;
    public int WallLevel
    {
        set
        {
            wallLevel = value;
        }
        get
        {
            return wallLevel;
        }
    }

    private int towerLevel;
    public int TowerLevel
    {
        set
        {
            towerLevel = value;
        }
        get
        {
            return towerLevel;
        }
    }

    private int wallType;
    public int WallType
    {
        set
        {
            wallType = value;
        }
        get
        {
            return wallType;
        }
    }
}
