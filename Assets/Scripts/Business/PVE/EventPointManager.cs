using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public class EventPointManager : MonoBehaviour {

    private static EventPointManager m_instance;
    public static EventPointManager GetInstance { get { return EventPointManager.m_instance; }}

    private Dictionary<int, List<GameObject>> childDic = null;
    private MonsterTalkLoader monsterTalkXmlLoader = null;
    
    private const int MONSTER_TYPE = 1; //仅type为1的显示聊天
    private const int TRANSMIT_TYPE = 2; //传送门
    private const int BAOXIANG_TYPE = 3; //宝箱

    private int showTime; //显示时间
    private int intervaTime; //间隔出现时间

    /// <summary>
    /// 获取EventPoint对象
    /// </summary>
    /// <param name="eventType">事件类别</param>
    /// <param name="eventPointNo">事件No</param>
    /// <returns></returns>
    public GameObject GetEventPointByTypeAndNo(int eventType, string eventPointNo)
    {
        if (childDic != null)
        {
            List<GameObject> list;
            if (this.childDic.TryGetValue(eventType, out list))
            {
                foreach (GameObject gameObj in list)
                {
                    if (string.Compare(gameObj.name, eventPointNo, true) == 0)
                    {
                        return gameObj;
                    }
                }
            }
        }

        return null;
    }

    void Awake()
    {
        m_instance = this;

        childDic = new Dictionary<int, List<GameObject>>();
        monsterTalkXmlLoader = XMLManager.monsterTalk;
        if(monsterTalkXmlLoader != null)
        {
            showTime = monsterTalkXmlLoader.ShowTime;
            intervaTime = monsterTalkXmlLoader.IntervaTime;
        }
    }

    public void AddChild(int type, GameObject childObj)
    {
        List<GameObject> list = null;
        if (childDic.TryGetValue(type, out list))
        {
            if (!list.Contains(childObj))
                list.Add(childObj);
        }
        else
        {
            list = new List<GameObject>();
            list.Add(childObj);

            childDic.Add(type, list);
        }
    }

    public void StartTalkTimer()
    {
        if (childDic == null || !childDic.ContainsKey(MONSTER_TYPE))
            return;
        if (childDic[MONSTER_TYPE].Count < 1)
            return;


        InvokeRepeating("TimeFinished", 2f, intervaTime);
    }

    void TimeFinished()
    {
        MonsterTalkPanelControl panelControl = RandomMonster(MONSTER_TYPE); // 随机选取NPC
        string talkMsg = RandomTalkMsg(); // 随机内容

        if (panelControl != null && talkMsg != null && talkMsg.Trim().Length > 0)
        {
            panelControl.SetData(talkMsg, showTime);
        }
    }

    private string RandomTalkMsg()
    {
        if (monsterTalkXmlLoader != null)
        {
            return monsterTalkXmlLoader.GetRandomTalk();
        }
        return null;
    }

    private MonsterTalkPanelControl RandomMonster(int type)
    {
        if (childDic.ContainsKey(type) && childDic[type].Count > 0)
        {
            GameObject monsterObj = childDic[type][Random.Range(0, childDic[type].Count)];

            MonsterTalkPanelControl talkPanelControl = monsterObj.GetComponent<MonsterTalkPanelControl>();
            if (talkPanelControl == null)
            {
                talkPanelControl = monsterObj.AddComponent<MonsterTalkPanelControl>();
            }
            return talkPanelControl;
        }
        return null;        
    }


    void OnDisable()
    {
        if (childDic != null && childDic.Count > 0)
        {
            childDic.Clear();
        }
        childDic = null;
    }


    public void CallRewardShowDialog(int eventPonitId, List<DropItemEntity> dropItems)
    {
        //List<GameObject> list = GetObjByType(BAOXIANG_TYPE);

        DialogBoxControl dialog = GUIManager.Instance.AddAndGetUIViewComponent<DialogBoxControl>(UIConfig.DialogBoxPanel);
        dialog.SetDialogBoxType(DialogBoxControl.Type.Prompt);
        StringBuilder content = new StringBuilder();
        if (dropItems == null || dropItems.Count < 1) return;
        //itemListCount = dropItems.Count;
        content.Append(UITextConfig.Instance.GetUIText("ItemOpenGet"));
        ItemLoader itemXmlLoader = XMLManager.Item;
        for (int i = 0; i < dropItems.Count; i++)
        {
            BaseItem baseItem = itemXmlLoader.GetItemById(dropItems[i].DropItemNo);
            if (baseItem != null)
            {
                content.Append(baseItem.ColorName + " x " + dropItems[i].DropItemNum);
                if (i != dropItems.Count - 1)
                    content.Append(", ");
                //UnityTimer.Start(this, i * 0.4f, delegate()
                //{
                    //CreateItem(conten);
                //});
            }
            else
            {
                Debug.LogError("Item not found in BaseItem. ID: " + dropItems[i].DropItemNo);
            }
        }
        dialog.SetDialogBoxContent(content.ToString());
        dialog.ShowButton(true, 1);
        ///10.12 宝箱资源物件在弹出提示框时就移除它
        //dialog.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, (GameObject go) => EventPointManager.GetInstance.DestroyEventPoint(eventPonitId.ToString()));
        //dialog.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Close, (GameObject go) => EventPointManager.GetInstance.DestroyEventPoint(eventPonitId.ToString()));

        EventPointManager.GetInstance.DestroyEventPoint(eventPonitId.ToString());
    }

    /// <summary>
    /// 调用显示宝箱奖励UI
    /// </summary>
    /// <param name="eventPonitId"></param>
    /// <param name="dropItems"></param>
    public void CallRewardShow(int eventPonitId, List<DropItemEntity> dropItems)
    {
        List<GameObject> list = GetObjByType(BAOXIANG_TYPE);
        if (list != null)
        {
            foreach (GameObject baoxiangObj in list)
            {
                if (baoxiangObj.name == eventPonitId.ToString())
                {
                    PickUpPanelControl pickUpPanelControl = baoxiangObj.GetComponent<PickUpPanelControl>();
                    if (pickUpPanelControl == null)
                        pickUpPanelControl = baoxiangObj.AddComponent<PickUpPanelControl>();

                    pickUpPanelControl.ViewRewards(dropItems);
                    break;
                }
            }
        }
        else
        {
            Debug.LogError("Unknown event point type: " + BAOXIANG_TYPE);
        }
    }

    public List<GameObject> GetObjByType(int eventPointType)
    {
        List<GameObject> objs;
        if (childDic.TryGetValue(eventPointType, out objs))
        {
            return objs;
        }
        return null;
    }

    /// <summary>
    /// 移除EventPointObj
    /// </summary>
    /// <param name="name">eventPointName</param>
    public void DestroyEventPoint(string name)
    {
        int eventPointType = -1;  //该eventPoint类型
        GameObject removeObj = null; //该eventPoint对象
        bool isRemoveType = false; //是否从字典中移除该类型

        foreach (KeyValuePair<int, List<GameObject>> entity in childDic)
        {
            foreach (GameObject childObj in entity.Value)
            {
                if (string.Compare(childObj.name, name, true) == 0)
                {
                    removeObj = childObj;
                    eventPointType = entity.Key;
                }
            }
        }

        if (eventPointType != -1 && removeObj != null)
        {
            List<GameObject> list = childDic[eventPointType];
            if (list.Contains(removeObj))
            {
                list.Remove(removeObj);
                if (list.Count == 0)
                {
                    isRemoveType = true;
                }
            }
        }

        if (isRemoveType)
        {
            childDic.Remove(eventPointType);
        }

        Destroy(removeObj); //移除该EventPoint对象
    }

    #region finger gesture hover事件处理函数
    void OnFingerHover(FingerHoverEvent e)
    {
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider collider in colliders)
        {
            if (e.Selection == collider.gameObject)
            {
                // finger entered the object
                if (e.Phase == FingerHoverPhase.Enter)
                {
                    collider.transform.parent.localScale = new Vector3(1.05f, 1.05f, 1);
                    UISprite sprite = collider.GetComponent<UISprite>();
                    if (sprite)
                        sprite.effectStyle = UISprite.Effect.Outline;
                    Debug.Log("Finger entered " + collider.name);
                }
                else if (e.Phase == FingerHoverPhase.Exit) // finger left the object
                {
                    collider.transform.parent.localScale = Vector3.one;
                    UISprite sprite = collider.GetComponent<UISprite>();
                    if(sprite)
                        sprite.effectStyle = UISprite.Effect.None;
                    Debug.Log("Finger left " + collider.name); 
                }

                break;
            }
        }
    }
    #endregion
}
