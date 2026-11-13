using UnityEngine;
using System.Collections;

public class MissionPanelControl : MonoBehaviour {

	// Use this for initialization
	void Start () {
        GameObject closeButton = transform.Find("CloseBtn").gameObject;
        UIEventListener.Get(closeButton).onClick += OnCloseClick;
        GameObject background = transform.Find("Background").gameObject;
        UIEventListener.Get(background).onClick += OnSwapPanel;
	}


    private void OnSwapPanel(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        GUIManager.Instance.SwapView(UIConfig.MissionPanel);
    }

    private void OnCloseClick(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.MissionPanel);
        //if (GUISceneConfig.CURRENT_SCENE == UIConfig.GameCityScenes)
        //{
        //    CityControl cc = FindObjectOfType(typeof(CityControl)) as CityControl;
        //    cc.RemoveSubWin();
        //}
    }
}
