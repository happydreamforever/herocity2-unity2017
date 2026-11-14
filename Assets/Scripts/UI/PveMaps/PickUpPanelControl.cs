using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PickUpPanelControl : MonoBehaviour {

    private GameObject pickUpPanel;
    public const string UIParentGameObjectPath = "UI/UICamera";
    private string pickUpPanelResName = "PickUpPanel";
    private float pickUpOffsetY = 45;

    private float showTime = 0.6f; //显示时间
    private float intervaTime = 0.4f; //间隔出现时间
    private float scaleRange = 1.3f; //缩放系数

    private GameObject item;
    private GameObject background;
    private Vector3 bgOriginScale;
    private int soleMark;
    private static int count = 0;
    void Awake()
    {
        if (pickUpPanel == null)
        {
            //Object pickUpPanelObj = Resources.Load(UrlManager.GAME_PVE_MAP_SINGLE_PATH + pickUpPanelResName);
            Object pickUpPanelObj = InitGame.Instance.GetCurrentSceneAssetPrefab(pickUpPanelResName);
            if (pickUpPanelObj != null)
            {
                pickUpPanel = Instantiate(pickUpPanelObj) as GameObject;
                UILabel pickUpLabel = pickUpPanel.transform.Find("Item").GetComponent<UILabel>();
                pickUpLabel.font = GlobalUI.GetUIFont();
                pickUpLabel.text = "";
                //唯一性
                soleMark = count;
                count++;
                pickUpPanel.name = pickUpPanelResName + soleMark;
                GameObjectTools.SetParent(pickUpPanel, GameObject.Find(UIParentGameObjectPath).gameObject, true);
                pickUpPanel.transform.localPosition = Vector3.zero;
                //GameObjectTools.SetParent(pickUpPanel, gameObject, true);
                //pickUpPanel.transform.localPosition = new Vector3(0, pickUpOffsetY, 0);
                //需求变动：改为在屏幕中心处弹出获得物品文字
                //pickUpPanel.transform.position = Camera.mainCamera.ScreenToWorldPoint(new Vector3(Screen.width / 2, Screen.height / 2, 0));
                Vector3 tmpV3 = pickUpPanel.transform.localPosition;
                tmpV3.z = 0;
                pickUpPanel.transform.localPosition = tmpV3;
            }
        }

        //pickUpPanel = transform.FindChild(pickUpPanelResName).gameObject;
        pickUpPanel = GameObject.Find(UIParentGameObjectPath).transform.Find(pickUpPanelResName + soleMark).gameObject;
        item = pickUpPanel.transform.Find("Item").gameObject;
        background = pickUpPanel.transform.Find("Background").gameObject;
        bgOriginScale = pickUpPanel.transform.Find("Background").localScale;
    }

    private int itemShowComp = 0; //记录已提示完成数
    private int itemListCount = 0; //记录掉落物品显示总数

    public void ViewRewards(List<DropItemEntity> dropItems)
    {
        if (dropItems == null || dropItems.Count < 1) return;
        itemListCount = dropItems.Count;

        ItemLoader itemXmlLoader = XMLManager.Item;
        for (int i = 0; i < dropItems.Count; i++)
        {
            BaseItem baseItem = itemXmlLoader.GetItemById(dropItems[i].DropItemNo);
            switch (dropItems[i].DropItemNo)
            {
                case 101:
                    AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_jinbi);
                    break;
                case 102:
                    AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_mucai);
                    break;
                case 103:
                    AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_kuangshi);
                    break;
                case 104:
                    AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_shuijing);
                    break;
            }
            if (baseItem != null)
            {
                string conten = baseItem.Name + " x " + dropItems[i].DropItemNum;
                UnityTimer.Start(this, i*0.4f, delegate()
                {
                    CreateItem(conten);
                });
            }
            else
            {
                Debug.LogError("Item not found in BaseItem. ID: " + dropItems[i].DropItemNo);
            }
        }
    }

    void CreateItem(string content)
    {
        GameObject child = NGUITools.AddChild(gameObject, item);
        child.transform.parent = pickUpPanel.transform;
        child.transform.localPosition = new Vector3(0f, 10f, 0f);
        child.transform.localScale = item.transform.localScale;
        //add
        background.transform.localPosition = new Vector3(0f, 10f, 1f);
        background.transform.localScale = bgOriginScale;
        //end add
        child.SetActive(true);
        UILabel ui = child.GetComponentInChildren<UILabel>();
        ui.text = content;
        TweenPosition.Begin(child, showTime, new Vector3(0f, child.transform.localPosition.y + pickUpOffsetY, 0f));
        TweenScale.Begin(child, showTime, new Vector3(child.transform.localScale.x * scaleRange, child.transform.localScale.y * scaleRange, child.transform.localScale.z * scaleRange));
        TweenPosition.Begin(background, showTime, new Vector3(0f, child.transform.localPosition.y + pickUpOffsetY, 0f));
        TweenScale.Begin(background, showTime, new Vector3(background.transform.localScale.x * scaleRange, background.transform.localScale.y * scaleRange, background.transform.localScale.z * scaleRange));
        UnityTimer.Start(this, showTime, delegate()
        {
            Destroy(child);
            itemShowComp++;

            if (itemListCount == itemShowComp) //最后一个
            {
                EventPointManager.GetInstance.DestroyEventPoint(name); //移除宝箱
                Destroy(pickUpPanel);
            }
        });
    }
}
