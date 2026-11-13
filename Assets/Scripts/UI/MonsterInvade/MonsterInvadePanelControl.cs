using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class MonsterInvadePanelControl : MonoBehaviour {
    private UILabel textLabel;
    private GameObject prefab;
    private GameObject parent;
    private List<MonsterInvadeItem> list = new List<MonsterInvadeItem>();
	// Use this for initialization
	void Awake () {
        //textLabel = transform.Find("Text").GetComponent<UILabel>();
        prefab = transform.Find("ItemPrefab").gameObject;
        parent = transform.Find("SubPanel/Grid").gameObject;
        Singleton<MonsterInvadeInfoCareTaker>.Instance.listChange = SetData;
        SetData(Singleton<MonsterInvadeInfoCareTaker>.Instance.MonsterMapIds);
        UIEventListener.Get(transform.Find("CloseButton").gameObject).onClick = (go) =>
        {
            GUIManager.Instance.RemoveUIView(UIConfig.MonsterInvadePanel);
        };
        UIEventListener.Get(transform.Find("CloseBtn").gameObject).onClick = (go) =>
        {
            GUIManager.Instance.RemoveUIView(UIConfig.MonsterInvadePanel);
        };
	}

    void OnDestroy()
    {
        Singleton<MonsterInvadeInfoCareTaker>.Instance.listChange -= SetData;
    }

    public void SetData(List<int> list)
    {
        //清除上一次数据
        for (int i = parent.transform.childCount - 1; i >= 0; i--)
        {
            GameObject.Destroy(parent.transform.GetChild(i).gameObject);
        }
        foreach (int i in list)
        {
            MonsterInvadeItem item = new MonsterInvadeItem(this.prefab, this.parent);
            item.SetData(i);
        }

    }
}

public class MonsterInvadeItem
{
    private GameObject go;
    private UILabel textLabel;
    private GameObject button;
    public MonsterInvadeItem(GameObject prefab, GameObject root)
    {
        this.go = NGUITools.AddChild(root, prefab);
        this.go.SetActive(true);
        this.textLabel = go.transform.Find("Text").GetComponent<UILabel>();
        this.button = go.transform.Find("Button").gameObject;
    }

    public void SetData(int stageId)
    {
        MissionMapXMLInfo info = XMLManager.MissionMap.GetMissionMapInfo(stageId);
        this.go.name = stageId.ToString();
        this.textLabel.text = info.Name;
        UIEventListener.Get(button).onClick = (go) =>
        {
            Global.PVE_LEVEL_NO = stageId;
            Singleton<MonsterInvadeInfoCareTaker>.Instance.InvadeFlag = true;
            EventManager.PostEvent(ObjectEvent.PVE_INTO_COPY_SCENE, new NextLevelBean() { nextLevelNo = stageId }); //发送进入副本消息
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_jinruguanka);
        };
    }
}

public class MonsterInvadeInfoCareTaker
{
    private Dictionary<int, Vector2> monsters = new Dictionary<int, Vector2>();

    public Action<List<int>> listChange;
    public Action<int> infoRemove;

    private bool invadeFlag = false;

    /// <summary>
    /// 用于在PVE场景初始化“目标达成”进度的显示判断标识（如果是通过入侵界面进入，说明已经达成目标了）
    /// 获取器只能在FightLevelControl里判断一次(get后自动将值置回false)，如果有需求变动，则需要改变这边的规则
    /// </summary>
    public bool InvadeFlag
    {
        get {
            bool tmp = invadeFlag;
            invadeFlag = false;
            return tmp;
        }
        set { invadeFlag = value; }
    }

    public void InitInfos(ArrayList list)
    {
        Debug.Log("MonsterInvadeInfoCareTaker.InitInfos");
        monsters.Clear();
        foreach (MonsterInvadeBody item in list)
        {
            int tmpX = 0;
            int tmpY = 0;
            string[] rawCoord = item.getCoordinate().Split(',');
            if (rawCoord.Length != 2)
                continue;
            if (!(int.TryParse(rawCoord[0], out tmpX) && int.TryParse(rawCoord[1], out tmpY)))
                continue;
            if (!monsters.ContainsKey(item.getNo()))
            {
                monsters.Add(item.getNo(), new Vector2(tmpX, tmpY));
            }
            Debug.Log("item.getNo(): " + item.getNo() +", tmpX: " +  tmpX +", tmpY: "  + tmpY);
        }
        if (listChange != null)
            listChange(new List<int>(monsters.Keys));
    }

    public List<int> MonsterMapIds
    {
        get
        {
            return new List<int>(monsters.Keys);
        }
    }

    public Vector2 CoordForStage(int stageId)
    {
        if (monsters.ContainsKey(stageId))
            return monsters[stageId];
        return Vector2.zero;
    }

    public bool HasBoss(int stageId)
    {
        return monsters.ContainsKey(stageId);
    }

    public void RemoveElement(int key)
    {
        Debug.Log("RemoveElement - " + key);
        if (monsters.ContainsKey(key))
        {
            monsters.Remove(key);
            if (infoRemove != null)
                infoRemove(key);
        }
    }
}
