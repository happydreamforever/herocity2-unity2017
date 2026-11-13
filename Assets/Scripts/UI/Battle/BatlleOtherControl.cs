using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BatlleOtherControl : MonoBehaviour
{
    private BattleArmyUINumControl armyNumControl;
    public BattleArmyUINumControl ArmyNumControl
    {
        get
        {
            return armyNumControl;
        }
    }
    private GameObject loseBloodPrefab;
    // Use this for initialization
    void Awake()
    {
        armyNumControl = transform.Find("armyNum").gameObject.AddComponent<BattleArmyUINumControl>();
        loseBloodPrefab = transform.Find("loseBlood").gameObject;
    }
    //战场兵种数量方法
    public void AddArmyNum(string key, GameObject target, string content, float armyHeight, Color color, bool isArmy)
    {
        if (armyNumControl == null)
        {
            armyNumControl = transform.Find("armyNum").gameObject.AddComponent<BattleArmyUINumControl>();
            loseBloodPrefab = transform.Find("loseBlood").gameObject;
        }
        armyNumControl.AddArmyNum(key, target, content, armyHeight, color, isArmy);
    }
    public void ChangeArmyContent(string key, string content)
    {
        armyNumControl.ChangeArmyContent(key, content);
    }
    public string GetArmyContent(string key)
    {
        return armyNumControl.GetArmyContent(key);
    }
    public void OnDestoryArmycontent(string key)
    {
        armyNumControl.OnDestoryArmycontent(key);
    }
    public void OnDestoryArmycontent(string key, float t)
    {
        armyNumControl.OnDestoryArmycontent(key, t);
    }
    //掉血的方法
    public void SetLoseBloodLabel(List<LoseBloodInfo> info)
    {
        if (info == null || info.Count < 1)
        {
            return;
        }
        UnityTimer.Start(this, 0.5f, delegate()
        {
            foreach (LoseBloodInfo loseInfo in info)
            {
                GameObject child = NGUITools.AddChild(gameObject, loseBloodPrefab);
                child.SetActive(true);
                BattleLoseBloodControl childControl = child.GetComponent<BattleLoseBloodControl>();
                if (childControl == null)
                {
                    childControl = child.AddComponent<BattleLoseBloodControl>();
                }
                childControl.Target = loseInfo.Target;
                childControl.SetLabel(loseInfo.LoseBloodNum,loseInfo.LoseArmyNum);
                childControl.SetNPCHeight(loseInfo.Height);
            }
        });

    }

    /// <summary>
    /// 显示或者隐藏兵种信息
    /// </summary>
    /// <param name="isShow"></param>
    public void ShowOrHideArmyNum(bool isShow)
    {
        if (isShow)
            this.gameObject.transform.GetComponent<UIPanel>().alpha = 1;
       else
            this.gameObject.transform.GetComponent<UIPanel>().alpha = 0;
    }
}
