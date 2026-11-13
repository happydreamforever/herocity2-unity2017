using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ArmChoosePanelControl : MonoBehaviour
{
    Transform myTransForm = null;
    Transform mArmyOfAll = null;
    Transform mArmOfFuse = null;
    Transform mArmOfNoFuse = null;
    // Use this for initialization
    void Awake()
    {
        myTransForm = this.transform;
    }
    void Start()
    {
        InitializeAllObj();
    }


    public void InitializeAllObj()
    {
        mArmyOfAll=myTransForm.Find("ArmOfAll");
        mArmOfFuse=myTransForm.Find("ArmOfFuse");
        mArmOfNoFuse=myTransForm.Find("ArmOfNoUse");
        UIEventListener.Get(mArmyOfAll.gameObject).onClick += OnArmOfAll;
        UIEventListener.Get(mArmOfFuse.gameObject).onClick += OnArmOfFuse;
        UIEventListener.Get(mArmOfNoFuse.gameObject).onClick += OnArmOfNoUse;

        UIEventListener.Get(myTransForm.Find("ChooseClose").gameObject).onClick += OnCloseChoosePanel;
    }

    void OnCloseChoosePanel(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.ArmChoosePanelControl);
    }

    void OnArmOfAll(GameObject go)
    {
        mArmyOfAll.Find("Background1").GetComponent<UISprite>().enabled = true;
        mArmOfFuse.Find("Background1").GetComponent<UISprite>().enabled = false;
        mArmOfNoFuse.Find("Background1").GetComponent<UISprite>().enabled = false;
        GUIManager.Instance.RemoveUIView(UIConfig.ArmChoosePanelControl);   
    }

    void OnArmOfFuse(GameObject go)
    {
        mArmyOfAll.Find("Background1").GetComponent<UISprite>().enabled = false;
        mArmOfFuse.Find("Background1").GetComponent<UISprite>().enabled = true;
        mArmOfNoFuse.Find("Background1").GetComponent<UISprite>().enabled = false;
        GUIManager.Instance.RemoveUIView(UIConfig.ArmChoosePanelControl);
    }

    void OnArmOfNoUse(GameObject go)
    {
        mArmyOfAll.Find("Background1").GetComponent<UISprite>().enabled = false;
        mArmOfFuse.Find("Background1").GetComponent<UISprite>().enabled = false;
        mArmOfNoFuse.Find("Background1").GetComponent<UISprite>().enabled = true;
        GUIManager.Instance.RemoveUIView(UIConfig.ArmChoosePanelControl);
    }
}
