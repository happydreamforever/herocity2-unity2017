using UnityEngine;
using System.Collections;

public class CopyLevelPanelControl : MonoBehaviour {

    private static CopyLevelPanelControl mInstance;
    public static CopyLevelPanelControl GetInstance() { return mInstance; }



    void Awake()
    {

    }

	void Start () {
        mInstance = this;
	}
	

    public void  LoadHeroAsset(HeroCurInfo heroInfo)
    {

    }

    public void LoadEventPointAsset(string eventPointIds)
    {

    }

}
