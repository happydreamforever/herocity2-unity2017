using UnityEngine;
using System.Collections;

public class TransmitInfo
{
    private int no;

    public int No
    {
        get { return no; }
        set { no = value; }
    }
    private string name;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    private int transmitX;

    public int TransmitX
    {
        get { return transmitX; }
        set { transmitX = value; }
    }
    private int transmitY;

    public int TransmitY
    {
        get { return transmitY; }
        set { transmitY = value; }
    }
    private int transLv;

    public int TransLv
    {
        get { return transLv; }
        set { transLv = value; }
    }
    private int needItemNo;

    public int NeedItemNo
    {
        get { return needItemNo; }
        set { needItemNo = value; }
    }
    private int missionMapNo;

    public int MissionMapNo
    {
        get { return missionMapNo; }
        set { missionMapNo = value; }
    }
}
