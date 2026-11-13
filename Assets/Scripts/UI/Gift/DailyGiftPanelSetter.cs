using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class DailyPanelSetter : SubPanelSetter {

    public override void SetContents(GameObject parent, GameObject itemPrefab, List<ItemStatus> statuses, Dictionary<ClickEvent, Action<int>> actions)
    {
        base.SetContents(parent, itemPrefab, statuses, null);
        for (int i = 0; i < 30; i++)
        {
            SetSingle(XMLManager.DailyGift.GetDailyGiftById(i + 1), statuses[i].status, actions[ClickEvent.GetGift]);
        }
        parent.GetComponent<UIGrid>().Reposition();
    }

    private void InitAll()
    {
        if (!parent || !itemPrefab)
            return;
    }

    private void SetSingle(DailyGiftInfo dgInfo, int status, Action<int> action)
    {
        GameObject instance = NGUITools.AddChild(parent, itemPrefab);
        instance.SetActive(true);
        instance.name = "Item" + dgInfo.Id.ToString().PadLeft(2, '0');
        //instance.transform.FindChild("SpriteNum").GetComponent<UISprite>().spriteName = "hero_libao_number" + dgInfo.Id;
        if (dgInfo.Id >= 10)
        {
            instance.transform.Find("SpriteNum0").GetComponent<UISprite>().spriteName = "hero_libao_number" + (dgInfo.Id % 10);
            instance.transform.Find("SpriteNum1").GetComponent<UISprite>().spriteName = "hero_libao_number" + (dgInfo.Id / 10);
        }
        else
        {
            instance.transform.Find("SpriteNum0").GetComponent<UISprite>().spriteName = "hero_libao_number" + dgInfo.Id;
            instance.transform.Find("SpriteNum1").GetComponent<UISprite>().spriteName = "hero_libao_number0";//gameObject.SetActive(false);
        }
        GameObject giftPrefab = instance.transform.Find("Gift").gameObject;
        
        Vector3 originPosition = giftPrefab.transform.localPosition;
        foreach (KeyValuePair<int, int> pair in dgInfo.Gifts)
        {
            GameObject gift = NGUITools.AddChild(instance, giftPrefab);
            gift.transform.localPosition = originPosition;
            gift.SetActive(true);
            //为下一个物品图标做偏移
            originPosition.x += 50f;
            UISprite icon = gift.transform.Find("Icon").GetComponent<UISprite>();
            icon.spriteName = XMLManager.Item.GetItemById(pair.Key).IconID;
            UITools.NomalizeSpriteSize(icon, 42, 1);
            gift.transform.Find("NumLabel").GetComponent<UILabel>().text = pair.Value.ToString();
        }
        if (status == 0)
        {
            instance.transform.Find("Status/WillGet").gameObject.SetActive(true);
        }
        else if (status == 1)
        {
            instance.transform.Find("Status/HaveGot").gameObject.SetActive(true);
        }
        else if (status == 2)
        {
            GameObject button = instance.transform.Find("Status/GetButton").gameObject;
            button.SetActive(true);
            UIEventListener.Get(button).onClick = (GameObject go) => { action(dgInfo.Id); AudioManagerControl.Instance.PlayAudio(AudioType.yinyue_huodejiangli); };
        }
    }
}
