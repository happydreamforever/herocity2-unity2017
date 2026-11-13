using UnityEngine;
using System.Collections;

public class HeroTowerPanelControl : MonoBehaviour {
    
    private static HeroTowerPanelControl mInstance;
    public static bool customDragging = false;

    public static HeroTowerPanelControl GetInstance()
    {
        if (mInstance == null)
            mInstance = Object.FindObjectOfType(typeof(HeroTowerPanelControl)) as HeroTowerPanelControl;
        return mInstance;
    }

    private HeroTrainControl heroTrainControl;
    public HeroTrainControl TrainControl
    {
        get
        {
            if (heroTrainControl == null)
                heroTrainControl = Object.FindObjectOfType(typeof(HeroTrainControl)) as HeroTrainControl;
            return heroTrainControl;
        }
    }

    private HeroInheritControl heroInheritControl;
    public HeroInheritControl InheritControl
    {
        get
        {
            if (heroInheritControl == null)
                heroInheritControl = Object.FindObjectOfType(typeof(HeroInheritControl)) as HeroInheritControl;
            return heroInheritControl;
        }
    }

    private HeroTowerList heroTowerList;
    public HeroTowerList HeroListControl
    {
        get
        {
            if (heroTowerList == null)
                heroTowerList = Object.FindObjectOfType(typeof(HeroTowerList)) as HeroTowerList;
            return heroTowerList;
        }
    }

    public const float DragWaitTime = 0.15f;

    void Awake()
    {
        mInstance = this;
    }
    void OnDestory()
    {
        mInstance = null;
    }

    // Use this for initialization
    void Start()
    {
        heroTrainControl = transform.Find("Train").GetComponent<HeroTrainControl>();
        heroTowerList = transform.Find("HeroList").GetComponent<HeroTowerList>();
        GameObject closeButton = transform.Find("CloseBtn").gameObject;
        UIEventListener.Get(closeButton).onClick += OnCloseClick;
        GameObject background = transform.Find("Background").gameObject;
        UIEventListener.Get(background).onClick += OnSwapPanel;
    }


    private void OnSwapPanel(GameObject go)
    {
        GUIManager.Instance.SwapView(UIConfig.HeroTowerPanel);
    }

    private void OnCloseClick(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.HeroTowerPanel);
        //if (GUISceneConfig.CURRENT_SCENE == UIConfig.GameCityScenes)
        //{
        //    CityControl cc = FindObjectOfType(typeof(CityControl)) as CityControl;
        //    cc.RemoveSubWin();
        //}
    }

    public void SwitchCategory(HeroTowerCategory.TowerCategory category)
    {
    }
}
