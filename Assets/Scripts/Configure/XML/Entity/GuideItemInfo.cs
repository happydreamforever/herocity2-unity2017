using UnityEngine;
using System.Collections;

public class GuideItemInfo{
    private string no;
    public string No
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

    private string guideScene;
    public string GuideScene
    {
        get { return guideScene; }
        set { guideScene = value; }
    }

    private string guideSkip;
    public string GuideSkip
    {
        get { return guideSkip; }
        set { guideSkip = value; }
    }

    private int closeActivePanel;
    public int CloseActivePanel
    {
        get { return closeActivePanel; }
        set { closeActivePanel = value; }
    }
}
