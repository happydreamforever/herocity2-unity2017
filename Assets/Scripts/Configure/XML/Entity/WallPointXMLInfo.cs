using UnityEngine;
using System.Collections;

public class WallPointXMLInfo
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

    private float pointX;
    public float PointX
    {
        set
        {
            pointX = value;
        }
        get
        {
            return pointX;
        }
    }

    private float pointY;
    public float PointY
    {
        set
        {
            pointY = value;
        }
        get
        {
            return pointY;
        }
    }

    private float pointZ;
    public float PointZ
    {
        set
        {
            pointZ = value;
        }
        get
        {
            return pointZ;
        }
    }
}
