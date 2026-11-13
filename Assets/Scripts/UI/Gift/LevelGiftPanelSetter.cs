using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class LevelGiftPanelSetter : SubPanelSetter
{
    public override void SetContents(GameObject parent, GameObject itemPrefab, System.Collections.Generic.List<ItemStatus> statuses, System.Collections.Generic.Dictionary<ClickEvent, System.Action<int>> actions)
    {
        base.SetContents(parent, itemPrefab, statuses, actions);
        for (int i = 0; i < statuses.Count; i++)
        {
            Debug.Log("statuses[i].id = " + statuses[i].id);
            SetSingle(XMLManager.LevelGift.GetLevelGiftById(statuses[i].id), statuses[i].status, actions[ClickEvent.GetGift]);
        }
        parent.GetComponent<UIGrid>().Reposition();
    }

    private void SetSingle(LevelGiftInfo lgInfo, int status, Action<int> action)
    {
        GameObject instance = NGUITools.AddChild(parent, itemPrefab);
        instance.SetActive(true);
        instance.name = "Item" + lgInfo.Id;
        if (lgInfo.Id >= 10)
        {
            instance.transform.Find("SpriteNum0").GetComponent<UISprite>().spriteName = "hero_libao_number" + (lgInfo.Id % 10);
            instance.transform.Find("SpriteNum1").GetComponent<UISprite>().spriteName = "hero_libao_number" + (lgInfo.Id / 10);
        }
        else
        {
            instance.transform.Find("SpriteNum0").GetComponent<UISprite>().spriteName = "hero_libao_number" + lgInfo.Id;
            instance.transform.Find("SpriteNum1").gameObject.SetActive(false);
        }
        GameObject giftPrefab = instance.transform.Find("Gift").gameObject;

        Vector3 originPosition = giftPrefab.transform.localPosition;
        foreach (KeyValuePair<int, int> pair in lgInfo.Gifts)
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
            UIEventListener.Get(button).onClick = (GameObject go) => { action(lgInfo.Id); AudioManagerControl.Instance.PlayAudio(AudioType.yinyue_huodejiangli); };
        }
    }
}
