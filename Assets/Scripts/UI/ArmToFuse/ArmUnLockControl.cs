using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ArmUnLockControl : MonoBehaviour
{
    Transform myTransform = null;
    Transform mClosePanel = null;
    Transform mLeft = null;
    Transform mRight = null;
    Transform mArmFuseButton = null;
    UILabel mArmUnLockLabel = null;

    GameObject mArmUnLockChild = null;
    GameObject mArmChooseChild = null;
    
    GameObject mPageOne = null;
    GameObject mPageTwo = null;

    private bool mUpdatePage = false;
    private int mArmOfNew = 0;
    // Use this for initialization
    void Awake()
    {
        Initialzation();
        //
        //mPageOne = GameObject.Find("Checkbox0");
        //mPageTwo = GameObject.Find("Checkbox1"); ;
    }

    //初始化
    void Initialzation()
    {
        mArmUnLockChild = Resources.Load("UI/Prefab/ArmChooseItem") as GameObject;
        myTransform = this.transform;
        mClosePanel = myTransform.Find("CloseButton");
        mLeft = myTransform.Find("Left");
        mRight = myTransform.Find("Right");
        mArmFuseButton = myTransform.Find("ArmUnLockButton");
        mArmChooseChild = GameObject.Find("ArmUnLockChoose");
        UIEventListener.Get(mClosePanel.gameObject).onClick += OnClosePanel;
        UIEventListener.Get(mArmFuseButton.gameObject).onClick += OnArmFuse;

        mArmUnLockLabel = myTransform.Find("ArmUnLockLabel").GetComponent<UILabel>();
    }

    /// <summary>
    /// 关闭按钮
    /// </summary>
    /// <param name="go"></param>
    void OnClosePanel(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.ArmUnLockPanel);
    }

    /// <summary>
    /// 兵种融合
    /// </summary>
    /// <param name="go"></param>
    void OnArmFuse(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.ArmUnLockPanel);
        if (GUIManager.Instance.GetUIView(UIConfig.ArmCallOrStarUpPanel) == null)
        {
            GUIManager.Instance.AddUIView(UIConfig.ArmCallOrStarUpPanel);
        }
    }

    // Update is called once per frame
    //void Update()
    //{
    //    if (mUpdatePage)
    //    {
    //        SetArmPage(mArmChooseChild.transform.localPosition.x);
    //    }
    //}

    /// <summary>
    /// 显示被解锁的兵种
    /// </summary>
    /// <param name="armNum"></param>
    public void ArmUnLockInit(string armId)
    {
        int armNum = 0;
        string[] lockArmId = armId.Split(',');
        armNum = lockArmId.Length;
        mArmOfNew = armNum;
        if (armNum <= 2)
        {
            mLeft.gameObject.SetActive(false);
            mRight.gameObject.SetActive(false);
        }
        else
        {
            mLeft.gameObject.SetActive(false);
            mRight.gameObject.SetActive(true);
        }
        for (int i = 0; i < armNum; i++)
        {
            GameObject armUnLockChild = NGUITools.AddChild(mArmChooseChild, mArmUnLockChild);
            Transform t = armUnLockChild.transform;
            t.localPosition = new Vector3(-70 + i * 170, -50, -0.01f); 
            NGUITools.AddWidgetCollider(armUnLockChild);
            armUnLockChild.AddComponent<UIDragPanelContents>();
            armUnLockChild.AddComponent<ArmChooseItem>();
            ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(int.Parse(lockArmId[i]));
            armUnLockChild.GetComponent<ArmChooseItem>().SetArmName(armyInfo.getName());
            armUnLockChild.GetComponent<ArmChooseItem>().SetArmPhoto(armyInfo.getFullImage(),false);
            armUnLockChild.GetComponent<ArmChooseItem>().BoolIsLock(false);
            armUnLockChild.GetComponent<ArmChooseItem>().BoolIsNew(false);
            UIEventListener.Get(armUnLockChild).onClick += OnGetArmyInfo;
        }
    }

    /// <summary>
    /// 设置魂石名
    /// </summary>
    /// <param name="soulId"></param>
    public void SetSoulName(string soulId)
    {
        string[] lockSoulId = soulId.Split(',');
        ArmyComposeInfo armyComposeInfo = XMLManager.armyCompose.GetArmyComposeById(int.Parse(lockSoulId[0]));
        Debug.Log("**********" + armyComposeInfo.Name);
        mArmUnLockLabel.text = Global.Text.GetText("ArmyUnLock3") + "[00FF00]" +armyComposeInfo.Name+"[-]"+ Global.Text.GetText("ArmyUnLock4");//armyComposeInfo.Name;
    }

    void OnGetArmyInfo(GameObject go)
    {

    }

    public void  SetArmPage(float posX)
    {
        float choosePosX = 0;
        if (mArmOfNew == 3)
        {
            choosePosX = -145;
        }
        else
        {
            choosePosX = -280;
        }
        if (posX < choosePosX)
        {
            mPageOne.transform.Find("Checkmark").GetComponent<UISprite>().enabled = false;
            mPageTwo.transform.Find("Checkmark").GetComponent<UISprite>().enabled = true;
            mUpdatePage = false;
        }
        else
        {
            mPageOne.transform.Find("Checkmark").GetComponent<UISprite>().enabled = true;
            mPageTwo.transform.Find("Checkmark").GetComponent<UISprite>().enabled = false;
            mUpdatePage = false;
        }
    }
}
