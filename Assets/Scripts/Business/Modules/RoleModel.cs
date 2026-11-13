using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Resource;


public class RoleModel : ActorModel {
    
    private int roleId;
    private string roleName;
    private int chatStatus;
    private int rolePackageSize; //背包默认格子大小
    private long chatTime;
    private byte sex; //0-女 1-男
    private int _mp;
    private int _hp;
    private int _max_hp;
    private int _max_mp;
    private int _level;
    private int _isGm;
    private bool IsMainRole;
    private int _currX;
    private List<DownloadItem> gameObjects = new List<DownloadItem>();

    public int CurrX
    {
        get { return _currX; }
        set { _currX = value; }
    }
    private int _currY;

    public int CurrY
    {
        get { return _currY; }
        set { _currY = value; }
    }
    private float _moveSpeed;

    public float MoveSpeed
    {
        get { return _moveSpeed; }
        set { _moveSpeed = value; }
    }
    public bool isRobort;
    

    public int RoleId
    {
        get { return roleId; }
        set { roleId = value; }
    }

    public string RoleName
    {
        get { return roleName; }
        set { roleName = value; }
    }

    public int ChatStatus
    {
        get { return chatStatus; }
        set { chatStatus = value; }
    }

    public int RolePackageSize
    {
        get { return rolePackageSize; }
        set { rolePackageSize = value; }
    }

    public long ChatTime
    {
        get { return chatTime; }
        set { chatTime = value; }
    }


    public RoleModel(UserLoginResp objData, bool autoCreateObj, bool isMainRole)
        : base(autoCreateObj)
    {
        //....
        this.roleId = objData.getRoleId();
        this.roleName = objData.getRoleName();
        this.chatStatus = objData.getChatStatus();
        this.chatTime = objData.getChatTime();
        this.rolePackageSize = objData.getRolePackageSize();
        BackpackCache.InitActiveNum(this.rolePackageSize);
        this.sex = objData.getSex();
    }

    public void CreateAsset()
    {
        CoroutineManager.StartCoroutine(InstanceRoleAsset());
        CoroutineManager.StartCoroutine(InstanceNPCAsset());
    }

    public IEnumerator InstanceRoleAsset()
    {
        string assetPath = "Role/210010.assetBundle";
        DownloadItem item = ResourceManager.GetDownload(assetPath);

        while (!item.IsDone)
        {
            yield return Utility.timeWaitForDownload;
        }

        GameObject empty = new GameObject() { name = "Player" };
        empty.AddComponent<Rigidbody>().useGravity = false;
        empty.AddComponent<BoxCollider>().isTrigger = true;
        empty.GetComponent<BoxCollider>().size = new Vector3(2f, 2f, 2f);
        empty.GetComponent<BoxCollider>().center = new Vector3(0.07f, 0.93f, 0.1f);
        empty.transform.localPosition = new Vector3(CurrY * 16, CurrX * 16 * -1, 0);
        empty.transform.localScale = new Vector3(25, 25, 25);

        GameObject roleAsset = UnityEngine.Object.Instantiate(item.www.assetBundle.MainAsset(), new Vector3(0, 0, 0), Quaternion.identity) as GameObject;
        roleAsset.name = "Role";
        GameObjectTools.SetParent(roleAsset, empty, true);

        int playerLayer = LayerMask.NameToLayer("Player");
        GameObjectTools.SetLayers(empty, playerLayer, -1);


        string shadowAssetPath = "SingleObj/shadow.assetBundle";
        DownloadItem shadowItem = ResourceManager.GetDownload(shadowAssetPath);
        while (!shadowItem.IsDone)
        {
            yield return Utility.timeWaitForDownload;
        }

        GameObject shadowGO = UnityEngine.Object.Instantiate(shadowItem.ab.MainAsset()) as GameObject;
        GameObjectTools.SetParent(shadowGO, empty, false);

        //相机跟随
        Utility.GetMainCamera().SetidealPos(empty.transform.localPosition);
        yield return true;
    }

    private IEnumerator InstanceNPCAsset()
    {
        Dictionary<int, EventPointXMLInfo> eventPoints = XMLManager.EventPoint.GetAllPointEvent();
        List<string> assetPath = new List<string>();

        foreach (KeyValuePair<int, EventPointXMLInfo> eventPoint in eventPoints)
        {
            EventPointXMLInfo info = eventPoint.Value;
            DownloadItem item = ResourceManager.GetDownload("Role/" + info.Image +".assetBundle");
            while(!item.IsDone)
            {
                yield return Utility.timeWaitForDownload;
            }

            GameObject npcAsset = UnityEngine.Object.Instantiate(item.ab.MainAsset() as GameObject, new Vector3(info.CoordinateX * 16, info.CoordinateY * 16 * -1, 0), Quaternion.identity) as GameObject;
            npcAsset.transform.localScale = new Vector3(30f, 30f, 30f);
            npcAsset.name = "npc_" + info.No;
            int npcLayer = LayerMask.NameToLayer("NPC");
            GameObjectTools.SetLayers(npcAsset, npcLayer, -1);
            //if (!gameObjects.Contains(item))
            //{
            //    gameObjects.Add(item);
            //}
        }
        yield return null;
    }

    public void RemoveDownItem()
    {
        foreach (DownloadItem item in gameObjects)
        {
            item.Dispose();
        }
    }
}
