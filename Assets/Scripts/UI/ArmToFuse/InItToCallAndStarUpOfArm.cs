using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Resource;

public class InItToCallAndStarUpOfArm : MonoBehaviour
{
    static private InItToCallAndStarUpOfArm mInstance;
    static public InItToCallAndStarUpOfArm Instance
    {
        set
        {
            mInstance = value;
        }
        get
        {
            return mInstance;
        }
    }

    Dictionary<int, int> mSoulCount = new Dictionary<int, int>();                       //魂石列表
    List<int> mYetHaveArm = new List<int>();
    List<int> mTwoClass = new List<int>();


    public List<ArmyStarUpInfo> mArmList = new List<ArmyStarUpInfo>();                  //兵种列表
    public List<SoulRockInfo> mSoulList = new List<SoulRockInfo>();                     //魂石列表
    Dictionary<int, ArmyStarUpInfo> mArmDic = new Dictionary<int, ArmyStarUpInfo>();    //兵种列表

    Dictionary<int, string> mCallOfArmyInfo = new Dictionary<int, string>();            //召唤的兵种信息

    public bool isStarUpReq = false;
    bool isAround = false;
    GameObject mEffectOfCall = null;
    GameObject mCamera = null;
    WWW www = null;
    Shader mRoleShader = null;
    // Use this for initialization
    void Awake()
    {
        mInstance = this;
    }

    void Start()
    {
        mRoleShader = Resources.Load("Shader/" + "Transparent-Cutout-Unlit", typeof(Shader)) as Shader;
    }

    #region CallOfArm

    /// <summary>
    /// 用于显示魂石
    /// </summary>
    /// <param name="soulNum"></param>
    public void CreateSoulList(string soulNum)
    {
        mSoulCount.Clear();
        int curSoulCount = 0;
        int soulRockNum = 0;
        if (!string.IsNullOrEmpty(soulNum))
        {
            string[] soulList = soulNum.Split(';');
            int index = soulList.Length;
            for (int i = 0; i < index; i++)
            {
                string[] soulInfo = soulList[i].Split(':');
                for (int j = curSoulCount; j < curSoulCount + int.Parse(soulInfo[1]); j++)
                {
                    CallOfArmPanel.Instance.ShowSoulItem(j, int.Parse(soulInfo[0]));
                    mSoulCount.Add(j, int.Parse(soulInfo[0]));
                    soulRockNum = curSoulCount + int.Parse(soulInfo[1]);
                }
                curSoulCount = curSoulCount + int.Parse(soulList[i].Split(':')[1]);
            }
        }
        if (CallOfArmPanel.Instance != null)
        {
            CallOfArmPanel.Instance.ShowSoulStoneNum(soulRockNum);
            if (soulRockNum == 0) CallOfArmPanel.Instance.ShowEmptySoulList();
        }
    }

    /// <summary>
    /// 获取魂石By Index
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public int GetSoulByKey(int index)
    {
        if (mSoulCount.ContainsKey(index))
            return mSoulCount[index];
        return 0;
    }

    /// <summary>
    /// 用于显示兵种
    /// </summary>
    /// <param name="unLockArm"></param>
    /// <param name="lockArm"></param>
    public void CreateArmList(string unLockArmList, string lockArmList)
    {
        mYetHaveArm.Clear();
        mCallOfArmyInfo.Clear();
        int unLockIndex = 0;
        if (unLockArmList != "")
        {
            string[] unLockArm = unLockArmList.Split(',');
            unLockIndex = unLockArm.Length;
            for (int i = 0; i < unLockIndex; i++)
            {
                string[] armyInfo = unLockArm[i].Split(':');
                int star = 0;
                if (armyInfo[1] != "")
                    star = int.Parse(armyInfo[1]);
                CallOfArmPanel.Instance.ShowArmInfo(i, int.Parse(armyInfo[0]), false, star);
                string callOfArmyInfo = armyInfo[0] + "," + star;
                mCallOfArmyInfo.Add(i, callOfArmyInfo);
                mYetHaveArm.Add(int.Parse(armyInfo[0]));
            }
        }
        if (lockArmList != "")
        {
            string[] lockArm = lockArmList.Split(',');
            int lockIndex = lockArm.Length;
            for (int j = unLockIndex; j < unLockIndex + lockIndex; j++)
            {
                CallOfArmPanel.Instance.ShowArmInfo(j, int.Parse(lockArm[j - unLockIndex]), true, 0);
                string callOfArmyInfo = lockArm[j - unLockIndex] + "," + 0;
                mCallOfArmyInfo.Add(j, callOfArmyInfo);
            }
        }
    }

    /// <summary>
    /// 根据召唤的索引获得兵种信息
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public string GetCallOfArmyInfo(int index)
    {
        if (mCallOfArmyInfo.ContainsKey(index))
            return mCallOfArmyInfo[index];
        return "";
    }

    /// <summary>
    /// 显示召唤出的兵种
    /// </summary>
    /// <param name="armId"></param>
    public void GetCallArmy(int armId)
    {
        int index = mYetHaveArm.Count;
        bool yetHave = false;
        if (GUIManager.Instance.GetUIView(UIConfig.CallOfArm))
        {
            SendMessageOfArmyFuse.Instance.SendGetSoulInfo();
            CallOfArmPanel.Instance.OnSoulStoneClick();
        }
        for (int i = 0; i < index; i++)
        {
            if (armId == mYetHaveArm[i])
            {
                yetHave = true;
            }
        }

        GUIManager.Instance.GetUIView(UIConfig.CallOfArm).transform.position = new Vector3(100000f, 0, 0);

        mEffectOfCall = Instantiate(Resources.Load("EffectOfCall/EffectOfCall")) as GameObject;

        ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(armId);
        string pathName = GetLocalFullPath("Role/" + StrUtil.GetMd5PathStr(armyInfo.getModel()) + GlobalUI.DependSuffix);
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhaohuan);
        UnityTimer.Start(this, 0.8f, delegate()
        {
            StartCoroutine(DownLoadArmy(pathName, armyInfo.getModel()));
        });

        CityUIControl control = GUIManager.Instance.GetUIView(UIConfig.CityPanel).GetComponent<CityUIControl>();
        control.BoolHideThisUI(false);
        UnityTimer.Start(this, 5.0f, delegate()
        {
            //DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
            //dbc.ShowButton(true, 1);
            if (yetHave)
            {
                DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
                dbc.ShowButton(true, 1);
                dbc.SetDialogBoxContent(Global.Text.GetText("CallArmYet0") + "[ffa800]" + " " + armyInfo.getName() + " !" + "[-]" + Global.Text.GetText("CallArmYet1") + "[ffa800]" + " + " + XMLManager.baseInfo.GetBaseInfo().OnAddArmNum + " !" + "[-]");
                dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, EnsureFunc);
                dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Close, EnsureFunc);
                dbc.SetDialogBoxType(DialogBoxControl.Type.Prompt);
            }
            else
            {
#if !PLATFORM_PP && !PLATFORM_UC
                if (int.Parse(armyInfo.ArmyClass) > 4)
                {
                    CallArmSucessPanelControl caspc = GUIManager.Instance.AddAndGetUIViewComponent<CallArmSucessPanelControl>(UIConfig.CallArmSucessPanel);
                    caspc.SetContent(Global.Text.GetText("CallArmNoYet") + "[ffa800]" + armyInfo.getName() + "!" + "[-]", EnsureFunc);
                }
                else
                {
                    DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
                    dbc.ShowButton(true, 1);
                    dbc.SetDialogBoxContent(Global.Text.GetText("CallArmNoYet") + "[ffa800]" + armyInfo.getName() + "!" + "[-]");
                    dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, EnsureFunc);
                    dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Close, EnsureFunc);
                    dbc.SetDialogBoxType(DialogBoxControl.Type.Prompt);
                }
#else
                    DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
                    dbc.ShowButton(true, 1);
                    dbc.SetDialogBoxContent(Global.Text.GetText("CallArmNoYet") + "[ffa800]" + armyInfo.getName() + "!" + "[-]");
                    dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, EnsureFunc);
                    dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Close, EnsureFunc);
                    dbc.SetDialogBoxType(DialogBoxControl.Type.Prompt);
#endif
                //dbc.SetDialogBoxContent(Global.Text.GetText("CallArmNoYet") + "[ffa800]" + armyInfo.getName() + "!" + "[-]");
            }
            //dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, EnsureFunc);
            //dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Close, EnsureFunc);
            //dbc.SetDialogBoxType(DialogBoxControl.Type.Prompt);
        });
    }

    /// <summary>
    /// 响应鼠标点击事件
    /// </summary>
    /// <param name="go"></param>
    void EnsureFunc(GameObject go)
    {
        Destroy(mEffectOfCall);
        if(GUIManager.Instance.GetUIView(UIConfig.CityPanel) != null)
        {
            CityUIControl control = GUIManager.Instance.GetUIView(UIConfig.CityPanel).GetComponent<CityUIControl>();
            control.BoolHideThisUI(true);
        }
        if(mCamera != null)
            mCamera.SetActive(true);
        if (GUIManager.Instance.GetUIView(UIConfig.CallOfArm))
        {
            GUIManager.Instance.RemoveUIView(UIConfig.CallOfArm);
            www.assetBundle.Unload(true);
        }
    }

    /// <summary>
    /// 加载兵种信息
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    private IEnumerator DownLoadArmy(string path, string model)
    {
        www = new WWW(path);
        yield return www;
        if (www.error != null)
        {
            yield break;
        }

        if (www.isDone)
        {
            mCamera = GameObject.Find("Camera");
            if (mCamera == null)
            {
                mCamera = GameObject.Find("Main Camera");
            }
            //mCamera.SetActive(false);
            GameObject go = NGUITools.AddChild(mEffectOfCall, www.assetBundle.MainAsset() as GameObject);
            for (int i = 0; i < go.transform.childCount; i++)
            {
                go.transform.GetChild(i).gameObject.layer = 4;
            }

            foreach (SkinnedMeshRenderer smr in go.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                smr.material.shader = mRoleShader;
            }
            if (model == "230031")
            {
                go.transform.localScale = new Vector3(2, 2, 2);
            }
            else
            {
                go.transform.localScale = new Vector3(3, 3, 3);
            }
            Quaternion rotationTo = Quaternion.identity;
            rotationTo.y = go.transform.localRotation.y + 108000;
            TweenRotation.Begin(go, 3.0f, rotationTo);
            UnityTimer.Start(this, 3.0f, delegate()
            {
                go.transform.GetComponent<Animation>().Play("attack");
            });
        }
    }

    #endregion

    #region StarUp

    public void CreateStarUpArmList()
    {
        mArmDic.Clear();
        StarOfArmPanel.Instance.ClearArmList();
        int index = mArmList.Count;
        if (index > 0)
        {
            for (int i = 0; i < index; i++)
            {
                StarOfArmPanel.Instance.CreateArmList(i, mArmList[i]);
                mArmDic.Add(i, mArmList[i]);
            }
        }
    }

    /// <summary>
    /// 获取兵种的信息
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public ArmyStarUpInfo GetArmIdByArmDic(int index)
    {
        if (mArmDic.ContainsKey(index))
            return mArmDic[index];
        return null;
    }

    #endregion

    public static string GetLocalFullPath(string fileName)
    {
        string pathName = "";
        if (Application.platform == RuntimePlatform.Android)
        {
            pathName = ResourceManager.GetLocalAssetPath();
        }
        else if (Application.platform == RuntimePlatform.IPhonePlayer)
        {
            pathName = "File://" + Application.dataPath + "/Raw/";
        }
        else
        {
            pathName = "file://" + Application.dataPath + "/StreamingAssets/";
        }

        return pathName + fileName;
    }
}
