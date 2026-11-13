using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public abstract class UIGameItem : MonoBehaviour
{
    public UISprite icon;//图标
    public UISprite border;
    public UIWidget background;//背景
    public UILabel countLabel;//数量角标

    public AudioClip grabSound;
    public AudioClip placeSound;
    public AudioClip errorSound;
    [HideInInspector]
    public bool active = true;
    protected GameItem mGameItem;
    string mText = "";

    protected static GameItem mDraggedItem;
    protected static int mDraggedItemIndex;

    abstract protected GameItem observedItem { get; }

    abstract protected GameItem Replace(GameItem item);

    abstract protected void AttachTipButtonEvent();
    abstract protected void RemoveTipButtonEvent();

    abstract protected void SetItem(int index, GameItem item);

    abstract protected void SetDraggedItemIndex();

    protected virtual void OnClick()
    {
        if (mGameItem != null)
        {
            AttachTipButtonEvent();
            if (mGameItem.BaseItem.Sort != BaseItem.Category.Equipment)
                UIItemTip.ShowText(mGameItem.BaseItem.GetFullDesc(0));
            else
            {
                Equipment equip = (Equipment)mGameItem.BaseItem;
                //exchange old suit to skill version,2014.1 one line 
                //EquipSuitInfo esi = XMLManager.EquipSuit.GetSuitById(equip.SetNo);
                EquipSuitInfoSkillVer esi = XMLManager.EquipSuit.GetSuitById(equip.SetNo);
                //end change
                if(esi != null)
                    UIItemTip.ShowTexts(new string[] { mGameItem.BaseItem.GetFullDesc(mGameItem.EnhancedLevel), esi.GetFullDesc(null), equip.DescThird() });//esi.GetFullDesc(0) //exchange old suit to skill version,2014.1 one param
                else
                    UIItemTip.ShowTexts(new string[] { mGameItem.BaseItem.GetFullDesc(mGameItem.EnhancedLevel), equip.DescThird() });
            }
            //UIItemTip.
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_Daoju);
        }
    }

    void OnDoubleClick()
    {
        //代替<打开tip->"使用">
    }

    //void OnDrag(Vector2 delta)
    //{
    //    if (mDraggedItem == null && mGameItem != null)
    //    {
    //        UICamera.currentTouch.clickNotification = UICamera.ClickNotification.BasedOnDelta;

    //        UIDragPanelContents dpc = GetComponent<UIDragPanelContents>();
    //        if (dpc)
    //            dpc.enabled = false;

    //        mDraggedItem = Replace(null);
    //        SetDraggedItemIndex();
    //        //替换dragItem

    //        NGUITools.PlaySound(grabSound);

    //        UpdateCursor();
    //        //更新鼠标
    //    }
    //}

    //void OnDrop(GameObject go)
    //{
    //    //Debug.Log(go.name + "-----------" +  go.GetComponent<UIBackpackItem>().index);
    //    //替换dragItem
    //    if (mDraggedItem != null)
    //    {
    //        if (mGameItem != null && mDraggedItem.BaseItem.ID == mGameItem.BaseItem.ID && mGameItem.ItemNum < mGameItem.BaseItem.StackNum)
    //        {
    //            int newCount = mDraggedItem.ItemNum + mGameItem.ItemNum;
    //            if (newCount <= mGameItem.BaseItem.StackNum)
    //            {
    //                mGameItem.ItemNum = newCount;
    //                countLabel.text = mGameItem.ItemNum.ToString();

    //            }
    //            else
    //            {
    //                mGameItem.ItemNum = mGameItem.BaseItem.StackNum;
    //                mDraggedItem.ItemNum = newCount - mGameItem.BaseItem.StackNum;
    //                countLabel.text = mGameItem.ItemNum.ToString();
    //                SetItem(mDraggedItemIndex, mDraggedItem);
    //            }
    //        }
    //        else if (active)
    //        {
    //            GameItem ig = Replace(mDraggedItem);
    //            SetItem(mDraggedItemIndex, ig);
    //        }
    //        else
    //        {
    //            //如果该格子为锁，则将鼠标移动的物品弹回原来的格子
    //            SetItem(mDraggedItemIndex, mDraggedItem);
    //        }
    //        UIDragPanelContents dpc = go.GetComponent<UIDragPanelContents>();
    //        if (dpc)
    //            dpc.enabled = true;

    //        mDraggedItem = null;
    //        mDraggedItemIndex = -1;
    //        UpdateCursor();
    //    }
 
    //}

    //void UpdateCursor()
    //{
    //    if (mDraggedItem != null && mDraggedItem.BaseItem != null)
    //    {
    //        UIMoveingItem.Set(icon.atlas, mDraggedItem.BaseItem.IconID.ToString());
    //    }
    //    else
    //    {
    //        UIMoveingItem.Clear();
    //    }
    //}

    void Update()
    {
        GameItem i = observedItem;

        if (mGameItem != i)
        {
            mGameItem = i;

            BaseItem baseItem = (i != null) ? i.BaseItem : null;
            if (countLabel != null && mGameItem != null)
            {
                if (mGameItem.ItemNum > 1 && mGameItem.ItemNum <= 99)
                {
                    countLabel.text = mGameItem.ItemNum.ToString();
                }
                else
                    countLabel.text = "";
            }
            else if (countLabel != null && mGameItem == null)
            {
                countLabel.text = "";
            }

            if (icon != null)
            {
                if (baseItem == null)
                {
                    icon.enabled = false;
                    border.enabled = false;
                }
                else
                {
                    //Debug.Log("---------" + baseItem.IconID);
                    if (GlobalUI.LoadType == 1)
                    {
                        if (baseItem.ID > 322000 && baseItem.ID < 323000)
                        {
                            if (!GlobalUI.SceneAtlas.ContainsKey("Army"))
                                return;
                            if (!icon.atlas.name.Equals("Army"))
                            {
                                icon.atlas = GlobalUI.SceneAtlas["Army"];
                                Vector3 tmpV3 = icon.transform.localPosition;
                                tmpV3.z = -0.1f;
                                icon.transform.localPosition = tmpV3;
                            }
                        }
                        else
                        {
                            if (!GlobalUI.SceneAtlas.ContainsKey("Backpack"))
                                return;
                            if (!icon.atlas.name.Equals("Backpack"))
                            {
                                icon.atlas = GlobalUI.SceneAtlas["Backpack"];
                                Vector3 tmpV3 = icon.transform.localPosition;
                                tmpV3.z = 0f;
                                icon.transform.localPosition = tmpV3;
                            }
                        }
                    } 
                    icon.spriteName = baseItem.IconID;
                    icon.enabled = true;
                    UITools.NomalizeSpriteSize(icon, 64f, 1);
                    //icon.MakePixelPerfect();
                    border.spriteName = baseItem.QualityColor;
                    border.enabled = true;
                    border.MakePixelPerfect();
                }
            }
            this.gameObject.name = i != null ? i.BaseItem.ID.ToString() : "null";
            
        }
    }
}
