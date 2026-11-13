using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ScientifiCenterModel
{
    private static ScientifiCenterModel _instance = null;

    public static ScientifiCenterModel Instance
    {
        get
        { 
            if(_instance == null)
            {
                _instance = new ScientifiCenterModel();
            }
            return _instance;
        }
    }

    private List<ChipInfo> mList = null;

    public List<ChipInfo> MList
    {
        get { return mList; }
        set 
        {
            if(value != null)
            {
                mList = value;
            }
        }
    } 
}
