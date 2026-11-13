using UnityEngine;
using System.Collections;

public class WallXmlInfo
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

    private string fullState;
    public string FullState
    {
        set
        {
            fullState = value;
        }
        get
        {
            return fullState;
        }
    }

    private string collapseState;
    public string CollapseState
    {
        set
        {
            collapseState = value;
        }
        get
        {
            return collapseState;
        }
    }
}
