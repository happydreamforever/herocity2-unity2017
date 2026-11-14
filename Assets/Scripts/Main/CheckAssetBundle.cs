using UnityEngine;
using System.Collections;
using System.Xml;
using Resource;

public class CheckAssetBundle : MonoBehaviour
{
    private ResourcesUpdater m_Updater = null;

    private GameObject downLoadPanel = null;
    private UISlider downLoadSlider = null;
    private UILabel downLoadContent = null;
    private string loadFilesDesc = "";
    // Use this for initialization
	void Start () {
        
	}

    public void OnStartCheckAsset()
    {
        GUIManager.ScreenChange(new Vector2(0, 0));

        GameObject camera = GameObject.Find("UI/UICamera");
        downLoadPanel = NGUITools.AddChild(camera, Resources.Load("Panel/DownLoadAsset/DownLoadPanel") as GameObject);
        downLoadSlider = downLoadPanel.transform.Find("Bottom/Progress Bar").GetComponent<UISlider>();
        downLoadContent = downLoadPanel.transform.Find("Bottom/content").GetComponent<UILabel>();
        downLoadContent.text = UITextConfig.Instance.GetUIText("DownLoadMoveAsset");
        //if (GlobalUI.LoadType == 0)//判断加载方式，如果是resources加载，就不进行资源更新//屏蔽resources加载不下载资源
        //{
        //    EnterScene();
        //    return;
        //}
        if (Application.isEditor
            || Application.platform == RuntimePlatform.WindowsPlayer
            || Application.platform == RuntimePlatform.LinuxPlayer
            || Application.platform == RuntimePlatform.Android
            || Application.platform == RuntimePlatform.WebGLPlayer)
        {
            m_Updater = gameObject.AddComponent<ResourcesUpdater>();
            m_Updater.SetResServerUrl(ResourceManager.RES_PATH);
            if (ResourceManager.RES_PATH.Contains("http"))
                loadFilesDesc = UITextConfig.Instance.GetUIText("DownLoadAssetTips1");
            else
                loadFilesDesc = UITextConfig.Instance.GetUIText("DownLoadAssetTips0");
            //m_Updater.MoveResFinishedEvent += MoveResFinished;
            m_Updater.CheckUpdateEvent += CheckUpdate;
            m_Updater.OnUpdatingEvent += Updating;
            m_Updater.UpdateErrorEvent += ErrorEvent;
            downLoadSlider.gameObject.SetActive(true);
            downLoadContent.text = UITextConfig.Instance.GetUIText("DownLoadAssetCheck");
            m_Updater.CheckUpdater();
            //m_Updater.PrepareResource();
            //isMoveAsset = true;
            //StartCoroutine(WaitScends(0.5f));
            //downLoadSlider.gameObject.SetActive(false);
        }
    }
    private bool isMoveAsset = false;
    private int tempIndex = 3;
    private IEnumerator WaitScends(float f)
    {
        while (isMoveAsset)
        {
            tempIndex--;
            if (tempIndex < 1)
                tempIndex = 3;
            downLoadContent.text = UITextConfig.Instance.GetUIText("DownLoadMoveAsset").Substring(0, UITextConfig.Instance.GetUIText("DownLoadMoveAsset").Length - tempIndex);
            yield return new WaitForSeconds(f);
        }
    }
    private void MoveResFinished()
    {
        isMoveAsset = false;
        //GlobalUI.m_ServerRVLDic = m_Updater.m_ServerRVLDic;
        GlobalUI.m_ServerRVLDic = new System.Collections.Generic.Dictionary<string, VersionAssetData>();
        foreach (string key in m_Updater.m_ServerRVLDic.Keys)
        {
            if (!GlobalUI.m_ServerRVLDic.ContainsKey(key))
                GlobalUI.m_ServerRVLDic.Add(key, m_Updater.m_ServerRVLDic[key]);
        }
        
    }
    /// <summary>
    /// 如果加载出错，就退出应用程序
    /// </summary>
    /// <param name="errorId"></param>
    private void ErrorEvent(int errorId)
    {
        DataCollectionManager.Instance.ResourceLoadComp(false);
        if(downLoadPanel == null)
        {
            UnityTimer.Start(this, 2, delegate {
                ErrorAndQuitGame();
            });
        }
        else
        {
            GameObject errorPanel = downLoadPanel.transform.Find("erroPanel").gameObject;
            errorPanel.SetActive(true);


            GameObject errorBg = errorPanel.transform.Find("bg1").gameObject;
            UIEventListener.Get(errorBg).onClick += delegate {
                UIEventListener.Get(errorBg).onClick = null;
                ErrorAndQuitGame();
            };
        }
    }

    private void ErrorAndQuitGame()
    {
        m_Updater.CheckUpdateEvent -= CheckUpdate;
        m_Updater.OnUpdatingEvent -= Updating;
        m_Updater.UpdateErrorEvent -= ErrorEvent;
        downLoadContent.text = UITextConfig.Instance.GetUIText("DownLoadAssetError");
        Application.Quit();
    }

    private IEnumerator WaitForScend(int seconds)
    {
        yield return new WaitForSeconds(seconds);
    }
    
    private void CheckUpdate(bool isNeedUpdate)
    {
        if (!isNeedUpdate)
        {
            GlobalUI.m_ServerRVLDic = new System.Collections.Generic.Dictionary<string, VersionAssetData>();
            foreach (string key in m_Updater.m_ServerRVLDic.Keys)
            {
                if (!GlobalUI.m_ServerRVLDic.ContainsKey(key))
                    GlobalUI.m_ServerRVLDic.Add(key, m_Updater.m_ServerRVLDic[key]);
            }
            EnterScene();
        }
        else
        {
            m_Updater.StartUpdate();
        }
    }

    private void EnterScene()
    {
        DataCollectionManager.Instance.ResourceLoadComp(true);
        NGUITools.Destroy(downLoadPanel);
        Resources.UnloadUnusedAssets();
        InitGame.Instance.EnterLoginScene();
    }

    void Updating()
    {
        downLoadContent.text = loadFilesDesc;// +m_Updater.UpdatedNumber.ToString() + "/" + m_Updater.UpdateTotalNumber.ToString();
        downLoadSlider.sliderValue = (float)((float)m_Updater.UpdatedNumber / (float)m_Updater.UpdateTotalNumber);
    }
}
