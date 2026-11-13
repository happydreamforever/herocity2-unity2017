using UnityEngine;
using System.Collections;

public class EnhanceConsume
{
    private int level;
    private int goldConsume;
    private int woodConsume;

    public int Level
    {
        set { level = value; }
        get { return level; }
    }

    public int GoldConsume
    {
        set { goldConsume = value; }
        get { return goldConsume; }
    }

    public int WoodConsume
    {
        set { woodConsume = value; }
        get { return woodConsume; }
    }
}
