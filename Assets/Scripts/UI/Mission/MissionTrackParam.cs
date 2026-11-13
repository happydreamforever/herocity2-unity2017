using UnityEngine;
using System.Collections;

public class MissionTrackParam : EventManager.EventParamInterface
{
    private int levelId;
    public int LevelId
    {
        set
        {
            this.levelId = value;
        }
        get
        {
            return this.levelId;
        }
    }

}
