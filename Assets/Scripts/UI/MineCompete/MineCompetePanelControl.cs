using UnityEngine;
using System.Collections;

public class MineCompetePanelControl : MonoBehaviour {

    private static MineCompetePanelControl mInstance;

    public static MineCompetePanelControl GetInstance()
    {
        if (mInstance == null)
            mInstance = Object.FindObjectOfType(typeof(MineCompetePanelControl)) as MineCompetePanelControl;
        return mInstance;
    }

    private MineMapControl mineMapControl;
    private MineAreaSelect mineAreaSelect;
    private MineInfoControl mineInfoControl;

    public MineMapControl MapControl
    {
        get
        {
            if (mineMapControl == null)
                mineMapControl = Object.FindObjectOfType(typeof(MineMapControl)) as MineMapControl;
            return mineMapControl;
        }
    }
    public MineAreaSelect AreaSelect
    {
        get
        {
            if (mineAreaSelect == null)
                mineAreaSelect = Object.FindObjectOfType(typeof(MineAreaSelect)) as MineAreaSelect;
            return mineAreaSelect;
        }
    }

    public MineInfoControl InfoControl
    {
        get
        {
            if (mineInfoControl == null)
                mineInfoControl = Object.FindObjectOfType(typeof(MineInfoControl)) as MineInfoControl;
            return mineInfoControl;
        }
    }

    void Awake()
    {
        mInstance = this;
    }
    void OnDestory()
    {
        mInstance = null;
    }

    public void SwitchToArea()
    {
        
    }

    public void SwitchToMap(int areaIndex, int pageIndex)
    {
        MapControl.InitMap(areaIndex, pageIndex);
        AreaSelect.gameObject.SetActive(false);
        MapControl.gameObject.SetActive(true);
    }

    public void OpenInfoBox()
    {

    }
}
