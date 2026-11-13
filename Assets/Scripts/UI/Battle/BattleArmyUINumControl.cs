using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class ArmyNumDate
{
    private string content;
    public string Content
    {
        get { return content; }
        set { content = value; }
    }

    private GameObject target;
    public GameObject Target
    {
        get { return target; }
        set { target = value; }
    }

    private GameObject uiTarget;
    public GameObject UITarget
    {
        get { return uiTarget; }
        set { uiTarget = value; }
    }

    private float armyHeight;
    public float ArmyHeight
    {
        get { return armyHeight; }
        set { armyHeight = value; }
    }

}
public class BattleArmyUINumControl : MonoBehaviour
{
    private Camera mWorldCamera;
    private Camera mGUICamera;
    private static BattleArmyUINumControl mInstance;

    private Dictionary<string, ArmyNumDate> listArmyNum;

    private GameObject mArmyNumGO;

    public static BattleArmyUINumControl Instance
    {
        get
        {
            return mInstance;
        }
        set
        {
            mInstance = value;
        }
    }
    // Use this for initialization
    void Awake()
    {
        mInstance = this;
        listArmyNum = new Dictionary<string, ArmyNumDate>();
        mArmyNumGO = transform.Find("armyLabel").gameObject;

        if (mWorldCamera == null)
        {
            mWorldCamera = GameObject.Find("Main Camera").GetComponent<Camera>();
        }
        if (mGUICamera == null)
        {
            mGUICamera = GameObject.Find("UI/UICamera").GetComponent<Camera>();
        }
    }
    /// <summary>
    /// 添加新的label
    /// </summary>
    /// <param name="key"></param>
    /// <param name="armyDate"></param>
    public void AddArmyNum(string key, GameObject target, string content, float armyHeight, Color color, bool isArmy)
    {
        if (listArmyNum.ContainsKey(key))
        {
            Destroy(listArmyNum[key].UITarget);
            listArmyNum.Remove(key);
        }
        listArmyNum.Add(key, CreateLabel(target, content, color, armyHeight, isArmy));
    }

    private ArmyNumDate CreateLabel(GameObject _targetGo, string _content, Color color, float height, bool isArmy)
    {
        ArmyNumDate ad = new ArmyNumDate();
        GameObject child = NGUITools.AddChild(gameObject, mArmyNumGO);
        child.SetActive(true);
        child.GetComponentInChildren<UILabel>().text = _content;
        //child.GetComponentInChildren<UILabel>().color = color;
        child.GetComponentInChildren<UILabel>().color = Color.white;
        if (isArmy)
        {
            child.transform.Find("lv").gameObject.SetActive(false);
            //是敌人
        }
        else
        {
            child.transform.Find("hong").gameObject.SetActive(false);
            //自己
        }
        child.transform.localScale = new Vector3(1f, 1f, 0f);
        child.SetActive(true);
        ad.Content = _content;
        ad.Target = _targetGo;
        ad.UITarget = child;
        ad.ArmyHeight = height;
        return ad;
    }

    /// <summary>
    /// 改变label内容
    /// </summary>
    /// <param name="key"></param>
    /// <param name="content"></param>
    public void ChangeArmyContent(string key, string content)
    {
        UnityTimer.Start(this, 1.4f, delegate
        {
            if (!listArmyNum.ContainsKey(key))
            {
                return;
            }
            if (listArmyNum.ContainsKey(key))
            {
                listArmyNum[key].Content = content;
                listArmyNum[key].UITarget.GetComponentInChildren<UILabel>().text = content;
            }
        });
    }

    public string GetArmyContent(string key)
    {
        return listArmyNum.ContainsKey(key) ? listArmyNum[key].UITarget.GetComponent<UILabel>().text : "";
    }

    public void OnDestoryArmycontent(string key)
    {
        UnityTimer.Start(this, 1.4f, delegate
        {
            if (!listArmyNum.ContainsKey(key))
            {
                return;
            }
            Destroy(listArmyNum[key].UITarget);
            listArmyNum.Remove(key);
        });

    }

    public void OnDestoryArmycontent(string key, float t)
    {
        if (!listArmyNum.ContainsKey(key))
        {
            return;
        }
        Destroy(listArmyNum[key].UITarget, t);
        listArmyNum.Remove(key);
    }
    void LateUpdate()
    {
        foreach (ArmyNumDate ad in listArmyNum.Values)
        {
            if (ad.Target == null || ad.UITarget == null)
            {
                continue;
            }
            Vector3 pos = mWorldCamera.WorldToViewportPoint(new Vector3(ad.Target.transform.position.x, ad.Target.transform.position.y + ad.ArmyHeight, ad.Target.transform.position.z));
            //Vector3 pos = mWorldCamera.WorldToViewportPoint(new Vector3(ad.Target.transform.position.x + 10, ad.Target.transform.position.y - 10, ad.Target.transform.position.z));
            pos = mGUICamera.ViewportToWorldPoint(pos);
            if (pos.z < 0)
            {
                pos = new Vector3(-10000f, 0f, 0f);
            }
            pos.z = 0f;
            ad.UITarget.transform.position = pos;
            if (mGUICamera.orthographic)
            {
                //ad.UITarget.transform.position = NGUIMath.ApplyHalfPixelOffset(ad.UITarget.transform.position, ad.UITarget.transform.localScale);
            }
        }
    }
}
