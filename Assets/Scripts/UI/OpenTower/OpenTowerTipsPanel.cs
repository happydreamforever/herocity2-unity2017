using UnityEngine;
using System.Collections;
using Resource;

public class OpenTowerTipsPanel : MonoBehaviour, EventManager.EventProcessInterface
{
    public static bool isOpenTower = false;//客户端缓存是否播放过引导图片
    private UITexture ui;
	// Use this for initialization
	void Start () {
        ui = transform.Find("Content").GetComponent<UITexture>();
        ui.gameObject.SetActive(false);
        EventManager.RegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
        Check();
	}

    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.ROLE_RES_CHANGE:
                Check();
                break;
            default:
                break;
        }
    }

    public void Check()
    {
        if (!Application.loadedLevelName.Equals("3_GameCity") || isOpenTower)
            return;
        //if (NGUITools.GetActive(GUIManager.Instance.GetUIView(UIConfig.GuidePanel).transform.Find("bg").gameObject))//新手引导期间不提示
        if(GuideStatic.IsGuide())
            return;

        transform.localPosition = new Vector3(0f, 0f, -2f);
        
        if (RoleInfo.title == XMLManager.baseInfo.GetBaseInfo().IntoTryTowerOfCityLevel)//试练塔
        {
            StartCoroutine(StartLoadTexture(ResourceManager.GetParamFullPathAtMD5("Texture", "shiliantakaiqi")));
        }
        else if (RoleInfo.title == XMLManager.baseInfo.GetBaseInfo().IntoSportOfCityLevel)//竞技场
        {
            StartCoroutine(StartLoadTexture(ResourceManager.GetParamFullPathAtMD5("Texture", "jingjichangkaiqi")));
        }
    }

    private IEnumerator StartLoadTexture(string url)
    {
        isOpenTower = true;
        WWW www = new WWW(url);
        yield return www;
        Texture texture = www.assetBundle.MainAsset() as Texture;
        ui.gameObject.SetActive(true);
        ui.mainTexture = texture;
        ui.transform.localScale = new Vector3(texture.width, texture.height, 0);
        ui.shader = Shader.Find("Unlit/Transparent Colored");
        UIEventListener.Get(ui.gameObject).onClick = delegate {
            ui.mainTexture = null;
            www.assetBundle.Unload(true);
            www.Dispose();
            ui.gameObject.SetActive(false);
            UIEventListener.Get(ui.gameObject).onClick = null;
        };
        yield return null;
    }
}
