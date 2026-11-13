using UnityEngine;
using System.Collections;

public class InitCity : MonoBehaviour {

    void Awake()
    { 
        GameObject city = null;
        switch (RoleInfo.castleStyle)
        {
            case 0:
                city = InitGame.Instance.GetCurrentSceneAssetPrefab("HumanGameObject");
                break;
            case 1:
                city = InitGame.Instance.GetCurrentSceneAssetPrefab("EidolonGameObject");
                break;
            case 2:
                city = InitGame.Instance.GetCurrentSceneAssetPrefab("BrutehoodGameObject");
                break;
            case 3:
                city = InitGame.Instance.GetCurrentSceneAssetPrefab("DeathGameObject");
                break;
            default:
                Application.Quit();
                break;
        }
        GameObject.Instantiate(city);
    }
	// Use this for initialization
	void Start () {
	    
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
