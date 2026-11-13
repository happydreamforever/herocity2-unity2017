using UnityEngine;
using System.Collections;
using Resource;

public class SceneLoadComp : MonoBehaviour {

    private static SceneLoadComp mInstance;
    public static SceneLoadComp Instance
    {
        get
        {
            return mInstance;
        }
        set
        {
            mInstance = value;
        }
    }
    void Awake()
    {
        mInstance = this;
    }

	// Use this for initialization
	void Start () 
    {
       // EventManager.PostEvent(ObjectEvent.SCENE_LOAD_COMP, new CurrSceneName());

        //CoroutineManager.StartCoroutine(InstanceRoleAsset());
	}

    public void LoadRoleAsset()
    {
        StartCoroutine(InstanceRoleAsset());
    }

    public IEnumerator InstanceRoleAsset()
    {
        string assetPath = "Role/210010.assetBundle";

        DownloadItem item = ResourceManager.GetDownload(assetPath);
        item.LoadCompletedEvent += new DownloadItem.LoadCompletedDelegate(OnItemLoadCompleted);
        while (!item.IsDone)
        {
            yield return Utility.timeWaitForDownload;
        }

        Instantiate(item.www.assetBundle.MainAsset() as GameObject, new Vector3(0, 0, 0), Quaternion.identity);

        yield return true;
        Debug.Log("===InstanceRoleAsset==" + item.IsDone + "," + item.www.assetBundle.name);
    }

    public void OnItemLoadCompleted(DownloadItem item)
    {
        Debug.Log("===OnItemLoadCompleted==" + item.IsDone + "," + item.ab + "," + item.www.assetBundle.name);
    }
}

class CurrSceneName : EventManager.EventParamInterface
{
    private string sceneName;

    public string SceneName
    {
        get { return sceneName; }
    }

    public CurrSceneName()
    {
        this.sceneName = Application.loadedLevelName;
    }
}
