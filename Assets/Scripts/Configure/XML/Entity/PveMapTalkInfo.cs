using UnityEngine;
using System.Collections;

public class PveMapTalkInfo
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

    private string map;

    public string Map
    {
        get { return map; }
        set { map = value; }
    }

    private string triggerType;

    public string TriggerType
    {
        get { return triggerType; }
        set { triggerType = value; }
    }

    private string triggerID;

    public string TriggerID
    {
        get { return triggerID; }
        set { triggerID = value; }
    }

    private string tip;

    public string Tip
    {
        get { return tip; }
        set { tip = value; }
    }

    private string camera;

    public string Camera
    {
        get { return camera; }
        set { camera = value; }
    }

    private string cameraTarget;

    public string CameraTarget
    {
        get { return cameraTarget; }
        set { cameraTarget = value; }
    }

}
