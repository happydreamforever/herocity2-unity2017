using UnityEngine;
using System.Collections;

public class BackpackPanelControl : MonoBehaviour {
    [HideInInspector]
    public float deltaTime = 1f;
    private GameObject clearButton;
    private GameObject closeButton;

    private float lastClickTime;
	// Use this for initialization
	void Start () {
        transform.localPosition = new Vector3(254f, transform.localPosition.y, transform.localPosition.z);
        clearButton = transform.Find("BackpackRoot/ClearButton").gameObject;
        closeButton = transform.Find("BackpackRoot/CloseButton").gameObject;
        UIEventListener.Get(clearButton).onClick += OnClearClick;
        UIEventListener.Get(closeButton).onClick += OnCloseClick;
        //初始化就向服务器请求背包物品
        //BaseItem bi = ItemInfoConfig.Instance.GetItemById(33010001);
        //ItemInfoConfig iic = ItemInfoConfig.Instance;
        //Debug.Log("#################" + XMLManager.Item.GetItemById(330001).Name + "#################");
        //Debug.Log("Start SendNetPacket - MSGID_C2S.C2S_GET_BACKPACK_REQ");
        Utility.SendNetPacket(MSGID_C2S.C2S_GET_BACKPACK_REQ, null);
        //Debug.Log("End SendNetPacket - MSGID_C2S.C2S_GET_BACKPACK_REQ");
        UIEventListener.Get(transform.Find("BackpackRoot/BackpackBg").gameObject).onClick += OnSwapPanel;
	}

    private void OnSwapPanel(GameObject go)
    {
        Debug.Log("%%%%%%%%%%%%%");
        GUIManager.Instance.SwapView(UIConfig.BackpackPanel);
        //GUIManager.Instance.SwapView(UIConfig.TipPanel);
    }

    void OnEnable()
    {
        //transform.localPosition = new Vector3(0, -100, 0);
        //Utility.SendNetPacket(MSGID_C2S.C2S_GET_BACKPACK_REQ, null);
    }

    void OnClearClick(GameObject go)
    {
        if (Time.time - lastClickTime > deltaTime)
        {
            Debug.Log("Start SendNetPacket - MSGID_C2S.C2S_SORT_BACKPACK_REQ");
            Utility.SendNetPacket(MSGID_C2S.C2S_SORT_BACKPACK_REQ, null);
            Debug.Log("End SendNetPacket - MSGID_C2S.C2S_SORT_BACKPACK_REQ");
            lastClickTime = Time.time;
        }
    }

    void OnCloseClick(GameObject go)
    {
        //GUIManager.Instance.RemoveUIView(UIConfig.BackpackPanel);
        GUIManager.Instance.RemoveUIView(UIConfig.BackpackPanel);
        //GUIManager.Instance.RemoveUIView(UIConfig.TipPanel);
        //if (GUISceneConfig.CURRENT_SCENE == UIConfig.GameCityScenes)
        //{
        //    CityControl cc = FindObjectOfType(typeof(CityControl)) as CityControl;
        //    cc.RemoveSubWin();
        //}
        //GUIManager.Instance.RemoveUIView(UIConfig.TipPanel);
    }
}
