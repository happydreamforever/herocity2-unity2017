using UnityEngine;
using System.Collections;

public class CityControl : MonoBehaviour, EventManager.EventProcessInterface
{
    private Collider[] buildColliders;
    DragRecognizer drag;
    private int subWinCount = 0;
    public int style;
    // Use this for initialization
    void Start()
    {
        if (RoleInfo.castleStyle != style)
        {
            //gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }
        gameObject.AddComponent<BoxSizeControl>();
        transform.Find("City/CityBG/_building").gameObject.AddComponent<CityBuildingControl>();
        buildColliders = transform.Find("City/CityBG/_building").GetComponentsInChildren<Collider>(true);
        drag = transform.Find("City/Camera").GetComponent<DragRecognizer>();
        Transform bg = transform.Find("City/CityBG");
        EnglishCityBuildingLabels.Install(bg, drag.GetComponent<Camera>());
        // Restore the source city prefab's camera boundary after loading the
        // shipped graph, whose serialized moveArea reference is empty.
        TBPan cameraPan = drag.GetComponent<TBPan>();
        cameraPan.moveArea = bg.GetComponent<BoxCollider>();
        cameraPan.TeleportTo(cameraPan.transform.position);
        bg.Find("jiuguanName").gameObject.SetActive(true);
        bg.Find("mofataName").gameObject.SetActive(false);
        //bg.FindChild("yingxiongtaName").gameObject.SetActive(false);
        //Debug.Log("===============" + bg.FindChild("jiuguanName").gameObject.activeSelf);
        Transform buidle = transform.Find("City/CityBG/_building");
        buidle.Find("_jiuguan").gameObject.SetActive(true);
        buidle.Find("_mofata").gameObject.SetActive(false);
        //buidle.FindChild("_yingxiongta").gameObject.SetActive(false);

        GameObject challengName = bg.Find("bingyingName").gameObject;
        GameObject challeng = buidle.Find("_bingying").gameObject;

        GameObject towerName = bg.Find("shiliantaName").gameObject;
        GameObject tower = buidle.Find("_shilianta").gameObject;

        buildEnable();
        
        CreatAudio();
        EventManager.RegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }
    private void buildEnable()
    {
        Transform bg = transform.Find("City/CityBG");
        Transform buidle = transform.Find("City/CityBG/_building");

        GameObject challengName = bg.Find("bingyingName").gameObject;
        GameObject challeng = buidle.Find("_bingying").gameObject;

        GameObject towerName = bg.Find("shiliantaName").gameObject;
        GameObject tower = buidle.Find("_shilianta").gameObject;

        GameObject mogicTower = buidle.Find("_mofata").gameObject;
        GameObject mogicTowerName = bg.Find("mofataName").gameObject;
        if (RoleInfo.title >= XMLManager.baseInfo.GetBaseInfo().OpenMagicTowerLevel)//魔法塔限制
        {
            mogicTower.SetActive(true);
            mogicTowerName.SetActive(true);
        }
        else
        {
            mogicTower.SetActive(false);
            mogicTowerName.SetActive(false); 
        }

        if (RoleInfo.title >= XMLManager.baseInfo.GetBaseInfo().IntoTryTowerOfCityLevel)//进入试练塔限制
        {
            towerName.SetActive(true);
            tower.SetActive(true);
        }
        else
        {
            towerName.SetActive(false);
            tower.SetActive(false);
        }

        if (RoleInfo.title >= XMLManager.baseInfo.GetBaseInfo().IntoSportOfCityLevel)//进入竞技场限制限制
        {
            challengName.SetActive(true);
            challeng.SetActive(true);
        }
        else
        {
            challengName.SetActive(false);
            challeng.SetActive(false);
        }
    }
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.ROLE_RES_CHANGE:
                buildEnable(); 
                break;
            default:
                break;
        }
    }
    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }

    public void AddSubWin()
    {
        if (subWinCount == 0)
        {
            foreach (Collider collider in buildColliders)
            {
                collider.enabled = false;
            }
            drag.enabled = false;
        }
        subWinCount++;

    }

    public void RemoveSubWin()
    {
        subWinCount--;
        if (subWinCount == 0)
        {
            foreach (Collider collider in buildColliders)
            {
                collider.enabled = true;
            }
            drag.enabled = true;
        }
        else if (subWinCount < 0)
            subWinCount = 0;

    }

    void CreatAudio()
    {
        UnityTimer.Start(this, 0.8f, delegate()
        {
            //GameObject go = Resources.Load("Music/AudioManager") as GameObject;
            //NGUITools.AddChild(this.gameObject, go);
            if (RoleInfo.castleStyle == 0)
            {
                //go.transform.GetComponent<AudioManagerControl>().PlayAudio(AudioType.CityOfHuman);
                AudioManagerControl.Instance.PlayAudio(AudioType.CityOfHuman);
            }
            else if (RoleInfo.castleStyle == 1)
            {
                //go.transform.GetComponent<AudioManagerControl>().PlayAudio(AudioType.CityOfSpirit);
                AudioManagerControl.Instance.PlayAudio(AudioType.CityOfSpirit);
            }
            else if (RoleInfo.castleStyle == 2)
            {
                //go.transform.GetComponent<AudioManagerControl>().PlayAudio(AudioType.CityOfSavage);
                AudioManagerControl.Instance.PlayAudio(AudioType.CityOfSavage);
            }
            else if (RoleInfo.castleStyle == 3)
            {
                //go.transform.GetComponent<AudioManagerControl>().PlayAudio(AudioType.CityOfGhost);
                AudioManagerControl.Instance.PlayAudio(AudioType.CityOfGhost);
            }
        });
    }
    //void OnEnable()
    //{
    //    foreach (Collider collider in buildColliders)
    //    {
    //        collider.enabled = true;
    //    }
    //    drag.enabled = true;
    //}

    //void OnDisable()
    //{
    //    foreach (Collider collider in buildColliders)
    //    {
    //        collider.enabled = false;
    //    }
    //    drag.enabled = false;
    //}
}
