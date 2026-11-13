using UnityEngine;
using System.Collections;

public class UIHero : MonoBehaviour {

    //public bool inverse = false;
    public UISprite headImage;
    public UISprite statusIcon;
    [HideInInspector]
    public HeroListManager manager;
    //[HideInInspector]
    public int index = -1;

    bool mUsingDelegates = false;

    void Start()
    {

        if (headImage == null)
            headImage = transform.Find("Icon").GetComponent<UISprite>();

        UICheckbox chk = GetComponent<UICheckbox>();

        if (chk != null)
        {
            mUsingDelegates = true;
            chk.onStateChange += OnActivateDelegate;
        }
    }

    void OnActivateDelegate(bool isActive)
    {
        if (isActive)
        {
            //Debug.Log("------------" + gameObject.name + "------------");
            //调用刷新属性面板的方法
            HeroBackpackPanelControl hpc = HeroBackpackPanelControl.GetInstance();
            if(hpc == null)
                hpc = FindObjectOfType(typeof(HeroBackpackPanelControl)) as HeroBackpackPanelControl;
            hpc.RefreshAttribute(this.index);
            //HeroBackpackPanelControl.GetInstance().RefreshAttribute(this.index);
            HeroBackpackPanelControl.SetCurrentHeroIndex(this.index);
            
            HeroLinkPackage.GetInstance().CurrentHeroIndex = this.index;
            //Debug.Log("HeroListManager.mHeroList[this.index].EquipmentsID.Count = " + HeroListManager.mHeroList[this.index].EquipmentsID.Count);
            //UIEquipment.GetInstance().BatchEquip(HeroListManager.mHeroList[this.index].EquipmentsID);
            //-------强化等级介入-------
            UIEquipment.GetInstance().BatchEquip(HeroListManager.mHeroList[this.index].EquipmentsInfo);
        }
        //UIBackpack.GetInstance().
    }

    /// <summary>
    /// Legacy functionality -- keeping it for backwards compatibility.
    /// </summary>

    void OnActivate(bool isActive) { if (!mUsingDelegates) OnActivateDelegate(isActive); }
}
